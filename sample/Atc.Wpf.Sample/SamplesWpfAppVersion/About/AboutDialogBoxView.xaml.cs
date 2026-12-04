namespace Atc.Wpf.Sample.SamplesWpfAppVersion.About;

public partial class AboutDialogBoxView
{
    private AboutDialogBoxSettings settings = CreateSettings(withLogo: false, withAdditionalText: false);

    public AboutDialogBoxView()
    {
        InitializeComponent();

        BackstageAboutView.Settings = settings;
        BackstageAboutView.Version = ApplicationVersion.Parse("2.4.0");
    }

    private static AboutDialogBoxSettings CreateSettings(
        bool withLogo,
        bool withAdditionalText)
    {
        var result = new AboutDialogBoxSettings
        {
            ApplicationName = "RailNode Control Center",
            Description = "Controls the model railway: trains, turnouts, signals and routes.",
            Copyright = $"© {DateTime.Now.Year} ATC",
            WebsiteUrl = new Uri("https://github.com/atc-net"),
            RepositoryUrl = new Uri("https://github.com/atc-net/atc-wpf"),
            LicenseUrl = new Uri("https://github.com/atc-net/atc-wpf/blob/main/LICENSE"),
        };

        result.Links.Add(new AboutLink("Release notes", new Uri("https://github.com/atc-net/atc-wpf/releases")));

        if (withLogo)
        {
            // From appsettings.json: "Logo": "pack://application:,,,/Atc.Wpf.Sample;component/Assets/atc.png"
            result.Logo = new BitmapImage(new Uri("pack://application:,,,/Atc.Wpf.Sample;component/Assets/atc.png"));
            result.LogoHeight = 48;
            result.ShowIcon = false;
        }

        if (withAdditionalText)
        {
            result.AdditionalText = "Licensed to the model railway club." + Environment.NewLine +
                                    "Support: support@example.com, weekdays 9-16.";
            result.Height = 420;
        }

        return result;
    }

    private void OnShowAboutDialogClicked(
        object sender,
        RoutedEventArgs e)
    {
        var dialog = new AboutDialogBox(Window.GetWindow(this), settings, ApplicationVersion.Parse("2.4.0"));
        dialog.ShowDialog();
    }

    private void OnShowDefaultAboutDialogClicked(
        object sender,
        RoutedEventArgs e)
    {
        // No settings: name, version, description and copyright come from the entry assembly, the icon from the main window.
        var dialog = new AboutDialogBox(Window.GetWindow(this));
        dialog.ShowDialog();
    }

    private void OnOptionChanged(
        object sender,
        RoutedEventArgs e)
    {
        settings = CreateSettings(CbLogo.IsChecked == true, CbAdditionalText.IsChecked == true);
        BackstageAboutView.Settings = settings;
    }
}