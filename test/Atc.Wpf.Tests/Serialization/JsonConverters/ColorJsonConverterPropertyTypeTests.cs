namespace Atc.Wpf.Tests.Serialization.JsonConverters;

/// <summary>
/// System.Text.Json picks a converter by the exact type, so a converter for <c>Color?</c> alone never applies to a
/// <c>Color</c> property. The colour converters apply to both, registered in the options or put on the property.
/// </summary>
public sealed class ColorJsonConverterPropertyTypeTests
{
    private static readonly Color UnnamedColor = Color.FromArgb(0xFF, 0x12, 0x34, 0x56);

    [Fact]
    public void NameConverter_InTheOptions_WritesAColorPropertyAsItsName()
    {
        var options = Options(new ColorToNameJsonConverter());

        var json = JsonSerializer.Serialize(new ColorModel { Color = Colors.Red, NullableColor = Colors.Blue }, options);

        Assert.Equal("""{"color":"Red","nullableColor":"Blue"}""", json);
    }

    [Fact]
    public void NameConverter_InTheOptions_WritesAnUnnamedColorPropertyAsHex()
    {
        var options = Options(new ColorToNameJsonConverter());

        var json = JsonSerializer.Serialize(new ColorModel { Color = UnnamedColor }, options);

        Assert.Equal("""{"color":"#FF123456","nullableColor":null}""", json);
    }

    [Fact]
    public void NameConverter_InTheOptions_ReadsAColorPropertyFromANameOrHex()
    {
        var options = Options(new ColorToNameJsonConverter());

        var fromName = JsonSerializer.Deserialize<ColorModel>("""{"color":"Red","nullableColor":"Blue"}""", options);
        var fromHex = JsonSerializer.Deserialize<ColorModel>("""{"color":"#FF123456","nullableColor":null}""", options);

        Assert.NotNull(fromName);
        Assert.Equal(Colors.Red, fromName.Color);
        Assert.Equal(Colors.Blue, fromName.NullableColor);
        Assert.NotNull(fromHex);
        Assert.Equal(UnnamedColor, fromHex.Color);
        Assert.Null(fromHex.NullableColor);
    }

    [Fact]
    public void NameConverter_OnTheProperties_WritesAndReadsAColorProperty()
    {
        var options = Options();
        var model = new AttributedNameModel { Color = Colors.Red, Unnamed = UnnamedColor };

        var json = JsonSerializer.Serialize(model, options);
        var actual = JsonSerializer.Deserialize<AttributedNameModel>(json, options);

        Assert.Equal("""{"color":"Red","unnamed":"#FF123456","nullableColor":null}""", json);
        Assert.NotNull(actual);
        Assert.Equal(Colors.Red, actual.Color);
        Assert.Equal(UnnamedColor, actual.Unnamed);
        Assert.Null(actual.NullableColor);
    }

    [Fact]
    public void NameConverter_OnANullableProperty_KeepsNull()
    {
        var options = Options();

        var json = JsonSerializer.Serialize(new AttributedNameModel(), options);
        var actual = JsonSerializer.Deserialize<AttributedNameModel>("""{"nullableColor":null}""", options);

        Assert.Contains("\"nullableColor\":null", json, StringComparison.Ordinal);
        Assert.NotNull(actual);
        Assert.Null(actual.NullableColor);
    }

    [Fact]
    public void NameConverter_ANullForAColorProperty_IsAJsonError()
    {
        var options = Options(new ColorToNameJsonConverter());

        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<ColorModel>("""{"color":null}""", options));
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<ColorModel>("""{"color":"NoSuchColor"}""", options));
    }

    [Fact]
    public void HexConverter_InTheOptions_WritesAndReadsAColorPropertyAsHex()
    {
        var options = Options(new ColorToHexJsonConverter());

        var json = JsonSerializer.Serialize(new ColorModel { Color = Colors.Red }, options);
        var actual = JsonSerializer.Deserialize<ColorModel>(json, options);

        Assert.Equal("""{"color":"#FFFF0000","nullableColor":null}""", json);
        Assert.NotNull(actual);
        Assert.Equal(Colors.Red, actual.Color);
        Assert.Null(actual.NullableColor);
    }

    [Fact]
    public void HexConverter_OnTheProperties_WritesAndReadsAColorProperty()
    {
        var options = Options();

        var json = JsonSerializer.Serialize(new AttributedHexModel { Color = Colors.Red, NullableColor = UnnamedColor }, options);
        var actual = JsonSerializer.Deserialize<AttributedHexModel>(json, options);

        Assert.Equal("""{"color":"#FFFF0000","nullableColor":"#FF123456"}""", json);
        Assert.NotNull(actual);
        Assert.Equal(Colors.Red, actual.Color);
        Assert.Equal(UnnamedColor, actual.NullableColor);
    }

    /// <summary>
    /// SolidColorBrush is a reference type: SolidColorBrush and SolidColorBrush? are one type to System.Text.Json.
    /// </summary>
    [Fact]
    public void BrushConverters_ApplyToANonNullableBrushProperty()
    {
        var nameOptions = Options(new SolidColorBrushToNameJsonConverter());
        var hexOptions = Options(new SolidColorBrushToHexJsonConverter());
        var model = new BrushModel { Brush = new SolidColorBrush(Colors.Red) };

        var nameJson = JsonSerializer.Serialize(model, nameOptions);
        var hexJson = JsonSerializer.Serialize(model, hexOptions);
        var attributedJson = JsonSerializer.Serialize(new AttributedBrushModel { Brush = new SolidColorBrush(UnnamedColor) }, Options());
        var attributed = JsonSerializer.Deserialize<AttributedBrushModel>(attributedJson, Options());

        Assert.Equal("""{"brush":"Red"}""", nameJson);
        Assert.Equal("""{"brush":"#FFFF0000"}""", hexJson);
        Assert.Equal(Colors.Red, JsonSerializer.Deserialize<BrushModel>(nameJson, nameOptions)?.Brush.Color);
        Assert.Equal(Colors.Red, JsonSerializer.Deserialize<BrushModel>(hexJson, hexOptions)?.Brush.Color);
        Assert.Equal("""{"brush":"#FF123456"}""", attributedJson);
        Assert.Equal(UnnamedColor, attributed?.Brush.Color);
    }

    private static JsonSerializerOptions Options(
        params System.Text.Json.Serialization.JsonConverter[] converters)
    {
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        };

        foreach (var converter in converters)
        {
            options.Converters.Add(converter);
        }

        return options;
    }

    private sealed class ColorModel
    {
        public Color Color { get; set; }

        public Color? NullableColor { get; set; }
    }

    private sealed class AttributedNameModel
    {
        [System.Text.Json.Serialization.JsonConverter(typeof(ColorToNameJsonConverter))]
        public Color Color { get; set; }

        [System.Text.Json.Serialization.JsonConverter(typeof(ColorToNameJsonConverter))]
        public Color Unnamed { get; set; }

        [System.Text.Json.Serialization.JsonConverter(typeof(ColorToNameJsonConverter))]
        public Color? NullableColor { get; set; }
    }

    private sealed class AttributedHexModel
    {
        [System.Text.Json.Serialization.JsonConverter(typeof(ColorToHexJsonConverter))]
        public Color Color { get; set; }

        [System.Text.Json.Serialization.JsonConverter(typeof(ColorToHexJsonConverter))]
        public Color? NullableColor { get; set; }
    }

    private sealed class BrushModel
    {
        public SolidColorBrush Brush { get; set; } = new(Colors.Black);
    }

    private sealed class AttributedBrushModel
    {
        [System.Text.Json.Serialization.JsonConverter(typeof(SolidColorBrushToNameJsonConverter))]
        public SolidColorBrush Brush { get; set; } = new(Colors.Black);
    }
}