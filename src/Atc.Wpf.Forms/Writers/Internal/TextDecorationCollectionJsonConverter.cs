namespace Atc.Wpf.Forms.Writers.Internal;

/// <summary>
/// Writes a <see cref="TextDecorationCollection"/> as the locations of its decorations, e.g.
/// <c>"Underline, Strikethrough"</c>, and reads it back with <see cref="TextDecorationCollectionConverter"/>.
/// Pens and offsets of the decorations are not kept.
/// </summary>
internal sealed class TextDecorationCollectionJsonConverter : System.Text.Json.Serialization.JsonConverter<TextDecorationCollection>
{
    public override TextDecorationCollection? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return null;
        }

        var text = reader.GetString();
        return string.IsNullOrWhiteSpace(text)
            ? null
            : TextDecorationCollectionConverter.ConvertFromString(text);
    }

    public override void Write(
        Utf8JsonWriter writer,
        TextDecorationCollection value,
        JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);

        if (value is null)
        {
            writer.WriteNullValue();
            return;
        }

        var locations = value
            .Select(x => x.Location.ToString())
            .Distinct(StringComparer.Ordinal);

        writer.WriteStringValue(string.Join(", ", locations));
    }
}