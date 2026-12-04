namespace Atc.Wpf.AppVersion.Internal;

/// <summary>
/// What <see cref="ApplicationUpdateDialogBox"/> shows: the installed and latest versions, the state of the check,
/// the release notes and the update button.
/// </summary>
internal sealed partial class ApplicationUpdateDialogViewModel : ViewModelBase
{
    private readonly IApplicationUpdateService updateService;
    private ApplicationRelease? renderedRelease;

    [ObservableProperty]
    private string applicationName = string.Empty;

    [ObservableProperty]
    private ImageSource? icon;

    [ObservableProperty]
    private ApplicationUpdateState state;

    [ObservableProperty]
    private string statusText = string.Empty;

    [ObservableProperty]
    private string? errorText;

    [ObservableProperty]
    private string currentVersionText = string.Empty;

    [ObservableProperty]
    private string latestVersionText = "-";

    [ObservableProperty]
    private string? publishedText;

    [ObservableProperty]
    private FlowDocument? releaseNotesDocument;

    [ObservableProperty]
    private bool hasReleaseNotes;

    [ObservableProperty]
    private bool isUpdateAvailable;

    [ObservableProperty]
    private string updateButtonText = string.Empty;

    public ApplicationUpdateDialogViewModel(
        IApplicationUpdateService updateService,
        AboutDialogBoxSettings? aboutSettings,
        Window? iconWindow)
    {
        ArgumentNullException.ThrowIfNull(updateService);

        this.updateService = updateService;

        var assembly = EntryAssemblyInfo.EntryAssembly;
        ApplicationName = string.IsNullOrWhiteSpace(aboutSettings?.ApplicationName)
            ? EntryAssemblyInfo.GetProductName(assembly)
            : aboutSettings.ApplicationName;
        Icon = aboutSettings?.Icon ?? iconWindow?.Icon;

        updateService.PropertyChanged += OnUpdateServicePropertyChanged;
        CultureManager.UiCultureChanged += OnUiCultureChanged;
        Refresh();
    }

    public bool IsChecking => State == ApplicationUpdateState.Checking;

    public bool CanCheckAgain
        => State is ApplicationUpdateState.Failed or ApplicationUpdateState.UpToDate or ApplicationUpdateState.UpdateAvailable;

    public void Detach()
    {
        updateService.PropertyChanged -= OnUpdateServicePropertyChanged;
        CultureManager.UiCultureChanged -= OnUiCultureChanged;
    }

    [RelayCommand(CanExecute = nameof(CanCheck))]
    private async Task Check()
    {
        State = ApplicationUpdateState.Checking;
        Refresh(fromService: false);

        await updateService.CheckAsync().ConfigureAwait(true);

        Refresh();
    }

    private bool CanCheck()
        => updateService.State != ApplicationUpdateState.Disabled &&
           updateService.State != ApplicationUpdateState.Checking;

    [RelayCommand(CanExecute = nameof(CanApplyUpdate))]
    private void ApplyUpdate()
        => updateService.ApplyUpdate();

    private bool CanApplyUpdate()
        => updateService.IsUpdateAvailable;

    private void OnUpdateServicePropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
        => Refresh();

    private void OnUiCultureChanged(
        object? sender,
        UiCultureEventArgs e)
        => Refresh();

    private void Refresh(bool fromService = true)
    {
        if (fromService)
        {
            State = updateService.State;
        }

        var release = updateService.LatestRelease;
        var culture = CultureInfo.CurrentUICulture;

        CurrentVersionText = updateService.CurrentVersion.ToString();
        LatestVersionText = release?.Version.ToString() ?? "-";
        PublishedText = release?.PublishedAt is { } published
            ? published.ToLocalTime().ToString("d", culture)
            : null;

        IsUpdateAvailable = updateService.IsUpdateAvailable && State != ApplicationUpdateState.Checking;
        ErrorText = State == ApplicationUpdateState.Failed
            ? updateService.LastErrorMessage
            : null;

        StatusText = State switch
        {
            ApplicationUpdateState.Disabled => Translations.UpdateChecksDisabled,
            ApplicationUpdateState.Checking => Translations.CheckingForUpdates,
            ApplicationUpdateState.Failed => Translations.CheckFailed,
            ApplicationUpdateState.UpdateAvailable => Translations.UpdateAvailableMessage,
            ApplicationUpdateState.UpToDate when release is null => Translations.NoReleasesYet,
            ApplicationUpdateState.UpToDate => Translations.UpToDate,
            _ => string.Empty,
        };

        UpdateButtonText = GetUpdateButtonText();

        if (!ReferenceEquals(release, renderedRelease))
        {
            renderedRelease = release;
            HasReleaseNotes = !string.IsNullOrWhiteSpace(release?.ReleaseNotes);
            ReleaseNotesDocument = release is null
                ? null
                : MarkdownFlowDocumentRenderer.Render(
                    HasReleaseNotes
                        ? release.ReleaseNotes
                        : Translations.NoReleaseNotes);
        }

        RaisePropertyChanged(nameof(IsChecking));
        RaisePropertyChanged(nameof(CanCheckAgain));
        CheckCommand.RaiseCanExecuteChanged();
        ApplyUpdateCommand.RaiseCanExecuteChanged();
    }

    private string GetUpdateButtonText()
    {
        var action = (updateService as ApplicationUpdateService)?.UpdateAction ?? UpdateAction.DownloadInstaller;
        var hasInstallerLink = (updateService as ApplicationUpdateService)?.LatestInstaller?.DownloadUrl is not null;

        return action switch
        {
            UpdateAction.DownloadInstaller when hasInstallerLink => Translations.DownloadInstaller,
            UpdateAction.DownloadInstaller or UpdateAction.OpenReleasePage => Translations.OpenReleasePage,
            _ => Translations.Update,
        };
    }
}