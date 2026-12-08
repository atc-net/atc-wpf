namespace Atc.Wpf.Controls.Tests.Selectors;

public sealed class CountryFlagsTests
{
    [StaTheory]
    [InlineData("DE", RenderFlagIndicatorType.Flat16)]
    [InlineData("dk", RenderFlagIndicatorType.Flat16)]
    [InlineData(" GB ", RenderFlagIndicatorType.Shiny16)]
    public void Get_KnownCode_ReturnsAFrozenImage(
        string countryCode,
        RenderFlagIndicatorType flagType)
    {
        var flag = CountryFlags.Get(countryCode, flagType);

        Assert.NotNull(flag);
        Assert.True(flag.IsFrozen);
        Assert.Equal(16, flag.Width, precision: 0);
    }

    [StaFact]
    public void Get_TheSameFlagTwice_ReturnsTheSameImage()
        => Assert.Same(CountryFlags.Get("DE"), CountryFlags.Get("de"));

    [StaFact]
    public void Get_FlatAndShiny_AreDifferentImages()
        => Assert.NotSame(
            CountryFlags.Get("DE", RenderFlagIndicatorType.Flat16),
            CountryFlags.Get("DE", RenderFlagIndicatorType.Shiny16));

    [StaTheory]
    [InlineData("XX")]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("DEU")]
    public void Get_UnknownCode_ReturnsNull(string? countryCode)
        => Assert.Null(CountryFlags.Get(countryCode));

    [StaFact]
    public void Get_None_ReturnsNull()
        => Assert.Null(CountryFlags.Get("DE", RenderFlagIndicatorType.None));

    [StaTheory]
    [InlineData(RenderFlagIndicatorType.Flat16, "Flat")]
    [InlineData(RenderFlagIndicatorType.Shiny16, "Shiny")]
    public void CountryCodes_ContainsEveryEmbeddedFile(
        RenderFlagIndicatorType flagType,
        string folder)
    {
        var embedded = typeof(CountryFlags).Assembly
            .GetManifestResourceNames()
            .Where(x => x.StartsWith($"Atc.Wpf.Controls.Resources.Flags.{folder}.", StringComparison.Ordinal))
            .Select(x => x.Split('.')[^2])
            .Order(StringComparer.Ordinal)
            .ToList();

        var codes = CountryFlags.CountryCodes(flagType);

        Assert.NotEmpty(codes);
        Assert.Equal(embedded, codes, StringComparer.Ordinal);
        Assert.Contains("DK", codes, StringComparer.Ordinal);
    }

    [StaFact]
    public void CountryCodes_None_IsEmpty()
        => Assert.Empty(CountryFlags.CountryCodes(RenderFlagIndicatorType.None));

    [StaFact]
    public void FlagImage_ShowsTheFlagOfItsCode()
    {
        var image = new FlagImage { CountryCode = "dk" };

        Assert.Same(CountryFlags.Get("DK"), image.Source);

        image.FlagType = RenderFlagIndicatorType.Shiny16;
        Assert.Same(CountryFlags.Get("DK", RenderFlagIndicatorType.Shiny16), image.Source);

        image.CountryCode = "XX";
        Assert.Null(image.Source);
    }
}