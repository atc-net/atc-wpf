namespace Atc.Wpf.Hardware.Services;

/// <summary>
/// Enumerates and watches the paired Bluetooth devices through a WinRT device watcher.
/// </summary>
public sealed class BluetoothDeviceService : IBluetoothDeviceService
{
    private const string IsConnectedPropertyKey = "System.Devices.Aep.IsConnected";

    private static readonly TimeSpan JustConnectedDuration = TimeSpan.FromSeconds(3);

    private static readonly string[] RequestedProperties =
    {
        IsConnectedPropertyKey,
    };

    private readonly IDeviceWatcherHost watcher;
    private int watchCount;
    private bool initialEnumerationCompleted;
    private bool disposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="BluetoothDeviceService"/> class.
    /// </summary>
    public BluetoothDeviceService()
        : this(new DeviceWatcherHost(
            Windows.Devices.Bluetooth.BluetoothDevice.GetDeviceSelectorFromPairingState(true),
            RequestedProperties))
    {
    }

    internal BluetoothDeviceService(IDeviceWatcherHost watcher)
    {
        this.watcher = watcher ?? throw new ArgumentNullException(nameof(watcher));
        Devices = new ObservableCollection<BluetoothDeviceInfo>();

        this.watcher.Added += OnAdded;
        this.watcher.Removed += OnRemoved;
        this.watcher.Updated += OnUpdated;
        this.watcher.EnumerationCompleted += OnEnumerationCompleted;
    }

    /// <inheritdoc />
    public ObservableCollection<BluetoothDeviceInfo> Devices { get; }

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

        for (var i = Devices.Count - 1; i >= 0; i--)
        {
            if (!foundIds.Contains(Devices[i].DeviceId))
            {
                Devices[i].State = DeviceState.Disconnected;
            }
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

    private void OnUpdated(
        object? sender,
        DeviceSnapshotEventArgs e)
    {
        // An update only carries the properties that changed; a missing IsConnected means it did not change.
        if (e.Snapshot.IsConnected is not { } isConnected)
        {
            return;
        }

        var existing = FindByDeviceId(e.Snapshot.Id);
        if (existing is not null)
        {
            existing.IsConnected = isConnected;
        }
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

        // Older enumerations without the IsConnected property only know whether the device is enabled.
        var isConnected = snapshot.IsConnected ?? snapshot.IsEnabled;

        if (existing is not null)
        {
            if (existing.State is DeviceState.Disconnected)
            {
                existing.State = DeviceState.Available;
            }

            existing.IsConnected = isConnected;
            return;
        }

        var newInfo = new BluetoothDeviceInfo(
            deviceId: snapshot.Id,
            friendlyName: snapshot.Name,
            isPaired: snapshot.IsPaired ?? true,
            isConnected: isConnected)
        {
            State = isInitialEnumeration
                ? DeviceState.Available
                : DeviceState.JustConnected,
        };

        Devices.Add(newInfo);

        if (newInfo.State is DeviceState.JustConnected)
        {
            JustConnectedTimer.TransitionToAvailableAfter(
                () => newInfo.State,
                state => newInfo.State = state,
                JustConnectedDuration);
        }
    }

    private BluetoothDeviceInfo? FindByDeviceId(string deviceId)
    {
        for (var i = 0; i < Devices.Count; i++)
        {
            if (string.Equals(Devices[i].DeviceId, deviceId, StringComparison.OrdinalIgnoreCase))
            {
                return Devices[i];
            }
        }

        return null;
    }
}