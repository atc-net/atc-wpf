namespace Atc.Wpf.AppVersion;

/// <summary>
/// Checks for a newer version of the application through an <see cref="IApplicationUpdateProvider"/> and runs the
/// update action.
/// </summary>
/// <remarks>
/// Checks run off the UI thread; property changes and events are raised on the thread of the WPF application
/// (or directly, without one). A failing check (offline, rate limited, ...) is logged and sets
/// <see cref="ApplicationUpdateState.Failed"/>; it never throws and never shows a dialog. A download in the app
/// (<see cref="UpdateAction.DownloadAndInstall"/>) runs off the UI thread too, and a failing one sets
/// <see cref="ApplicationUpdateDownloadState.Failed"/>. Disposing the service cancels a running download, but an
/// installer that is ready still runs when the application exits.
/// </remarks>
public sealed partial class ApplicationUpdateService : IApplicationUpdateService, IDisposable
{
    private readonly AppVersionOptions options;
    private readonly ILogger logger;
    private readonly Dispatcher? dispatcher;
    private readonly IApplicationUpdateProvider? provider;
    private readonly Lock syncLock = new();
    private readonly CancellationTokenSource lifetime = new();
    private Task<ApplicationUpdateCheckResult>? runningCheck;
    private ApplicationVersion? notifiedVersion;
    private bool backgroundChecksStarted;
    private bool disposed;
    private ApplicationUpdateState state;
    private ApplicationRelease? latestRelease;
    private ApplicationRelease? selectedInstallerRelease;
    private ApplicationReleaseAsset? selectedInstaller;
    private string? lastErrorMessage;
    private DateTimeOffset? lastCheckedAt;

    /// <summary>
    /// Initializes a new instance of the <see cref="ApplicationUpdateService"/> class.
    /// </summary>
    /// <param name="options">The options.</param>
    /// <param name="logger">An optional logger.</param>
    public ApplicationUpdateService(
        AppVersionOptions options,
        ILogger<ApplicationUpdateService>? logger = null)
        : this(options, logger, Environment.GetEnvironmentVariable, EntryAssemblyInfo.EntryAssembly)
    {
    }

    internal ApplicationUpdateService(
        AppVersionOptions options,
        ILogger? logger,
        Func<string, string?> getEnvironmentVariable,
        Assembly? entryAssembly,
        HttpClient? downloadHttpClient = null)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(getEnvironmentVariable);

        this.options = options;
        this.logger = logger ?? NullLogger.Instance;
        this.downloadHttpClient = downloadHttpClient ?? InstallerDownloader.DefaultHttpClient;
        installOnExit = new InstallOnExit(options, this.logger);
        applicationName = entryAssembly?.GetName().Name ?? "Application";
        dispatcher = Application.Current?.Dispatcher;
        CurrentVersion = options.CurrentVersion ?? EntryAssemblyInfo.GetVersion(entryAssembly);
        provider = ResolveProvider(options, getEnvironmentVariable, this.logger, out var disabledReason);
        state = provider is null
            ? ApplicationUpdateState.Disabled
            : ApplicationUpdateState.Unknown;

        if (disabledReason is not null)
        {
            this.logger.LogUpdateChecksDisabled(disabledReason);
        }
    }

    /// <inheritdoc />
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <inheritdoc />
    public event EventHandler<ApplicationUpdateAvailableEventArgs>? UpdateAvailable;

    /// <inheritdoc />
    public event EventHandler<ApplicationUpdateRequestedEventArgs>? UpdateRequested;

    /// <inheritdoc />
    public ApplicationVersion CurrentVersion { get; }

    /// <summary>
    /// Gets the provider checks use, after the environment variables in the options are applied;
    /// <see langword="null"/> when update checks are turned off.
    /// </summary>
    public IApplicationUpdateProvider? Provider => provider;

    /// <inheritdoc />
    public ApplicationUpdateState State => state;

    /// <inheritdoc />
    public ApplicationRelease? LatestRelease => latestRelease;

    /// <inheritdoc />
    /// <remarks>
    /// Stays <see langword="true"/> when a later check fails, so a found update is not hidden by a lost connection.
    /// </remarks>
    public bool IsUpdateAvailable
        => latestRelease is not null &&
           latestRelease.Version > CurrentVersion;

    /// <inheritdoc />
    public string? LastErrorMessage => lastErrorMessage;

    /// <inheritdoc />
    public DateTimeOffset? LastCheckedAt => lastCheckedAt;

    /// <inheritdoc />
    public ApplicationReleaseAsset? LatestInstaller
    {
        get
        {
            // Picked once per release: a pattern is a regular expression to build.
            var release = latestRelease;
            if (release is null)
            {
                return null;
            }

            lock (syncLock)
            {
                if (!ReferenceEquals(selectedInstallerRelease, release))
                {
                    selectedInstaller = InstallerAssetSelector.Select(release.Assets, options.InstallerAssetPattern);
                    selectedInstallerRelease = release;
                }

                return selectedInstaller;
            }
        }
    }

    /// <inheritdoc />
    public UpdateAction UpdateAction => options.UpdateAction;

    /// <inheritdoc />
    public Task<ApplicationUpdateCheckResult> CheckAsync(
        CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(disposed, this);

        if (provider is null)
        {
            return Task.FromResult(CreateResult());
        }

        Task<ApplicationUpdateCheckResult> check;

        lock (syncLock)
        {
            if (runningCheck is null || runningCheck.IsCompleted)
            {
                var checkProvider = provider;
                runningCheck = Task.Run(() => RunCheckAsync(checkProvider), CancellationToken.None);
            }

            check = runningCheck;
        }

        return check.WaitAsync(cancellationToken);
    }

    /// <inheritdoc />
    public void StartBackgroundChecks()
    {
        ObjectDisposedException.ThrowIf(disposed, this);

        lock (syncLock)
        {
            if (backgroundChecksStarted ||
                provider is null ||
                (!options.CheckOnStartup && options.CheckInterval is null))
            {
                return;
            }

            backgroundChecksStarted = true;
        }

        _ = Task.Run(() => RunBackgroundChecksAsync(lifetime.Token), lifetime.Token);
    }

    /// <inheritdoc />
    public void ApplyUpdate()
    {
        var release = latestRelease;
        if (release is null || release.Version <= CurrentVersion)
        {
            return;
        }

        var installer = LatestInstaller;
        var args = new ApplicationUpdateRequestedEventArgs(release, installer, options.UpdateAction);
        UpdateRequested?.Invoke(this, args);

        if (args.Handled)
        {
            return;
        }

        if (installer is not null &&
            DownloadsInAppFor(installer))
        {
            StartDownload(release, installer);
            return;
        }

        var url = options.UpdateAction switch
        {
            UpdateAction.DownloadInstaller or UpdateAction.DownloadAndInstall => installer?.DownloadUrl ?? release.ReleasePageUrl,
            UpdateAction.OpenReleasePage => release.ReleasePageUrl,
            _ => null,
        };

        if (url is null)
        {
            return;
        }

        logger.LogUpdateApplied(release.Version, options.UpdateAction, url);

        try
        {
            UrlLauncher.TryOpen(url);
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            logger.LogUpdateLinkFailed(ex, url);
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        lock (syncLock)
        {
            if (disposed)
            {
                return;
            }

            disposed = true;
        }

        lifetime.Cancel();
        lifetime.Dispose();
    }

    internal static IApplicationUpdateProvider? ResolveProvider(
        AppVersionOptions options,
        Func<string, string?> getEnvironmentVariable,
        ILogger logger,
        out string? disabledReason)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(getEnvironmentVariable);
        ArgumentNullException.ThrowIfNull(logger);

        disabledReason = null;
        options.ApplyGitHubSettings();

        if (!string.IsNullOrWhiteSpace(options.DisableEnvironmentVariable))
        {
            var value = getEnvironmentVariable(options.DisableEnvironmentVariable)?.Trim();
            if (value is not null &&
                (value == "1" || value.Equals("true", StringComparison.OrdinalIgnoreCase)))
            {
                disabledReason = $"environment variable {options.DisableEnvironmentVariable} is set";
                return null;
            }
        }

        if (!string.IsNullOrWhiteSpace(options.ReleaseSourceEnvironmentVariable))
        {
            var source = getEnvironmentVariable(options.ReleaseSourceEnvironmentVariable);
            if (!string.IsNullOrWhiteSpace(source))
            {
                logger.LogReleaseSourceOverridden(source.Trim(), options.ReleaseSourceEnvironmentVariable);
                return new ReleaseSourceApplicationUpdateProvider(source);
            }
        }

        if (options.Provider is null)
        {
            disabledReason = "no update provider is configured";
        }

        return options.Provider;
    }

    private async Task<ApplicationUpdateCheckResult> RunCheckAsync(
        IApplicationUpdateProvider updateProvider)
    {
        CancellationToken lifetimeToken;

        lock (syncLock)
        {
            // Disposed before the check got here: the lifetime's source is gone, and the check ends as it was.
            if (disposed)
            {
                return CreateResult();
            }

            lifetimeToken = lifetime.Token;
        }

        var (succeeded, release) = await FetchLatestReleaseAsync(updateProvider, lifetimeToken).ConfigureAwait(false);
        if (!succeeded)
        {
            return CreateResult();
        }

        var newState = release is not null && release.Version > CurrentVersion
            ? ApplicationUpdateState.UpdateAvailable
            : ApplicationUpdateState.UpToDate;

        logger.LogUpdateCheckSucceeded(CurrentVersion, release?.Version.ToString() ?? "none");

        if (release is null)
        {
            logger.LogNoReleaseFound(updateProvider.GetType().Name, options.IncludePrereleases);
        }

        Publish(newState, release, errorMessage: null);
        DropOutdatedDownload(release);

        if (newState == ApplicationUpdateState.UpdateAvailable &&
            release is not null &&
            notifiedVersion != release.Version)
        {
            NotifyUpdateAvailable(release);
        }

        return CreateResult();
    }

    /// <summary>
    /// Asks the provider for the latest release, within the request timeout; a failure is logged and published.
    /// </summary>
    /// <param name="updateProvider">The provider.</param>
    /// <param name="lifetimeToken">Cancelled when the service is disposed.</param>
    /// <returns>Whether the provider answered, and the latest release it gave.</returns>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A failed check must never take the application down; it is logged and reported as Failed.")]
    private async Task<(bool Succeeded, ApplicationRelease? Release)> FetchLatestReleaseAsync(
        IApplicationUpdateProvider updateProvider,
        CancellationToken lifetimeToken)
    {
        var stateBefore = state;
        SetState(ApplicationUpdateState.Checking);
        logger.LogUpdateCheckStarted(CurrentVersion);

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(lifetimeToken);
        timeout.CancelAfter(options.RequestTimeout);

        try
        {
            var release = await Task.Run(
                    () => updateProvider.GetLatestReleaseAsync(options.IncludePrereleases, timeout.Token),
                    timeout.Token)
                .ConfigureAwait(false);

            return (true, release);
        }
        catch (OperationCanceledException) when (lifetimeToken.IsCancellationRequested)
        {
            // Disposed during the check: no failure and no timeout, the state goes back to what it was.
            logger.LogUpdateCheckCancelled();
            Publish(stateBefore, latestRelease, lastErrorMessage);
            return (false, null);
        }
        catch (Exception ex)
        {
            var message = ex is OperationCanceledException
                ? Translations.CheckTimedOut
                : ex.Message;

            logger.LogUpdateCheckFailed(ex, message);
            Publish(ApplicationUpdateState.Failed, latestRelease, message);
            return (false, null);
        }
    }

    private void NotifyUpdateAvailable(ApplicationRelease release)
    {
        notifiedVersion = release.Version;
        logger.LogUpdateAvailable(release.Version, CurrentVersion);
        var args = new ApplicationUpdateAvailableEventArgs(CurrentVersion, release);
        var message = options.Messenger is null
            ? null
            : new ApplicationUpdateAvailableMessage(CurrentVersion, release, LatestInstaller);
        OnUiThread(() =>
        {
            UpdateAvailable?.Invoke(this, args);

            if (message is not null)
            {
                options.Messenger?.Send(message);
            }
        });
    }

    private async Task RunBackgroundChecksAsync(
        CancellationToken cancellationToken)
    {
        try
        {
            if (options.CheckOnStartup)
            {
                if (options.StartupDelay > TimeSpan.Zero)
                {
                    await Task.Delay(options.StartupDelay, cancellationToken).ConfigureAwait(false);
                }

                await CheckAsync(cancellationToken).ConfigureAwait(false);
            }

            if (options.CheckInterval is not { } interval || interval <= TimeSpan.Zero)
            {
                return;
            }

            using var timer = new PeriodicTimer(interval);
            while (await timer.WaitForNextTickAsync(cancellationToken).ConfigureAwait(false))
            {
                await CheckAsync(cancellationToken).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException)
        {
            // Disposed: the background checks end.
        }
        catch (ObjectDisposedException)
        {
            // Disposed while a check was starting.
        }
    }

    private ApplicationUpdateCheckResult CreateResult()
        => new(state, CurrentVersion, latestRelease, lastErrorMessage);

    private void SetState(ApplicationUpdateState newState)
        => Publish(newState, latestRelease, lastErrorMessage);

    private static bool IsSameRelease(
        ApplicationRelease? known,
        ApplicationRelease? read)
        => known is not null &&
           read is not null &&
           known.Version == read.Version &&
           known.PublishedAt == read.PublishedAt &&
           string.Equals(known.ReleaseNotes, read.ReleaseNotes, StringComparison.Ordinal) &&
           Equals(known.ReleasePageUrl, read.ReleasePageUrl) &&
           known.Assets.SequenceEqual(read.Assets);

    private void Publish(
        ApplicationUpdateState newState,
        ApplicationRelease? release,
        string? errorMessage)
    {
        var oldState = state;
        var oldRelease = latestRelease;
        var oldError = lastErrorMessage;

        // A check reads the release anew; the same release keeps the instance the app has, so an open dialog doesn't
        // render its notes again.
        if (IsSameRelease(oldRelease, release))
        {
            release = oldRelease;
        }

        state = newState;
        latestRelease = release;
        lastErrorMessage = errorMessage;

        if (newState is ApplicationUpdateState.UpToDate or ApplicationUpdateState.UpdateAvailable or ApplicationUpdateState.Failed)
        {
            lastCheckedAt = DateTimeOffset.Now;
        }

        var stateMessage = options.Messenger is not null && oldState != newState
            ? new ApplicationUpdateStateChangedMessage(oldState, newState, CurrentVersion, release, errorMessage)
            : null;

        OnUiThread(() =>
        {
            if (oldState != newState)
            {
                RaisePropertyChanged(nameof(State));
            }

            if (!ReferenceEquals(oldRelease, release))
            {
                RaisePropertyChanged(nameof(LatestRelease));
                RaisePropertyChanged(nameof(LatestInstaller));
                RaisePropertyChanged(nameof(IsUpdateAvailable));
                RaisePropertyChanged(nameof(DownloadsInApp));
            }

            if (!string.Equals(oldError, errorMessage, StringComparison.Ordinal))
            {
                RaisePropertyChanged(nameof(LastErrorMessage));
            }

            RaisePropertyChanged(nameof(LastCheckedAt));

            if (stateMessage is not null)
            {
                options.Messenger?.Send(stateMessage);
            }
        });
    }

    private void RaisePropertyChanged(
        [CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    private void OnUiThread(Action action)
    {
        if (dispatcher is null ||
            dispatcher.HasShutdownStarted ||
            dispatcher.CheckAccess())
        {
            action();
            return;
        }

        _ = dispatcher.BeginInvoke(action);
    }
}