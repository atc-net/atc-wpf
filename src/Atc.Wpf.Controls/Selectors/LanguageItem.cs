namespace Atc.Wpf.Controls.Selectors;

/// <summary>A language entry in a <see cref="LanguageSelector"/>.</summary>
/// <param name="Culture">The culture that represents the language.</param>
/// <param name="Image">The flag image for the language, if any.</param>
public record LanguageItem(
    Culture Culture,
    BitmapImage? Image)
{
    /// <summary>
    /// Gets a value indicating whether the country is shown after the language's name ("English - United States"). The
    /// selector sets it: for every language in the list of all languages, and in a list of the app's own languages for a
    /// language listed more than once.
    /// </summary>
    public bool ShowsCountry { get; init; }
}