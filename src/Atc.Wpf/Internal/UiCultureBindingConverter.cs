namespace Atc.Wpf.Internal;

/// <summary>
/// Runs the converter of a <see cref="Translation.UiCultureBindingExtension"/> on its value (the first of the values; the second is
/// the language, there only to run it again), with <see cref="Translation.CultureManager.UiCulture"/> as the culture.
/// </summary>
internal sealed class UiCultureBindingConverter : IMultiValueConverter
{
    private readonly IValueConverter? converter;
    private readonly string? stringFormat;

    public UiCultureBindingConverter(
        IValueConverter? converter,
        string? stringFormat)
    {
        this.converter = converter;
        this.stringFormat = stringFormat;
    }

    public object? Convert(
        object?[] values,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(values);

        var value = values.Length > 0 ? values[0] : null;
        if (value == DependencyProperty.UnsetValue)
        {
            return value;
        }

        if (converter is not null)
        {
            value = converter.Convert(value, stringFormat is null ? targetType : typeof(object), parameter, Translation.CultureManager.UiCulture);
        }

        if (value == DependencyProperty.UnsetValue ||
            value == Binding.DoNothing ||
            value is null)
        {
            return value;
        }

        if (stringFormat is not null)
        {
            return string.Format(culture, stringFormat, value);
        }

        return targetType == typeof(string) && value is not string
            ? System.Convert.ToString(value, culture)
            : value;
    }

    public object?[] ConvertBack(
        object? value,
        Type[] targetTypes,
        object? parameter,
        CultureInfo culture)
        => throw new NotSupportedException("A UiCultureBinding is one-way.");
}