namespace Atc.Wpf.Sample.SamplesWpf.Translation;

public partial class UiCultureView : INotifyPropertyChanged
{
    private const string NoLanguage = "(none)";

    private static readonly CultureInfo[] Offered =
    [
        new("en-US"),
        new("da-DK"),
        new("de-DE"),
    ];

    private DeviceStatus status = DeviceStatus.Online;

    public UiCultureView()
    {
        InitializeComponent();

        DataContext = this;
        CbStatus.ItemsSource = Enum.GetValues<DeviceStatus>();
        CbPolicy.ItemsSource = Enum.GetValues<FormatCulturePolicy>();
        CbPolicy.SelectedItem = CultureManager.FormatCulturePolicy;

        string[] languages = [NoLanguage, "en-US", "da", "da-DK", "de-DE", "fr-FR"];
        CbSaved.ItemsSource = languages;
        CbSaved.SelectedItem = NoLanguage;
        CbConfigured.ItemsSource = languages;
        CbConfigured.SelectedItem = NoLanguage;
        TbWindowsLanguage.Text = UiCulturePreference.WindowsLanguage.Name;

        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public DeviceStatus Status
    {
        get => status;
        set
        {
            status = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Status)));
        }
    }

    private void OnLoaded(
        object sender,
        RoutedEventArgs e)
    {
        CultureManager.UiCultureChanged += OnUiCultureChanged;
        CultureManager.FormatCultureChanged += OnFormatCultureChanged;
        ShowCultures();
        ShowStartLanguage();
    }

    private void OnUnloaded(
        object sender,
        RoutedEventArgs e)
    {
        CultureManager.UiCultureChanged -= OnUiCultureChanged;
        CultureManager.FormatCultureChanged -= OnFormatCultureChanged;
    }

    private void OnUiCultureChanged(
        object? sender,
        UiCultureEventArgs e)
        => _ = Dispatcher.BeginInvoke(ShowCultures);

    private void OnFormatCultureChanged(
        object? sender,
        EventArgs e)
        => _ = Dispatcher.BeginInvoke(ShowCultures);

    private void OnPolicySelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        if (CbPolicy.SelectedItem is FormatCulturePolicy policy &&
            policy != CultureManager.FormatCulturePolicy)
        {
            CultureManager.FormatCulturePolicy = policy;
        }

        ShowCultures();
    }

    private void OnStartRuleChanged(
        object sender,
        SelectionChangedEventArgs e)
        => ShowStartLanguage();

    private void ShowCultures()
        => TbCultures.Text = $"{CultureManager.UiCulture.Name} / {CultureManager.FormatCulture.Name}";

    private void ShowStartLanguage()
    {
        var start = UiCulturePreference.Choose(
            saved: ToCulture(CbSaved.SelectedItem),
            configured: ToCulture(CbConfigured.SelectedItem),
            windows: UiCulturePreference.WindowsLanguage,
            offered: Offered,
            fallback: Offered[0]);

        TbStartsIn.Text = start.Name;
    }

    private static CultureInfo? ToCulture(object? selected)
        => selected is string name && name != NoLanguage
            ? CultureInfo.GetCultureInfo(name)
            : null;
}