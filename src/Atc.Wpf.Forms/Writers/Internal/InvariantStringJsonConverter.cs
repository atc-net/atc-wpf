namespace Atc.Wpf.Forms.Writers.Internal;

/// <summary>
/// Writes a value as the invariant text of its <see cref="TypeConverter"/> and reads it back, e.g. a
/// <see cref="FontFamily"/> as <c>"Arial"</c> or a <see cref="FontWeight"/> as <c>"Bold"</c>.
/// </summary>
/// <typeparam name="T">The type with a type converter to and from text.</typeparam>
internal sealed class InvariantStringJsonConverter<T> : System.Text.Json.Serialization.JsonConverter<T>
{
    private static readonly TypeConverter Converter = TypeDescriptor.GetConverter(typeof(T));

    public override T? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return default;
        }

        var text = reader.GetString();
        return string.IsNullOrEmpty(text)
            ? default
            : (T?)Converter.ConvertFromInvariantString(text);
    }

    public override void Write(
        Utf8JsonWriter writer,
        T value,
        JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);

        if (value is null)
        {
            writer.WriteNullValue();
            return;
        }

        writer.WriteStringValue(Converter.ConvertToInvariantString(value));
    }
}