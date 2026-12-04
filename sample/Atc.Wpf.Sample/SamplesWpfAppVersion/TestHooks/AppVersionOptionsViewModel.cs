namespace Atc.Wpf.Sample.SamplesWpfAppVersion.TestHooks;

/// <summary>
/// Shows the environment variables UI tests use: one turns the check off, one points it at a local release JSON.
/// Each application names its own variables (the log viewer keeps ATCSOFT_LOGVIEWER_*).
/// </summary>
public sealed partial class AppVersionOptionsViewModel : ViewModelBase
{
    public const string DisableVariable = "ATC_SAMPLE_SKIP_UPDATE_CHECK";
    public const string SourceVariable = "ATC_SAMPLE_RELEASE_URL";

    [ObservableProperty(AfterChangedCallback = nameof(Rebuild))]
    private bool disableChecks;

    [ObservableProperty(AfterChangedCallback = nameof(Rebuild))]
    private bool useLocalReleaseFile = true;

    [ObservableProperty]
    private ApplicationUpdateService? updateService;

    [ObservableProperty]
    private AppVersionDialogService? dialogService;

    [ObservableProperty]
    private string providerText = string.Empty;

    public AppVersionOptionsViewModel()
        => Rebuild();

    public string ReleaseFilePath { get; } = Path.Combine(AppContext.BaseDirectory, "SamplesWpfAppVersion", "TestHooks", "log-viewer-release.json");

    public string DisableVariableName => DisableVariable;

    public string SourceVariableName => SourceVariable;

    public string SetupCode => $$"""
        services.AddAtcAppVersion(o =>
        {
            o.UseGitHub("atc-net-apps", "atc-soft-log-viewer");
            o.InstallerAssetPattern = "AtcSoft.Log.Viewer.Installer.msi";
            o.DisableEnvironmentVariable = "{{DisableVariable}}";
            o.ReleaseSourceEnvironmentVariable = "{{SourceVariable}}";
        });
        """;

    [RelayCommand]
    private Task Check()
        => UpdateService?.CheckAsync() ?? Task.CompletedTask;

    [RelayCommand]
    private void ShowCheckForUpdates()
        => DialogService?.ShowCheckForUpdates();

    private void Rebuild()
    {
        UpdateService?.Dispose();

        Environment.SetEnvironmentVariable(DisableVariable, DisableChecks ? "1" : null);
        Environment.SetEnvironmentVariable(SourceVariable, UseLocalReleaseFile ? ReleaseFilePath : null);

        var options = new AppVersionOptions
        {
            CurrentVersion = ApplicationVersion.Parse("1.0.0"),
            InstallerAssetPattern = "AtcSoft.Log.Viewer.Installer.msi",
            DisableEnvironmentVariable = DisableVariable,
            ReleaseSourceEnvironmentVariable = SourceVariable,
        };

        options.UseGitHub("atc-net-apps", "atc-soft-log-viewer");
        options.About.ApplicationName = "Log Viewer";

        var service = new ApplicationUpdateService(options);
        UpdateService = service;
        DialogService = new AppVersionDialogService(options, service);
        ProviderText = service.Provider switch
        {
            null => "None: update checks are turned off",
            ReleaseSourceApplicationUpdateProvider source => $"ReleaseSourceApplicationUpdateProvider ({source.Source})",
            GitHubApplicationUpdateProvider gitHub => $"GitHubApplicationUpdateProvider ({gitHub.Owner}/{gitHub.Repository})",
            { } other => other.GetType().Name,
        };
    }
}