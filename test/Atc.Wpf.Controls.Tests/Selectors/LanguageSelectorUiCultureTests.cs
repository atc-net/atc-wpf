namespace Atc.Wpf.Controls.Tests.Selectors;

/// <summary>
/// The LanguageSelector without a SelectedKey shows the app's language (Atc.Wpf.Translation.CultureManager.UiCulture), not the calling
/// thread's culture, which an async flow can keep old, and its own pick never changes the app's language.
/// </summary>
[Collection(nameof(UiCultureTestGroup))]
public sealed class LanguageSelectorUiCultureTests : IDisposable
{
    private const string Danish = "1030";
    private const string German = "1031";
    private const string English = "1033";

    private readonly CultureInfo originalUiCulture = Atc.Wpf.Translation.CultureManager.UiCulture;
    private readonly CultureInfo threadCulture = CultureInfo.CurrentCulture;
    private readonly CultureInfo threadUiCulture = CultureInfo.CurrentUICulture;
    private readonly CultureInfo? defaultCulture = CultureInfo.DefaultThreadCurrentCulture;
    private readonly CultureInfo? defaultUiCulture = CultureInfo.DefaultThreadCurrentUICulture;

    public void Dispose()
    {
        Atc.Wpf.Translation.CultureManager.UiCulture = originalUiCulture;
        CultureInfo.DefaultThreadCurrentCulture = defaultCulture;
        CultureInfo.DefaultThreadCurrentUICulture = defaultUiCulture;
        CultureInfo.CurrentCulture = threadCulture;
        CultureInfo.CurrentUICulture = threadUiCulture;
        Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();
    }

    [StaFact]
    public void Without_a_SelectedKey_the_app_language_is_shown_and_kept()
    {
        Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("da-DK");

        // As after an async flow that set the language: the calling thread still has the old culture.
        CultureInfo.CurrentUICulture = new CultureInfo("en-US");
        var sut = new LanguageSelector();

        RunInWindow(sut, () =>
        {
            Assert.Equal(Danish, sut.SelectedKey);
            Assert.Equal("da-DK", Atc.Wpf.Translation.CultureManager.UiCulture.Name);
        });
    }

    [StaFact]
    public void A_shown_default_follows_a_later_change_of_the_app_language()
    {
        Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("da-DK");
        var sut = new LanguageSelector();

        RunInWindow(sut, () =>
        {
            Assert.Equal(Danish, sut.SelectedKey);

            Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("de-DE");

            Assert.Equal(German, sut.SelectedKey);
            Assert.Equal("de-DE", Atc.Wpf.Translation.CultureManager.UiCulture.Name);
        });
    }

    [StaFact]
    public void A_given_SelectedKey_does_not_follow_the_app_language()
    {
        Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("da-DK");
        var sut = new LanguageSelector { UpdateUiCultureOnChangeEvent = false, SelectedKey = English };

        RunInWindow(sut, () =>
        {
            Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("de-DE");

            Assert.Equal(English, sut.SelectedKey);
        });
    }

    [StaFact]
    public void A_picked_language_sets_the_app_language_and_stops_following()
    {
        Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("da-DK");
        var sut = new LanguageSelector();

        RunInWindow(sut, () =>
        {
            sut.SelectedKey = German;
            Assert.Equal("de-DE", Atc.Wpf.Translation.CultureManager.UiCulture.Name);

            Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("en-US");

            Assert.Equal(German, sut.SelectedKey);
        });
    }

    [StaFact]
    public void A_default_for_a_language_that_is_not_listed_does_not_change_the_app_language()
    {
        Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("fr-FR");
        var sut = new LanguageSelector();

        RunInWindow(sut, () =>
        {
            Assert.False(string.IsNullOrEmpty(sut.SelectedKey));
            Assert.Equal("fr-FR", Atc.Wpf.Translation.CultureManager.UiCulture.Name);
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
            Height = 200,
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