namespace Atc.Wpf.AppVersion.Dialogs;

/// <summary>
/// The About box: the application's icon, name, version, description, copyright and links, hosted from an
/// <see cref="AboutView"/>. It only shows the installed version; it does not check for updates.
/// </summary>
public partial class AboutDialogBox
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AboutDialogBox"/> class.
    /// </summary>
    /// <param name="owningWindow">The owner window; <see langword="null"/> centres the dialog on the screen.</param>
    /// <param name="settings">What the About box shows; <see langword="null"/> shows the defaults.</param>
    /// <param name="version">The version shown; <see langword="null"/> shows the entry assembly's version.</param>
    public AboutDialogBox(
        Window? owningWindow,
        AboutDialogBoxSettings? settings = null,
        ApplicationVersion? version = null)
    {
        InitializeComponent();

        Settings = settings ?? new AboutDialogBoxSettings();
        Width = Settings.Width;
        Height = Settings.Height;
        View.Settings = Settings;
        View.Version = version;

        Title = string.Format(
            CultureInfo.CurrentCulture,
            Translations.AboutApplication1,
            View.Model.ApplicationName);

        DialogWindowHelper.ApplyOwner(this, owningWindow);
    }

    /// <summary>
    /// Gets what the About box shows.
    /// </summary>
    public AboutDialogBoxSettings Settings { get; }

    /// <summary>
    /// Gets the hosted <see cref="AboutView"/>, e.g. to set its <see cref="AboutView.ExtraContent"/>.
    /// </summary>
    public AboutView AboutView => View;

    private void OnCloseClicked(
        object sender,
        RoutedEventArgs e)
        => Close();
}