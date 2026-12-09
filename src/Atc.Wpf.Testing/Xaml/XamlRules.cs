namespace Atc.Wpf.Testing.Xaml;

/// <summary>
/// Rules for an app's XAML files that no compiler checks: no text a person reads written as a literal, no
/// translation key that does not exist, no group box inside a group box, no dialog larger than the main window.
/// </summary>
/// <remarks>
/// The files are read as XML with line numbers and never loaded as WPF objects, so the checks need no STA thread
/// and no theme, and run wherever <c>dotnet test</c> runs. Each check reads the <c>*.xaml</c> files of the folders
/// given (and their sub folders, except <c>bin</c>, <c>obj</c> and folders whose names start with a dot), and
/// returns its findings: empty when the rule holds. A folder that does not exist throws, so a typo cannot make a
/// check pass. What only a designer reads is left out: the namespaces <c>mc:Ignorable</c> names (<c>d:</c>), and
/// <c>x:Code</c> and <c>x:XData</c>.
/// </remarks>
public static partial class XamlRules
{
    /// <summary>
    /// Finds the texts a person reads that are written as literals instead of coming from the translations, such
    /// as <c>Text="Remove"</c>, <c>ToolTip="Delete the camera"</c>, <c>AutomationProperties.Name="Close"</c>,
    /// <c>&lt;TextBlock&gt;Remove&lt;/TextBlock&gt;</c> or <c>&lt;Setter Property="ToolTip" Value="Close" /&gt;</c>.
    /// </summary>
    /// <param name="folders">The folders (or single <c>.xaml</c> files) to check.</param>
    /// <param name="allowList">The texts that may stay, each with a reason; its own problems (a line without a reason, an entry whose text is gone) are findings too.</param>
    /// <param name="options">Which properties and elements hold a text a person reads; the defaults when <see langword="null"/>.</param>
    /// <returns>The findings, in file order.</returns>
    /// <remarks>
    /// A markup extension (<c>{atcTranslation:Resx ...}</c>, <c>{Binding ...}</c>) is not a literal, but a value
    /// escaped with <c>{}</c> is. A text without a word of two letters or more (a number, a symbol, a single
    /// letter, path data) is not counted. Texts inside a binding's <c>StringFormat</c> are not checked.
    /// </remarks>
    public static IReadOnlyList<XamlFinding> FindLiteralTexts(
        IEnumerable<string> folders,
        XamlAllowList? allowList = null,
        XamlLiteralTextOptions? options = null)
    {
        options ??= new XamlLiteralTextOptions();
        var files = XamlFiles.Find(folders);
        var findings = new List<XamlFinding>();
        var usage = allowList?.StartUsage();

        if (allowList is not null)
        {
            findings.AddRange(allowList.Problems);
        }

        foreach (var file in files)
        {
            var document = XamlFiles.Load(file, findings);
            if (document is null)
            {
                continue;
            }

            var display = XamlFiles.DisplayPath(file);
            usage?.MarkChecked(display);

            foreach (var literal in LiteralTexts(document, options))
            {
                if (options.IsAllowedText?.Invoke(literal.Text) == true ||
                    usage?.Allows(display, literal.Text) == true)
                {
                    continue;
                }

                var message = $"{literal.Where}\"{literal.Text}\" is not translated; use {{atcTranslation:Resx ...}}, " +
                              $"or add '{display}|{literal.Text}|why' to the allow list";
                findings.Add(new XamlFinding(display, literal.Line, message));
            }
        }

        if (usage is not null)
        {
            findings.AddRange(usage.StaleEntries());
        }

        return findings;
    }

    internal static string? LiteralOf(string value)
    {
        string text;

        if (value.StartsWith("{}", StringComparison.Ordinal))
        {
            text = value[2..];
        }
        else if (value.TrimStart().StartsWith('{'))
        {
            return null;
        }
        else
        {
            text = value;
        }

        return HasWord(text) ? text : null;
    }

    private static IEnumerable<Literal> LiteralTexts(
        XDocument document,
        XamlLiteralTextOptions options)
    {
        foreach (var element in XamlFiles.Elements(document))
        {
            foreach (var attribute in XamlFiles.Attributes(element))
            {
                if (options.IsTextAttribute(element.Name.LocalName, attribute.Name.LocalName) &&
                    LiteralOf(attribute.Value) is { } text)
                {
                    yield return new Literal($"{attribute.Name.LocalName}=", text, XamlFiles.LineOf(attribute));
                }
            }

            if (SetterLiteral(element, options) is { } setterLiteral)
            {
                yield return setterLiteral;
            }

            if (options.IsTextElement(element.Name.LocalName) &&
                LiteralOf(OwnText(element)) is { } content)
            {
                yield return new Literal($"<{element.Name.LocalName}>", content, XamlFiles.LineOf(element));
            }
        }
    }

    private static Literal? SetterLiteral(
        XElement element,
        XamlLiteralTextOptions options)
    {
        if (!string.Equals(element.Name.LocalName, "Setter", StringComparison.Ordinal) ||
            element.Attribute("Property")?.Value is not { } property ||
            element.Attribute("Value") is not { } value)
        {
            return null;
        }

        var name = property[(property.IndexOf(':', StringComparison.Ordinal) + 1)..].Trim('(', ')', ' ');
        return options.IsTextProperty(name) && LiteralOf(value.Value) is { } text
            ? new Literal($"Setter {name}=", text, XamlFiles.LineOf(value))
            : null;
    }

    private static string OwnText(XElement element)
    {
        var text = string.Concat(element.Nodes().OfType<XText>().Select(node => node.Value));
        return string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
    }

    private static bool HasWord(string text)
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

    private static double? Number(
        XElement element,
        string attribute)
        => double.TryParse(element.Attribute(attribute)?.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
            ? value
            : null;

    private sealed record Literal(
        string Where,
        string Text,
        int Line);
}