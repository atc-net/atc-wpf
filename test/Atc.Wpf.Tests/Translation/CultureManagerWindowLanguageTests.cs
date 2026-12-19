namespace Atc.Wpf.Tests.Translation;

/// <summary>
/// CultureManager.UpdateWindowLanguage: once the UI culture is set, every window's Language follows the format culture
/// (open windows on the switch, from any thread, and new ones when loaded), so bindings format numbers in it; a window
/// whose Language the app set keeps it.
/// </summary>
[Collection(nameof(UiCultureTestGroup))]
public sealed class CultureManagerWindowLanguageTests : IDisposable
{
    private readonly CultureInfo uiCulture = CultureManager.UiCulture;
    private readonly FormatCulturePolicy policy = CultureManager.FormatCulturePolicy;
    private readonly CultureInfo formatCulture = CultureManager.FormatCulture;
    private readonly bool updateWindowLanguage = CultureManager.UpdateWindowLanguage;
    private readonly CultureInfo threadCulture = CultureInfo.CurrentCulture;
    private readonly CultureInfo threadUiCulture = CultureInfo.CurrentUICulture;
    private readonly CultureInfo? defaultCulture = CultureInfo.DefaultThreadCurrentCulture;
    private readonly CultureInfo? defaultUiCulture = CultureInfo.DefaultThreadCurrentUICulture;
    private readonly List<Window> windows = [];

    public CultureManagerWindowLanguageTests()
    {
        // Windows follow from the first time the UI culture is set.
        CultureManager.UpdateWindowLanguage = true;
        CultureManager.FormatCulturePolicy = FormatCulturePolicy.FollowLanguage;
        CultureManager.UiCulture = new CultureInfo("en-US");
    }

    public void Dispose()
    {
        foreach (var window in windows.Where(x => x.Dispatcher.CheckAccess()))
        {
            window.Close();
        }

        CultureManager.UpdateWindowLanguage = updateWindowLanguage;
        CultureManager.FormatCulturePolicy = FormatCulturePolicy.Fixed;
        CultureManager.UiCulture = uiCulture;
        CultureManager.SetBackendCulture(formatCulture);
        CultureManager.FormatCulturePolicy = policy;
        CultureInfo.DefaultThreadCurrentCulture = defaultCulture;
        CultureInfo.DefaultThreadCurrentUICulture = defaultUiCulture;
        CultureInfo.CurrentCulture = threadCulture;
        CultureInfo.CurrentUICulture = threadUiCulture;
        Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();
    }

    [StaFact]
    public void An_open_window_and_a_new_one_format_their_bindings_in_the_new_language()
    {
        var (open, openText) = ShowNumberWindow();
        Assert.Equal("1,234.50", openText.Text);

        CultureManager.UiCulture = new CultureInfo("da-DK");

        Assert.Equal("da-DK", open.Language.IetfLanguageTag, ignoreCase: true);
        Assert.Equal("1.234,50", openText.Text);

        var (added, addedText) = ShowNumberWindow();
        Assert.Equal("da-DK", added.Language.IetfLanguageTag, ignoreCase: true);
        Assert.Equal("1.234,50", addedText.Text);

        // The Language Atc gave the windows is not taken for one the app set.
        CultureManager.UiCulture = new CultureInfo("de-CH");

        Assert.Equal("de-CH", open.Language.IetfLanguageTag, ignoreCase: true);
        Assert.Equal("de-CH", added.Language.IetfLanguageTag, ignoreCase: true);
        Assert.Equal(1234.5.ToString("N2", new CultureInfo("de-CH")), openText.Text);
    }

    [StaFact]
    public void Windows_get_the_format_culture_not_the_language_when_they_differ()
    {
        var (window, _) = ShowNumberWindow();
        CultureManager.FormatCulturePolicy = FormatCulturePolicy.Fixed;
        CultureManager.SetBackendCulture(new CultureInfo("de-DE"));

        CultureManager.UiCulture = new CultureInfo("da-DK");

        Assert.Equal("de-DE", window.Language.IetfLanguageTag, ignoreCase: true);
    }

    [StaFact]
    public void A_window_whose_Language_the_app_set_keeps_it()
    {
        var own = (Window)XamlReader.Parse(
            """
            <Window xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" Language="de-DE" />
            """);
        var (window, _) = ShowNumberWindow(own);

        CultureManager.UiCulture = new CultureInfo("da-DK");

        Assert.Equal("de-DE", window.Language.IetfLanguageTag, ignoreCase: true);
    }

    [StaFact]
    public void UpdateWindowLanguage_false_leaves_the_windows_as_they_are()
    {
        var (window, _) = ShowNumberWindow();
        CultureManager.UpdateWindowLanguage = false;

        CultureManager.UiCulture = new CultureInfo("da-DK");
        Assert.Equal("en-US", window.Language.IetfLanguageTag, ignoreCase: true);

        var (added, _) = ShowNumberWindow();
        Assert.Equal("en-US", added.Language.IetfLanguageTag, ignoreCase: true);

        CultureManager.UpdateWindowLanguage = true;
        Assert.Equal("da-DK", window.Language.IetfLanguageTag, ignoreCase: true);
        Assert.Equal("da-DK", added.Language.IetfLanguageTag, ignoreCase: true);
    }

    [StaFact]
    public void A_switch_from_another_thread_reaches_an_open_window_on_its_own_thread()
    {
        var (window, text) = ShowNumberWindow();

        Task.Run(() => CultureManager.UiCulture = new CultureInfo("da-DK"), TestContext.Current.CancellationToken)
            .Wait(TestContext.Current.CancellationToken);
        window.Dispatcher.Invoke(() => { }, DispatcherPriority.ContextIdle);

        Assert.Equal("da-DK", window.Language.IetfLanguageTag, ignoreCase: true);
        Assert.Equal("1.234,50", text.Text);
    }

    /// <summary>
    /// WPF makes a binding's culture from the window's <see cref="FrameworkElement.Language"/>, a language name, so it
    /// has the region's standard format and not the user's own changes to it in Windows. The translation readme says
    /// so; when this fails, WPF has changed and the readme can say that a StringFormat follows the user's changes.
    /// </summary>
    [StaFact]
    public void Under_Regional_a_binding_formats_in_the_regions_standard_format()
    {
        var regional = RequireRegionalCulture();
        var (window, converter) = ShowCultureRecordingWindow(new Binding("."));

        CultureManager.FormatCulturePolicy = FormatCulturePolicy.Regional;
        window.UpdateLayout();

        Assert.NotNull(converter.Culture);
        Assert.Equal(regional.Name, converter.Culture.Name);
        Assert.False(converter.Culture.UseUserOverride);
    }

    [StaFact]
    public void Under_Regional_a_binding_with_the_format_culture_as_its_ConverterCulture_has_the_users_own_changes()
    {
        var regional = RequireRegionalCulture();
        CultureManager.FormatCulturePolicy = FormatCulturePolicy.Regional;

        var (_, converter) = ShowCultureRecordingWindow(new Binding(".") { ConverterCulture = CultureManager.FormatCulture });

        Assert.Same(regional, converter.Culture);
        Assert.True(converter.Culture!.UseUserOverride);
    }

    private (Window Window, TextBlock Text) ShowNumberWindow(
        Window? window = null)
    {
        var text = new TextBlock();
        text.SetBinding(TextBlock.TextProperty, new Binding(".") { StringFormat = "N2" });

        window ??= new Window();
        window.Content = text;
        window.DataContext = 1234.5;
        window.Left = -10000;
        window.Top = -10000;
        window.Width = 200;
        window.Height = 100;
        window.ShowActivated = false;
        window.ShowInTaskbar = false;
        window.WindowStyle = WindowStyle.None;
        windows.Add(window);
        window.Show();
        window.UpdateLayout();

        return (window, text);
    }

    private static CultureInfo RequireRegionalCulture()
    {
        var regional = CultureManager.RegionalCulture;
        if (regional.Name.Length == 0)
        {
            Assert.Skip("Windows does not tell its regional format here.");
        }

        return regional;
    }

    private (Window Window, CultureRecordingConverter Converter) ShowCultureRecordingWindow(
        Binding binding)
    {
        var converter = new CultureRecordingConverter();
        binding.Converter = converter;
        var text = new TextBlock();
        text.SetBinding(TextBlock.TextProperty, binding);

        var (window, _) = ShowNumberWindow();
        window.Content = text;
        window.UpdateLayout();

        return (window, converter);
    }
}