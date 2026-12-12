namespace Atc.Wpf.Serialization.JsonConverters;

/// <summary>
/// Converts a <see cref="Color"/>, which can't be <see langword="null"/>: a JSON <c>null</c>, an empty text or a text
/// that is not a color is a <see cref="JsonException"/>.
/// </summary>
internal sealed class ColorJsonConverter : JsonConverter<Color>
{
    private readonly ColorJsonFormat format;

    public ColorJsonConverter(ColorJsonFormat format)
        => this.format = format;

    public override Color Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            throw new JsonException($"A {nameof(Color)} is written as a text, not as {reader.TokenType}; use {nameof(Color)}? for a color that can be null.");
        }

        var text = reader.GetString();
        if (string.IsNullOrEmpty(text))
        {
            throw new JsonException($"An empty text is not a {nameof(Color)}.");
        }

        Color? color;

        try
        {
            color = ColorJsonText.Parse(text, format);
        }
        catch (ArgumentException ex)
        {
            throw new JsonException($"'{text}' is not a {nameof(Color)}.", ex);
        }

        return color ?? throw new JsonException($"'{text}' is not a {nameof(Color)}.");
    }

    public override void Write(
        Utf8JsonWriter writer,
        Color value,
        JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);

        writer.WriteStringValue(ColorJsonText.Format(value, format));
    }
}