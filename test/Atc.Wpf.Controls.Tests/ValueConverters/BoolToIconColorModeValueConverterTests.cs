namespace Atc.Wpf.Controls.Tests.ValueConverters;

public sealed class BoolToIconColorModeValueConverterTests
{
    private readonly IValueConverter converter = new BoolToIconColorModeValueConverter();

    [Fact]
    public void Instance_Is_Not_Null()
        => Assert.NotNull(BoolToIconColorModeValueConverter.Instance);

    [Theory]
    [InlineData(IconColorMode.Colored, true)]
    [InlineData(IconColorMode.Monochrome, false)]
    public void Convert(
        IconColorMode expected,
        bool input)
        => Assert.Equal(
            expected,
            converter.Convert(
                input,
                targetType: null,
                parameter: null,
                culture: CultureInfo.InvariantCulture));

    [Fact]
    public void Convert_Null_ReturnsMonochrome()
        => Assert.Equal(
            IconColorMode.Monochrome,
            converter.Convert(
                value: null,
                targetType: null,
                parameter: null,
                culture: CultureInfo.InvariantCulture));

    [Fact]
    public void Convert_NonBool_ReturnsMonochrome()
        => Assert.Equal(
            IconColorMode.Monochrome,
            converter.Convert(
                value: "NotABool",
                targetType: null,
                parameter: null,
                culture: CultureInfo.InvariantCulture));

    [Theory]
    [InlineData(true, IconColorMode.Colored)]
    [InlineData(false, IconColorMode.Monochrome)]
    public void ConvertBack(
        bool expected,
        IconColorMode input)
        => Assert.Equal(
            expected,
            converter.ConvertBack(
                input,
                targetType: null,
                parameter: null,
                culture: CultureInfo.InvariantCulture));

    [Fact]
    public void ConvertBack_NonColorMode_ReturnsFalse()
        => Assert.False(
            (bool)converter.ConvertBack(
                value: null,
                targetType: null,
                parameter: null,
                culture: CultureInfo.InvariantCulture));
}