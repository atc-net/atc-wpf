namespace Atc.Wpf.Tests.Controls.Media.W3cSvg;

public sealed class ShapeUtilTests
{
    [Theory]
    [InlineData("url(#gradient)", "#gradient")]
    [InlineData("rotate(45 10 10)", "45 10 10")]
    [InlineData("url(#gradient", "#gradient")]
    [InlineData("none", "none")]
    [InlineData("()", "")]
    public void ExtractBetween_ReturnsTheTextInsideTheBrackets(
        string value,
        string expected)
        => Assert.Equal(expected, ShapeUtil.ExtractBetween(value, '(', ')'));
}