namespace Atc.Wpf.Serialization.JsonConverters;

/// <summary>
/// Converts a <see cref="Nullable{T}"/> of <see cref="Color"/>: <see langword="null"/> is written as <c>null</c>, and
/// <c>null</c> or an empty text is read as <see langword="null"/>.
/// </summary>
internal sealed class NullableColorJsonConverter : JsonConverter<Color?>
{
    private readonly ColorJsonFormat format;

    public NullableColorJsonConverter(ColorJsonFormat format)
        => this.format = format;

    public override Color? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        var text = reader.GetString();
        return string.IsNullOrEmpty(text)
            ? null
            : ColorJsonText.Parse(text, format);
    }

    public override void Write(
        Utf8JsonWriter writer,
        Color? value,
        JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);

        if (value is null)
        {
            writer.WriteNullValue();
        }
        else
        {
            writer.WriteStringValue(ColorJsonText.Format(value.Value, format));
        }
    }
}