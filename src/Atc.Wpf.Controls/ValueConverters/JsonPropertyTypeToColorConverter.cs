namespace Atc.Wpf.Controls.ValueConverters;

/// <summary>
/// Converts a JsonPropertyNode's value type to a color brush for syntax highlighting.
/// </summary>
/// <remarks>
/// The theme mode comes with each binding, so views in other modes can share the converter: in a
/// <see cref="MultiBinding"/> the values are the node and the view's <see cref="ThemeMode"/> (as <c>JsonViewer</c>
/// binds its own <c>ThemeMode</c>); in a <see cref="Binding"/> the <c>ConverterParameter</c> is the theme mode
/// (<c>Light</c> or <c>Dark</c>). Without a mode, the brushes follow <see cref="JsonColorSchema.SetThemeMode"/>.
/// </remarks>
public sealed class JsonPropertyTypeToColorConverter : IValueConverter, IMultiValueConverter
{
    /// <summary>The shared instance of the converter.</summary>
    public static readonly JsonPropertyTypeToColorConverter Instance = new();

    /// <inheritdoc />
    public object? Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        if (value is not JsonPropertyNode propertyNode)
        {
            return value;
        }

        return JsonNodeBrushes.ForValueType(propertyNode.ValueType, JsonNodeBrushes.ToThemeMode(parameter)) ?? value;
    }

    /// <summary>
    /// Converts a JsonPropertyNode's value type to its brush in a theme mode.
    /// </summary>
    /// <param name="values">The node, and the theme mode (a <see cref="ThemeMode"/> or its name).</param>
    /// <param name="targetType">The type of the binding target property.</param>
    /// <param name="parameter">Not used: the theme mode is the second value.</param>
    /// <param name="culture">Not used.</param>
    /// <returns>The brush, or <see cref="DependencyProperty.UnsetValue"/> for a node whose value has no colour.</returns>
    public object Convert(
        object[]? values,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        if (values is null ||
            values.Length == 0 ||
            values[0] is not JsonPropertyNode propertyNode)
        {
            return DependencyProperty.UnsetValue;
        }

        return JsonNodeBrushes.ForValueType(propertyNode.ValueType, JsonNodeBrushes.SecondValueAsThemeMode(values)) ??
               DependencyProperty.UnsetValue;
    }

    /// <inheritdoc />
    public object ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
        => throw new NotSupportedException(GetType().Name + " can only be used for one way conversion.");

    /// <inheritdoc />
    public object[] ConvertBack(
        object? value,
        Type[] targetTypes,
        object? parameter,
        CultureInfo culture)
        => throw new NotSupportedException(GetType().Name + " can only be used for one way conversion.");
}