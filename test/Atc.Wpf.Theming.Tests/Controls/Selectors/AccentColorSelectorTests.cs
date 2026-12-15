namespace Atc.Wpf.Theming.Tests.Controls.Selectors;

/// <summary>
/// Changing the UI culture is process-wide, so these tests don't run alongside others.
/// </summary>
[Collection(nameof(UiCultureTestGroup))]
public sealed class AccentColorSelectorTests : IDisposable
{
    private readonly CultureInfo originalUiCulture = Atc.Wpf.Translation.CultureManager.UiCulture;

    public AccentColorSelectorTests()
        => Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("en-US");

    public void Dispose()
        => Atc.Wpf.Translation.CultureManager.UiCulture = originalUiCulture;

    [StaFact]
    public void A_shown_selector_names_the_colors_in_the_new_language()
    {
        var selector = new AccentColorSelector();
        var window = Show(selector);

        try
        {
            Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("da-DK");

            Assert.Equal("Blå", NameOf(selector, "Blue"));
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// A test process has no Application, and an app's has none once it has shut down: the selector has no accent to
    /// set then, and the language switch must not fail on it.
    /// </summary>
    [StaFact]
    public void A_language_switch_without_an_application_does_not_fail()
    {
        Assert.SkipWhen(Application.Current is not null, "An Application exists in this test host.");
        var selector = new AccentColorSelector();
        var window = Show(selector);

        try
        {
            var exception = Record.Exception(() => Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("da-DK"));

            Assert.Null(exception);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// The language event never keeps a subscriber alive, but a selector of a closed window gets it until it is
    /// collected: it would set its old accent again, over one chosen since. It follows the language only while it is
    /// shown, and names the colors anew when it is shown again.
    /// </summary>
    [StaFact]
    public void A_selector_that_left_its_window_follows_the_language_only_when_it_is_shown_again()
    {
        var selector = new AccentColorSelector();
        var first = Show(selector);
        first.Content = null;
        first.Close();
        DispatcherPump.Idle();
        var itemsWhileAway = selector.Items;

        Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("da-DK");

        Assert.Same(itemsWhileAway, selector.Items);

        var second = Show(selector);

        try
        {
            Assert.Equal("Blå", NameOf(selector, "Blue"));
        }
        finally
        {
            second.Close();
        }
    }

    /// <summary>
    /// Away from its window a selector misses an accent chosen meanwhile: shown again in another language it names the
    /// colors anew and shows the app's accent, without setting its old one over it.
    /// </summary>
    [Fact]
    public Task In_an_app_a_selector_shown_again_keeps_the_accent_chosen_while_it_was_away()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_an_app_a_selector_shown_again_keeps_the_accent_chosen_while_it_was_away));

    [Fact]
    public void Inside_an_app_a_selector_shown_again_keeps_the_accent_chosen_while_it_was_away()
    {
        ProcessOfItsOwn.SkipUnlessInside();

        var (accent, selected, name) = StaRunner.Run(() =>
        {
            var application = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            application.Resources.MergedDictionaries.Add(new ResourceDictionary
            {
                Source = new Uri("pack://application:,,,/Atc.Wpf.Theming;component/Styles/Default.xaml", UriKind.Absolute),
            });
            ThemeManagerHelper.SetThemeAndAccent(application, "Light.Blue");
            var selector = new AccentColorSelector();
            var first = Show(selector);
            first.Content = null;
            first.Close();
            DispatcherPump.Idle();

            ThemeManager.Current.ChangeThemeColorScheme(application, "Green");
            Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("da-DK");
            var second = Show(selector);

            try
            {
                return (ThemeManager.Current.DetectTheme(application)?.ColorScheme, selector.SelectedKey, NameOf(selector, "Blue"));
            }
            finally
            {
                second.Close();
            }
        });

        Assert.Equal("Green", accent);
        Assert.Equal("Green", selected);
        Assert.Equal("Blå", name);
    }

    private static string? NameOf(
        AccentColorSelector selector,
        string colorScheme)
        => selector.Items.FirstOrDefault(x => string.Equals(x.Key, colorScheme, StringComparison.Ordinal))?.DisplayName;

    private static Window Show(AccentColorSelector selector)
    {
        var window = new Window
        {
            Content = selector,
            Left = -10000,
            Top = -10000,
            Width = 300,
            Height = 100,
            ShowInTaskbar = false,
            ShowActivated = false,
            WindowStyle = WindowStyle.None,
        };
        window.Show();
        DispatcherPump.Idle();
        return window;
    }
}