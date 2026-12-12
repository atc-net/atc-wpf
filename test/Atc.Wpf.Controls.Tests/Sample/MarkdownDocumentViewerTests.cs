namespace Atc.Wpf.Controls.Tests.Sample;

/// <summary>
/// The readme tab's viewer shows the markdown it is given in the markdown style, opens a linked readme in place and
/// colours the code again when the theme mode changes.
/// </summary>
public sealed class MarkdownDocumentViewerTests
{
    [StaFact]
    public void Markdown_IsShownInTheDocumentStyle()
    {
        var style = new Style(typeof(FlowDocument));

        var viewer = new MarkdownDocumentViewer
        {
            DocumentStyle = style,
            Markdown = "# Badge\n\nShows a count.",
        };

        Assert.NotNull(viewer.Document);
        Assert.Same(style, viewer.Document.Style);
        Assert.Contains("Shows a count.", TextOf(viewer.Document), StringComparison.Ordinal);
    }

    [StaFact]
    public void Markdown_Null_ShowsAnEmptyDocument()
    {
        var viewer = new MarkdownDocumentViewer { Markdown = "# Badge" };

        viewer.Markdown = null;

        Assert.True(viewer.Document is null || viewer.Document.Blocks.Count == 0);
    }

    [StaFact]
    public void RelativeMarkdownLink_ShowsTheLinkedReadmeInPlace_UntilTheMarkdownChanges()
    {
        var folder = Path.Combine(Path.GetTempPath(), "AtcMarkdownViewer-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(folder, "Sub"));

        try
        {
            File.WriteAllText(Path.Combine(folder, "Sub", "Other_Readme.md"), "# Other\n\n[Back](../Main_Readme.md)");
            File.WriteAllText(Path.Combine(folder, "Main_Readme.md"), "# Main again");
            var viewer = new MarkdownDocumentViewer
            {
                BaseFolder = folder,
                Markdown = "# Main\n\n[Other](Sub/Other_Readme.md)",
            };

            Click(Assert.Single(Descendants(viewer.Document).OfType<Hyperlink>()));
            Assert.Contains("Other", TextOf(viewer.Document), StringComparison.Ordinal);

            // A link in the linked readme is relative to its own folder.
            Click(Assert.Single(Descendants(viewer.Document).OfType<Hyperlink>()));
            Assert.Contains("Main again", TextOf(viewer.Document), StringComparison.Ordinal);

            viewer.Markdown = "# Next sample";
            Assert.Contains("Next sample", TextOf(viewer.Document), StringComparison.Ordinal);
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [StaFact]
    public void ThemeMode_Change_ColoursTheCodeAgain()
    {
        var viewer = new MarkdownDocumentViewer
        {
            ThemeMode = ThemeMode.Light,
            Markdown = "```csharp\nvar answer = 42;\n```",
        };
        var onLight = KeywordColour(viewer.Document);

        viewer.ThemeMode = ThemeMode.Dark;

        Assert.NotEqual(onLight, KeywordColour(viewer.Document));
    }

    private static Color KeywordColour(FlowDocument document)
        => ((SolidColorBrush)Descendants(document).OfType<Run>().First(run => run.Text == "var").Foreground).Color;

    private static void Click(Hyperlink link)
        => link.RaiseEvent(new RoutedEventArgs(Hyperlink.ClickEvent, link));

    private static string TextOf(FlowDocument document)
        => new TextRange(document.ContentStart, document.ContentEnd).Text;

    private static IEnumerable<DependencyObject> Descendants(
        DependencyObject parent)
    {
        foreach (var child in LogicalTreeHelper.GetChildren(parent).OfType<DependencyObject>())
        {
            yield return child;

            foreach (var descendant in Descendants(child))
            {
                yield return descendant;
            }
        }
    }
}