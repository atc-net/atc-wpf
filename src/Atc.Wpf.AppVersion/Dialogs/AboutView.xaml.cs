namespace Atc.Wpf.AppVersion.Dialogs;

/// <summary>
/// Shows the application's icon, name, version, description, copyright and links. <see cref="AboutDialogBox"/>
/// hosts it; place it in a ribbon backstage tab or a <see cref="TabItem"/> to show About there, with
/// application-specific sections in <see cref="ExtraContent"/>.
/// </summary>
public partial class AboutView
{
    private readonly AboutViewModel model = new();

    /// <summary>
    /// Gets or sets what the view shows; <see langword="null"/> shows the defaults from the entry assembly.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnContentPropertyChanged))]
    private AboutDialogBoxSettings? settings;

    /// <summary>
    /// Gets or sets the version shown; <see langword="null"/> shows the entry assembly's version.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnContentPropertyChanged))]
    private ApplicationVersion? version;

    /// <summary>
    /// Gets or sets content shown below the application details, e.g. application-specific sections.
    /// It keeps the view's data context.
    /// </summary>
    [DependencyProperty]
    private object? extraContent;

    /// <summary>
    /// Initializes a new instance of the <see cref="AboutView"/> class.
    /// </summary>
    public AboutView()
    {
        InitializeComponent();

        Root.DataContext = model;
        Loaded += (_, _) => Refresh();
        CultureManager.UiCultureChanged += OnUiCultureChanged;
        Refresh();
    }

    internal AboutViewModel Model => model;

    private static void OnContentPropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((AboutView)d).Refresh();

    private void OnUiCultureChanged(
        object? sender,
        UiCultureEventArgs e)
        => Refresh();

    private void Refresh()
        => model.Update(Settings, Version, Window.GetWindow(this)?.Owner ?? Application.Current?.MainWindow);

    private void OnLinkClicked(
        object sender,
        RoutedEventArgs e)
    {
        if (sender is Hyperlink { NavigateUri: { } uri })
        {
            UrlLauncher.TryOpen(uri);
            e.Handled = true;
        }
    }
}