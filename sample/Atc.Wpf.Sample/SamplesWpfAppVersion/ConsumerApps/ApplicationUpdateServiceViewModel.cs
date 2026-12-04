namespace Atc.Wpf.Sample.SamplesWpfAppVersion.ConsumerApps;

/// <summary>
/// Runs Atc.Wpf.AppVersion against the real GitHub releases of the released applications, pretending an older
/// version is installed. Nothing is fetched until a button is clicked.
/// </summary>
public sealed partial class ApplicationUpdateServiceViewModel : ViewModelBase, IDisposable
{
    [ObservableProperty(AfterChangedCallback = nameof(OnPresetChanged))]
    private ConsumerAppPreset selectedPreset = ConsumerAppPreset.All[0];

    [ObservableProperty(AfterChangedCallback = nameof(Rebuild))]
    private string pretendInstalledVersion = ConsumerAppPreset.All[0].PretendInstalledVersion;

    [ObservableProperty(AfterChangedCallback = nameof(Rebuild))]
    private bool includePrereleases;

    [ObservableProperty(AfterChangedCallback = nameof(Rebuild))]
    private string gitHubToken = string.Empty;

    [ObservableProperty]
    private bool openLinksInBrowser;

    [ObservableProperty]
    private ApplicationUpdateService? updateService;

    [ObservableProperty]
    private AppVersionDialogService? dialogService;

    [ObservableProperty]
    private string installerText = "-";

    [ObservableProperty]
    private string? versionError;

    public ApplicationUpdateServiceViewModel()
        => Rebuild();

    public IReadOnlyList<ConsumerAppPreset> Presets => ConsumerAppPreset.All;

    public ObservableCollection<string> EventLog { get; } = [];

    public void Dispose()
        => DisposeService();

    [RelayCommand]
    private async Task CheckNow()
    {
        if (UpdateService is null)
        {
            return;
        }

        Log($"Checking {SelectedPreset.Owner}/{SelectedPreset.Repository} ...");
        var result = await UpdateService.CheckAsync().ConfigureAwait(true);
        Log(result.State switch
        {
            ApplicationUpdateState.UpdateAvailable => $"Update available: {result.LatestRelease!.Version} (installed {result.CurrentVersion})",
            ApplicationUpdateState.UpToDate when result.LatestRelease is null => "No release has been published yet.",
            ApplicationUpdateState.UpToDate => $"Up to date: latest is {result.LatestRelease!.Version}",
            ApplicationUpdateState.Failed => $"Check failed: {result.ErrorMessage}",
            _ => $"State: {result.State}",
        });
    }

    [RelayCommand]
    private void SimulateAppStart()
    {
        Rebuild();
        Log("App started: the background check runs in 3 seconds and never blocks startup.");
        UpdateService?.StartBackgroundChecks();
    }

    [RelayCommand]
    private void ShowCheckForUpdates()
        => DialogService?.ShowCheckForUpdates();

    [RelayCommand]
    private void ShowAbout()
        => DialogService?.ShowAbout();

    [RelayCommand]
    private void ApplyUpdate()
    {
        if (UpdateService?.IsUpdateAvailable != true)
        {
            Log("No update to apply: run a check first.");
            return;
        }

        UpdateService.ApplyUpdate();
    }

    [RelayCommand]
    private void OpenReleasesPage()
        => Process.Start(new ProcessStartInfo(SelectedPreset.ReleasesUrl.AbsoluteUri) { UseShellExecute = true })?.Dispose();

    [RelayCommand]
    private void ClearLog()
        => EventLog.Clear();

    private void OnPresetChanged()
    {
        // Setting the version rebuilds the service; set it even when it is unchanged.
        if (string.Equals(PretendInstalledVersion, SelectedPreset.PretendInstalledVersion, StringComparison.Ordinal))
        {
            Rebuild();
        }
        else
        {
            PretendInstalledVersion = SelectedPreset.PretendInstalledVersion;
        }
    }

    private void Rebuild()
    {
        DisposeService();

        if (!ApplicationVersion.TryParse(PretendInstalledVersion, out var installed))
        {
            VersionError = $"'{PretendInstalledVersion}' is not a version.";
            return;
        }

        VersionError = null;
        var preset = SelectedPreset;
        var options = new AppVersionOptions
        {
            CurrentVersion = installed,
            InstallerAssetPattern = preset.InstallerAssetPattern,
            IncludePrereleases = IncludePrereleases,
            StartupDelay = TimeSpan.FromSeconds(3),
        };

        options.UseGitHub(preset.Owner, preset.Repository, string.IsNullOrWhiteSpace(GitHubToken) ? null : GitHubToken);
        options.About.ApplicationName = preset.Name;
        options.About.Description = preset.Notes;
        options.About.Copyright = $"© {DateTime.Now.Year} ATC";

        var service = new ApplicationUpdateService(options);
        service.PropertyChanged += OnUpdateServicePropertyChanged;
        service.UpdateAvailable += OnUpdateAvailable;
        service.UpdateRequested += OnUpdateRequested;

        UpdateService = service;
        DialogService = new AppVersionDialogService(options, service);
        InstallerText = "-";
        Log($"{preset.Name}: installed {installed}, pattern '{preset.InstallerAssetPattern ?? "(only .msi, else only .exe)"}'.");
    }

    private void DisposeService()
    {
        if (UpdateService is null)
        {
            return;
        }

        UpdateService.PropertyChanged -= OnUpdateServicePropertyChanged;
        UpdateService.UpdateAvailable -= OnUpdateAvailable;
        UpdateService.UpdateRequested -= OnUpdateRequested;
        UpdateService.Dispose();
        UpdateService = null;
        DialogService = null;
    }

    private void OnUpdateServicePropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(ApplicationUpdateService.LatestInstaller) ||
            sender is not ApplicationUpdateService service)
        {
            return;
        }

        InstallerText = service.LatestRelease is null
            ? "-"
            : service.LatestInstaller is { } installer
                ? $"{installer.Name} ({installer.Size / 1024 / 1024} MB)"
                : "No matching installer: the update button opens the release page.";
    }

    private void OnUpdateAvailable(
        object? sender,
        ApplicationUpdateAvailableEventArgs e)
        => Log(SelectedPreset.ShowsToast
            ? $"UpdateAvailable -> the app shows its toast: \"Version {e.Release.Version} is available\""
            : $"UpdateAvailable: {e.Release.Version}");

    private void OnUpdateRequested(
        object? sender,
        ApplicationUpdateRequestedEventArgs e)
    {
        var url = e.Action == UpdateAction.DownloadInstaller && e.Installer?.DownloadUrl is not null
            ? e.Installer.DownloadUrl
            : e.Release.ReleasePageUrl;

        if (OpenLinksInBrowser)
        {
            Log($"UpdateRequested: opening {url}");
            return;
        }

        e.Handled = true;
        Log($"UpdateRequested: would open {url} (turn on 'Open links in the browser' to download for real)");
    }

    private void Log(string message)
        => EventLog.Insert(0, $"{DateTime.Now:HH:mm:ss}  {message}");
}