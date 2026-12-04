namespace Atc.Wpf.Hardware.Services;

/// <summary>
/// Enumerates and watches the serial (COM) ports of the system through a WinRT device watcher.
/// </summary>
public sealed class SerialPortService : ISerialPortService
{
    private const string PortNamePropertyKey = "System.DeviceInterface.Serial.PortName";

    private static readonly TimeSpan JustConnectedDuration = TimeSpan.FromSeconds(3);

    private static readonly string[] RequestedProperties =
    {
        PortNamePropertyKey,
    };

    private readonly IDeviceWatcherHost watcher;
    private readonly System.Threading.Lock syncRoot = new();
    private int watchCount;
    private bool initialEnumerationCompleted;
    private bool disposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="SerialPortService"/> class.
    /// </summary>
    public SerialPortService()
        : this(new DeviceWatcherHost(SerialDevice.GetDeviceSelector(), RequestedProperties))
    {
    }

    internal SerialPortService(IDeviceWatcherHost watcher)
    {
        this.watcher = watcher ?? throw new ArgumentNullException(nameof(watcher));
        Ports = new ObservableCollection<SerialPortInfo>();

        this.watcher.Added += OnAdded;
        this.watcher.Removed += OnRemoved;
        this.watcher.Updated += OnUpdated;
        this.watcher.EnumerationCompleted += OnEnumerationCompleted;
    }

    /// <inheritdoc />
    public ObservableCollection<SerialPortInfo> Ports { get; }

    /// <inheritdoc />
    public void StartWatching()
    {
        // Several pickers can share one service: the watcher runs while at least one of them watches.
        watchCount++;

        if (watchCount != 1)
        {
            return;
        }

        try
        {
            watcher.StartWatching();
        }
        catch
        {
            watchCount--;
            throw;
        }
    }

    /// <inheritdoc />
    public void StopWatching()
    {
        if (watchCount == 0)
        {
            return;
        }

        watchCount--;

        if (watchCount == 0)
        {
            watcher.StopWatching();
        }
    }

    /// <inheritdoc />
    public async Task RefreshAsync()
    {
        var host = watcher;
        var found = await host.FindAllAsync().ConfigureAwait(false);

        // The collection is bound to the picker and the watcher events already arrive on the UI thread,
        // so the sync has to run there too, whichever thread called RefreshAsync.
        await host.InvokeOnUiAsync(() => SyncWith(found)).ConfigureAwait(false);
    }

    private void SyncWith(IReadOnlyList<DeviceSnapshot> found)
    {
        var foundIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var snapshot in found)
        {
            foundIds.Add(snapshot.Id);
            UpsertFromSnapshot(snapshot, isInitialEnumeration: true);
        }

        for (var i = Ports.Count - 1; i >= 0; i--)
        {
            if (!foundIds.Contains(Ports[i].DeviceId))
            {
                Ports[i].State = DeviceState.Disconnected;
            }
        }
    }

    /// <inheritdoc />
    public async Task<bool> ProbeInUseAsync(SerialPortInfo port)
    {
        ArgumentNullException.ThrowIfNull(port);

        try
        {
            using var device = await SerialDevice.FromIdAsync(port.DeviceId);
            return device is null;
        }
        catch (UnauthorizedAccessException)
        {
            return true;
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (disposed)
        {
            return;
        }

        disposed = true;

        watcher.Added -= OnAdded;
        watcher.Removed -= OnRemoved;
        watcher.Updated -= OnUpdated;
        watcher.EnumerationCompleted -= OnEnumerationCompleted;
        watcher.Dispose();
    }

    private void OnAdded(
        object? sender,
        DeviceSnapshotEventArgs e)
        => UpsertFromSnapshot(e.Snapshot, isInitialEnumeration: !initialEnumerationCompleted);

    private void OnRemoved(
        object? sender,
        DeviceRemovedEventArgs e)
    {
        var existing = FindByDeviceId(e.DeviceId);
        if (existing is not null)
        {
            existing.State = DeviceState.Disconnected;
        }
    }

    private static void OnUpdated(
        object? sender,
        DeviceSnapshotEventArgs e)
    {
        // Property updates (rare for serial). No-op today.
    }

    private void OnEnumerationCompleted(
        object? sender,
        EventArgs e)
    {
        initialEnumerationCompleted = true;
    }

    private void UpsertFromSnapshot(
        DeviceSnapshot snapshot,
        bool isInitialEnumeration)
    {
        var existing = FindByDeviceId(snapshot.Id);

        if (existing is not null)
        {
            if (existing.State is DeviceState.Disconnected)
            {
                existing.State = DeviceState.Available;
            }

            return;
        }

        var portName = snapshot.PortName ?? snapshot.Name;

        var (vid, pid) = UsbIdParser.Parse(snapshot.Id);

        var newInfo = new SerialPortInfo(
            deviceId: snapshot.Id,
            portName: portName,
            friendlyName: snapshot.Name,
            vendorId: vid,
            productId: pid)
        {
            State = isInitialEnumeration
                ? DeviceState.Available
                : DeviceState.JustConnected,
        };

        lock (syncRoot)
        {
            Ports.Add(newInfo);
        }

        if (newInfo.State is DeviceState.JustConnected)
        {
            JustConnectedTimer.TransitionToAvailableAfter(
                () => newInfo.State,
                state => newInfo.State = state,
                JustConnectedDuration);
        }
    }

    private SerialPortInfo? FindByDeviceId(string deviceId)
    {
        for (var i = 0; i < Ports.Count; i++)
        {
            if (string.Equals(Ports[i].DeviceId, deviceId, StringComparison.OrdinalIgnoreCase))
            {
                return Ports[i];
            }
        }

        return null;
    }
}