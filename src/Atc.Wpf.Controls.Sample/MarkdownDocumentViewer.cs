namespace Atc.Wpf.Controls.Sample;

/// <summary>
/// Shows a readme written in markdown, rendered by <see cref="SampleMarkdownRenderer"/>: a web link opens in the
/// browser, a link to a heading scrolls to it, and a link to another readme shows that readme here until
/// <see cref="Markdown"/> or <see cref="BaseFolder"/> changes. The code blocks are coloured for the theme mode, and
/// coloured again when the theme changes while the viewer is shown.
/// </summary>
internal sealed partial class MarkdownDocumentViewer : FlowDocumentScrollViewer
{
    /// <summary>
    /// The markdown to show.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnSourceChanged))]
    private string? markdown;

    /// <summary>
    /// The folder of the readme in <see cref="Markdown"/>: its relative links and pictures are found from it.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnSourceChanged))]
    private string? baseFolder;

    /// <summary>
    /// The style of the shown document; its resources dress the parts by their tags.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnRenderSettingChanged))]
    private Style? documentStyle;

    /// <summary>
    /// The theme mode the code blocks are coloured for; it follows the application's theme while the viewer is shown.
    /// </summary>
    [DependencyProperty(DefaultValue = ThemeMode.Light, PropertyChangedCallback = nameof(OnRenderSettingChanged))]
    private ThemeMode themeMode;

    /// <summary>
    /// The readme shown: the one given, or one a link led to.
    /// </summary>
    private string? shownMarkdown;
    private string? shownFolder;

    /// <summary>
    /// Initializes a new instance of the <see cref="MarkdownDocumentViewer"/> class.
    /// </summary>
    public MarkdownDocumentViewer()
    {
        if (DetectThemeMode() is { } detected)
        {
            ThemeMode = detected;
        }

        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    private static void OnSourceChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var viewer = (MarkdownDocumentViewer)d;
        viewer.shownMarkdown = viewer.Markdown;
        viewer.shownFolder = viewer.BaseFolder;
        viewer.Render(anchor: null);
    }

    private static void OnRenderSettingChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((MarkdownDocumentViewer)d).Render(anchor: null);

    private static ThemeMode? DetectThemeMode()
        => ToThemeMode(ThemeManager.Current.DetectTheme());

    private static ThemeMode? ToThemeMode(Theme? theme)
        => theme is not null &&
           Enum<ThemeMode>.TryParse(theme.BaseColorScheme, ignoreCase: false, out var mode)
            ? mode
            : null;

    private void Render(string? anchor)
    {
        Document = SampleMarkdownRenderer.Render(
            shownMarkdown,
            new SampleMarkdownOptions
            {
                ThemeMode = ThemeMode,
                BaseFolder = shownFolder,
                DocumentStyle = DocumentStyle,
                OpenMarkdownFile = OpenMarkdownFile,
            });

        if (anchor is not null &&
            SampleMarkdownRenderer.FindHeading(Document, anchor) is { } heading)
        {
            // The heading can be brought into view once the new document is laid out.
            _ = Dispatcher.BeginInvoke(DispatcherPriority.Loaded, heading.BringIntoView);
        }
    }

    private void OpenMarkdownFile(
        string path,
        string? anchor)
    {
        try
        {
            shownMarkdown = File.ReadAllText(path);
            shownFolder = Path.GetDirectoryName(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Trace.TraceWarning($"The readme {path} could not be read: {ex.Message}");
            return;
        }

        Render(anchor);
    }

    /// <summary>
    /// ThemeManager is process-wide: listen only while shown, so it does not keep the viewer alive.
    /// </summary>
    private void OnLoaded(
        object sender,
        RoutedEventArgs e)
    {
        ThemeManager.Current.ThemeChanged -= OnThemeChanged;
        ThemeManager.Current.ThemeChanged += OnThemeChanged;

        // Catch up on a theme change while the viewer was not shown, such as in a hidden tab.
        if (DetectThemeMode() is { } mode)
        {
            ThemeMode = mode;
        }
    }

    private void OnUnloaded(
        object sender,
        RoutedEventArgs e)
        => ThemeManager.Current.ThemeChanged -= OnThemeChanged;

    private void OnThemeChanged(
        object? sender,
        ThemeChangedEventArgs e)
    {
        if (ToThemeMode(e.NewTheme) is { } mode)
        {
            ThemeMode = mode;
        }
    }
}