namespace Atc.Wpf.Controls.Tests.ValueConverters;

public sealed class BoolToIconToggleColorModeValueConverterTests
{
    private readonly IValueConverter converter = new BoolToIconToggleColorModeValueConverter();

    [Fact]
    public void Instance_Is_Not_Null()
        => Assert.NotNull(BoolToIconToggleColorModeValueConverter.Instance);

    [Theory]
    [InlineData(IconToggleColorMode.Colored, true)]
    [InlineData(IconToggleColorMode.Monochrome, false)]
    public void Convert(
        IconToggleColorMode expected,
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
            IconToggleColorMode.Monochrome,
            converter.Convert(
                value: null,
                targetType: null,
                parameter: null,
                culture: CultureInfo.InvariantCulture));

    [Fact]
    public void Convert_NonBool_ReturnsMonochrome()
        => Assert.Equal(
            IconToggleColorMode.Monochrome,
            converter.Convert(
                value: "NotABool",
                targetType: null,
                parameter: null,
                culture: CultureInfo.InvariantCulture));

    [Theory]
    [InlineData(true, IconToggleColorMode.Colored)]
    [InlineData(false, IconToggleColorMode.Monochrome)]
    public void ConvertBack(
        bool expected,
        IconToggleColorMode input)
        => Assert.Equal(
            expected,
            converter.ConvertBack(
                input,
                targetType: null,
                parameter: null,
                culture: CultureInfo.InvariantCulture));

    [Fact]
    public void ConvertBack_NonColorMode_ReturnsFalse()
        => Assert.Equal(
            false,
            converter.ConvertBack(
                value: null,
                targetType: null,
                parameter: null,
                culture: CultureInfo.InvariantCulture));
}