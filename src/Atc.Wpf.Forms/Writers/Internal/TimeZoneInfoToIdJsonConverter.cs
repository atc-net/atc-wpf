namespace Atc.Wpf.Forms.Writers.Internal;

/// <summary>
/// Writes a <see cref="TimeZoneInfo"/> as its <see cref="TimeZoneInfo.Id"/> and reads it back from the system's
/// time zones; an id the system doesn't know reads as <see langword="null"/>.
/// </summary>
internal sealed class TimeZoneInfoToIdJsonConverter : System.Text.Json.Serialization.JsonConverter<TimeZoneInfo>
{
    public override TimeZoneInfo? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return null;
        }

        var id = reader.GetString();
        if (string.IsNullOrEmpty(id))
        {
            return null;
        }

        return TimeZoneInfo.TryFindSystemTimeZoneById(id, out var timeZone)
            ? timeZone
            : null;
    }

    public override void Write(
        Utf8JsonWriter writer,
        TimeZoneInfo value,
        JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);

        if (value is null)
        {
            writer.WriteNullValue();
            return;
        }

        writer.WriteStringValue(value.Id);
    }
}