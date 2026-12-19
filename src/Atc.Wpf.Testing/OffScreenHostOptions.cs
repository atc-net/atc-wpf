namespace Atc.Wpf.Testing;

/// <summary>
/// How <see cref="OffScreenHost"/> shows a view: its theme, culture, direction, size and resources.
/// </summary>
public sealed class OffScreenHostOptions
{
    /// <summary>
    /// Gets the theme's base colour: <c>Light</c> (the default) or <c>Dark</c>.
    /// </summary>
    public string ThemeBaseColor { get; init; } = "Light";

    /// <summary>
    /// Gets the theme's accent colour, as the Atc themes name them; <c>Blue</c> by default.
    /// </summary>
    public string ThemeAccent { get; init; } = "Blue";

    /// <summary>
    /// Gets a value indicating whether the Atc control styles are merged into the window: those of Atc.Wpf.Theming, and
    /// of Atc.Wpf.Controls and Atc.Wpf.Components when the test can load them. <see langword="true"/> by default;
    /// without them only the theme's brushes are there.
    /// </summary>
    public bool IncludeAtcStyles { get; init; } = true;

    /// <summary>
    /// Gets the look of the Atc control styles: <see cref="AtcLook.Classic"/> (the default) or
    /// <see cref="AtcLook.Fluent"/>, whose Atc.Wpf.Theming styles are its Fluent controls, sizes and fonts
    /// (<c>Styles/Fluent/</c>), and whose Atc.Wpf.Controls and Atc.Wpf.Components styles are their
    /// <c>Styles/Fluent.xaml</c> instead of <c>Styles/Controls.xaml</c>. Used with <see cref="IncludeAtcStyles"/>.
    /// </summary>
    public AtcLook Look { get; init; } = AtcLook.Classic;

    /// <summary>
    /// Gets the app's own resource dictionaries, merged after the theme and the Atc styles.
    /// </summary>
    public IReadOnlyList<Uri> ExtraResources { get; init; } = [];

    /// <summary>
    /// Gets a value indicating whether the window gets the theme's background, so a view without a background of its
    /// own looks as in the app (and in its picture). <see langword="true"/> by default.
    /// </summary>
    public bool ThemeBackground { get; init; } = true;

    /// <summary>
    /// Gets the culture numbers and dates are formatted in: the test thread's culture and the window's
    /// <see cref="FrameworkElement.Language"/>. <see langword="null"/> (the default) leaves both as they are.
    /// </summary>
    public CultureInfo? Culture { get; init; }

    /// <summary>
    /// Gets the culture the test thread looks texts up in. <see langword="null"/> (the default) leaves it as it is.
    /// Atc's own texts follow <c>CultureManager.UiCulture</c>, which is the same for the whole process: a test that
    /// changes it must not run in parallel with others.
    /// </summary>
    public CultureInfo? UiCulture { get; init; }

    /// <summary>
    /// Gets the window's flow direction; left to right by default.
    /// </summary>
    public FlowDirection FlowDirection { get; init; } = FlowDirection.LeftToRight;

    /// <summary>
    /// Gets the window's width; <see langword="null"/> (the default) sizes it to the view.
    /// </summary>
    public double? Width { get; init; }

    /// <summary>
    /// Gets the window's height; <see langword="null"/> (the default) sizes it to the view.
    /// </summary>
    public double? Height { get; init; }
}