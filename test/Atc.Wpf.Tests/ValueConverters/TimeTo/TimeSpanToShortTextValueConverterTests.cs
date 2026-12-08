// ReSharper disable once CheckNamespace
namespace Atc.Wpf.Tests.ValueConverters;

public sealed class TimeSpanToShortTextValueConverterTests
{
    private readonly IValueConverter converter = TimeSpanToShortTextValueConverter.Instance;

    [Fact]
    public void Convert_TimeSpan_InTheUiCulture()
    {
        var duration = new TimeSpan(2, 5, 0);

        // The binding's culture (here invariant) is not used: the unit names follow CultureManager.UiCulture.
        Assert.Equal(
            DurationFormatter.ToShortText(duration, CultureManager.UiCulture),
            converter.Convert(duration, typeof(string), parameter: null, CultureInfo.InvariantCulture));
    }

    [Fact]
    public void Convert_Seconds()
        => Assert.Equal(
            DurationFormatter.ToShortText(TimeSpan.FromMinutes(45)),
            converter.Convert(2700.0, typeof(string), parameter: null, CultureInfo.InvariantCulture));

    [Theory]
    [InlineData(null)]
    [InlineData("2700")]
    [InlineData(double.NaN)]
    public void Convert_NotADuration_ReturnsEmpty(object? value)
        => Assert.Equal(string.Empty, converter.Convert(value, typeof(string), parameter: null, CultureInfo.InvariantCulture));
}