namespace Atc.Wpf.Tests.Helpers;

/// <summary>
/// The localized brush names are looked up by color, so a brush equal to a known one is found, and a localized name
/// gives the known brush instead of a copy kept for each culture.
/// </summary>
public sealed class SolidColorBrushHelperCacheTests
{
    private static readonly CultureInfo Danish = new("da-DK");

    [Fact]
    public void GetBrushNameFromBrush_ABrushEqualToAKnownOne_IsFound()
    {
        var fromBytes = new SolidColorBrush(Color.FromRgb(0xFF, 0x00, 0x00));
        var fromScRgb = new SolidColorBrush(Color.FromScRgb(1f, 1f, 0f, 0f));

        Assert.Equal("Rød", SolidColorBrushHelper.GetBrushNameFromBrush(fromBytes, Danish));
        Assert.Equal("Rød", SolidColorBrushHelper.GetBrushNameFromBrush(fromScRgb, Danish));
        Assert.Equal("Red", SolidColorBrushHelper.GetBrushKeyFromBrush(fromScRgb));
    }

    [Fact]
    public void GetBrushFromName_ALocalizedName_GivesTheKnownBrush()
    {
        var known = SolidColorBrushHelper.GetBrushFromName("Red", GlobalizationConstants.EnglishCultureInfo);

        var danish = SolidColorBrushHelper.GetBrushFromName("Rød", Danish);
        var german = SolidColorBrushHelper.GetBrushFromName("Rot", new CultureInfo("de-DE"));

        Assert.NotNull(known);
        Assert.True(known.IsFrozen);
        Assert.Same(known, danish);
        Assert.Same(known, german);
    }
}