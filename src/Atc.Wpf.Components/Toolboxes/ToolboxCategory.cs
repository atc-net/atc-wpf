namespace Atc.Wpf.Components.Toolboxes;

/// <summary>
/// One kind of item in a <see cref="ToolboxTab"/>, shown in the row under the tab's title as a picture or an icon (or
/// as a short text when it has neither): choosing it lists only the items of that kind, such as straights or curves
/// among track pieces, or the signals of one country's railway (with its flag, from <c>CountryFlags</c>).
/// </summary>
public sealed class ToolboxCategory
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ToolboxCategory"/> class.
    /// </summary>
    /// <param name="key">The category's key, as the tab's <c>categoryOf</c> gives it for an item; also in its automation id (<c>ToolboxCategory_{key}</c>).</param>
    /// <param name="title">The category's name: its tooltip and UI Automation name, and its text when it has neither an icon nor a text.</param>
    /// <param name="icon">A line drawing in a 24 × 24 box, as the built-in icon sets (<c>Atc.Wpf.Controls.Icons</c>) have them; <see langword="null"/> to show a text.</param>
    /// <param name="text">The short text shown when there is no icon; the title when <see langword="null"/>.</param>
    /// <param name="image">A picture shown instead of the icon, such as a flag from <c>CountryFlags.Get</c>; <see langword="null"/> for the icon.</param>
    public ToolboxCategory(
        string key,
        string title,
        Geometry? icon = null,
        string? text = null,
        ImageSource? image = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentNullException.ThrowIfNull(title);

        Key = key;
        Title = title;
        Icon = icon;
        Text = text;
        Image = image;
    }

    /// <summary>
    /// Gets the category's key.
    /// </summary>
    public string Key { get; }

    /// <summary>
    /// Gets the category's name.
    /// </summary>
    public string Title { get; }

    /// <summary>
    /// Gets the category's line icon, or <see langword="null"/>.
    /// </summary>
    public Geometry? Icon { get; }

    /// <summary>
    /// Gets the category's picture, shown instead of the icon, or <see langword="null"/>.
    /// </summary>
    public ImageSource? Image { get; }

    /// <summary>
    /// Gets what the category's segment shows: <see cref="Image"/>, or else <see cref="Icon"/>; <see langword="null"/>
    /// when it shows a text.
    /// </summary>
    public object? DisplayIcon
        => (object?)Image ?? Icon;

    /// <summary>
    /// Gets the short text shown when there is no icon, or <see langword="null"/> for the title.
    /// </summary>
    public string? Text { get; }

    /// <summary>
    /// Gets the text of the category's segment: <see cref="Text"/>, or the title.
    /// </summary>
    public string DisplayText
        => Text ?? Title;

    /// <summary>
    /// Gets the automation id of the category's segment.
    /// </summary>
    public string AutomationId
        => "ToolboxCategory_" + Key;
}