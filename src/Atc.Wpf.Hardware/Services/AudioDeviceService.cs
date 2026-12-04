namespace Atc.Wpf.Hardware.Services;

/// <summary>
/// Enumerates and watches the audio input or output endpoints of the system through a WinRT device watcher.
/// </summary>
public sealed class AudioDeviceService : IAudioDeviceService
{
    private static readonly TimeSpan JustConnectedDuration = TimeSpan.FromSeconds(3);

    private readonly IDeviceWatcherHost watcher;
    private readonly IDefaultAudioDeviceSource? defaultSource;
    private int watchCount;
    private bool initialEnumerationCompleted;
    private bool disposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="AudioDeviceService"/> class.
    /// </summary>
    /// <param name="kind">Whether to enumerate capture (input) or render (output) endpoints.</param>
    public AudioDeviceService(AudioDeviceKind kind)
        : this(
            kind,
            new DeviceWatcherHost(DeviceInformation.GetAqsFilterFromDeviceClass(
                kind is AudioDeviceKind.Input ? DeviceClass.AudioCapture : DeviceClass.AudioRender)),
            new MediaDeviceDefaultAudioSource(kind))
    {
    }

    internal AudioDeviceService(
        AudioDeviceKind kind,
        IDeviceWatcherHost watcher,
        IDefaultAudioDeviceSource? defaultSource = null)
    {
        this.watcher = watcher ?? throw new ArgumentNullException(nameof(watcher));
        this.defaultSource = defaultSource;
        Kind = kind;
        Devices = new ObservableCollection<AudioDeviceInfo>();

        this.watcher.Added += OnAdded;
        this.watcher.Removed += OnRemoved;
        this.watcher.Updated += OnUpdated;
        this.watcher.EnumerationCompleted += OnEnumerationCompleted;
    }

    /// <inheritdoc />
    public ObservableCollection<AudioDeviceInfo> Devices { get; }

    /// <inheritdoc />
    public AudioDeviceKind Kind { get; }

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

        // The Windows default can change while nothing watches; catch up, then follow it.
        if (defaultSource is not null)
        {
            defaultSource.DefaultDeviceChanged += OnDefaultDeviceChanged;
            ApplyDefaultDeviceFromSource();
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
            UnfollowDefaultDevice();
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

        // The enumerated flag can disagree with Windows' own default; that one wins, also on known devices.
        ApplyDefaultDeviceFromSource();
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (disposed)
        {
            return;
        }

        disposed = true;

        UnfollowDefaultDevice();
        watcher.Added -= OnAdded;
        watcher.Removed -= OnRemoved;
        watcher.Updated -= OnUpdated;
        watcher.EnumerationCompleted -= OnEnumerationCompleted;
        watcher.Dispose();
    }

    private void OnAdded(
        object? sender,
        DeviceSnapshotEventArgs e)
    {
        UpsertFromSnapshot(e.Snapshot, isInitialEnumeration: !initialEnumerationCompleted);
        ApplyDefaultDeviceFromSource();
    }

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
        // No-op for audio enumeration changes today.
    }

    private void UnfollowDefaultDevice()
    {
        if (defaultSource is not null)
        {
            defaultSource.DefaultDeviceChanged -= OnDefaultDeviceChanged;
        }
    }

    private void OnDefaultDeviceChanged(
        object? sender,
        EventArgs e)
    {
        // Raised on a WinRT thread; the collection and its items are only changed on the UI thread.
        var source = defaultSource;
        if (source is null || disposed)
        {
            return;
        }

        var defaultId = source.GetDefaultDeviceId();
        _ = watcher.InvokeOnUiAsync(() =>
        {
            if (!disposed)
            {
                ApplyDefaultDevice(defaultId);
            }
        });
    }

    private void ApplyDefaultDeviceFromSource()
    {
        if (defaultSource is not null)
        {
            ApplyDefaultDevice(defaultSource.GetDefaultDeviceId());
        }
    }

    private void ApplyDefaultDevice(string? defaultId)
    {
        if (defaultId is null)
        {
            return;
        }

        foreach (var device in Devices)
        {
            device.IsDefault = string.Equals(device.DeviceId, defaultId, StringComparison.OrdinalIgnoreCase);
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

        var newInfo = new AudioDeviceInfo(
            deviceId: snapshot.Id,
            friendlyName: snapshot.Name,
            kind: Kind,
            isEnabled: snapshot.IsEnabled,
            isDefault: snapshot.IsDefault)
        {
            State = !snapshot.IsEnabled
                ? DeviceState.InUse
                : isInitialEnumeration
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

    private AudioDeviceInfo? FindByDeviceId(string deviceId)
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