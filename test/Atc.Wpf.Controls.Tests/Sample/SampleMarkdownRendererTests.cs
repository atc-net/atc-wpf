namespace Atc.Wpf.Controls.Tests.Sample;

/// <summary>
/// The sample viewer renders readmes with Markdig: headings, tables, code coloured for the theme, quotes, lists,
/// links (web pages, headings and other readmes) and pictures, tagged the way the markdown style dresses them.
/// </summary>
public sealed class SampleMarkdownRendererTests
{
    [StaFact]
    public void Headings_AreTaggedByLevel_AndCarryTheirText()
    {
        var document = Render("# Title\n\n## Usage\n\n#### Deep");

        var headings = document.Blocks.OfType<Paragraph>().ToList();
        Assert.Equal(["Heading1", "Heading2", "Heading4"], headings.Select(heading => heading.Tag));
        Assert.Equal("Usage", TextOf(headings[1]));
    }

    [StaFact]
    public void EmptyOrMissingMarkdown_IsAnEmptyDocument()
    {
        Assert.Empty(Render(markdown: null).Blocks);
        Assert.Empty(Render("  \n").Blocks);
    }

    [StaFact]
    public void Document_GetsTheGivenStyle()
    {
        var style = new Style(typeof(FlowDocument));

        var document = SampleMarkdownRenderer.Render("text", new SampleMarkdownOptions { DocumentStyle = style });

        Assert.Same(style, document.Style);
    }

    [StaFact]
    public void PipeTable_IsATable_WithAHeaderRowAndAlternatingBodyRows()
    {
        const string markdown = """
            | Property | Type   | Default |
            |----------|:------:|--------:|
            | Value    | int    | 0       |
            | Text     | string | null    |
            | Mode     | enum   | Auto    |
            """;

        var table = Assert.Single(Render(markdown).Blocks.OfType<Table>());

        Assert.Equal(3, table.Columns.Count);
        Assert.Equal(2, table.RowGroups.Count);
        var header = table.RowGroups[0];
        Assert.Equal("TableHeader", header.Tag);
        Assert.Equal(new[] { "Property", "Type", "Default" }, header.Rows[0].Cells.Select(TextOf), StringComparer.Ordinal);
        var body = table.RowGroups[1].Rows;
        Assert.Equal(["EvenTableRow", "OddTableRow", "EvenTableRow"], body.Select(row => row.Tag));
        Assert.Equal(new[] { "Text", "string", "null" }, body[1].Cells.Select(TextOf), StringComparer.Ordinal);
        Assert.Equal(TextAlignment.Center, body[0].Cells[1].TextAlignment);
        Assert.Equal(TextAlignment.Right, body[0].Cells[2].TextAlignment);
    }

    [StaFact]
    public void HtmlLineBreak_InATableCell_IsALineBreak_AndOtherHtmlIsLeftOut()
    {
        const string markdown = """
            | Value | Meaning |
            |-------|---------|
            | True  | Shown<br/>Enabled <span>x</span> |

            <div>
            hidden
            </div>

            After
            """;

        var document = Render(markdown);

        var cell = Assert.Single(document.Blocks.OfType<Table>()).RowGroups[1].Rows[0].Cells[1];
        Assert.Contains(Descendants(cell), element => element is LineBreak);
        var text = TextOf(document);
        Assert.DoesNotContain("<", text, StringComparison.Ordinal);
        Assert.DoesNotContain("hidden", text, StringComparison.Ordinal);
        Assert.Contains("After", text, StringComparison.Ordinal);
    }

    [StaTheory]
    [InlineData("csharp", "var answer = 42;")]
    [InlineData("xml", "<Button Content=\"OK\" />")]
    [InlineData("bash", "dotnet build\ndotnet test")]
    [InlineData("", "plain text")]
    public void FencedCode_IsACodeBlock_WithItsTextKept(
        string language,
        string code)
    {
        ArgumentNullException.ThrowIfNull(code);

        var document = Render($"```{language}\n{code}\n```");

        var block = Assert.Single(document.Blocks.OfType<Paragraph>());
        Assert.Equal("CodeBlock", block.Tag);
        Assert.Equal(code, TextOf(block).ReplaceLineEndings("\n"));
    }

    [StaFact]
    public void FencedXmlThatIsNotWellFormed_StillShowsItsText()
    {
        const string code = "<Project Sdk=\"Microsoft.NET.Sdk\">\n  <a b=\n  & <<";

        var block = Assert.Single(Render($"```xml\n{code}\n```").Blocks.OfType<Paragraph>());

        Assert.Equal("CodeBlock", block.Tag);
        Assert.Equal(code, TextOf(block).ReplaceLineEndings("\n"));
    }

    [StaTheory]
    [InlineData("csharp", "var answer = 42; // comment")]
    [InlineData("cs", "var answer = 42; // comment")]
    [InlineData("c#", "var answer = 42; // comment")]
    [InlineData("xml", "<Button Content=\"OK\" />")]
    [InlineData("xaml", "<Button Content=\"OK\" />")]
    public void FencedCSharpAndXaml_AreColoured(
        string language,
        string code)
    {
        var block = Assert.Single(Render($"```{language}\n{code}\n```").Blocks.OfType<Paragraph>());

        var colours = ColouredRuns(block).Select(run => run.Color).Distinct().Count();
        Assert.True(colours >= 3, $"expected the {language} code in several colours, got {colours}");
    }

    [StaTheory]
    [InlineData(ThemeMode.Light, "Light.Blue")]
    [InlineData(ThemeMode.Dark, "Dark.Blue")]
    public void FencedCSharp_IsColouredForTheThemeMode_AndStaysReadable(
        ThemeMode themeMode,
        string theme)
    {
        var background = BrushColor(LoadTheme(theme), "AtcApps.Brushes.ThemeBackground2");

        var document = SampleMarkdownRenderer.Render(
            "```csharp\nvar answer = 42; // comment\n```",
            new SampleMarkdownOptions { ThemeMode = themeMode });

        var runs = ColouredRuns(Assert.Single(document.Blocks.OfType<Paragraph>()));
        var keyword = runs.First(run => run.Text == "var").Color;
        var comment = runs.First(run => run.Text.StartsWith("//", StringComparison.Ordinal)).Color;
        Assert.NotEqual(keyword, comment);
        Assert.True(
            themeMode == ThemeMode.Light ? Luminance(keyword) < 0.4 : Luminance(keyword) > 0.4,
            $"{theme}: the keyword colour {keyword} does not suit the background");

        foreach (var (text, color) in runs)
        {
            Assert.True(
                ContrastRatio(color, background) >= 3,
                $"{theme}: '{text}' in {color} on {background} has contrast {ContrastRatio(color, background):F2}");
        }
    }

    [StaFact]
    public void InlineCode_IsACodeSpan()
    {
        var run = Assert.Single(Descendants(Render("Call `Show()` now.")).OfType<Run>(), run => run.Text == "Show()");

        Assert.Equal("CodeSpan", run.Tag);
    }

    [StaFact]
    public void Quote_IsABlockquoteSection()
    {
        var section = Assert.Single(Render("> **Note:** read this").Blocks.OfType<Section>());

        Assert.Equal("Blockquote", section.Tag);
        Assert.Equal("Note: read this", TextOf(section));
    }

    [StaFact]
    public void Lists_AreBulletedAndNumbered_AndTaskItemsShowTheirState()
    {
        var lists = Render("- one\n- two\n\n3. three\n4. four\n\n- [x] done\n- [ ] open").Blocks.OfType<List>().ToList();

        Assert.Equal(3, lists.Count);
        Assert.Equal(TextMarkerStyle.Disc, lists[0].MarkerStyle);
        Assert.Equal(new[] { "one", "two" }, lists[0].ListItems.Select(RunText), StringComparer.Ordinal);
        Assert.Equal(TextMarkerStyle.Decimal, lists[1].MarkerStyle);
        Assert.Equal(3, lists[1].StartIndex);
        Assert.Equal(new[] { "\u2611 done", "\u2610 open" }, lists[2].ListItems.Select(RunText), StringComparer.Ordinal);
    }

    [StaFact]
    public void ThematicBreak_IsARule()
    {
        var rule = Assert.Single(Render("above\n\n---\n\nbelow").Blocks.OfType<BlockUIContainer>());

        Assert.Equal("RuleSingle", rule.Tag);
    }

    [StaFact]
    public void Emphasis_IsBoldItalicOrStruckThrough()
    {
        var elements = Descendants(Render("**bold** *italic* ~~gone~~")).ToList();

        Assert.Contains(elements, element => element is Bold bold && TextOf(bold) == "bold");
        Assert.Contains(elements, element => element is Italic italic && TextOf(italic) == "italic");
        Assert.Contains(
            elements,
            element => element is Span span &&
                       span.TextDecorations == TextDecorations.Strikethrough &&
                       TextOf(span) == "gone");
    }

    [StaFact]
    public void WebLink_IsOpenedThroughTheOptions()
    {
        var opened = new List<Uri>();

        var document = SampleMarkdownRenderer.Render(
            "See [the docs](https://example.com/docs) and https://example.com/auto.",
            new SampleMarkdownOptions { OpenWebLink = opened.Add });

        var links = Descendants(document).OfType<Hyperlink>().ToList();
        Assert.Equal(2, links.Count);
        Click(links[0]);
        Click(links[1]);
        Assert.Equal(
            [new Uri("https://example.com/docs"), new Uri("https://example.com/auto")],
            opened);
    }

    [StaTheory]
    [InlineData("[run](javascript:alert(1))")]
    [InlineData("[file](file:///C:/Windows/notepad.exe)")]
    [InlineData("[missing](NotThere_Readme.md)")]
    public void LinkThatCanNotBeFollowed_IsPlainText(string markdown)
    {
        var document = Render(markdown);

        Assert.DoesNotContain(Descendants(document), element => element is Hyperlink);
        Assert.False(string.IsNullOrWhiteSpace(TextOf(document)));
    }

    [StaFact]
    public void AnchorLink_ScrollsToItsHeading()
    {
        var scrolledTo = new List<FrameworkContentElement>();

        var document = SampleMarkdownRenderer.Render(
            "[Go](#getting-started)\n\n[Nowhere](#no-such-heading)\n\n## Getting started\n\nText",
            new SampleMarkdownOptions { ScrollTo = scrolledTo.Add });

        var links = Descendants(document).OfType<Hyperlink>().ToList();
        Click(links[0]);
        Click(links[1]);
        var heading = Assert.Single(scrolledTo);
        Assert.Equal("Getting started", TextOf((TextElement)heading));
    }

    [StaFact]
    public void RelativeMarkdownLink_ToAnExistingFile_IsOpenedWithItsAnchor()
    {
        using var folder = new TemporaryFolder();
        var other = folder.Write(Path.Combine("Sub", "Other_Readme.md"), "# Other");
        var opened = new List<(string Path, string? Anchor)>();

        var document = SampleMarkdownRenderer.Render(
            "[Other](Sub/Other_Readme.md#usage) and [same](Sub/Other_Readme.md)",
            new SampleMarkdownOptions
            {
                BaseFolder = folder.Path,
                OpenMarkdownFile = (path, anchor) => opened.Add((path, anchor)),
            });

        foreach (var link in Descendants(document).OfType<Hyperlink>().ToList())
        {
            Click(link);
        }

        Assert.Equal([(other, "usage"), (other, (string?)null)], opened);
    }

    [StaFact]
    public void LocalPicture_IsShown_AndAWebPictureShowsItsAlternativeText()
    {
        using var folder = new TemporaryFolder();
        folder.WritePng(Path.Combine("Assets", "dot.png"));

        var document = SampleMarkdownRenderer.Render(
            "![dot](Assets/dot.png) ![badge](https://img.example.com/badge.svg)",
            new SampleMarkdownOptions { BaseFolder = folder.Path });

        var image = Assert.Single(Descendants(document).OfType<InlineUIContainer>()).Child;
        Assert.NotNull(Assert.IsType<Image>(image).Source);
        Assert.Contains("badge", TextOf(document), StringComparison.Ordinal);
    }

    [StaFact]
    public void EveryReadme_Renders()
    {
        var root = RepositoryRoot.Path;
        var files = new[] { "docs", "src", "sample" }
            .Select(folder => Path.Combine(root, folder))
            .Where(Directory.Exists)
            .SelectMany(folder => Directory.EnumerateFiles(folder, "*Readme.md", SearchOption.AllDirectories))
            .Where(file => !file.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase) &&
                           !file.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase))
            .ToList();

        Assert.True(files.Count > 100, $"expected the repository's readmes, found {files.Count}");

        foreach (var file in files)
        {
            var markdown = File.ReadAllText(file);

            foreach (var themeMode in new[] { ThemeMode.Light, ThemeMode.Dark })
            {
                var document = SampleMarkdownRenderer.Render(
                    markdown,
                    new SampleMarkdownOptions { ThemeMode = themeMode, BaseFolder = Path.GetDirectoryName(file) });

                Assert.True(
                    string.IsNullOrWhiteSpace(markdown) || document.Blocks.Count > 0,
                    $"{file} rendered nothing");
            }
        }
    }

    private static FlowDocument Render(string? markdown)
        => SampleMarkdownRenderer.Render(markdown, new SampleMarkdownOptions());

    private static void Click(Hyperlink link)
        => link.RaiseEvent(new RoutedEventArgs(Hyperlink.ClickEvent, link));

    private static string TextOf(TextElement element)
        => new TextRange(element.ContentStart, element.ContentEnd).Text.Trim();

    private static string TextOf(FlowDocument document)
        => new TextRange(document.ContentStart, document.ContentEnd).Text;

    /// <summary>
    /// A list item's text range starts with its marker; its runs hold only its own text.
    /// </summary>
    private static string RunText(ListItem item)
        => string.Concat(Descendants(item).OfType<Run>().Select(run => run.Text)).Trim();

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

    private static List<(string Text, Color Color)> ColouredRuns(
        Paragraph block)
        => Descendants(block)
            .OfType<Run>()
            .Where(run => !string.IsNullOrWhiteSpace(run.Text) && run.Foreground is SolidColorBrush)
            .Select(run => (run.Text.Trim(), ((SolidColorBrush)run.Foreground).Color))
            .ToList();

    private static ResourceDictionary LoadTheme(string theme)
    {
        // The theme dictionaries use the StaticResource markup type from Atc.Wpf.
        _ = typeof(Atc.Wpf.MarkupExtensions.StaticResourceExtension).Assembly;
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
        return new ResourceDictionary
        {
            Source = new Uri($"pack://application:,,,/Atc.Wpf.Theming;component/Styles/Themes/{theme}.xaml", UriKind.Absolute),
        };
    }

    private static Color BrushColor(
        ResourceDictionary resources,
        string key)
        => Assert.IsType<SolidColorBrush>(resources[key]).Color;

    /// <summary>
    /// WCAG 2 contrast ratio between two opaque sRGB colours (1 = identical, 21 = black on white).
    /// </summary>
    private static double ContrastRatio(
        Color first,
        Color second)
    {
        var a = RelativeLuminance(first);
        var b = RelativeLuminance(second);
        return (System.Math.Max(a, b) + 0.05) / (System.Math.Min(a, b) + 0.05);
    }

    private static double RelativeLuminance(Color color)
        => (0.2126 * Linear(color.R)) + (0.7152 * Linear(color.G)) + (0.0722 * Linear(color.B));

    private static double Linear(byte channel)
    {
        var value = channel / 255d;
        return value <= 0.04045
            ? value / 12.92
            : System.Math.Pow((value + 0.055) / 1.055, 2.4);
    }

    private static double Luminance(Color color)
        => ((0.2126 * color.R) + (0.7152 * color.G) + (0.0722 * color.B)) / 255d;

    private sealed class TemporaryFolder : IDisposable
    {
        public TemporaryFolder()
        {
            Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "AtcMarkdown-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path);
        }

        public string Path { get; }

        public string Write(
            string relativePath,
            string text)
        {
            var path = System.IO.Path.Combine(Path, relativePath);
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path)!);
            File.WriteAllText(path, text);
            return path;
        }

        public void WritePng(string relativePath)
        {
            var path = System.IO.Path.Combine(Path, relativePath);
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path)!);
            var bitmap = BitmapSource.Create(2, 2, 96, 96, PixelFormats.Bgra32, palette: null, new byte[16], 8);
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bitmap));
            using var stream = File.Create(path);
            encoder.Save(stream);
        }

        public void Dispose()
        {
            try
            {
                Directory.Delete(Path, recursive: true);
            }
            catch (IOException)
            {
                // A picture still being read keeps its file; the folder is in the temp folder.
            }
        }
    }
}