namespace Atc.Wpf.Sample.SamplesWpfTheming.Theme;

public partial class AppearanceSnapshotView
{
    private AppearanceSnapshot? snapshot;

    public AppearanceSnapshotView()
    {
        InitializeComponent();
        Unloaded += OnUnloaded;
    }

    private void OnStartPreviewClick(
        object sender,
        RoutedEventArgs e)
    {
        snapshot = AppearanceSnapshot.Capture();
        TbSnapshot.Text = Describe(snapshot);
        SetPreviewing(isPreviewing: true);
    }

    private void OnCancelPreviewClick(
        object sender,
        RoutedEventArgs e)
    {
        snapshot?.Apply();
        SetPreviewing(isPreviewing: false);
    }

    private void OnKeepPreviewClick(
        object sender,
        RoutedEventArgs e)
    {
        snapshot = null;
        TbSnapshot.Text = "(kept the new look; a settings dialog would save AppearanceSnapshot.Capture() now)";
        SetPreviewing(isPreviewing: false);
    }

    private void OnUnloaded(
        object sender,
        RoutedEventArgs e)
    {
        // Leaving the page while previewing counts as Cancel, as closing a settings dialog would.
        if (snapshot is not null &&
            BtnCancelPreview.IsEnabled)
        {
            snapshot.Apply();
            SetPreviewing(isPreviewing: false);
        }
    }

    private void SetPreviewing(bool isPreviewing)
    {
        BtnStartPreview.IsEnabled = !isPreviewing;
        BtnCancelPreview.IsEnabled = isPreviewing;
        BtnKeepPreview.IsEnabled = isPreviewing;
        SelectorsPanel.IsEnabled = isPreviewing;
    }

    private static string Describe(AppearanceSnapshot value)
        => $"Theme: {value.ThemeName ?? "(none)"}{Environment.NewLine}" +
           $"Follows Windows: {value.ThemeSync}{Environment.NewLine}" +
           $"Language: {value.UiCulture?.Name ?? "(none)"}{Environment.NewLine}" +
           $"Format policy: {value.FormatCulturePolicy}{Environment.NewLine}" +
           $"Format: {value.FormatCulture?.Name ?? "(none)"}";
}