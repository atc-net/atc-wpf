namespace Atc.Wpf.Testing.Xaml;

/// <summary>
/// What <see cref="XamlRules.FindLiteralTexts"/> counts as a text a person reads.
/// </summary>
public sealed class XamlLiteralTextOptions
{
    /// <summary>
    /// Gets the properties that hold a text a person reads, set as an attribute
    /// (<c>Text="..."</c>), a property element (<c>&lt;TextBlock.Text&gt;</c>) or a setter
    /// (<c>&lt;Setter Property="ToolTip" Value="..." /&gt;</c>).
    /// </summary>
    /// <remarks>
    /// An attached property counts by its full name (<c>AutomationProperties.Name</c>) or by the part after the dot
    /// (<c>atc:TextBoxHelper.Watermark</c> counts as <c>Watermark</c>). Add a control's own text properties here.
    /// </remarks>
    public ISet<string> Attributes { get; } = new HashSet<string>(StringComparer.Ordinal)
    {
        "AllText",
        "AutomationProperties.HelpText",
        "AutomationProperties.Name",
        "AvailableHeader",
        "Caption",
        "CheckedLabel",
        "Content",
        "Description",
        "Header",
        "InformationText",
        "Label",
        "LabelText",
        "Message",
        "NoneText",
        "OffContent",
        "OnContent",
        "PaneTitle",
        "SelectedHeader",
        "Subtitle",
        "Text",
        "Title",
        "ToolTip",
        "UncheckedLabel",
        "Watermark",
        "WatermarkDateText",
        "WatermarkText",
    };

    /// <summary>
    /// Gets the elements whose own text a person reads (<c>&lt;TextBlock&gt;Remove&lt;/TextBlock&gt;</c>).
    /// </summary>
    public ISet<string> Elements { get; } = new HashSet<string>(StringComparer.Ordinal)
    {
        "Bold",
        "Button",
        "CheckBox",
        "ComboBoxItem",
        "Expander",
        "GroupBox",
        "Hyperlink",
        "Italic",
        "Label",
        "ListBoxItem",
        "MenuItem",
        "Paragraph",
        "RadioButton",
        "RepeatButton",
        "Run",
        "Span",
        "TabItem",
        "TextBlock",
        "ToggleButton",
        "ToolTip",
        "Underline",
    };

    /// <summary>
    /// Gets or sets a rule for texts that are allowed everywhere, such as units or product names;
    /// <see langword="true"/> leaves the text alone. A text without a word of two letters or more (a number, a
    /// symbol, a single letter, path data) is never counted.
    /// </summary>
    public Func<string, bool>? IsAllowedText { get; set; }

    internal bool IsTextProperty(string name)
    {
        if (Attributes.Contains(name))
        {
            return true;
        }

        var dot = name.LastIndexOf('.');
        return dot >= 0 && Attributes.Contains(name[(dot + 1)..]);
    }

    internal bool IsTextElement(string localName)
        => Elements.Contains(localName) ||
           (localName.Contains('.', StringComparison.Ordinal) && IsTextProperty(localName));
}