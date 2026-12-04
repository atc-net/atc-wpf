namespace Atc.Wpf.AppVersion.Internal;

/// <summary>
/// The values <see cref="AboutView"/> shows, with the defaults filled in.
/// </summary>
internal sealed partial class AboutViewModel : ViewModelBase
{
    [ObservableProperty]
    private ImageSource? icon;

    [ObservableProperty]
    private string applicationName = string.Empty;

    [ObservableProperty]
    private string versionText = string.Empty;

    [ObservableProperty]
    private string? description;

    [ObservableProperty]
    private string? copyright;

    [ObservableProperty]
    private IReadOnlyList<AboutLink> links = [];

    [ObservableProperty]
    private ImageSource? logo;

    [ObservableProperty]
    private double logoHeight = 56;

    [ObservableProperty]
    private string? additionalText;

    public bool HasIcon => Icon is not null;

    public bool HasLogo => Logo is not null;

    public bool HasAdditionalText => !string.IsNullOrWhiteSpace(AdditionalText);

    public bool HasDescription => !string.IsNullOrWhiteSpace(Description);

    public bool HasCopyright => !string.IsNullOrWhiteSpace(Copyright);

    public void Update(
        AboutDialogBoxSettings? settings,
        ApplicationVersion? version,
        Window? iconWindow)
    {
        var assembly = EntryAssemblyInfo.EntryAssembly;

        Icon = settings?.ShowIcon == false
            ? null
            : settings?.Icon ?? iconWindow?.Icon;
        Logo = settings?.Logo;
        LogoHeight = settings?.LogoHeight is > 0 and var height
            ? height
            : 56;
        AdditionalText = settings?.AdditionalText;
        ApplicationName = string.IsNullOrWhiteSpace(settings?.ApplicationName)
            ? EntryAssemblyInfo.GetProductName(assembly)
            : settings.ApplicationName;
        VersionText = (version ?? EntryAssemblyInfo.GetVersion(assembly)).ToString();
        Description = settings?.Description ?? EntryAssemblyInfo.GetDescription(assembly);
        Copyright = settings?.Copyright ?? EntryAssemblyInfo.GetCopyright(assembly);
        Links = CreateLinks(settings);

        RaisePropertyChanged(nameof(HasIcon));
        RaisePropertyChanged(nameof(HasDescription));
        RaisePropertyChanged(nameof(HasCopyright));
        RaisePropertyChanged(nameof(HasLogo));
        RaisePropertyChanged(nameof(HasAdditionalText));
    }

    internal static List<AboutLink> CreateLinks(
        AboutDialogBoxSettings? settings)
    {
        var result = new List<AboutLink>();

        if (settings is null)
        {
            return result;
        }

        if (settings.WebsiteUrl is not null)
        {
            result.Add(new AboutLink(Translations.Website, settings.WebsiteUrl));
        }

        if (settings.RepositoryUrl is not null)
        {
            result.Add(new AboutLink(Translations.Repository, settings.RepositoryUrl));
        }

        if (settings.LicenseUrl is not null)
        {
            result.Add(new AboutLink(Translations.License, settings.LicenseUrl));
        }

        result.AddRange(settings.Links);
        return result;
    }
}