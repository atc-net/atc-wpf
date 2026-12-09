namespace Atc.Wpf.Testing.Xaml;

/// <summary>
/// What <see cref="XamlRules.FindLiteralTexts"/> counts as a text a person reads.
/// </summary>
public sealed class XamlLiteralTextOptions
{
    private static readonly char[] UnitSeparators = [' ', '\t', '\r', '\n', '/', '\u00B7'];
    private static readonly char[] UnitBrackets = ['(', ')', '[', ']', ',', ';', ':', '.'];

    /// <summary>
    /// Gets the properties that hold a text a person reads, set as an attribute
    /// (<c>Text="..."</c>), a property element (<c>&lt;TextBlock.Text&gt;</c>) or a setter
    /// (<c>&lt;Setter Property="ToolTip" Value="..." /&gt;</c>).
    /// </summary>
    /// <remarks>
    /// An attached property counts by its full name (<c>AutomationProperties.Name</c>) or by the part after the dot
    /// (<c>atc:TextBoxHelper.Watermark</c> counts as <c>Watermark</c>). A name with its element
    /// (<c>KeyboardShortcutEntry.Group</c>) counts only on that element, for a property whose short name is not always
    /// a text. Add a control's own text properties here.
    /// </remarks>
    public ISet<string> Attributes { get; } = new HashSet<string>(StringComparer.Ordinal)
    {
        "AllText",
        "AutomationProperties.HelpText",
        "AutomationProperties.Name",
        "AvailableFooter",
        "AvailableHeader",
        "Badge",
        "BusyContent",
        "CapsLockWarningToolTip",
        "Caption",
        "CheckedLabel",
        "CommandText",
        "ConfirmLabel",
        "ConnectContent",
        "Content",
        "CountFormat",
        "Description",
        "DisconnectContent",
        "ErrorText",
        "FilterToolTip",
        "Footer",
        "Header",
        "HeaderCountFormat",
        "InformationText",
        "KeyboardShortcutEntry.Group",
        "KeyboardShortcuts.Group",
        "KeysText",
        "Label",
        "LabelText",
        "LoadingContent",
        "LoginContent",
        "LogoutContent",
        "Message",
        "NoneText",
        "OffContent",
        "OffText",
        "OnContent",
        "OnText",
        "Overline",
        "PaneTitle",
        "PreviewText",
        "SelectedFooter",
        "SelectedHeader",
        "StatusText",
        "Subtitle",
        "Tagline",
        "Text",
        "Title",
        "ToolTip",
        "ToolTipText",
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
    /// Gets the unit symbols allowed everywhere, compared by case (<c>MB</c> is not <c>mb</c>): a text whose parts
    /// (between spaces and slashes, without brackets) are these, numbers and symbols is never counted, such as
    /// <c>mm</c>, <c>0.5 mm</c>, <c>(ms)</c> or <c>km/h</c>. Symbols without a word of two letters (<c>%</c>, <c>°C</c>,
    /// <c>m</c>, <c>s</c>) never count anyway. Add an app's own; clear it to count them all.
    /// </summary>
    public ISet<string> UnitSymbols { get; } = new HashSet<string>(StringComparer.Ordinal)
    {
        // Length, area, volume and resolution
        "mm", "cm", "dm", "km", "µm", "μm", "nm", "in", "ft", "yd", "mi", "px", "pt", "dpi", "ppi",
        "mm²", "cm²", "km²", "mm³", "cm³", "ml", "cl", "dl",

        // Time, frequency and speed
        "ms", "µs", "μs", "ns", "min", "Hz", "kHz", "MHz", "GHz", "rpm", "fps", "mph",

        // Mass and force
        "mg", "kg", "lb", "lbs", "oz", "Nm", "kN",

        // Data
        "kB", "KB", "MB", "GB", "TB", "KiB", "MiB", "GiB", "TiB", "bps", "kbps", "Mbps", "Gbps",

        // Electricity, sound, light and pressure
        "mA", "mV", "kV", "mW", "kW", "MW", "Wh", "kWh", "MWh", "VA", "kVA", "Ah", "mAh", "kΩ", "MΩ",
        "dB", "dBm", "lx", "lm", "Pa", "kPa", "hPa", "bar", "mbar", "psi",
    };

    /// <summary>
    /// Gets or sets a rule for texts that are allowed everywhere, such as units or product names;
    /// <see langword="true"/> leaves the text alone. A text without a word of two letters or more (a number, a
    /// symbol, a single letter, path data) is never counted.
    /// </summary>
    public Func<string, bool>? IsAllowedText { get; set; }

    internal bool IsUnitText(string text)
    {
        if (UnitSymbols.Count == 0)
        {
            return false;
        }

        foreach (var part in text.Split(UnitSeparators, StringSplitOptions.RemoveEmptyEntries))
        {
            var symbol = part.Trim(UnitBrackets);

            if (HasWord(symbol) && !UnitSymbols.Contains(symbol))
            {
                return false;
            }
        }

        return true;
    }

    internal static bool HasWord(string text)
    {
        for (var i = 1; i < text.Length; i++)
        {
            if (char.IsLetter(text[i - 1]) && char.IsLetter(text[i]))
            {
                return true;
            }
        }

        return false;
    }

    internal bool IsTextProperty(string name)
    {
        if (Attributes.Contains(name))
        {
            return true;
        }

        var dot = name.LastIndexOf('.');
        return dot >= 0 && Attributes.Contains(name[(dot + 1)..]);
    }

    internal bool IsTextAttribute(
        string elementName,
        string attributeName)
        => IsTextProperty(attributeName) ||
           Attributes.Contains($"{elementName}.{attributeName}");

    internal bool IsTextElement(string localName)
        => Elements.Contains(localName) ||
           (localName.Contains('.', StringComparison.Ordinal) && IsTextProperty(localName));
}