// ReSharper disable once CheckNamespace
namespace Atc.Wpf.Tests.ValueConverters;

[Collection("Sequential")]
public sealed class DecimalToDoubleValueConverterTests
{
    private readonly IValueConverter converter = DecimalToDoubleValueConverter.Instance;

    [Theory]
    [InlineData("12.5", 12.5)]
    [InlineData("0", 0.0)]
    [InlineData("-3.25", -3.25)]
    public void Convert_Decimal_ReturnsDouble(
        string number,
        double expected)
    {
        var result = converter.Convert(decimal.Parse(number, CultureInfo.InvariantCulture), typeof(double), parameter: null, CultureInfo.InvariantCulture);

        Assert.Equal(expected, Assert.IsType<double>(result));
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("da-DK")]
    public void ConvertBack_Double_ReturnsDecimal_WithItsShortestDigits(
        string cultureName)
    {
        var culture = CultureInfo.GetCultureInfo(cultureName);

        Assert.Equal(0.2m, Assert.IsType<decimal>(converter.ConvertBack(0.2, typeof(decimal), parameter: null, culture)));
        Assert.Equal(12.5m, Assert.IsType<decimal>(converter.ConvertBack(12.5, typeof(decimal), parameter: null, culture)));
        Assert.Equal(0.0000001m, Assert.IsType<decimal>(converter.ConvertBack(1e-7, typeof(decimal), parameter: null, culture)));
    }

    [Fact]
    public void RoundTrip_KeepsTheDecimal()
    {
        foreach (var number in new[] { 0.1m, 0.2m, 0.3m, 1.05m, 123.456m, -42.75m })
        {
            var asDouble = converter.Convert(number, typeof(double), parameter: null, CultureInfo.InvariantCulture);

            Assert.Equal(number, converter.ConvertBack(asDouble, typeof(decimal), parameter: null, CultureInfo.InvariantCulture));
        }
    }

    [Theory]
    [InlineData(null)]
    [InlineData("12.5")]
    [InlineData(12.5)]
    public void Convert_NotADecimal_ReturnsUnsetValue(object? value)
        => Assert.Same(DependencyProperty.UnsetValue, converter.Convert(value, typeof(double), parameter: null, CultureInfo.InvariantCulture));

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    [InlineData(1e30)]
    public void ConvertBack_NoDecimalForIt_ReturnsUnsetValue(double value)
        => Assert.Same(DependencyProperty.UnsetValue, converter.ConvertBack(value, typeof(decimal), parameter: null, CultureInfo.InvariantCulture));

    [Fact]
    public void ConvertBack_NotADouble_ReturnsUnsetValue()
        => Assert.Same(DependencyProperty.UnsetValue, converter.ConvertBack("0.2", typeof(decimal), parameter: null, CultureInfo.InvariantCulture));
}