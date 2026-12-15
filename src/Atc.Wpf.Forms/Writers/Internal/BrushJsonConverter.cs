namespace Atc.Wpf.Forms.Writers.Internal;

/// <summary>
/// Carries a property declared as the abstract <see cref="Brush"/> through the writer's JSON round trip. A single
/// opaque colour is written as hex (and hex is read as a <see cref="SolidColorBrush"/>, as for a
/// <see cref="SolidColorBrush"/> property); any other brush (a gradient, a see-through or picture brush) is kept as
/// the instance itself, behind a token only this converter knows, so a property the form leaves alone keeps its brush.
/// </summary>
/// <remarks>
/// One converter serves one call of the writer; it holds the brushes it wrote until then.
/// </remarks>
internal sealed class BrushJsonConverter : JsonConverter<Brush?>
{
    private const string TokenPrefix = "atc-brush:";

    private readonly SolidColorBrushToHexJsonConverter hexConverter = new();
    private readonly List<Brush> keptBrushes = [];

    /// <inheritdoc />
    public override Brush? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        var text = reader.GetString();

        if (text is not null &&
            text.StartsWith(TokenPrefix, StringComparison.Ordinal) &&
            int.TryParse(text.AsSpan(TokenPrefix.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var index) &&
            index < keptBrushes.Count)
        {
            return keptBrushes[index];
        }

        return hexConverter.Read(ref reader, typeof(SolidColorBrush), options);
    }

    /// <inheritdoc />
    public override void Write(
        Utf8JsonWriter writer,
        Brush? value,
        JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);

        switch (value)
        {
            case null:
                writer.WriteNullValue();
                break;
            case SolidColorBrush { Opacity: 1d } solidColorBrush:
                hexConverter.Write(writer, solidColorBrush, options);
                break;
            default:
                keptBrushes.Add(value);
                writer.WriteStringValue(TokenPrefix + (keptBrushes.Count - 1).ToString(CultureInfo.InvariantCulture));
                break;
        }
    }
}