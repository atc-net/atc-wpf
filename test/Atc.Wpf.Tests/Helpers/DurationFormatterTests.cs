namespace Atc.Wpf.Tests.Helpers;

public sealed class DurationFormatterTests
{
    [Theory]
    [InlineData(0, "0:00")]
    [InlineData(0.9, "0:00")]
    [InlineData(59, "0:59")]
    [InlineData(59.99, "0:59")]
    [InlineData(65, "1:05")]
    [InlineData(725, "12:05")]
    [InlineData(3599, "59:59")]
    [InlineData(3600, "1:00:00")]
    [InlineData(3723, "1:02:03")]
    [InlineData(90000, "25:00:00")]
    [InlineData(-65, "-1:05")]
    [InlineData(-0.5, "0:00")]
    public void ToClock(
        double seconds,
        string expected)
        => Assert.Equal(expected, DurationFormatter.ToClock(TimeSpan.FromSeconds(seconds)));

    [Theory]
    [InlineData(0, "0 s")]
    [InlineData(45, "45 s")]
    [InlineData(59.4, "59 s")]
    [InlineData(59.6, "1 min")]
    [InlineData(90, "2 min")]
    [InlineData(2700, "45 min")]
    [InlineData(3580, "1 h")]
    [InlineData(7200, "2 h")]
    [InlineData(7500, "2 h 5 min")]
    [InlineData(86_370, "1 d")]
    [InlineData(273_600, "3 d 4 h")]
    [InlineData(-7500, "-2 h 5 min")]
    public void ToShortText_English(
        double seconds,
        string expected)
        => Assert.Equal(expected, DurationFormatter.ToShortText(TimeSpan.FromSeconds(seconds), CultureInfo.GetCultureInfo("en-US")));

    [Theory]
    [InlineData("da-DK", "45 sek.", "45 min", "2 t 5 min", "3 d 4 t")]
    [InlineData("de-DE", "45 Sek.", "45 Min.", "2 Std. 5 Min.", "3 T. 4 Std.")]
    public void ToShortText_InTheLanguageOfTheCulture(
        string cultureName,
        string seconds,
        string minutes,
        string hours,
        string days)
    {
        var culture = CultureInfo.GetCultureInfo(cultureName);

        Assert.Equal(seconds, DurationFormatter.ToShortText(TimeSpan.FromSeconds(45), culture));
        Assert.Equal(minutes, DurationFormatter.ToShortText(TimeSpan.FromMinutes(45), culture));
        Assert.Equal(hours, DurationFormatter.ToShortText(new TimeSpan(2, 5, 0), culture));
        Assert.Equal(days, DurationFormatter.ToShortText(new TimeSpan(3, 4, 0, 0), culture));
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("da-DK")]
    [InlineData("de-DE")]
    public void TheUnitTexts_AreTranslated_WithOnePlaceholder(
        string cultureName)
    {
        var culture = CultureInfo.GetCultureInfo(cultureName);

        foreach (var key in new[] { "DurationSeconds1", "DurationMinutes1", "DurationHours1", "DurationDays1" })
        {
            var text = Atc.Wpf.Resources.Miscellaneous.ResourceManager.GetString(key, culture);
            Assert.False(string.IsNullOrEmpty(text));
            Assert.Contains("{0}", text, StringComparison.Ordinal);
        }
    }
}