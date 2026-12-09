namespace Atc.Wpf.Translation;

/// <summary>
/// What <see cref="CultureManager"/> formats numbers and dates in when the <see cref="CultureManager.UiCulture"/>
/// changes.
/// </summary>
public enum FormatCulturePolicy
{
    /// <summary>
    /// Numbers and dates follow the language of the words: a Danish UI formats "1.234,50" and dd-MM-yyyy. The default.
    /// </summary>
    FollowLanguage,

    /// <summary>
    /// Numbers and dates keep Windows' regional format (<see cref="CultureManager.RegionalCulture"/>), whatever
    /// language the words are in: a user with a Danish region keeps "1.234,50" and 24-hour time in an English UI.
    /// </summary>
    Regional,

    /// <summary>
    /// Numbers and dates stay in the culture they are in; set it with <see cref="CultureManager.SetBackendCulture"/>.
    /// Until one is set, they are in the language of the thread that shows them, as before there was a format culture.
    /// </summary>
    Fixed,
}