namespace Atc.Wpf.Controls.Tests.Selectors;

/// <summary>
/// The country and language selectors take each item's flag from <see cref="CountryFlags"/>, and none at all when
/// flags are switched off.
/// </summary>
[Collection(nameof(UiCultureTestGroup))]
public sealed class SelectorFlagTests : IDisposable
{
    private readonly CultureInfo originalUiCulture = Atc.Wpf.Translation.CultureManager.UiCulture;

    public SelectorFlagTests()
        => Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("en-US");

    public void Dispose()
    {
        Atc.Wpf.Translation.CultureManager.UiCulture = originalUiCulture;
        Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();
    }

    [StaFact]
    public void CountrySelector_FlagsSwitchedOff_HasNoFlagImages()
    {
        var sut = new CountrySelector { RenderFlagIndicatorType = RenderFlagIndicatorType.None };

        RunInWindow(sut, () =>
        {
            Assert.NotEmpty(sut.Items);
            Assert.All(sut.Items, x => Assert.Null(x.Image));
        });
    }

    [StaFact]
    public void CountrySelector_Flat16_TakesTheFlagOfEachCountry()
    {
        var sut = new CountrySelector { RenderFlagIndicatorType = RenderFlagIndicatorType.Flat16 };

        RunInWindow(sut, () =>
        {
            var denmark = Assert.Single(sut.Items, x => x.Culture.CountryCodeA2 == "DK");
            Assert.Same(CountryFlags.Get("DK", RenderFlagIndicatorType.Flat16), denmark.Image);
        });
    }

    [StaFact]
    public void LanguageSelector_FlagsSwitchedOff_HasNoFlagImages()
    {
        var sut = new LanguageSelector { RenderFlagIndicatorType = RenderFlagIndicatorType.None };

        RunInWindow(sut, () =>
        {
            Assert.NotEmpty(sut.Items);
            Assert.All(sut.Items, x => Assert.Null(x.Image));
        });
    }

    [StaFact]
    public void LanguageSelector_Shiny16_TakesTheFlagOfEachCountry()
    {
        var sut = new LanguageSelector { RenderFlagIndicatorType = RenderFlagIndicatorType.Shiny16 };

        RunInWindow(sut, () =>
        {
            var german = sut.Items.First(x => x.Culture.CountryCodeA2 == "DE");
            Assert.Same(CountryFlags.Get("DE", RenderFlagIndicatorType.Shiny16), german.Image);
        });
    }

    private static void RunInWindow(
        FrameworkElement content,
        Action action)
    {
        var window = new Window
        {
            Content = content,
            Width = 300,
            Height = 400,
            Left = -10000,
            Top = -10000,
            ShowActivated = false,
            ShowInTaskbar = false,
            WindowStyle = WindowStyle.None,
        };
        window.Show();

        try
        {
            window.UpdateLayout();
            action();
        }
        finally
        {
            window.Close();
        }
    }
}