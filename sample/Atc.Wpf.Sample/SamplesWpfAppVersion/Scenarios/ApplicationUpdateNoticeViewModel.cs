namespace Atc.Wpf.Sample.SamplesWpfAppVersion.Scenarios;

/// <summary>
/// Plays update scenarios (update available, up to date, offline, ...) without network access.
/// </summary>
public sealed partial class ApplicationUpdateNoticeViewModel : ViewModelBase
{
    private readonly SimulatedUpdateProvider provider = new();

    [ObservableProperty(AfterChangedCallback = nameof(OnScenarioChanged))]
    private SimulatedUpdateScenario scenario = SimulatedUpdateScenario.UpdateAvailable;

    [ObservableProperty(AfterChangedCallback = nameof(Rebuild))]
    private bool includePrereleases;

    [ObservableProperty(AfterChangedCallback = nameof(Rebuild))]
    private UpdateAction updateAction = UpdateAction.DownloadInstaller;

    [ObservableProperty]
    private bool isPulsing = true;

    [ObservableProperty]
    private ApplicationUpdateService? updateService;

    [ObservableProperty]
    private AppVersionDialogService? dialogService;

    public ApplicationUpdateNoticeViewModel()
    {
        // The service sends its messages through MessengerInstance (Messenger.Default), as AppVersionOptions.Messenger says.
        MessengerInstance.Register<ApplicationUpdateAvailableMessage>(this, OnUpdateAvailableMessage);
        MessengerInstance.Register<ApplicationUpdateStateChangedMessage>(this, OnStateChangedMessage);
        Rebuild();
    }

    public IReadOnlyList<SimulatedUpdateScenario> Scenarios { get; } = Enum.GetValues<SimulatedUpdateScenario>();

    public IReadOnlyList<UpdateAction> UpdateActions { get; } = Enum.GetValues<UpdateAction>();

    public ObservableCollection<string> EventLog { get; } = [];

    [RelayCommand]
    private async Task Check()
    {
        if (UpdateService is null)
        {
            return;
        }

        Log($"Checking ({Scenario}) ...");
        var result = await UpdateService.CheckAsync().ConfigureAwait(true);
        Log($"Result: {result.State}{(result.ErrorMessage is null ? string.Empty : $" - {result.ErrorMessage}")}");
    }

    [RelayCommand]
    private void ShowCheckForUpdates()
        => DialogService?.ShowCheckForUpdates();

    [RelayCommand]
    private void ShowAbout()
        => DialogService?.ShowAbout();

    private void OnScenarioChanged()
    {
        provider.Scenario = Scenario;
        Log($"Scenario: {Scenario}. Click Check or open the dialog.");
    }

    private void Rebuild()
    {
        if (UpdateService is not null)
        {
            UpdateService.UpdateAvailable -= OnUpdateAvailable;
            UpdateService.UpdateRequested -= OnUpdateRequested;
            UpdateService.Dispose();
        }

        provider.Scenario = Scenario;
        var options = new AppVersionOptions
        {
            Provider = provider,
            CurrentVersion = ApplicationVersion.Parse(SimulatedUpdateProvider.InstalledVersion),
            InstallerAssetPattern = "AtcSoft.Storage.Organizer.Client.Installer.msi",
            IncludePrereleases = IncludePrereleases,
            UpdateAction = UpdateAction,
            RequestTimeout = TimeSpan.FromSeconds(2),
            Messenger = MessengerInstance,
            DownloadFolder = Path.Combine(Path.GetTempPath(), "Atc.Wpf.Sample.AppVersion"),

            // The simulated installer is not a real one: log instead of running it or closing the sample.
            StartInstaller = path => Log($"The installer would start now: {path}"),
            ExitApplication = () => Log("Install now: the application would close now, and the installer start when it has."),
        };

        options.About.ApplicationName = "Storage Organizer (simulated)";
        options.About.Description = "Keeps your drives tidy. The update checks in this sample are simulated.";
        options.About.Copyright = $"© {DateTime.Now.Year} ATC";
        options.About.WebsiteUrl = new Uri("https://github.com/atc-net-apps");
        options.About.RepositoryUrl = new Uri("https://github.com/atc-net-apps/atc-soft-storage-organizer");
        options.About.LicenseUrl = new Uri("https://github.com/atc-net/atc-wpf/blob/main/LICENSE");

        var service = new ApplicationUpdateService(options);
        service.UpdateAvailable += OnUpdateAvailable;
        service.UpdateRequested += OnUpdateRequested;
        UpdateService = service;
        DialogService = new AppVersionDialogService(options, service);
    }

    private void OnUpdateAvailable(
        object? sender,
        ApplicationUpdateAvailableEventArgs e)
        => Log($"UpdateAvailable: {e.Release.Version} (raised once per version, e.g. for a toast)");

    private void OnUpdateAvailableMessage(
        ApplicationUpdateAvailableMessage message)
        => Log($"Message ApplicationUpdateAvailableMessage: {message.Release.Version}, installer {message.Installer?.Name ?? "-"}");

    private void OnStateChangedMessage(
        ApplicationUpdateStateChangedMessage message)
        => Log($"Message ApplicationUpdateStateChangedMessage: {message.PreviousState} -> {message.State}");

    private void OnUpdateRequested(
        object? sender,
        ApplicationUpdateRequestedEventArgs e)
    {
        if (UpdateService?.DownloadsInApp == true)
        {
            Log($"UpdateRequested ({e.Action}): downloading {e.Installer?.Name} in the app");
            return;
        }

        // The simulated links do not exist: log them instead of opening them.
        e.Handled = true;
        Log(e.Action == UpdateAction.None
            ? $"UpdateRequested ({e.Action}): the app runs its own update for {e.Release.Version}"
            : $"UpdateRequested ({e.Action}): would open {e.Installer?.DownloadUrl ?? e.Release.ReleasePageUrl}");
    }

    private void Log(string message)
        => EventLog.Insert(0, $"{DateTime.Now:HH:mm:ss}  {message}");
}