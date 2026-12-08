namespace Atc.Wpf.Sample.SamplesWpf.Translation;

public partial class FormatCultureView
{
    public FormatCultureView()
    {
        InitializeComponent();

        DataContext = this;
        CbPolicy.ItemsSource = Enum.GetValues<FormatCulturePolicy>();
        CbPolicy.SelectedItem = CultureManager.FormatCulturePolicy;

        // Ends when this view is collected; no -= needed.
        CultureManager.UiCultureChanged += (_, _) => ShowCultures();
        Loaded += (_, _) => ShowCultures();
    }

    public double Number => 1234567.891;

    public DateTime Date => new(2026, 12, 8, 14, 30, 0, DateTimeKind.Local);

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

    private void ShowCultures()
    {
        TbUiCulture.Text = CultureManager.UiCulture.Name;
        TbFormatCulture.Text = CultureManager.FormatCulture.Name;
        TbRegionalCulture.Text = CultureManager.RegionalCulture.Name;
        TbWindowLanguage.Text = Window.GetWindow(this)?.Language.IetfLanguageTag ?? string.Empty;
        TbFormattedInCode.Text = $"{Number.ToString("N2", CultureInfo.CurrentCulture)}   {Date.ToString("g", CultureInfo.CurrentCulture)}";
        TbAtcTexts.Text = $"{Atc.Wpf.Resources.Word.Yes} / {Atc.Wpf.Resources.Word.No}";
    }
}