namespace Atc.Wpf.Controls.ValueConverters;

/// <summary>
/// The brushes the JSON colour converters give, and how they read a theme mode.
/// </summary>
internal static class JsonNodeBrushes
{
    /// <summary>
    /// The brush of a value type: in the theme mode given, or in the mode of <see cref="JsonColorSchema"/>'s brush
    /// properties without one.
    /// </summary>
    /// <param name="nodeType">The node type.</param>
    /// <param name="themeMode">The theme mode, or <see langword="null"/>.</param>
    /// <returns>The brush, or <see langword="null"/> for a type that is not a value (an object, an array or a property).</returns>
    public static SolidColorBrush? ForValueType(
        JsonNodeType nodeType,
        ThemeMode? themeMode)
    {
        if (nodeType is not (JsonNodeType.String or JsonNodeType.Float or JsonNodeType.Integer or JsonNodeType.Boolean
            or JsonNodeType.Date or JsonNodeType.Guid or JsonNodeType.Uri or JsonNodeType.Null))
        {
            return null;
        }

        if (themeMode is { } mode)
        {
            return JsonColorSchema.GetBrush(mode, nodeType);
        }

        return nodeType switch
        {
            JsonNodeType.String => JsonColorSchema.StringBrush,
            JsonNodeType.Float => JsonColorSchema.FloatBrush,
            JsonNodeType.Integer => JsonColorSchema.IntegerBrush,
            JsonNodeType.Boolean => JsonColorSchema.BooleanBrush,
            JsonNodeType.Date => JsonColorSchema.DateBrush,
            JsonNodeType.Guid => JsonColorSchema.GuidBrush,
            JsonNodeType.Uri => JsonColorSchema.UriBrush,
            _ => JsonColorSchema.NullBrush,
        };
    }

    /// <summary>
    /// Reads a theme mode: a <see cref="ThemeMode"/>, or its name.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The theme mode, or <see langword="null"/> when the value is none.</returns>
    public static ThemeMode? ToThemeMode(object? value)
        => value switch
        {
            ThemeMode themeMode => themeMode,
            string text when Enum.TryParse<ThemeMode>(text, ignoreCase: true, out var themeMode) && Enum.IsDefined(themeMode) => themeMode,
            _ => null,
        };

    /// <summary>
    /// Reads a node type: a <see cref="JsonNodeType"/>, or its name.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The node type, or <see langword="null"/> when the value is none.</returns>
    public static JsonNodeType? ToNodeType(object? value)
        => value switch
        {
            JsonNodeType nodeType => nodeType,
            string text when Enum.TryParse<JsonNodeType>(text, ignoreCase: true, out var nodeType) && Enum.IsDefined(nodeType) => nodeType,
            _ => null,
        };

    /// <summary>
    /// The theme mode of a multi-binding: its second value.
    /// </summary>
    /// <param name="values">The values.</param>
    /// <returns>The theme mode, or <see langword="null"/>.</returns>
    public static ThemeMode? SecondValueAsThemeMode(object[]? values)
        => values is { Length: > 1 }
            ? ToThemeMode(values[1])
            : null;
}