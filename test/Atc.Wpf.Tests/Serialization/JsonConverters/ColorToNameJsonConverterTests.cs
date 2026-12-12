namespace Atc.Wpf.Tests.Serialization.JsonConverters;

[Collection("Sequential")]
public sealed class ColorToNameJsonConverterTests
{
    [StaTheory]
    [InlineData("Red")]
    public void Read_ShouldReturnExpectedColor(string colorName)
    {
        // Arrange
        var jsonSerializerOptions = JsonSerializerOptionsFactory.Create();
        var jsonConverter = (System.Text.Json.Serialization.JsonConverter<Color?>)new ColorToNameJsonConverter().CreateConverter(typeof(Color?), jsonSerializerOptions);
        var json = $"\"{colorName}\"";
        var utf8JsonReader = new Utf8JsonReader(Encoding.UTF8.GetBytes(json));

        utf8JsonReader.Read();

        // Act
        var result = jsonConverter.Read(ref utf8JsonReader, typeof(Color), jsonSerializerOptions);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(ColorHelper.GetColorFromName(colorName, CultureInfo.InvariantCulture), result);
    }

    [StaTheory]
    [InlineData("Red")]
    public void Write_ShouldWriteColorNameToUtf8JsonWriter(string colorName)
    {
        // Arrange
        var jsonSerializerOptions = JsonSerializerOptionsFactory.Create();
        var jsonConverter = (System.Text.Json.Serialization.JsonConverter<Color?>)new ColorToNameJsonConverter().CreateConverter(typeof(Color?), jsonSerializerOptions);
        var memoryStream = new MemoryStream();
        using var utf8JsonWriter = new Utf8JsonWriter(memoryStream);
        var color = ColorHelper.GetColorFromName(colorName, CultureInfo.InvariantCulture) ?? Colors.Transparent;

        // Act
        jsonConverter.Write(utf8JsonWriter, color, jsonSerializerOptions);

        // Assert
        utf8JsonWriter.Flush();
        var result = Encoding.UTF8.GetString(memoryStream.ToArray());

        Assert.NotNull(result);
        Assert.Equal($"\"{ColorHelper.GetColorNameFromColor(color)}\"", result);
    }

    [StaFact]
    public void Write_UnnamedColor_WritesHexThatReadsBack()
    {
        // Arrange
        var jsonSerializerOptions = JsonSerializerOptionsFactory.Create();
        var jsonConverter = (System.Text.Json.Serialization.JsonConverter<Color?>)new ColorToNameJsonConverter().CreateConverter(typeof(Color?), jsonSerializerOptions);
        var memoryStream = new MemoryStream();
        using var utf8JsonWriter = new Utf8JsonWriter(memoryStream);
        var color = Color.FromArgb(0xFF, 0x12, 0x34, 0x56);

        // Act
        jsonConverter.Write(utf8JsonWriter, color, jsonSerializerOptions);
        utf8JsonWriter.Flush();
        var json = Encoding.UTF8.GetString(memoryStream.ToArray());

        var utf8JsonReader = new Utf8JsonReader(Encoding.UTF8.GetBytes(json));
        utf8JsonReader.Read();
        var result = jsonConverter.Read(ref utf8JsonReader, typeof(Color?), jsonSerializerOptions);

        // Assert
        Assert.Equal("\"#FF123456\"", json);
        Assert.Equal(color, result);
    }

    [StaFact]
    public void Write_Null_WritesNull()
    {
        // Arrange
        var jsonSerializerOptions = JsonSerializerOptionsFactory.Create();
        var jsonConverter = (System.Text.Json.Serialization.JsonConverter<Color?>)new ColorToNameJsonConverter().CreateConverter(typeof(Color?), jsonSerializerOptions);
        var memoryStream = new MemoryStream();
        using var utf8JsonWriter = new Utf8JsonWriter(memoryStream);

        // Act
        jsonConverter.Write(utf8JsonWriter, value: null, jsonSerializerOptions);
        utf8JsonWriter.Flush();

        // Assert
        Assert.Equal("null", Encoding.UTF8.GetString(memoryStream.ToArray()));
    }
}