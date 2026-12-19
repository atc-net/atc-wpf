namespace Atc.Wpf.Tests.Helpers;

/// <summary>
/// Every culture Windows has no LCID for reports 4096 (LOCALE_CUSTOM_UNSPECIFIED), so the color names are cached by
/// culture name: two such cultures whose resources give other names each get their own names.
/// </summary>
/// <remarks>
/// Without admin rights no custom culture can be registered, so the tests look for cultures .NET makes without an LCID
/// of their own: a region the language is not registered for (en-DK resolves to the neutral English names), or a
/// variant or extension of a culture with translations (de-DE-1996 resolves to de-DE's German names). The expected
/// names come from the resources themselves, through the culture's own fallback.
/// </remarks>
public sealed class ColorHelperCustomCultureTests
{
    private const int LocaleCustomUnspecified = 4096;

    private static readonly string[] CandidateCultureNames =
    [
        "da-DK-1996",
        "de-DE-1996",
        "de-DE-1901",
        "da-DK-u-nu-latn",
        "de-DE-u-nu-latn",
        "da-DK-u-ca-gregory",
        "de-DE-u-ca-gregory",
        "da-DK-x-atc",
        "de-DE-x-atc",
        "da-GL",
        "de-IT",
        "en-DK",
        "en-DE",
        "en-150",
        "en-001",
    ];

    [Fact]
    public void GetColorNameFromColor_TwoCulturesWithoutAnLcid_GetTheirOwnNames()
    {
        var (first, second) = TwoCustomCulturesWithOtherNames();

        var firstName = ColorHelper.GetColorNameFromColor(Colors.Red, first);
        var secondName = ColorHelper.GetColorNameFromColor(Colors.Red, second);

        Assert.Equal(ExpectedRedName(first), firstName);
        Assert.Equal(ExpectedRedName(second), secondName);
        Assert.Equal(Colors.Red, ColorHelper.GetColorFromString(secondName!, second));
        Assert.Contains(secondName!, ColorHelper.GetAllColorNames(second), StringComparer.Ordinal);
    }

    [Fact]
    public void GetBrushNameFromBrush_TwoCulturesWithoutAnLcid_GetTheirOwnNames()
    {
        var (first, second) = TwoCustomCulturesWithOtherNames();

        var firstName = SolidColorBrushHelper.GetBrushNameFromBrush(Brushes.Red, first);
        var secondName = SolidColorBrushHelper.GetBrushNameFromBrush(Brushes.Red, second);

        Assert.Equal(ExpectedRedName(first), firstName);
        Assert.Equal(ExpectedRedName(second), secondName);
        Assert.Equal(Colors.Red, SolidColorBrushHelper.GetBrushFromString(secondName!, second)?.Color);
    }

    [Fact]
    public void GetColorItems_TwoCulturesWithoutAnLcid_GetTheirOwnNames()
    {
        var (first, second) = TwoCustomCulturesWithOtherNames();
        var original = CultureInfo.CurrentUICulture;

        try
        {
            CultureInfo.CurrentUICulture = first;
            var firstName = RedItemName(ColorItemHelper.GetColorItems());
            CultureInfo.CurrentUICulture = second;
            var secondName = RedItemName(ColorItemHelper.GetBasicColorItems());
            var secondAllName = RedItemName(ColorItemHelper.GetColorItems());
            CultureInfo.CurrentUICulture = first;
            var firstBasicName = RedItemName(ColorItemHelper.GetBasicColorItems());

            Assert.Equal(ExpectedRedName(first), firstName);
            Assert.Equal(ExpectedRedName(first), firstBasicName);
            Assert.Equal(ExpectedRedName(second), secondName);
            Assert.Equal(ExpectedRedName(second), secondAllName);
        }
        finally
        {
            CultureInfo.CurrentUICulture = original;
        }
    }

    private static string RedItemName(Atc.Wpf.Data.Models.ColorItem[] items)
        => items.Single(x => string.Equals(x.Key, "Red", StringComparison.Ordinal)).DisplayName;

    private static string? ExpectedRedName(CultureInfo culture)
        => Atc.Wpf.Resources.ColorNames.ResourceManager.GetString("Red", culture);

    /// <summary>
    /// Finds two cultures that report LCID 4096 and whose resources give Red other names.
    /// </summary>
    private static (CultureInfo First, CultureInfo Second) TwoCustomCulturesWithOtherNames()
    {
        var found = new List<CultureInfo>();

        foreach (var name in CandidateCultureNames)
        {
            CultureInfo culture;

            try
            {
                culture = new CultureInfo(name);
            }
            catch (CultureNotFoundException)
            {
                continue;
            }

            if (culture.LCID == LocaleCustomUnspecified &&
                !found.Exists(x => string.Equals(ExpectedRedName(x), ExpectedRedName(culture), StringComparison.Ordinal)))
            {
                found.Add(culture);
            }
        }

        if (found.Count < 2)
        {
            Assert.Skip("No two cultures reporting LCID 4096 (LOCALE_CUSTOM_UNSPECIFIED) with other color names are available on this machine.");
        }

        TestContext.Current.TestOutputHelper?.WriteLine(
            $"Cultures with LCID 4096: {found[0].Name} (Red: {ExpectedRedName(found[0])}), {found[1].Name} (Red: {ExpectedRedName(found[1])})");

        return (found[0], found[1]);
    }
}