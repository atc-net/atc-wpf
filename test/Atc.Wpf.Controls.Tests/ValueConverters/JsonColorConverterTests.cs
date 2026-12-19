namespace Atc.Wpf.Controls.Tests.ValueConverters;

/// <summary>
/// The JSON colour converters take the theme mode with each binding (the second value of a multi-binding, or the
/// converter parameter), so views in other modes share one stateless <c>Instance</c>.
/// </summary>
public sealed class JsonColorConverterTests
{
    [Theory]
    [InlineData(ThemeMode.Light)]
    [InlineData(ThemeMode.Dark)]
    public void GetBrush_GivesEachModesOwnFrozenBrushes(ThemeMode themeMode)
    {
        var other = themeMode == ThemeMode.Light ? ThemeMode.Dark : ThemeMode.Light;

        foreach (var nodeType in Enum.GetValues<Atc.Wpf.Viewers.JsonTree.JsonNodeType>())
        {
            var brush = Atc.Wpf.Documents.ColorSchemas.JsonColorSchema.GetBrush(themeMode, nodeType);

            Assert.True(brush.IsFrozen, $"{nodeType} is not frozen");
            Assert.Same(brush, Atc.Wpf.Documents.ColorSchemas.JsonColorSchema.GetBrush(themeMode, nodeType));

            if (nodeType != Atc.Wpf.Viewers.JsonTree.JsonNodeType.Date)
            {
                // Dates have the same colour in both modes.
                Assert.NotEqual(brush.Color, Atc.Wpf.Documents.ColorSchemas.JsonColorSchema.GetBrush(other, nodeType).Color);
            }
        }

        Assert.Equal(Atc.Wpf.Documents.ColorSchemas.JsonColorSchema.GetBrush(themeMode, Atc.Wpf.Viewers.JsonTree.JsonNodeType.Object), Atc.Wpf.Documents.ColorSchemas.JsonColorSchema.GetBrush(themeMode, Atc.Wpf.Viewers.JsonTree.JsonNodeType.Array));
    }

    [Fact]
    public void ValueConverter_InTwoModesAtOnce_GivesEachModesBrush()
    {
        var node = Assert.IsType<Atc.Wpf.Viewers.JsonTree.JsonValueNode>(Atc.Wpf.Viewers.JsonTree.JsonNode.Parse("\"text\""));

        var light = JsonValueTypeToColorConverter.Instance.Convert(
            [node, ThemeMode.Light],
            typeof(Brush),
            parameter: null,
            CultureInfo.InvariantCulture);
        var dark = JsonValueTypeToColorConverter.Instance.Convert(
            [node, ThemeMode.Dark],
            typeof(Brush),
            parameter: null,
            CultureInfo.InvariantCulture);

        Assert.Same(Atc.Wpf.Documents.ColorSchemas.JsonColorSchema.GetBrush(ThemeMode.Light, Atc.Wpf.Viewers.JsonTree.JsonNodeType.String), light);
        Assert.Same(Atc.Wpf.Documents.ColorSchemas.JsonColorSchema.GetBrush(ThemeMode.Dark, Atc.Wpf.Viewers.JsonTree.JsonNodeType.String), dark);
        Assert.Same(
            Atc.Wpf.Documents.ColorSchemas.JsonColorSchema.GetBrush(ThemeMode.Dark, Atc.Wpf.Viewers.JsonTree.JsonNodeType.String),
            JsonValueTypeToColorConverter.Instance.Convert(node, typeof(Brush), "Dark", CultureInfo.InvariantCulture));
    }

    [Fact]
    public void PropertyConverter_InTwoModesAtOnce_GivesEachModesBrush()
    {
        var node = Property("""{"enabled":true}""");

        var light = JsonPropertyTypeToColorConverter.Instance.Convert(
            [node, ThemeMode.Light],
            typeof(Brush),
            parameter: null,
            CultureInfo.InvariantCulture);
        var dark = JsonPropertyTypeToColorConverter.Instance.Convert(
            [node, "Dark"],
            typeof(Brush),
            parameter: null,
            CultureInfo.InvariantCulture);

        Assert.Same(Atc.Wpf.Documents.ColorSchemas.JsonColorSchema.GetBrush(ThemeMode.Light, Atc.Wpf.Viewers.JsonTree.JsonNodeType.Boolean), light);
        Assert.Same(Atc.Wpf.Documents.ColorSchemas.JsonColorSchema.GetBrush(ThemeMode.Dark, Atc.Wpf.Viewers.JsonTree.JsonNodeType.Boolean), dark);
        Assert.Same(
            Atc.Wpf.Documents.ColorSchemas.JsonColorSchema.GetBrush(ThemeMode.Light, Atc.Wpf.Viewers.JsonTree.JsonNodeType.Boolean),
            JsonPropertyTypeToColorConverter.Instance.Convert(node, typeof(Brush), ThemeMode.Light, CultureInfo.InvariantCulture));
    }

    [Fact]
    public void MultiValueConverters_WithoutAColouredNode_LeaveTheTargetUnset()
    {
        Assert.Same(
            DependencyProperty.UnsetValue,
            JsonValueTypeToColorConverter.Instance.Convert([], typeof(Brush), parameter: null, CultureInfo.InvariantCulture));
        Assert.Same(
            DependencyProperty.UnsetValue,
            JsonValueTypeToColorConverter.Instance.Convert(values: null, typeof(Brush), parameter: null, CultureInfo.InvariantCulture));
        Assert.Same(
            DependencyProperty.UnsetValue,
            JsonPropertyTypeToColorConverter.Instance.Convert(
                [Property("""{"items":[1]}"""), ThemeMode.Dark],
                typeof(Brush),
                parameter: null,
                CultureInfo.InvariantCulture));
    }

    [Theory]
    [InlineData(ThemeMode.Light, Atc.Wpf.Viewers.JsonTree.JsonNodeType.Property)]
    [InlineData(ThemeMode.Dark, Atc.Wpf.Viewers.JsonTree.JsonNodeType.Property)]
    [InlineData(ThemeMode.Dark, Atc.Wpf.Viewers.JsonTree.JsonNodeType.Uri)]
    [InlineData("Dark", "Null")]
    public void ThemeModeToJsonColor_GivesTheBrushOfTheNodeTypeInTheParameter(
        object themeMode,
        object nodeType)
    {
        var expected = Atc.Wpf.Documents.ColorSchemas.JsonColorSchema.GetBrush(
            themeMode as ThemeMode? ?? Enum.Parse<ThemeMode>((string)themeMode),
            nodeType as Atc.Wpf.Viewers.JsonTree.JsonNodeType? ?? Enum.Parse<Atc.Wpf.Viewers.JsonTree.JsonNodeType>((string)nodeType));

        Assert.Same(
            expected,
            ThemeModeToJsonColorConverter.Instance.Convert(themeMode, typeof(Brush), nodeType, CultureInfo.InvariantCulture));
    }

    [Fact]
    public void ThemeModeToJsonColor_WithoutAModeOrANodeType_LeavesTheTargetUnset()
    {
        Assert.Same(
            DependencyProperty.UnsetValue,
            ThemeModeToJsonColorConverter.Instance.Convert(value: null, typeof(Brush), Atc.Wpf.Viewers.JsonTree.JsonNodeType.String, CultureInfo.InvariantCulture));
        Assert.Same(
            DependencyProperty.UnsetValue,
            ThemeModeToJsonColorConverter.Instance.Convert(ThemeMode.Dark, typeof(Brush), parameter: null, CultureInfo.InvariantCulture));
        Assert.Same(
            DependencyProperty.UnsetValue,
            ThemeModeToJsonColorConverter.Instance.Convert("Sepia", typeof(Brush), Atc.Wpf.Viewers.JsonTree.JsonNodeType.String, CultureInfo.InvariantCulture));
    }

    private static Atc.Wpf.Viewers.JsonTree.JsonPropertyNode Property(
        string json)
        => Assert.IsType<Atc.Wpf.Viewers.JsonTree.JsonPropertyNode>(Atc.Wpf.Viewers.JsonTree.JsonNode.Parse(json).Children().Single());
}