namespace Atc.Wpf.Serialization.JsonConverters;

/// <summary>
/// JSON converter that serializes a <see cref="Color"/> as a known color name and back.
/// A color without a name is written as its hex value (for example <c>#FF123456</c>).
/// </summary>
/// <remarks>
/// <para>
/// It converts both <see cref="Color"/> and <see cref="Nullable{T}"/> of <see cref="Color"/> properties, whether it is
/// added to <see cref="JsonSerializerOptions.Converters"/> or put on a property with
/// <see cref="JsonConverterAttribute"/> (System.Text.Json picks a converter by the exact type, so a converter for
/// <c>Color?</c> alone would never apply to a <c>Color</c>).
/// </para>
/// <para>
/// A <see langword="null"/> <c>Color?</c> is written as <c>null</c>, and <c>null</c> or an empty text is read as
/// <see langword="null"/>. A <c>Color</c> can't be <see langword="null"/>: reading <c>null</c>, an empty text or a text
/// that is neither a color name nor a hex value throws a <see cref="JsonException"/>.
/// </para>
/// </remarks>
public sealed class ColorToNameJsonConverter : JsonConverterFactory
{
    private static readonly ColorJsonConverter ValueConverter = new(ColorJsonFormat.Name);
    private static readonly NullableColorJsonConverter NullableConverter = new(ColorJsonFormat.Name);

    /// <inheritdoc />
    public override bool CanConvert(Type typeToConvert)
        => typeToConvert == typeof(Color) ||
           typeToConvert == typeof(Color?);

    /// <inheritdoc />
    public override JsonConverter CreateConverter(
        Type typeToConvert,
        JsonSerializerOptions options)
        => typeToConvert == typeof(Color)
            ? ValueConverter
            : NullableConverter;
}