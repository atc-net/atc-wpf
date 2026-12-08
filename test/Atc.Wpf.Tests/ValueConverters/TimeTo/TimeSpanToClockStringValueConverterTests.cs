// ReSharper disable once CheckNamespace
namespace Atc.Wpf.Tests.ValueConverters;

public sealed class TimeSpanToClockStringValueConverterTests
{
    private readonly IValueConverter converter = TimeSpanToClockStringValueConverter.Instance;

    [Fact]
    public void Convert_TimeSpan()
        => Assert.Equal("1:02:03", Convert(new TimeSpan(1, 2, 3)));

    [Fact]
    public void Convert_Seconds()
    {
        Assert.Equal("1:05", Convert(65.4));
        Assert.Equal("1:05", Convert(65));
        Assert.Equal("1:05", Convert(65L));
        Assert.Equal("1:05", Convert(65m));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("65")]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.MaxValue)]
    public void Convert_NotADuration_ReturnsEmpty(object? value)
        => Assert.Equal(string.Empty, Convert(value));

    [Fact]
    public void ConvertBack_IsNotSupported()
        => Assert.Throws<NotSupportedException>(() => converter.ConvertBack("1:05", typeof(TimeSpan), parameter: null, CultureInfo.InvariantCulture));

    private object Convert(object? value)
        => converter.Convert(value, typeof(string), parameter: null, CultureInfo.InvariantCulture);
}