namespace Atc.Wpf.Serialization.JsonConverters;

/// <summary>
/// JSON converter that serializes a <see cref="SolidColorBrush"/> as a known brush name and back.
/// A brush whose color has no name is written as its hex value (for example <c>#FF123456</c>).
/// </summary>
public sealed class SolidColorBrushToNameJsonConverter : JsonConverter<SolidColorBrush?>
{
    /// <inheritdoc />
    public override SolidColorBrush? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        var colorName = reader.GetString();
        return string.IsNullOrEmpty(colorName)
            ? null
            : SolidColorBrushHelper.GetBrushFromString(colorName, CultureInfo.InvariantCulture);
    }

    /// <inheritdoc />
    public override void Write(
        Utf8JsonWriter writer,
        SolidColorBrush? value,
        JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);

        if (string.IsNullOrEmpty(value?.ToString(GlobalizationConstants.EnglishCultureInfo)))
        {
            writer.WriteNullValue();
        }
        else
        {
            var brushName = SolidColorBrushHelper.GetBrushKeyFromBrush(value);

            // A brush whose color has no name is written as its hex value, which Read accepts.
            writer.WriteStringValue(
                string.IsNullOrEmpty(brushName)
                    ? value.Color.ToString(GlobalizationConstants.EnglishCultureInfo)
                    : brushName);
        }
    }
}