namespace Atc.Wpf.Forms.Tests.Writers;

/// <summary>
/// The values the Label controls give to the form (GetKeyValues) must survive the writer's JSON round trip into a
/// model property of the matching type.
/// </summary>
public sealed class LabelControlsFormToModelWriterValueTypeTests
{
    [Fact]
    public void Update_WritesADecimal()
        => Assert.Equal(12.5m, Write(nameof(Settings.Price), 12.5m).Price);

    [Fact]
    public void Update_WritesAPoint()
        => Assert.Equal(new Point(3, 4), Write(nameof(Settings.Position), new Point(3, 4)).Position);

    [Fact]
    public void Update_WritesAPoint2D()
        => Assert.Equal(new Point2D(1.5, 2.5), Write(nameof(Settings.Location), new Point2D(1.5, 2.5)).Location);

    [Fact]
    public void Update_WritesAColor()
        => Assert.Equal(Color.FromArgb(0xFF, 0x12, 0x34, 0x56), Write(nameof(Settings.Color), Color.FromArgb(0xFF, 0x12, 0x34, 0x56)).Color);

    [StaFact]
    public void Update_WritesABrush()
    {
        var brush = new SolidColorBrush(Color.FromArgb(0xFF, 0x12, 0x34, 0x56));

        var actual = Write(nameof(Settings.Brush), brush).Brush;

        Assert.NotNull(actual);
        Assert.Equal(brush.Color, actual.Color);
    }

    /// <summary>
    /// A LabelColorPicker gives a brush for any brush type, so a property declared as the abstract Brush takes it too.
    /// </summary>
    [StaFact]
    public void Update_WritesABrushToAPropertyOfTheAbstractBrushType()
    {
        var brush = new SolidColorBrush(Color.FromArgb(0xFF, 0x12, 0x34, 0x56));

        var actual = Write(nameof(Settings.Fill), brush).Fill;

        var solid = Assert.IsType<SolidColorBrush>(actual);
        Assert.Equal(brush.Color, solid.Color);
    }

    /// <summary>
    /// The writer round-trips the whole model, so a Brush property the form leaves alone keeps a brush that is not a
    /// single colour.
    /// </summary>
    [StaFact]
    public void Update_KeepsAGradientInABrushPropertyTheFormLeavesAlone()
    {
        var gradient = new LinearGradientBrush(Colors.Red, Colors.Blue, 90);
        var model = new Settings { Fill = gradient };

        var actual = LabelControlsFormToModelWriter.Update(
            model,
            new Dictionary<string, object>(StringComparer.Ordinal) { [nameof(Settings.Price)] = 1m }).Fill;

        var kept = Assert.IsType<LinearGradientBrush>(actual);
        Assert.Equal([Colors.Red, Colors.Blue], kept.GradientStops.Select(x => x.Color));
        Assert.Equal(gradient.EndPoint, kept.EndPoint);
    }

    [Fact]
    public void Update_WritesAUri()
        => Assert.Equal(new Uri("https://example.com:8443"), Write(nameof(Settings.Endpoint), new Uri("https://example.com:8443")).Endpoint);

    [Fact]
    public void Update_WritesATimeZone()
        => Assert.Equal(TimeZoneInfo.Utc.Id, Write(nameof(Settings.Zone), TimeZoneInfo.Utc).Zone?.Id);

    [Fact]
    public void Update_WritesATimeZoneId()
        => Assert.Equal(TimeZoneInfo.Utc.Id, Write(nameof(Settings.ZoneId), TimeZoneInfo.Utc.Id).ZoneId);

    [Fact]
    public void Update_WritesAFontFamily()
        => Assert.Equal("Arial", Write(nameof(Settings.Family), new FontFamily("Arial")).Family?.Source);

    [Fact]
    public void Update_WritesAFontFamilyName()
        => Assert.Equal("Arial", Write(nameof(Settings.FamilyName), "Arial").FamilyName);

    [Fact]
    public void Update_WritesAFontSize()
        => Assert.Equal(14d, Write(nameof(Settings.FontSize), 14d).FontSize);

    [StaFact]
    public void Update_WritesAFontDescription()
    {
        var font = new FontDescription(
            new FontFamily("Arial"),
            14,
            FontWeights.Bold,
            FontStyles.Italic,
            FontStretches.Condensed,
            new SolidColorBrush(Colors.Red),
            new SolidColorBrush(Colors.Yellow),
            TextDecorations.Underline);

        var actual = Write(nameof(Settings.Font), font).Font;

        Assert.NotNull(actual);
        Assert.Equal("Arial", actual.Family.Source);
        Assert.Equal(14d, actual.Size);
        Assert.Equal(FontWeights.Bold, actual.Weight);
        Assert.Equal(FontStyles.Italic, actual.Style);
        Assert.Equal(FontStretches.Condensed, actual.Stretch);
        Assert.Equal(Colors.Red, actual.Foreground?.Color);
        Assert.Equal(Colors.Yellow, actual.Background?.Color);
        Assert.NotNull(actual.TextDecorations);
        Assert.Contains(actual.TextDecorations, d => d.Location == TextDecorationLocation.Underline);
    }

    private static Settings Write(
        string key,
        object value)
        => LabelControlsFormToModelWriter.Update(
            new Settings(),
            new Dictionary<string, object>(StringComparer.Ordinal) { [key] = value });

    [SuppressMessage("Minor Code Smell", "S3459:Unassigned members should be removed", Justification = "Written by the JSON round trip.")]
    private sealed class Settings
    {
        public decimal Price { get; set; }

        public Point Position { get; set; }

        public Point2D Location { get; set; }

        public Color Color { get; set; }

        public SolidColorBrush? Brush { get; set; }

        public Brush? Fill { get; set; }

        public Uri? Endpoint { get; set; }

        public TimeZoneInfo? Zone { get; set; }

        public string? ZoneId { get; set; }

        public FontFamily? Family { get; set; }

        public string? FamilyName { get; set; }

        public double FontSize { get; set; }

        public FontDescription? Font { get; set; }
    }
}