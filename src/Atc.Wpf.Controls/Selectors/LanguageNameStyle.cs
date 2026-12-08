namespace Atc.Wpf.Controls.Selectors;

/// <summary>How a <see cref="LanguageSelector"/> names each language.</summary>
public enum LanguageNameStyle
{
    /// <summary>In the app's UI language: "Danish", "English" in an English UI, "Dansk", "Engelsk" in a Danish one.</summary>
    UiLanguage,

    /// <summary>
    /// In the language itself: "Dansk", "English", "Deutsch", whatever the UI language is. Someone who switched to a
    /// language they can't read finds their own in the list.
    /// </summary>
    Native,

    /// <summary>
    /// In the language itself, with the UI language's name after it when that differs: "Dansk (Danish)", "English" in an
    /// English UI.
    /// </summary>
    NativeAndUiLanguage,
}