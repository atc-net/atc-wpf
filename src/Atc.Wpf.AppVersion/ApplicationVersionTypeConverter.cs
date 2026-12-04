namespace Atc.Wpf.AppVersion;

/// <summary>
/// Converts text such as <c>1.4.0</c> or <c>v1.4.0-beta.2</c> to an <see cref="ApplicationVersion"/> and back,
/// so a version binds from configuration and XAML.
/// </summary>
public sealed class ApplicationVersionTypeConverter : TypeConverter
{
    /// <inheritdoc />
    public override bool CanConvertFrom(
        ITypeDescriptorContext? context,
        Type sourceType)
        => sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);

    /// <inheritdoc />
    public override bool CanConvertTo(
        ITypeDescriptorContext? context,
        Type? destinationType)
        => destinationType == typeof(string) || base.CanConvertTo(context, destinationType);

    /// <inheritdoc />
    public override object? ConvertFrom(
        ITypeDescriptorContext? context,
        CultureInfo? culture,
        object value)
        => value is string text
            ? ApplicationVersion.Parse(text)
            : base.ConvertFrom(context, culture, value);

    /// <inheritdoc />
    public override object? ConvertTo(
        ITypeDescriptorContext? context,
        CultureInfo? culture,
        object? value,
        Type destinationType)
        => destinationType == typeof(string) && value is ApplicationVersion version
            ? version.ToString()
            : base.ConvertTo(context, culture, value, destinationType);
}