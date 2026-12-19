using CSharpColourer = Atc.Wpf.Documents.TextFormatters.SourceCode.Format.CSharp;
using MarkdownBlock = Markdig.Syntax.Block;
using MarkdownInline = Markdig.Syntax.Inlines.Inline;
using MarkdownTable = Markdig.Extensions.Tables.Table;
using MarkdownTableCell = Markdig.Extensions.Tables.TableCell;
using MarkdownTableColumnAlign = Markdig.Extensions.Tables.TableColumnAlign;
using MarkdownTableRow = Markdig.Extensions.Tables.TableRow;
using WpfInline = System.Windows.Documents.Inline;
using WpfList = System.Windows.Documents.List;
using WpfTable = System.Windows.Documents.Table;
using WpfTableCell = System.Windows.Documents.TableCell;
using WpfTableRow = System.Windows.Documents.TableRow;
using XamlColourer = Atc.Wpf.Documents.TextFormatters.XamlFormatter;

namespace Atc.Wpf.Controls.Sample;

/// <summary>
/// Turns a readme written in markdown into a <see cref="FlowDocument"/> for the sample viewer: headings, paragraphs,
/// lists and task lists, quotes, tables, rules, emphasis, inline code, code blocks (C# and XAML/XML coloured for the
/// theme mode, other languages plain), links and local pictures. Each part carries the tag the markdown style dresses
/// it by (Heading1, CodeBlock, CodeSpan, Blockquote, TableHeader, EvenTableRow, OddTableRow, RuleSingle).
/// HTML is left out, except a &lt;br&gt; line break; a web picture shows its alternative text.
/// </summary>
internal static class SampleMarkdownRenderer
{
    /// <summary>
    /// The headings of each rendered document by their anchor, for a link that opens a readme at a heading.
    /// </summary>
    private static readonly ConditionalWeakTable<FlowDocument, Dictionary<string, Paragraph>> HeadingsByDocument = [];

    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder()
        .UsePipeTables()
        .UseEmphasisExtras()
        .UseAutoLinks()
        .UseTaskLists()
        .UseAutoIdentifiers(AutoIdentifierOptions.GitHub)
        .Build();

    /// <summary>
    /// Renders <paramref name="markdown"/>; an empty document for empty text.
    /// </summary>
    /// <param name="markdown">The markdown text.</param>
    /// <param name="options">How to render it.</param>
    /// <returns>The document.</returns>
    public static FlowDocument Render(
        string? markdown,
        SampleMarkdownOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var document = new FlowDocument();

        if (options.DocumentStyle is not null)
        {
            document.Style = options.DocumentStyle;
        }

        if (string.IsNullOrWhiteSpace(markdown))
        {
            return document;
        }

        var context = new RenderContext(options);

        foreach (var block in Markdown.Parse(markdown, Pipeline))
        {
            AddBlock(document.Blocks, block, context);
        }

        HeadingsByDocument.AddOrUpdate(document, context.Headings);
        return document;
    }

    /// <summary>
    /// Finds the heading of a rendered document by its anchor, as a link to it names it.
    /// </summary>
    /// <param name="document">A document from <see cref="Render"/>.</param>
    /// <param name="anchor">The heading's anchor, without the #.</param>
    /// <returns>The heading, or <see langword="null"/> when the document has no such heading.</returns>
    public static Paragraph? FindHeading(
        FlowDocument document,
        string anchor)
        => HeadingsByDocument.TryGetValue(document, out var headings) &&
           headings.TryGetValue(anchor, out var heading)
            ? heading
            : null;

    private static void AddBlock(
        BlockCollection blocks,
        MarkdownBlock block,
        RenderContext context)
    {
        switch (block)
        {
            case HeadingBlock heading:
                blocks.Add(CreateHeading(heading, context));
                break;
            case ParagraphBlock paragraph:
                blocks.Add(CreateParagraph(paragraph.Inline, context));
                break;
            case MarkdownTable table:
                blocks.Add(CreateTable(table, context));
                break;
            case ListBlock list:
                blocks.Add(CreateList(list, context));
                break;
            case QuoteBlock quote:
                blocks.Add(CreateQuote(quote, context));
                break;
            case CodeBlock code:
                blocks.Add(CreateCodeBlock(code, context.Options.ThemeMode));
                break;
            case ThematicBreakBlock:
                blocks.Add(new BlockUIContainer(new Separator()) { Tag = "RuleSingle" });
                break;
            case HtmlBlock:
                break;
            case ContainerBlock container:
                foreach (var child in container)
                {
                    AddBlock(blocks, child, context);
                }

                break;
            case LeafBlock { Inline: not null } leaf:
                blocks.Add(CreateParagraph(leaf.Inline, context));
                break;
        }
    }

    private static Paragraph CreateHeading(
        HeadingBlock heading,
        RenderContext context)
    {
        var paragraph = CreateParagraph(heading.Inline, context);
        paragraph.Tag = "Heading" + heading.Level.ToString(CultureInfo.InvariantCulture);

        var id = heading.TryGetAttributes()?.Id;
        if (!string.IsNullOrEmpty(id))
        {
            context.Headings.TryAdd(id, paragraph);
        }

        return paragraph;
    }

    private static Paragraph CreateParagraph(
        ContainerInline? inline,
        RenderContext context)
    {
        var paragraph = new Paragraph();

        if (inline is not null)
        {
            AddInlines(paragraph.Inlines, inline, context);
        }

        return paragraph;
    }

    private static WpfTable CreateTable(
        MarkdownTable table,
        RenderContext context)
    {
        var rows = table.OfType<MarkdownTableRow>().ToList();
        var result = new WpfTable();
        var columnCount = rows.Count == 0 ? 0 : rows.Max(row => row.Count);
        for (var i = 0; i < columnCount; i++)
        {
            result.Columns.Add(new TableColumn());
        }

        TableRowGroup? header = null;
        var body = new TableRowGroup();

        foreach (var row in rows)
        {
            var tableRow = new WpfTableRow();
            var columnIndex = 0;

            foreach (var cell in row.OfType<MarkdownTableCell>())
            {
                tableRow.Cells.Add(CreateTableCell(table, cell, columnIndex, context));
                columnIndex += System.Math.Max(1, cell.ColumnSpan);
            }

            if (row.IsHeader)
            {
                header ??= new TableRowGroup { Tag = "TableHeader" };
                header.Rows.Add(tableRow);
            }
            else
            {
                tableRow.Tag = body.Rows.Count % 2 == 0 ? "EvenTableRow" : "OddTableRow";
                body.Rows.Add(tableRow);
            }
        }

        if (header is not null)
        {
            result.RowGroups.Add(header);
        }

        if (body.Rows.Count > 0)
        {
            result.RowGroups.Add(body);
        }

        return result;
    }

    private static WpfTableCell CreateTableCell(
        MarkdownTable table,
        MarkdownTableCell cell,
        int columnIndex,
        RenderContext context)
    {
        var result = new WpfTableCell
        {
            ColumnSpan = System.Math.Max(1, cell.ColumnSpan),
        };

        foreach (var child in cell)
        {
            AddBlock(result.Blocks, child, context);
        }

        var alignment = columnIndex < table.ColumnDefinitions.Count
            ? table.ColumnDefinitions[columnIndex].Alignment
            : null;
        switch (alignment)
        {
            case MarkdownTableColumnAlign.Center:
                result.TextAlignment = TextAlignment.Center;
                break;
            case MarkdownTableColumnAlign.Right:
                result.TextAlignment = TextAlignment.Right;
                break;
            case MarkdownTableColumnAlign.Left:
                result.TextAlignment = TextAlignment.Left;
                break;
        }

        return result;
    }

    private static WpfList CreateList(
        ListBlock list,
        RenderContext context)
    {
        var result = new WpfList
        {
            MarkerStyle = list.IsOrdered ? TextMarkerStyle.Decimal : TextMarkerStyle.Disc,
        };

        if (list.IsOrdered &&
            int.TryParse(list.OrderedStart, NumberStyles.None, CultureInfo.InvariantCulture, out var start) &&
            start > 0)
        {
            result.StartIndex = start;
        }

        foreach (var child in list)
        {
            var item = new ListItem();

            if (child is ContainerBlock container)
            {
                foreach (var itemBlock in container)
                {
                    AddBlock(item.Blocks, itemBlock, context);
                }
            }

            result.ListItems.Add(item);
        }

        return result;
    }

    private static Section CreateQuote(
        QuoteBlock quote,
        RenderContext context)
    {
        var section = new Section { Tag = "Blockquote" };

        foreach (var child in quote)
        {
            AddBlock(section.Blocks, child, context);
        }

        return section;
    }

    private static Paragraph CreateCodeBlock(
        CodeBlock code,
        ThemeMode themeMode)
    {
        var text = code.Lines.ToString().TrimEnd();
        var language = (code as FencedCodeBlock)?.Info?.Trim().ToLowerInvariant();
        var paragraph = language switch
        {
            "csharp" or "cs" or "c#" => TryColour(text, themeMode, ColourCSharp),
            "xml" or "xaml" => TryColour(text, themeMode, ColourXaml),
            _ => null,
        } ?? new Paragraph(new Run(text));

        paragraph.Tag = "CodeBlock";
        return paragraph;
    }

    /// <summary>
    /// A colourer that can't read the code (a snippet, a project file) leaves it plain.
    /// </summary>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Any failure of a colourer leaves the code plain.")]
    private static Paragraph? TryColour(
        string text,
        ThemeMode themeMode,
        Func<string, ThemeMode, Paragraph?> colour)
    {
        try
        {
            var paragraph = colour(text, themeMode);
            if (paragraph is null ||
                !string.Equals(
                    PlainText(paragraph).ReplaceLineEndings("\n"),
                    text.ReplaceLineEndings("\n"),
                    StringComparison.Ordinal))
            {
                return null;
            }

            return paragraph;
        }
        catch (Exception ex)
        {
            Trace.TraceWarning($"A code block could not be coloured: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// The colourer finds a // comment only before a line end: the text gets one, and it is taken off again.
    /// </summary>
    private static Paragraph ColourCSharp(
        string text,
        ThemeMode themeMode)
    {
        var paragraph = new CSharpColourer().FormatCode(text + "\n", themeMode);
        if (paragraph.Inlines.LastInline is Run last &&
            last.Text.EndsWith('\n'))
        {
            last.Text = last.Text[..^1];

            if (last.Text.Length == 0)
            {
                paragraph.Inlines.Remove(last);
            }
        }

        return paragraph;
    }

    private static Paragraph? ColourXaml(
        string text,
        ThemeMode themeMode)
    {
        var scratch = XamlColourer.ColorizeXaml(new FlowDocument(), text, themeMode);
        if (scratch.Blocks.FirstBlock is not Paragraph paragraph)
        {
            return null;
        }

        scratch.Blocks.Remove(paragraph);
        return paragraph;
    }

    private static string PlainText(Paragraph paragraph)
        => string.Concat(paragraph.Inlines.OfType<Run>().Select(run => run.Text));

    private static void AddInlines(
        InlineCollection inlines,
        ContainerInline container,
        RenderContext context)
    {
        foreach (var inline in container)
        {
            var element = CreateInline(inline, context);
            if (element is not null)
            {
                inlines.Add(element);
            }
        }
    }

    private static WpfInline? CreateInline(
        MarkdownInline inline,
        RenderContext context)
    {
        switch (inline)
        {
            case LiteralInline literal:
                return new Run(literal.Content.ToString());
            case CodeInline code:
                return new Run(code.Content) { Tag = "CodeSpan" };
            case LineBreakInline lineBreak:
                return lineBreak.IsHard
                    ? new LineBreak()
                    : new Run(" ");
            case HtmlEntityInline entity:
                return new Run(entity.Transcoded.ToString());
            case TaskList task:
                return new Run(task.Checked ? "☑" : "☐");
            case AutolinkInline autolink:
                return CreateLink(autolink.IsEmail ? null : autolink.Url, [new Run(autolink.Url)], context);
            case LinkInline { IsImage: true } image:
                return CreatePicture(image, context);
            case LinkInline link:
                var span = new Span();
                AddInlines(span.Inlines, link, context);
                return CreateLink(link.GetDynamicUrl?.Invoke() ?? link.Url, [span], context);
            case EmphasisInline emphasis:
                return CreateEmphasis(emphasis, context);
            case HtmlInline html:
                return IsLineBreakTag(html.Tag)
                    ? new LineBreak()
                    : null;
            case ContainerInline nested:
                var nestedSpan = new Span();
                AddInlines(nestedSpan.Inlines, nested, context);
                return nestedSpan;
            default:
                return null;
        }
    }

    private static bool IsLineBreakTag(string? tag)
        => tag is not null &&
           (tag.Equals("<br>", StringComparison.OrdinalIgnoreCase) ||
            tag.Equals("<br/>", StringComparison.OrdinalIgnoreCase) ||
            tag.Equals("<br />", StringComparison.OrdinalIgnoreCase));

    private static Span CreateEmphasis(
        EmphasisInline emphasis,
        RenderContext context)
    {
        Span span = (emphasis.DelimiterChar, emphasis.DelimiterCount) switch
        {
            ('~', >= 2) => new Span { TextDecorations = TextDecorations.Strikethrough },
            ('~', _) => new Span { BaselineAlignment = BaselineAlignment.Subscript },
            ('^', _) => new Span { BaselineAlignment = BaselineAlignment.Superscript },
            ('+', _) => new Span { TextDecorations = TextDecorations.Underline },
            ('=', _) => new Span(),
            (_, >= 2) => new Bold(),
            _ => new Italic(),
        };

        AddInlines(span.Inlines, emphasis, context);
        return span;
    }

    private static WpfInline CreateLink(
        string? url,
        IEnumerable<WpfInline> content,
        RenderContext context)
    {
        var target = SampleMarkdownLink.Resolve(url, context.Options.BaseFolder);
        if (target is null)
        {
            var span = new Span();
            span.Inlines.AddRange(content);
            return span;
        }

        var hyperlink = new Hyperlink { ToolTip = target.Description };
        hyperlink.Inlines.AddRange(content);
        hyperlink.Click += (_, _) => Follow(target, context);
        return hyperlink;
    }

    private static void Follow(
        SampleMarkdownLink target,
        RenderContext context)
    {
        switch (target)
        {
            case { WebUri: { } uri }:
                context.Options.OpenWebLink(uri);
                break;
            case { MarkdownFile: { } path }:
                context.Options.OpenMarkdownFile(path, target.Anchor);
                break;
            case { Anchor: { } anchor } when context.Headings.TryGetValue(anchor, out var heading):
                context.Options.ScrollTo(heading);
                break;
        }
    }

    private static WpfInline CreatePicture(
        LinkInline image,
        RenderContext context)
    {
        var alternativeText = GetPlainText(image);
        var path = SampleMarkdownLink.ResolveLocalFile(image.Url, context.Options.BaseFolder);
        var picture = path is null
            ? null
            : BitmapImageFactory.TryCreateFromFile(path);

        return picture is null
            ? new Run(alternativeText)
            : new InlineUIContainer(new Image
            {
                Source = picture,
                Stretch = Stretch.None,
                ToolTip = string.IsNullOrEmpty(alternativeText) ? null : alternativeText,
            });
    }

    private static string GetPlainText(ContainerInline container)
    {
        var builder = new StringBuilder();

        foreach (var inline in container)
        {
            switch (inline)
            {
                case LiteralInline literal:
                    builder.Append(literal.Content.ToString());
                    break;
                case CodeInline code:
                    builder.Append(code.Content);
                    break;
                case ContainerInline nested:
                    builder.Append(GetPlainText(nested));
                    break;
            }
        }

        return builder.ToString();
    }

    private sealed class RenderContext(SampleMarkdownOptions options)
    {
        public SampleMarkdownOptions Options { get; } = options;

        /// <summary>
        /// Headings by their anchor, filled while rendering; a link may come before its heading.
        /// </summary>
        public Dictionary<string, Paragraph> Headings { get; } = new(StringComparer.Ordinal);
    }
}