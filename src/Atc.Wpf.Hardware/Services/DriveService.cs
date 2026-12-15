namespace Atc.Wpf.Hardware.Services;

/// <summary>
/// Enumerates the logical drives and polls for changes; the collection is only changed on the UI thread.
/// </summary>
public sealed class DriveService : IDriveService
{
    private static readonly TimeSpan JustConnectedDuration = TimeSpan.FromSeconds(3);
    private static readonly TimeSpan DefaultVolumeReadTimeout = TimeSpan.FromSeconds(1);

    private readonly Func<IReadOnlyList<(string Name, System.IO.DriveType DriveType)>> listDrives;
    private readonly Func<string, System.IO.DriveType, DriveSnapshot> readVolume;
    private readonly TimeSpan volumeReadTimeout;
    private readonly PollingServiceHost host;

    /// <summary>
    /// Used by the poll only (polls never overlap): the volume reads that outlived their time limit, and the
    /// network and optical drives that have been read once.
    /// </summary>
    private readonly Dictionary<string, Task<DriveSnapshot>> pendingReads = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> slowDrivesRead = new(StringComparer.OrdinalIgnoreCase);
    private bool initialEnumerationCompleted;

    /// <summary>
    /// Initializes a new instance of the <see cref="DriveService"/> class.
    /// </summary>
    public DriveService()
        : this(ListDrives, ReadVolume)
    {
    }

    internal DriveService(
        Func<IReadOnlyList<(string Name, System.IO.DriveType DriveType)>> listDrives,
        Func<string, System.IO.DriveType, DriveSnapshot> readVolume,
        Dispatcher? uiDispatcher = null,
        TimeSpan? volumeReadTimeout = null)
    {
        this.listDrives = listDrives;
        this.readVolume = readVolume;
        this.volumeReadTimeout = volumeReadTimeout ?? DefaultVolumeReadTimeout;
        Drives = new ObservableCollection<DiskDriveInfo>();
        host = new PollingServiceHost(nameof(DriveService), PollAsync, uiDispatcher);
    }

    /// <inheritdoc />
    public ObservableCollection<DiskDriveInfo> Drives { get; }

    /// <inheritdoc />
    public TimeSpan PollingInterval
    {
        get => host.Interval;
        set => host.Interval = value;
    }

    /// <inheritdoc />
    public void StartWatching()
        => host.Start();

    /// <inheritdoc />
    public void StopWatching()
        => host.Stop();

    /// <inheritdoc />
    public Task RefreshAsync()
        => host.RefreshAsync();

    /// <inheritdoc />
    public void Dispose()
        => host.Dispose();

    private async Task PollAsync()
    {
        var drives = listDrives();

        if (host.IsDisposed)
        {
            return;
        }

        // The volume details are read here, on the thread pool, with a time limit per poll: an offline mapped
        // drive or a sleeping USB disk can block a read for many seconds, and must never block the UI thread.
        var volumes = await ReadVolumesAsync(drives).ConfigureAwait(false);

        if (host.IsDisposed)
        {
            return;
        }

        // The sync changes the bound collection and starts the just-connected DispatcherTimer,
        // so it runs on the UI thread.
        await host
            .InvokeOnUiAsync(() =>
            {
                if (host.IsDisposed)
                {
                    return;
                }

                SyncWith(drives, volumes, isInitialEnumeration: !initialEnumerationCompleted);
                initialEnumerationCompleted = true;
            })
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the volume details of the listed drives in parallel and waits for them at most the time limit.
    /// A drive missing from the result was not read this time: a known network or optical drive (read once,
    /// when it appears) or a drive whose read is still running. A read that outlives the limit is kept and
    /// applied by a later poll once it ends; no second read of that drive starts meanwhile.
    /// </summary>
    private async Task<Dictionary<string, DriveSnapshot>> ReadVolumesAsync(
        IReadOnlyList<(string Name, System.IO.DriveType DriveType)> drives)
    {
        var reads = new List<(string Name, System.IO.DriveType DriveType, Task<DriveSnapshot> Read)>(drives.Count);

        // A drive that went away while its read was running is read anew if it comes back.
        foreach (var name in pendingReads.Keys.Where(n => !drives.Any(d => string.Equals(d.Name, n, StringComparison.OrdinalIgnoreCase))).ToList())
        {
            pendingReads.Remove(name);
        }

        foreach (var (name, driveType) in drives)
        {
            if (pendingReads.Remove(name, out var pending))
            {
                reads.Add((name, driveType, pending));
                continue;
            }

            // Volume metadata of an offline network share or a spinning-up optical drive can block for seconds,
            // so drives of those kinds are read once, when they appear, and not on every poll.
            if (driveType is System.IO.DriveType.Network or System.IO.DriveType.CDRom &&
                !slowDrivesRead.Add(name))
            {
                continue;
            }

            reads.Add((name, driveType, Task.Run(() => readVolume(name, driveType))));
        }

        if (reads.Count > 0)
        {
            // Neither a timeout nor a failed read throws here: each read is looked at on its own below.
            Task all = Task.WhenAll(reads.Select(r => r.Read)).WaitAsync(volumeReadTimeout);
            await all.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        }

        var volumes = new Dictionary<string, DriveSnapshot>(StringComparer.OrdinalIgnoreCase);

        foreach (var (name, driveType, read) in reads)
        {
            if (!read.IsCompleted)
            {
                pendingReads[name] = read;
                continue;
            }

            volumes[name] = read.IsCompletedSuccessfully
                ? await read.ConfigureAwait(false)
                : NotReady(name, driveType);
        }

        return volumes;
    }

    private static DriveSnapshot NotReady(
        string name,
        System.IO.DriveType driveType)
        => new(name, name, driveType, IsReady: false, TotalSize: null, AvailableFreeSpace: null);

    private static IReadOnlyList<(string Name, System.IO.DriveType DriveType)> ListDrives()
        => System.IO.DriveInfo
            .GetDrives()
            .Select(d => (d.Name, d.DriveType))
            .ToList();

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Removable drives without media throw on metadata access.")]
    private static DriveSnapshot ReadVolume(
        string name,
        System.IO.DriveType driveType)
    {
        var drive = new System.IO.DriveInfo(name);

        try
        {
            var isReady = drive.IsReady;
            return isReady
                ? new DriveSnapshot(name, drive.VolumeLabel, driveType, IsReady: true, drive.TotalSize, drive.AvailableFreeSpace)
                : NotReady(name, driveType);
        }
        catch (Exception)
        {
            return NotReady(name, driveType);
        }
    }

    private void SyncWith(
        IReadOnlyList<(string Name, System.IO.DriveType DriveType)> drives,
        Dictionary<string, DriveSnapshot> volumes,
        bool isInitialEnumeration)
    {
        var foundIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var (name, driveType) in drives)
        {
            foundIds.Add(name);
            Upsert(name, driveType, volumes.GetValueOrDefault(name), isInitialEnumeration);
        }

        for (var i = Drives.Count - 1; i >= 0; i--)
        {
            if (!foundIds.Contains(Drives[i].DeviceId))
            {
                Drives[i].State = DeviceState.Disconnected;
            }
        }
    }

    private void Upsert(
        string name,
        System.IO.DriveType driveType,
        DriveSnapshot? snapshot,
        bool isInitialEnumeration)
    {
        var existing = FindByDeviceId(name);

        if (existing is null)
        {
            // A new drive whose read is still running is listed as not ready until the read ends.
            AddNew(snapshot ?? NotReady(name, driveType), isInitialEnumeration);
            return;
        }

        // Not read this time (a known network or optical drive, or a read that is still running).
        if (snapshot is null)
        {
            MarkAvailable(existing);
            return;
        }

        if (IsSameVolume(existing, snapshot))
        {
            MarkAvailable(existing);
            existing.AvailableFreeSpace = snapshot.AvailableFreeSpace;
            return;
        }

        // Another volume is now mounted on this drive letter (e.g. a different USB stick).
        AddNew(snapshot, isInitialEnumeration);
        RemoveStale(existing);
    }

    private static void MarkAvailable(DiskDriveInfo drive)
    {
        if (drive.State is DeviceState.Disconnected)
        {
            drive.State = DeviceState.Available;
        }
    }

    private static bool IsSameVolume(
        DiskDriveInfo existing,
        DriveSnapshot snapshot)
        => existing.DriveType == snapshot.DriveType &&
           existing.IsReady == snapshot.IsReady &&
           existing.TotalSize == snapshot.TotalSize &&
           string.Equals(existing.FriendlyName, snapshot.Label, StringComparison.Ordinal);

    private void AddNew(
        DriveSnapshot snapshot,
        bool isInitialEnumeration)
    {
        var newInfo = new DiskDriveInfo(
            deviceId: snapshot.Name,
            friendlyName: snapshot.Label,
            driveType: snapshot.DriveType,
            isReady: snapshot.IsReady,
            totalSize: snapshot.TotalSize,
            availableFreeSpace: snapshot.AvailableFreeSpace)
        {
            State = isInitialEnumeration
                ? DeviceState.Available
                : DeviceState.JustConnected,
        };

        Drives.Add(newInfo);

        if (newInfo.State is DeviceState.JustConnected)
        {
            JustConnectedTimer.TransitionToAvailableAfter(
                () => newInfo.State,
                state => newInfo.State = state,
                JustConnectedDuration);
        }
    }

    /// <summary>
    /// Retires an entry whose id now belongs to something else. Called after the fresh entry has been added,
    /// so a picker that still has the stale entry selected sees it disconnect and leave - and does not
    /// auto-rebind to the newcomer just because it reuses the same id.
    /// </summary>
    private void RemoveStale(DiskDriveInfo stale)
    {
        stale.State = DeviceState.Disconnected;
        Drives.Remove(stale);
    }

    private DiskDriveInfo? FindByDeviceId(string deviceId)
    {
        for (var i = 0; i < Drives.Count; i++)
        {
            if (string.Equals(Drives[i].DeviceId, deviceId, StringComparison.OrdinalIgnoreCase))
            {
                return Drives[i];
            }
        }

        return null;
    }
}