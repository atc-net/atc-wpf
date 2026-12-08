namespace Atc.Wpf.ValueConverters;

/// <summary>
/// MultiValueConverter: the first of the bound values that is set, for an override over a default
/// ("this item's value, else the value for all items").
/// </summary>
/// <remarks>
/// <para>A value is skipped when it is <see langword="null"/> or <see cref="DependencyProperty.UnsetValue"/>, and,
/// with <see cref="TreatEmptyStringAsNull"/>, when it is an empty string.</para>
/// <para>When no value is set the result is <see cref="DependencyProperty.UnsetValue"/>, so the binding's
/// <c>FallbackValue</c> (or the target's default) applies.</para>
/// <para>One-way: ConvertBack is not supported.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;TextBlock.Foreground&gt;
///     &lt;MultiBinding Converter="{x:Static valueConverters:FirstNotNullMultiValueConverter.Instance}"&gt;
///         &lt;Binding Path="Camera.OverlayBrush" /&gt;
///         &lt;Binding Path="Grid.OverlayBrush" /&gt;
///     &lt;/MultiBinding&gt;
/// &lt;/TextBlock.Foreground&gt;
/// </code>
/// </example>
public sealed class FirstNotNullMultiValueConverter : MarkupMultiValueConverterBase
{
    /// <summary>
    /// Gets a static default instance of <see cref="FirstNotNullMultiValueConverter"/>.
    /// </summary>
    public static readonly FirstNotNullMultiValueConverter Instance = new();

    /// <summary>
    /// Gets or sets a value indicating whether an empty string counts as not set. The default is <see langword="false"/>.
    /// </summary>
    public bool TreatEmptyStringAsNull { get; set; }

    /// <inheritdoc />
    public override object? Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
        => IsSet(value)
            ? value
            : DependencyProperty.UnsetValue;

    /// <inheritdoc />
    public override object? Convert(
        object[]? values,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        if (values is null)
        {
            return DependencyProperty.UnsetValue;
        }

        foreach (var value in values)
        {
            if (IsSet(value))
            {
                return value;
            }
        }

        return DependencyProperty.UnsetValue;
    }

    /// <inheritdoc />
    public override object? ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
        => throw new NotSupportedException("This is a OneWay converter.");

    /// <inheritdoc />
    public override object[]? ConvertBack(
        object? value,
        Type[] targetTypes,
        object? parameter,
        CultureInfo culture)
        => throw new NotSupportedException("This is a OneWay converter.");

    private bool IsSet(object? value)
    {
        if (value is null ||
            value == DependencyProperty.UnsetValue)
        {
            return false;
        }

        return !TreatEmptyStringAsNull ||
               value is not string text ||
               text.Length > 0;
    }
}