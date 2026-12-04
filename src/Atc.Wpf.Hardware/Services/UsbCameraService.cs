namespace Atc.Wpf.Hardware.Services;

/// <summary>
/// Enumerates and watches the video capture devices (cameras) of the system through a WinRT device watcher.
/// </summary>
public sealed class UsbCameraService : IUsbCameraService
{
    private static readonly TimeSpan JustConnectedDuration = TimeSpan.FromSeconds(3);

    private readonly IDeviceWatcherHost watcher;
    private int watchCount;
    private bool initialEnumerationCompleted;
    private bool disposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="UsbCameraService"/> class.
    /// </summary>
    public UsbCameraService()
        : this(new DeviceWatcherHost(
            DeviceInformation.GetAqsFilterFromDeviceClass(DeviceClass.VideoCapture)))
    {
    }

    internal UsbCameraService(IDeviceWatcherHost watcher)
    {
        this.watcher = watcher ?? throw new ArgumentNullException(nameof(watcher));
        Cameras = new ObservableCollection<UsbCameraInfo>();

        this.watcher.Added += OnAdded;
        this.watcher.Removed += OnRemoved;
        this.watcher.Updated += OnUpdated;
        this.watcher.EnumerationCompleted += OnEnumerationCompleted;
    }

    /// <inheritdoc />
    public ObservableCollection<UsbCameraInfo> Cameras { get; }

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

        for (var i = Cameras.Count - 1; i >= 0; i--)
        {
            if (!foundIds.Contains(Cameras[i].DeviceId))
            {
                Cameras[i].State = DeviceState.Disconnected;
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
        var snapshot = e.Snapshot;
        var existing = FindByDeviceId(snapshot.Id);
        if (existing is null)
        {
            return;
        }

        if (!string.IsNullOrEmpty(snapshot.UpdatedName))
        {
            existing.FriendlyName = snapshot.UpdatedName;
        }

        if (snapshot.UpdatedIsEnabled is not { } isEnabled)
        {
            return;
        }

        existing.IsEnabled = isEnabled;

        // A disabled camera is shown as in use, as on enumeration; a removed one stays disconnected.
        if (!isEnabled && existing.State is not DeviceState.Disconnected)
        {
            existing.State = DeviceState.InUse;
        }
        else if (isEnabled && existing.State is DeviceState.InUse)
        {
            existing.State = DeviceState.Available;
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

        if (existing is not null)
        {
            if (existing.State is DeviceState.Disconnected)
            {
                existing.State = DeviceState.Available;
            }

            return;
        }

        var newInfo = new UsbCameraInfo(
            deviceId: snapshot.Id,
            friendlyName: snapshot.Name,
            panel: snapshot.Panel ?? CameraPanel.Unknown,
            isEnabled: snapshot.IsEnabled)
        {
            State = !snapshot.IsEnabled
                ? DeviceState.InUse
                : isInitialEnumeration
                    ? DeviceState.Available
                    : DeviceState.JustConnected,
        };

        Cameras.Add(newInfo);

        if (newInfo.State is DeviceState.JustConnected)
        {
            JustConnectedTimer.TransitionToAvailableAfter(
                () => newInfo.State,
                state => newInfo.State = state,
                JustConnectedDuration);
        }
    }

    private UsbCameraInfo? FindByDeviceId(string deviceId)
    {
        for (var i = 0; i < Cameras.Count; i++)
        {
            if (string.Equals(Cameras[i].DeviceId, deviceId, StringComparison.OrdinalIgnoreCase))
            {
                return Cameras[i];
            }
        }

        return null;
    }
}