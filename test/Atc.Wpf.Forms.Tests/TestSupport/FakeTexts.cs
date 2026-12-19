namespace Atc.Wpf.Forms.Tests.TestSupport;

/// <summary>
/// A resource class shaped like the one the resx designer makes (an internal class with an internal static
/// ResourceManager), with its texts in English, Danish and German.
/// </summary>
internal static class FakeTexts
{
    internal static System.Resources.ResourceManager ResourceManager { get; } = new DictionaryResourceManager();

    private sealed class DictionaryResourceManager : System.Resources.ResourceManager
    {
        private static readonly Dictionary<string, Dictionary<string, string>> Texts = new(StringComparer.Ordinal)
        {
            ["FirstName"] = new(StringComparer.Ordinal) { ["en"] = "First name", ["da"] = "Fornavn", ["de"] = "Vorname" },
            ["EmailPrompt"] = new(StringComparer.Ordinal) { ["en"] = "Your e-mail", ["da"] = "Din e-mail", ["de"] = "Ihre E-Mail" },
            ["Contact"] = new(StringComparer.Ordinal) { ["en"] = "Contact", ["da"] = "Kontakt", ["de"] = "Kontakt" },
            ["Kontakt"] = new(StringComparer.Ordinal) { ["en"] = "Contact details", ["da"] = "Kontakt", ["de"] = "Kontaktdaten" },
            ["Address"] = new(StringComparer.Ordinal) { ["en"] = "Home address", ["da"] = "Hjemadresse", ["de"] = "Wohnadresse" },
            ["IpText"] = new(StringComparer.Ordinal) { ["en"] = "IP-adresse", ["da"] = "IP-adresse", ["de"] = "IP-Adresse" },
        };

        public override string? GetString(string name)
            => GetString(name, culture: null);

        public override string? GetString(
            string name,
            CultureInfo? culture)
        {
            if (!Texts.TryGetValue(name, out var byLanguage))
            {
                return null;
            }

            var language = (culture ?? CultureInfo.CurrentUICulture).TwoLetterISOLanguageName;
            return byLanguage.TryGetValue(language, out var text)
                ? text
                : byLanguage["en"];
        }
    }
}