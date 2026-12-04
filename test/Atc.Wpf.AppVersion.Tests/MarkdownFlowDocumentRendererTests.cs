namespace Atc.Wpf.AppVersion.Tests;

public sealed class MarkdownFlowDocumentRendererTests
{
    [StaFact]
    public void Render_EmptyText_GivesAnEmptyDocument()
        => MarkdownFlowDocumentRenderer.Render("  ").Blocks.Should().BeEmpty();

    [StaFact]
    public void Render_MapsTheBlocks()
    {
        // Arrange
        const string markdown = """
            # Title

            Some **bold**, *italic*, ~~gone~~ and `code`.

            * one
            * two

            1. first
            2. second

            > quoted

            ```
            var x = 1;
            ```

            ---
            """;

        // Act
        var document = MarkdownFlowDocumentRenderer.Render(markdown);

        // Assert
        var blocks = document.Blocks.ToList();
        blocks[0].Should().BeOfType<Paragraph>().Which.FontSize.Should().Be(20);
        var paragraph = blocks[1].Should().BeOfType<Paragraph>().Subject;
        paragraph.Inlines.OfType<Bold>().Should().ContainSingle();
        paragraph.Inlines.OfType<Italic>().Should().ContainSingle();
        paragraph.Inlines.OfType<Span>().Should().Contain(span => span.TextDecorations == TextDecorations.Strikethrough);
        blocks[2].Should().BeOfType<List>().Which.MarkerStyle.Should().Be(TextMarkerStyle.Disc);
        blocks[3].Should().BeOfType<List>().Which.MarkerStyle.Should().Be(TextMarkerStyle.Decimal);
        blocks[4].Should().BeOfType<Section>();
        blocks[5].Should().BeOfType<Paragraph>().Which.FontFamily.Source.Should().Contain("Consolas");
        blocks.Should().HaveCount(7);

        var text = MarkdownFlowDocumentRenderer.GetText(document);
        text.Should().Contain("Title").And.Contain("bold").And.Contain("var x = 1;").And.Contain("second");
    }

    [StaFact]
    public void Render_RecordedReleaseNotes_MakesLinksClickable()
    {
        // Arrange
        var release = GitHubReleaseJson.ParseLatest(TestDataFiles.Read("video-surveillance-latest.json"), includePrereleases: false)!;
        var clicked = new List<Uri>();

        // Act
        var document = MarkdownFlowDocumentRenderer.Render(release.ReleaseNotes, clicked.Add);

        // Assert
        var hyperlinks = FindHyperlinks(document).ToList();
        hyperlinks.Should().NotBeEmpty();
        hyperlinks[0].NavigateUri!.AbsoluteUri.Should().StartWith("https://github.com/atc-net-apps/atc-soft-video-surveillance/compare/");
        hyperlinks[0].DoClick();
        clicked.Should().ContainSingle();
        MarkdownFlowDocumentRenderer.GetText(document).Should().Contain("New features").And.Contain("Bug fixes");
    }

    [StaFact]
    public void Render_BareUrlsBecomeLinks_AndUnsafeLinksStayText()
    {
        // Act
        var document = MarkdownFlowDocumentRenderer.Render("See https://example.com and [x](javascript:alert(1)) <b>html</b>");

        // Assert
        FindHyperlinks(document).Select(link => link.NavigateUri!.Host).Should().Equal("example.com");
        MarkdownFlowDocumentRenderer.GetText(document).Should().Contain("x").And.NotContain("<b>");
    }

    private static IEnumerable<Hyperlink> FindHyperlinks(FlowDocument document)
    {
        var position = document.ContentStart;
        while (position is not null && position.CompareTo(document.ContentEnd) < 0)
        {
            if (position.GetPointerContext(LogicalDirection.Forward) == TextPointerContext.ElementStart &&
                position.GetAdjacentElement(LogicalDirection.Forward) is Hyperlink hyperlink)
            {
                yield return hyperlink;
            }

            position = position.GetNextContextPosition(LogicalDirection.Forward);
        }
    }
}