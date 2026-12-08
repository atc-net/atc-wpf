namespace Atc.Wpf.Controls.Selectors.Internal;

/// <summary>
/// Converts culture names separated by <c>;</c> or <c>,</c> ("en-US;da-DK") to a list of cultures, so
/// <see cref="LanguageSelector.Cultures"/> can be written as text in XAML. An unknown name fails the conversion.
/// </summary>
internal sealed class CultureInfoListTypeConverter : TypeConverter
{
    public override bool CanConvertFrom(
        ITypeDescriptorContext? context,
        Type sourceType)
        => sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);

    public override bool CanConvertTo(
        ITypeDescriptorContext? context,
        Type? destinationType)
        => destinationType == typeof(string) || base.CanConvertTo(context, destinationType);

    public override object? ConvertFrom(
        ITypeDescriptorContext? context,
        CultureInfo? culture,
        object value)
        => value is string text
            ? Parse(text)
            : base.ConvertFrom(context, culture, value);

    public override object? ConvertTo(
        ITypeDescriptorContext? context,
        CultureInfo? culture,
        object? value,
        Type destinationType)
        => destinationType == typeof(string) && value is IEnumerable<CultureInfo> cultures
            ? string.Join(';', cultures.Select(x => x.Name))
            : base.ConvertTo(context, culture, value, destinationType);

    internal static List<CultureInfo> Parse(string text)
        => text
            .Split([';', ','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(CultureInfo.GetCultureInfo)
            .ToList();
}