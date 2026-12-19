namespace Atc.Wpf.AppVersion.Internal;

/// <summary>
/// What <see cref="ApplicationUpdateDialogBox"/> shows: the installed and latest versions, the state of the check,
/// the release notes, the update button and the download in the app.
/// </summary>
internal sealed partial class ApplicationUpdateDialogViewModel : ViewModelBase
{
    private const double Kilobyte = 1024;
    private const double Megabyte = Kilobyte * 1024;
    private const double Gigabyte = Megabyte * 1024;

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

    [ObservableProperty]
    private ApplicationUpdateDownloadState downloadState;

    [ObservableProperty]
    private double downloadPercent;

    [ObservableProperty]
    private bool isDownloadSizeUnknown;

    /// <summary>
    /// Never null: the progress bar's automation name refuses null.
    /// </summary>
    [ObservableProperty]
    private string downloadProgressText = string.Empty;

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

    public bool IsDownloading
        => DownloadState == ApplicationUpdateDownloadState.Downloading;

    public bool IsReadyToInstall
        => DownloadState == ApplicationUpdateDownloadState.ReadyToInstall;

    public bool CanCheckAgain
        => (State is ApplicationUpdateState.Failed or ApplicationUpdateState.UpToDate or ApplicationUpdateState.UpdateAvailable) &&
           !IsDownloading &&
           !IsReadyToInstall;

    public bool ShowUpdateButton
        => IsUpdateAvailable &&
           !IsDownloading;

    public void Detach()
    {
        updateService.PropertyChanged -= OnUpdateServicePropertyChanged;
        CultureManager.UiCultureChanged -= OnUiCultureChanged;
    }

    internal static string FormatSize(
        long bytes,
        CultureInfo culture)
        => bytes switch
        {
            >= (long)Gigabyte => string.Format(culture, "{0:0.0} GB", bytes / Gigabyte),
            >= (long)Megabyte => string.Format(culture, "{0:0.0} MB", bytes / Megabyte),
            _ => string.Format(culture, "{0:0} KB", System.Math.Ceiling(bytes / Kilobyte)),
        };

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
    {
        if (updateService.DownloadState == ApplicationUpdateDownloadState.ReadyToInstall)
        {
            updateService.InstallNow();
            return;
        }

        updateService.ApplyUpdate();
    }

    private bool CanApplyUpdate()
        => updateService.IsUpdateAvailable &&
           updateService.DownloadState != ApplicationUpdateDownloadState.Downloading;

    [RelayCommand(CanExecute = nameof(CanCancelDownload))]
    private void CancelDownload()
        => updateService.CancelDownload();

    private bool CanCancelDownload()
        => updateService.DownloadState == ApplicationUpdateDownloadState.Downloading;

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
        DownloadState = IsUpdateAvailable
            ? updateService.DownloadState
            : ApplicationUpdateDownloadState.None;

        RefreshDownloadProgress(culture);
        StatusText = GetStatusText(release);
        ErrorText = GetErrorText();
        UpdateButtonText = GetUpdateButtonText();
        RefreshReleaseNotes(release);

        RaisePropertyChanged(nameof(IsChecking));
        RaisePropertyChanged(nameof(IsDownloading));
        RaisePropertyChanged(nameof(IsReadyToInstall));
        RaisePropertyChanged(nameof(CanCheckAgain));
        RaisePropertyChanged(nameof(ShowUpdateButton));
        CheckCommand.RaiseCanExecuteChanged();
        ApplyUpdateCommand.RaiseCanExecuteChanged();
        CancelDownloadCommand.RaiseCanExecuteChanged();
    }

    private void RefreshDownloadProgress(CultureInfo culture)
    {
        var received = updateService.DownloadedBytes;
        var total = updateService.DownloadTotalBytes;

        IsDownloadSizeUnknown = total is null or <= 0;
        DownloadPercent = total is > 0
            ? System.Math.Clamp(received * 100d / total.Value, 0, 100)
            : 0;

        if (DownloadState != ApplicationUpdateDownloadState.Downloading)
        {
            DownloadProgressText = string.Empty;
        }
        else if (total is > 0)
        {
            DownloadProgressText = string.Format(culture, Translations.DownloadProgress2, FormatSize(received, culture), FormatSize(total.Value, culture));
        }
        else
        {
            DownloadProgressText = FormatSize(received, culture);
        }
    }

    private string GetStatusText(ApplicationRelease? release)
    {
        var downloadVersion = updateService.DownloadVersion?.ToString() ?? LatestVersionText;

        return DownloadState switch
        {
            ApplicationUpdateDownloadState.Downloading => string.Format(CultureInfo.CurrentCulture, Translations.DownloadingVersion1, downloadVersion),
            ApplicationUpdateDownloadState.ReadyToInstall => string.Format(CultureInfo.CurrentCulture, Translations.ReadyToInstall2, downloadVersion, ApplicationName),
            ApplicationUpdateDownloadState.Failed => Translations.DownloadFailed,
            ApplicationUpdateDownloadState.Cancelled => Translations.DownloadCancelled,
            _ => State switch
            {
                ApplicationUpdateState.Disabled => Translations.UpdateChecksDisabled,
                ApplicationUpdateState.Checking => Translations.CheckingForUpdates,
                ApplicationUpdateState.Failed => Translations.CheckFailed,
                ApplicationUpdateState.UpdateAvailable => Translations.UpdateAvailableMessage,
                ApplicationUpdateState.UpToDate when release is null => Translations.NoReleasesYet,
                ApplicationUpdateState.UpToDate => Translations.UpToDate,
                _ => string.Empty,
            },
        };
    }

    private string? GetErrorText()
    {
        if (DownloadState == ApplicationUpdateDownloadState.Failed)
        {
            return updateService.DownloadErrorMessage;
        }

        return State == ApplicationUpdateState.Failed
            ? updateService.LastErrorMessage
            : null;
    }

    private string GetUpdateButtonText()
    {
        if (DownloadState == ApplicationUpdateDownloadState.ReadyToInstall)
        {
            return Translations.InstallNow;
        }

        if (updateService.DownloadsInApp)
        {
            return Translations.DownloadAndInstall;
        }

        var hasInstallerLink = updateService.LatestInstaller?.DownloadUrl is not null;

        return updateService.UpdateAction switch
        {
            UpdateAction.DownloadInstaller or UpdateAction.DownloadAndInstall when hasInstallerLink => Translations.DownloadInstaller,
            UpdateAction.DownloadInstaller or UpdateAction.DownloadAndInstall or UpdateAction.OpenReleasePage => Translations.OpenReleasePage,
            _ => Translations.Update,
        };
    }

    private void RefreshReleaseNotes(ApplicationRelease? release)
    {
        if (ReferenceEquals(release, renderedRelease))
        {
            return;
        }

        renderedRelease = release;
        HasReleaseNotes = !string.IsNullOrWhiteSpace(release?.ReleaseNotes);
        ReleaseNotesDocument = release is null
            ? null
            : MarkdownFlowDocumentRenderer.Render(
                HasReleaseNotes
                    ? release.ReleaseNotes
                    : Translations.NoReleaseNotes);
    }
}