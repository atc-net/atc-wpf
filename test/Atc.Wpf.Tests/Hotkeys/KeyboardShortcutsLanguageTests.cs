namespace Atc.Wpf.Tests.Hotkeys;

[Collection(nameof(UiCultureTestGroup))]
public sealed class KeyboardShortcutsLanguageTests
{
    [Fact]
    public void Without_a_culture_the_keys_are_named_in_the_language_the_app_shows()
    {
        var original = CultureManager.UiCulture;

        try
        {
            CultureManager.UiCulture = new CultureInfo("de-DE");
            Assert.Equal("Strg+Umschalt+Entf", KeyboardShortcuts.FormatKeys(ModifierKeys.Control | ModifierKeys.Shift, Key.Delete));

            CultureManager.UiCulture = new CultureInfo("en-US");
            Assert.Equal("Ctrl+Shift+Delete", KeyboardShortcuts.FormatKeys(ModifierKeys.Control | ModifierKeys.Shift, Key.Delete));
        }
        finally
        {
            CultureManager.UiCulture = original;
        }
    }
}