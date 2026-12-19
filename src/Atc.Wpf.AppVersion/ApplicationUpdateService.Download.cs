namespace Atc.Wpf.AppVersion;

/// <content>
/// The installer download in the app (<see cref="UpdateAction.DownloadAndInstall"/>).
/// </content>
public sealed partial class ApplicationUpdateService
{
    private static readonly long ProgressInterval = Stopwatch.Frequency / 10;
    private readonly HttpClient downloadHttpClient;
    private readonly InstallOnExit installOnExit;
    private readonly string applicationName;
    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "Each download disposes its own source when it ends; Dispose cancels it through the service's lifetime.")]
    private CancellationTokenSource? downloadCancellation;

    /// <summary>
    /// The last download attempt: a new one starts when it has ended, so a cancelled attempt that still holds its
    /// partial file never meets the next one there.
    /// </summary>
    private Task lastDownload = Task.CompletedTask;
    private ApplicationUpdateDownloadState downloadState;
    private ApplicationVersion? downloadVersion;
    private long downloadedBytes;
    private long? downloadTotalBytes;
    private string? downloadErrorMessage;
    private string? downloadedInstallerPath;
    private long lastProgressTimestamp;

    /// <inheritdoc />
    public bool DownloadsInApp
        => LatestInstaller is { } installer &&
           DownloadsInAppFor(installer);

    /// <inheritdoc />
    public ApplicationUpdateDownloadState DownloadState => downloadState;

    /// <inheritdoc />
    public ApplicationVersion? DownloadVersion => downloadVersion;

    /// <inheritdoc />
    public long DownloadedBytes => Interlocked.Read(ref downloadedBytes);

    /// <inheritdoc />
    public long? DownloadTotalBytes => downloadTotalBytes;

    /// <inheritdoc />
    public string? DownloadErrorMessage => downloadErrorMessage;

    /// <inheritdoc />
    public string? DownloadedInstallerPath => downloadedInstallerPath;

    /// <summary>
    /// Gets a value indicating whether a downloaded installer waits for the application to exit.
    /// </summary>
    internal bool IsInstallerScheduled => installOnExit.IsScheduled;

    /// <inheritdoc />
    public void CancelDownload()
    {
        ApplicationVersion? version;

        lock (syncLock)
        {
            if (downloadState is not (ApplicationUpdateDownloadState.Downloading or ApplicationUpdateDownloadState.ReadyToInstall))
            {
                return;
            }

            version = downloadVersion;
            downloadCancellation?.Cancel();
            downloadCancellation = null;
            installOnExit.Cancel();
            SetDownload(ApplicationUpdateDownloadState.Cancelled, version, downloadTotalBytes, errorMessage: null, installerPath: null);
        }

        logger.LogDownloadCancelled(version);
        RaiseDownloadChanged();
    }

    /// <inheritdoc />
    public void InstallNow()
    {
        ApplicationVersion? version;

        lock (syncLock)
        {
            if (downloadState != ApplicationUpdateDownloadState.ReadyToInstall)
            {
                return;
            }

            version = downloadVersion;
        }

        logger.LogInstallNow(version);
        OnUiThread(options.ExitApplication ?? CloseApplication);
    }

    /// <summary>
    /// Runs the installer that waits for the application to exit now, as the exit would.
    /// </summary>
    /// <returns><see langword="true"/> when it was started.</returns>
    internal bool RunScheduledInstaller()
        => installOnExit.Run();

    /// <summary>
    /// Ends the application for "Install now": closes the main window, so the application can ask about unsaved work,
    /// and shuts the application down once it has closed, also a tray application (<see cref="ShutdownMode.OnExplicitShutdown"/>)
    /// or one with other windows open; nothing happens when the user keeps the main window open.
    /// </summary>
    internal static void CloseApplication()
    {
        var application = Application.Current;
        if (application is null)
        {
            return;
        }

        if (application.MainWindow is { IsLoaded: true } window)
        {
            var closed = false;
            window.Closed += OnClosed;
            window.Close();

            // Close is synchronous: a window still open was kept open by the user (unsaved work), and a later close
            // of it is the user's own, such as to the tray, not "Install now".
            if (!closed)
            {
                window.Closed -= OnClosed;
            }

            void OnClosed(
                object? sender,
                EventArgs e)
            {
                closed = true;
                application.Shutdown();
            }
        }
        else
        {
            application.Shutdown();
        }
    }

    private bool DownloadsInAppFor(ApplicationReleaseAsset installer)
        => InstallerDownloader.IsInstallable(installer) &&
           InstallerDownloader.CanFetch(provider, installer) &&
           (options.UpdateAction == UpdateAction.DownloadAndInstall ||
            (options.UpdateAction == UpdateAction.DownloadInstaller && installer.DownloadUrl is null));

    private void StartDownload(
        ApplicationRelease release,
        ApplicationReleaseAsset installer)
    {
        CancellationTokenSource cancellation;
        Task previous;
        var ended = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        lock (syncLock)
        {
            if (disposed ||
                (downloadVersion == release.Version &&
                 downloadState is ApplicationUpdateDownloadState.Downloading or ApplicationUpdateDownloadState.ReadyToInstall))
            {
                return;
            }

            downloadCancellation?.Cancel();
            installOnExit.Cancel();
            cancellation = CancellationTokenSource.CreateLinkedTokenSource(lifetime.Token);
            downloadCancellation = cancellation;
            lastProgressTimestamp = 0;
            previous = lastDownload;
            lastDownload = ended.Task;
            SetDownload(ApplicationUpdateDownloadState.Downloading, release.Version, installer.Size, errorMessage: null, installerPath: null);
        }

        RaiseDownloadChanged();
        _ = Task.Run(
            async () =>
            {
                try
                {
                    await previous.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
                    await RunDownloadAsync(release, installer, cancellation).ConfigureAwait(false);
                }
                finally
                {
                    ended.SetResult();
                }
            },
            CancellationToken.None);
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A failed download must never take the application down; it is logged and reported as Failed.")]
    private async Task RunDownloadAsync(
        ApplicationRelease release,
        ApplicationReleaseAsset installer,
        CancellationTokenSource cancellation)
    {
        try
        {
            var request = CreateDownloadRequest(release, installer);
            var result = await InstallerDownloader
                .DownloadAsync(request, (received, total) => ReportProgress(cancellation, received, total), cancellation.Token)
                .ConfigureAwait(false);

            lock (syncLock)
            {
                if (!ReferenceEquals(downloadCancellation, cancellation))
                {
                    return;
                }

                downloadCancellation = null;
                installOnExit.Schedule(result.Path, result.Sha256);
                Interlocked.Exchange(ref downloadedBytes, result.Size);
                SetDownload(ApplicationUpdateDownloadState.ReadyToInstall, release.Version, result.Size, errorMessage: null, result.Path);
            }

            logger.LogDownloadCompleted(result.Path, result.Size, release.Version);
            RaiseDownloadChanged();

            foreach (var notDeleted in InstallerDownloader.DeleteOtherVersions(request.Folder))
            {
                logger.LogOldDownloadNotDeleted(notDeleted);
            }
        }
        catch (Exception ex)
        {
            OnDownloadFailed(release, cancellation, ex);
        }
        finally
        {
            lock (syncLock)
            {
                if (ReferenceEquals(downloadCancellation, cancellation))
                {
                    downloadCancellation = null;
                }

                cancellation.Dispose();
            }
        }
    }

    private InstallerDownloadRequest CreateDownloadRequest(
        ApplicationRelease release,
        ApplicationReleaseAsset installer)
    {
        var folder = InstallerDownloader.GetVersionFolder(options.DownloadFolder, applicationName, release.Version);
        logger.LogDownloadStarted(installer.Name, release.Version, folder);

        if (string.IsNullOrWhiteSpace(installer.Sha256))
        {
            logger.LogNoChecksumPublished(installer.Name);
        }

        return new InstallerDownloadRequest(
            provider,
            installer,
            folder,
            downloadHttpClient,
            options.RequestTimeout,
            options.DownloadIdleTimeout,
            options.RequireChecksum,
            [.. options.TrustedSignerThumbprints]);
    }

    private void OnDownloadFailed(
        ApplicationRelease release,
        CancellationTokenSource cancellation,
        Exception exception)
    {
        var cancelled = exception is OperationCanceledException && cancellation.IsCancellationRequested;

        lock (syncLock)
        {
            if (!ReferenceEquals(downloadCancellation, cancellation))
            {
                return;
            }

            downloadCancellation = null;
            SetDownload(
                cancelled ? ApplicationUpdateDownloadState.Cancelled : ApplicationUpdateDownloadState.Failed,
                release.Version,
                downloadTotalBytes,
                cancelled ? null : exception.Message,
                installerPath: null);
        }

        if (cancelled)
        {
            logger.LogDownloadCancelled(release.Version);
        }
        else
        {
            logger.LogDownloadFailed(exception, release.Version, exception.Message);
        }

        RaiseDownloadChanged();
    }

    private void ReportProgress(
        CancellationTokenSource cancellation,
        long received,
        long? total)
    {
        var now = Stopwatch.GetTimestamp();

        lock (syncLock)
        {
            if (!ReferenceEquals(downloadCancellation, cancellation))
            {
                return;
            }

            Interlocked.Exchange(ref downloadedBytes, received);
            downloadTotalBytes = total;

            if (received != 0 &&
                received != total &&
                now - lastProgressTimestamp < ProgressInterval)
            {
                return;
            }

            lastProgressTimestamp = now;
        }

        OnUiThread(() =>
        {
            RaisePropertyChanged(nameof(DownloadedBytes));
            RaisePropertyChanged(nameof(DownloadTotalBytes));
        });
    }

    /// <summary>
    /// Drops a download of another version than the latest release, after a check that succeeded: a newer release
    /// replaces it, and a release that was taken down (the latest is older, or there is none) must not install on exit.
    /// </summary>
    /// <param name="release">The latest release the check found; <see langword="null"/> when there is none.</param>
    private void DropOutdatedDownload(ApplicationRelease? release)
    {
        ApplicationVersion dropped;

        lock (syncLock)
        {
            if (downloadVersion is not { } version ||
                downloadState == ApplicationUpdateDownloadState.None ||
                (release is not null && release.Version == version))
            {
                return;
            }

            dropped = version;

            downloadCancellation?.Cancel();
            downloadCancellation = null;
            installOnExit.Cancel();
            Interlocked.Exchange(ref downloadedBytes, 0);
            SetDownload(ApplicationUpdateDownloadState.None, version: null, totalBytes: null, errorMessage: null, installerPath: null);
        }

        logger.LogDownloadDropped(dropped, release?.Version.ToString() ?? "none");
        RaiseDownloadChanged();
    }

    /// <summary>
    /// Sets the download fields; the caller holds the lock and raises the changes afterwards.
    /// </summary>
    private void SetDownload(
        ApplicationUpdateDownloadState newState,
        ApplicationVersion? version,
        long? totalBytes,
        string? errorMessage,
        string? installerPath)
    {
        if (newState == ApplicationUpdateDownloadState.Downloading)
        {
            Interlocked.Exchange(ref downloadedBytes, 0);
        }

        downloadState = newState;
        downloadVersion = version;
        downloadTotalBytes = totalBytes;
        downloadErrorMessage = errorMessage;
        downloadedInstallerPath = installerPath;
    }

    private void RaiseDownloadChanged()
        => OnUiThread(() =>
        {
            RaisePropertyChanged(nameof(DownloadState));
            RaisePropertyChanged(nameof(DownloadVersion));
            RaisePropertyChanged(nameof(DownloadedBytes));
            RaisePropertyChanged(nameof(DownloadTotalBytes));
            RaisePropertyChanged(nameof(DownloadErrorMessage));
            RaisePropertyChanged(nameof(DownloadedInstallerPath));
        });
}