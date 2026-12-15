namespace Atc.Wpf.Tests.Translation;

/// <summary>
/// Before anything sets a format culture, <see cref="CultureManager.FormatCulture"/> is the language of the thread that
/// asks; the first language the app sets is then a new format. Nothing may have set one first, so each check runs in
/// a process of its own.
/// </summary>
public sealed class CultureManagerFirstFormatTests
{
    private static readonly CultureInfo EnUs = CultureInfo.GetCultureInfo("en-US");
    private static readonly CultureInfo DaDk = CultureInfo.GetCultureInfo("da-DK");

    [Fact]
    public Task The_first_language_the_app_sets_is_a_new_format()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_the_first_language_the_app_sets_is_a_new_format));

    [Fact]
    public Task Under_Fixed_with_no_format_set_a_new_language_is_a_new_format()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_under_Fixed_with_no_format_set_a_new_language_is_a_new_format));

    [Fact]
    public void Inside_the_first_language_the_app_sets_is_a_new_format()
    {
        ProcessOfItsOwn.SkipUnlessInside();
        CultureInfo.CurrentUICulture = EnUs;
        var before = CultureManager.FormatCulture.Name;
        var told = new List<string>();
        CultureManager.FormatCultureChanged += (_, _) => told.Add(CultureManager.FormatCulture.Name);

        CultureManager.UiCulture = DaDk;

        Assert.Equal("en-US", before);
        Assert.Equal(["da-DK"], told);
    }

    /// <summary>
    /// The format follows the language until one is set, under Fixed too: a new language is told as a new format.
    /// </summary>
    [Fact]
    public void Inside_under_Fixed_with_no_format_set_a_new_language_is_a_new_format()
    {
        ProcessOfItsOwn.SkipUnlessInside();
        CultureInfo.CurrentUICulture = EnUs;
        CultureManager.FormatCulturePolicy = FormatCulturePolicy.Fixed;
        var told = new List<string>();
        CultureManager.FormatCultureChanged += (_, _) => told.Add(CultureManager.FormatCulture.Name);

        CultureManager.UiCulture = DaDk;
        CultureManager.UiCulture = DaDk;

        Assert.Equal(["da-DK"], told);
    }
}