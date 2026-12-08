namespace Atc.Wpf.Components.Progressing;

/// <summary>
/// What a splash shows: title, texts, pictures, colours, the start-up message and the progress. It only shows its
/// properties; its look is a style (<see cref="SplashLook"/>, or one of the app's own), and the
/// <see cref="SplashWindow"/> that hosts it feeds it the progress.
/// </summary>
/// <remarks>
/// <para>
/// Atc's looks are the styles <c>AtcApps.Styles.SplashView.Card</c>, <c>.Hero</c>, <c>.Side</c> and <c>.Minimal</c>
/// in <c>pack://application:,,,/Atc.Wpf.Components;component/Progressing/SplashView.xaml</c>; Card is the default.
/// They render without the Atc theme and use its brushes when it is loaded.
/// </para>
/// <para>
/// A look of your own gets every value through these properties; it sets the automation IDs
/// <c>SplashMessage</c> (on the message) and <c>SplashProgress</c> (on the bar), and runs its own animations only
/// while <see cref="IsMotionEnabled"/> is <see langword="true"/>.
/// </para>
/// </remarks>
[DefaultStyleKey]
public sealed partial class SplashView : Control
{
    /// <summary>
    /// The app's name, shown large.
    /// </summary>
    [DependencyProperty]
    private string? title;

    /// <summary>
    /// A short line above the title, such as the product family.
    /// </summary>
    [DependencyProperty]
    private string? overline;

    /// <summary>
    /// A line under the title.
    /// </summary>
    [DependencyProperty]
    private string? tagline;

    /// <summary>
    /// The version line, already formatted, such as "Version 1.8.0".
    /// </summary>
    [DependencyProperty]
    private string? versionText;

    /// <summary>
    /// A small logo.
    /// </summary>
    [DependencyProperty]
    private ImageSource? logo;

    /// <summary>
    /// A large picture, raster or vector (<see cref="DrawingImage"/>); where it shows depends on the look.
    /// </summary>
    [DependencyProperty]
    private ImageSource? picture;

    /// <summary>
    /// The colour of the bar, and of the title or overline where a look uses it.
    /// </summary>
    [DependencyProperty]
    private Brush? accent;

    /// <summary>
    /// Laid over the picture and the background, under the text, to keep the text readable.
    /// </summary>
    [DependencyProperty]
    private Brush? scrim;

    /// <summary>
    /// The title's font; the other texts use <see cref="Control.FontFamily"/>.
    /// </summary>
    [DependencyProperty]
    private FontFamily? titleFontFamily;

    /// <summary>
    /// The corners of the splash.
    /// </summary>
    [DependencyProperty]
    private CornerRadius cornerRadius;

    /// <summary>
    /// The start-up step being done.
    /// </summary>
    [DependencyProperty]
    private string? message;

    /// <summary>
    /// How far the start-up is, from 0 to 100; other values are clamped.
    /// </summary>
    [DependencyProperty(
        DefaultValue = 0d,
        PropertyChangedCallback = nameof(OnProgressChanged),
        CoerceValueCallback = nameof(CoercePercent))]
    private double percent;

    /// <summary>
    /// The percent is not known: the bar moves instead of showing it.
    /// </summary>
    [DependencyProperty(DefaultValue = false, PropertyChangedCallback = nameof(OnProgressChanged))]
    private bool isIndeterminate;

    /// <summary>
    /// <see cref="Percent"/> as a text in the current (format) culture, such as "42 %"; empty while
    /// <see cref="IsIndeterminate"/>.
    /// </summary>
    [DependencyProperty(DefaultValue = "", IsReadOnly = true)]
    private string percentText;

    /// <summary>
    /// A short corner label, such as "BETA".
    /// </summary>
    [DependencyProperty]
    private string? badge;

    /// <summary>
    /// A small line at the bottom, such as a copyright.
    /// </summary>
    [DependencyProperty]
    private string? footer;

    /// <summary>
    /// Motion may play now. A <see cref="SplashWindow"/> sets it: <see langword="true"/> only on a thread of its own
    /// while Windows shows animations. A look's animations run only while it is <see langword="true"/>.
    /// </summary>
    [DependencyProperty(DefaultValue = false)]
    private bool isMotionEnabled;

    /// <summary>
    /// The picture drifts slowly, while <see cref="IsMotionEnabled"/>.
    /// </summary>
    [DependencyProperty(DefaultValue = false)]
    private bool animatePicture;

    /// <summary>
    /// Windows high contrast is on: Atc's looks leave the picture out and use the system colours. A
    /// <see cref="SplashWindow"/> sets it from <see cref="SystemParameters.HighContrast"/>.
    /// </summary>
    [DependencyProperty(DefaultValue = false)]
    private bool isHighContrast;

    /// <summary>
    /// Initializes a new instance of the <see cref="SplashView"/> class.
    /// </summary>
    public SplashView()
    {
        UpdatePercentText();
    }

    private static object CoercePercent(
        DependencyObject d,
        object baseValue)
        => baseValue is double value
            ? double.IsNaN(value) ? 0d : System.Math.Clamp(value, 0d, 100d)
            : 0d;

    private static void OnProgressChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((SplashView)d).UpdatePercentText();

    private void UpdatePercentText()
        => PercentText = IsIndeterminate
            ? string.Empty
            : (Percent / 100d).ToString("P0", CultureInfo.CurrentCulture);
}