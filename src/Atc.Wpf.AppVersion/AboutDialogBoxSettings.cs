namespace Atc.Wpf.AppVersion;

/// <summary>
/// What the About box shows. Every value is optional: the defaults come from the entry assembly and the main window.
/// </summary>
public sealed class AboutDialogBoxSettings
{
    /// <summary>
    /// Gets or sets the application name; <see langword="null"/> uses the entry assembly's product, else its title,
    /// else its name.
    /// </summary>
    public string? ApplicationName { get; set; }

    /// <summary>
    /// Gets or sets a function that gives the application name each time the About box opens, such as a text in the
    /// user's language; it wins over <see cref="ApplicationName"/> when it gives a text. Called on the UI thread.
    /// </summary>
    public Func<string?>? ApplicationNameProvider { get; set; }

    /// <summary>
    /// Gets or sets the icon, shown 64 x 64 next to the name; <see langword="null"/> uses the main window's icon.
    /// From configuration: a pack URI or a file path.
    /// </summary>
    public ImageSource? Icon { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the icon is shown. Default <see langword="true"/>; turn it off when
    /// <see cref="Logo"/> already shows the brand.
    /// </summary>
    public bool ShowIcon { get; set; } = true;

    /// <summary>
    /// Gets or sets a logo, e.g. a company or product logo, shown above the name at <see cref="LogoHeight"/>,
    /// keeping its aspect ratio. From configuration: a pack URI or a file path.
    /// </summary>
    public ImageSource? Logo { get; set; }

    /// <summary>
    /// Gets or sets the height of <see cref="Logo"/>. Default 56.
    /// </summary>
    public double LogoHeight { get; set; } = 56;

    /// <summary>
    /// Gets or sets a short description; <see langword="null"/> uses the entry assembly's description.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets a function that gives the description each time the About box opens, such as a text in the user's
    /// language; it wins over <see cref="Description"/> when it gives a text. Called on the UI thread.
    /// </summary>
    public Func<string?>? DescriptionProvider { get; set; }

    /// <summary>
    /// Gets or sets the copyright line; <see langword="null"/> uses the entry assembly's copyright.
    /// </summary>
    public string? Copyright { get; set; }

    /// <summary>
    /// Gets or sets the website shown as a link.
    /// </summary>
    public Uri? WebsiteUrl { get; set; }

    /// <summary>
    /// Gets or sets the source code repository shown as a link. <see cref="AppVersionOptions.UseGitHub"/> sets it
    /// to the GitHub repository unless it is already set.
    /// </summary>
    public Uri? RepositoryUrl { get; set; }

    /// <summary>
    /// Gets or sets the license shown as a link.
    /// </summary>
    public Uri? LicenseUrl { get; set; }

    /// <summary>
    /// Gets further links shown after the website, repository and license links.
    /// </summary>
    public IList<AboutLink> Links { get; } = new List<AboutLink>();

    /// <summary>
    /// Gets or sets more text, shown below the links, e.g. a licensee, a support line or third-party notices;
    /// line breaks are kept. For own controls, use <see cref="Dialogs.AboutView.ExtraContent"/>.
    /// </summary>
    public string? AdditionalText { get; set; }

    /// <summary>
    /// Gets or sets a function that gives <see cref="AdditionalText"/> each time the About box opens, such as a text in
    /// the user's language; it wins over <see cref="AdditionalText"/> when it gives a text. Called on the UI thread.
    /// </summary>
    public Func<string?>? AdditionalTextProvider { get; set; }

    /// <summary>
    /// Gets or sets the width of the About dialog box. Default 460.
    /// </summary>
    public double Width { get; set; } = 460;

    /// <summary>
    /// Gets or sets the height of the About dialog box. Default 340.
    /// </summary>
    public double Height { get; set; } = 340;
}