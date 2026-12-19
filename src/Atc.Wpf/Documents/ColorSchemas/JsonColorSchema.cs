namespace Atc.Wpf.Documents.ColorSchemas;

/// <summary>
/// Provides the brushes used for JSON syntax highlighting in light and dark theme modes.
/// </summary>
/// <remarks>
/// <see cref="GetBrush"/> gives the brush of a theme mode, so each view can show its own mode (each
/// <c>JsonViewer</c> has a <c>ThemeMode</c> of its own). The brush properties follow one mode for the whole process,
/// set with <see cref="SetThemeMode"/> (<see cref="TextFormatters.JsonFormatter"/> sets it to the mode it formats in).
/// </remarks>
public static class JsonColorSchema
{
    /// <summary>
    /// Light Theme Colors
    /// </summary>
    private static readonly SolidColorBrush LightDefaultBrush = CreateFrozenBrush(Colors.Black);
    private static readonly SolidColorBrush LightKeyBrush = CreateFrozenBrush(Color.FromRgb(64, 101, 195));
    private static readonly SolidColorBrush LightStringBrush = CreateFrozenBrush(Color.FromRgb(210, 99, 40));
    private static readonly SolidColorBrush LightNumberBrush = CreateFrozenBrush(Color.FromRgb(76, 175, 80));
    private static readonly SolidColorBrush LightIntegerBrush = CreateFrozenBrush(Color.FromRgb(76, 175, 80));
    private static readonly SolidColorBrush LightFloatBrush = CreateFrozenBrush(Color.FromRgb(76, 175, 80));
    private static readonly SolidColorBrush LightBooleanBrush = CreateFrozenBrush(Color.FromRgb(218, 165, 30));
    private static readonly SolidColorBrush LightGuidBrush = CreateFrozenBrush(Color.FromRgb(156, 39, 176));
    private static readonly SolidColorBrush LightDateBrush = CreateFrozenBrush(Color.FromRgb(121, 134, 203));
    private static readonly SolidColorBrush LightUriBrush = CreateFrozenBrush(Color.FromRgb(77, 140, 183));
    private static readonly SolidColorBrush LightNullBrush = CreateFrozenBrush(Colors.Gray);

    /// <summary>
    /// Dark Theme Colors
    /// </summary>
    private static readonly SolidColorBrush DarkDefaultBrush = CreateFrozenBrush(Colors.White);
    private static readonly SolidColorBrush DarkKeyBrush = CreateFrozenBrush(Color.FromRgb(79, 195, 247));
    private static readonly SolidColorBrush DarkStringBrush = CreateFrozenBrush(Color.FromRgb(255, 152, 0));
    private static readonly SolidColorBrush DarkNumberBrush = CreateFrozenBrush(Color.FromRgb(139, 195, 74));
    private static readonly SolidColorBrush DarkIntegerBrush = CreateFrozenBrush(Color.FromRgb(139, 195, 74));
    private static readonly SolidColorBrush DarkFloatBrush = CreateFrozenBrush(Color.FromRgb(139, 195, 74));
    private static readonly SolidColorBrush DarkBooleanBrush = CreateFrozenBrush(Color.FromRgb(255, 220, 6));
    private static readonly SolidColorBrush DarkGuidBrush = CreateFrozenBrush(Color.FromRgb(206, 147, 216));
    private static readonly SolidColorBrush DarkDateBrush = CreateFrozenBrush(Color.FromRgb(121, 134, 203));
    private static readonly SolidColorBrush DarkUriBrush = CreateFrozenBrush(Color.FromRgb(86, 156, 203));
    private static readonly SolidColorBrush DarkNullBrush = CreateFrozenBrush(Color.FromRgb(158, 158, 158));

    private static ThemeMode mode = ThemeMode.Light;

    /// <summary>
    /// Gets the default brush for the current theme mode.
    /// </summary>
    public static SolidColorBrush DefaultBrush
        => mode == ThemeMode.Light
            ? LightDefaultBrush
            : DarkDefaultBrush;

    /// <summary>
    /// Gets the brush for property keys for the current theme mode.
    /// </summary>
    public static SolidColorBrush KeyBrush
        => mode == ThemeMode.Light
            ? LightKeyBrush
            : DarkKeyBrush;

    /// <summary>
    /// Gets the brush for string values for the current theme mode.
    /// </summary>
    public static SolidColorBrush StringBrush
        => mode == ThemeMode.Light
            ? LightStringBrush
            : DarkStringBrush;

    /// <summary>
    /// Gets the brush for number values for the current theme mode.
    /// </summary>
    public static SolidColorBrush NumberBrush
        => mode == ThemeMode.Light
            ? LightNumberBrush
            : DarkNumberBrush;

    /// <summary>
    /// Gets the brush for integer values for the current theme mode.
    /// </summary>
    public static SolidColorBrush IntegerBrush
        => mode == ThemeMode.Light
            ? LightIntegerBrush
            : DarkIntegerBrush;

    /// <summary>
    /// Gets the brush for floating-point values for the current theme mode.
    /// </summary>
    public static SolidColorBrush FloatBrush
        => mode == ThemeMode.Light
            ? LightFloatBrush
            : DarkFloatBrush;

    /// <summary>
    /// Gets the brush for boolean values for the current theme mode.
    /// </summary>
    public static SolidColorBrush BooleanBrush
        => mode == ThemeMode.Light
            ? LightBooleanBrush
            : DarkBooleanBrush;

    /// <summary>
    /// Gets the brush for GUID values for the current theme mode.
    /// </summary>
    public static SolidColorBrush GuidBrush
        => mode == ThemeMode.Light
            ? LightGuidBrush
            : DarkGuidBrush;

    /// <summary>
    /// Gets the brush for date values for the current theme mode.
    /// </summary>
    public static SolidColorBrush DateBrush
        => mode == ThemeMode.Light
            ? LightDateBrush
            : DarkDateBrush;

    /// <summary>
    /// Gets the brush for URI values for the current theme mode.
    /// </summary>
    public static SolidColorBrush UriBrush
        => mode == ThemeMode.Light
            ? LightUriBrush
            : DarkUriBrush;

    /// <summary>
    /// Gets the brush for null values for the current theme mode.
    /// </summary>
    public static SolidColorBrush NullBrush
        => mode == ThemeMode.Light
            ? LightNullBrush
            : DarkNullBrush;

    /// <summary>
    /// Gets the brush for a JSON node type in a theme mode, whatever mode the brush properties follow: the brush of
    /// a property's name (<see cref="KeyBrush"/>) for <see cref="JsonNodeType.Property"/>, the default brush for
    /// <see cref="JsonNodeType.Object"/> and <see cref="JsonNodeType.Array"/>, and each value type's own brush for the
    /// others.
    /// </summary>
    /// <param name="themeMode">The theme mode; any mode but <see cref="ThemeMode.Light"/> gives the dark brushes.</param>
    /// <param name="nodeType">The node type.</param>
    /// <returns>The brush, frozen.</returns>
    public static SolidColorBrush GetBrush(
        ThemeMode themeMode,
        JsonNodeType nodeType)
    {
        var isLight = themeMode == ThemeMode.Light;

        return nodeType switch
        {
            JsonNodeType.Property => isLight ? LightKeyBrush : DarkKeyBrush,
            JsonNodeType.String => isLight ? LightStringBrush : DarkStringBrush,
            JsonNodeType.Integer => isLight ? LightIntegerBrush : DarkIntegerBrush,
            JsonNodeType.Float => isLight ? LightFloatBrush : DarkFloatBrush,
            JsonNodeType.Boolean => isLight ? LightBooleanBrush : DarkBooleanBrush,
            JsonNodeType.Null => isLight ? LightNullBrush : DarkNullBrush,
            JsonNodeType.Date => isLight ? LightDateBrush : DarkDateBrush,
            JsonNodeType.Guid => isLight ? LightGuidBrush : DarkGuidBrush,
            JsonNodeType.Uri => isLight ? LightUriBrush : DarkUriBrush,
            _ => isLight ? LightDefaultBrush : DarkDefaultBrush,
        };
    }

    /// <summary>
    /// Sets the theme mode that determines which brushes the brush properties return, for the whole process. A view
    /// with a mode of its own uses <see cref="GetBrush"/> instead.
    /// </summary>
    /// <param name="themeMode">The theme mode.</param>
    public static void SetThemeMode(ThemeMode themeMode)
    {
        if (Equals(mode, themeMode))
        {
            return;
        }

        mode = themeMode;
    }

    private static SolidColorBrush CreateFrozenBrush(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }
}