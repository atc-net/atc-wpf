namespace Atc.Wpf.Controls.ValueConverters;

/// <summary>
/// Converts a theme mode to the JSON syntax highlighting brush of the node type given as the <c>ConverterParameter</c>
/// (<see cref="JsonColorSchema.GetBrush"/>): <see cref="JsonNodeType.Property"/> for a property's name, a value type
/// such as <see cref="JsonNodeType.String"/> for its values.
/// </summary>
/// <example>
/// <code language="xml">
/// &lt;TextBlock Foreground="{Binding ElementName=Viewer, Path=ThemeMode,
///     Converter={x:Static atcControlsValueConverters:ThemeModeToJsonColorConverter.Instance},
///     ConverterParameter={x:Static jsonTree:JsonNodeType.Property}}" /&gt;
/// </code>
/// </example>
public sealed class ThemeModeToJsonColorConverter : IValueConverter
{
    /// <summary>The shared instance of the converter.</summary>
    public static readonly ThemeModeToJsonColorConverter Instance = new();

    /// <summary>
    /// Converts a theme mode to the brush of a node type.
    /// </summary>
    /// <param name="value">The theme mode: a <see cref="ThemeMode"/> or its name.</param>
    /// <param name="targetType">The type of the binding target property.</param>
    /// <param name="parameter">The node type: a <see cref="JsonNodeType"/> or its name.</param>
    /// <param name="culture">Not used.</param>
    /// <returns>The brush, or <see cref="DependencyProperty.UnsetValue"/> without a theme mode or a node type.</returns>
    public object Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
        => JsonNodeBrushes.ToThemeMode(value) is { } themeMode &&
           JsonNodeBrushes.ToNodeType(parameter) is { } nodeType
            ? JsonColorSchema.GetBrush(themeMode, nodeType)
            : DependencyProperty.UnsetValue;

    /// <inheritdoc />
    public object ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
        => throw new NotSupportedException(GetType().Name + " can only be used for one way conversion.");
}