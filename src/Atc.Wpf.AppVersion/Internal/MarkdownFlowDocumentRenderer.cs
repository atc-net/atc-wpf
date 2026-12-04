using MarkdownBlock = Markdig.Syntax.Block;
using MarkdownInline = Markdig.Syntax.Inlines.Inline;
using WpfBlock = System.Windows.Documents.Block;
using WpfInline = System.Windows.Documents.Inline;
using WpfList = System.Windows.Documents.List;

namespace Atc.Wpf.AppVersion.Internal;

/// <summary>
/// Turns release notes written in markdown into a <see cref="FlowDocument"/>: headings, paragraphs, bullet and
/// numbered lists, quotes, code blocks, horizontal rules, bold, italic, strikethrough, inline code and links
/// (also bare URLs). HTML is dropped; images show their alternative text.
/// </summary>
internal static class MarkdownFlowDocumentRenderer
{
    private const string TextBrushKey = "AtcApps.Brushes.Text";
    private const string AccentBrushKey = "AtcApps.Brushes.Accent";
    private const string CodeBackgroundBrushKey = "AtcApps.Brushes.ThemeBackground2";
    private const string QuoteBrushKey = "AtcApps.Brushes.Gray5";

    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder()
        .UseEmphasisExtras()
        .UseAutoLinks()
        .Build();

    private static readonly FontFamily CodeFontFamily = new("Cascadia Mono, Consolas, Courier New");

    /// <summary>
    /// Renders <paramref name="markdown"/>; an empty document for empty text.
    /// </summary>
    /// <param name="markdown">The markdown text.</param>
    /// <param name="onLinkClicked">Called when a link is clicked; <see langword="null"/> opens it in the browser.</param>
    public static FlowDocument Render(
        string? markdown,
        Action<Uri>? onLinkClicked = null)
    {
        var document = new FlowDocument
        {
            PagePadding = new Thickness(0),
            FontSize = 13,
            TextAlignment = TextAlignment.Left,
        };

        document.SetResourceReference(TextElement.ForegroundProperty, TextBrushKey);
        document.SetResourceReference(FlowDocument.FontFamilyProperty, SystemFonts.MessageFontFamilyKey);

        if (string.IsNullOrWhiteSpace(markdown))
        {
            return document;
        }

        var context = new RenderContext(onLinkClicked ?? (uri => UrlLauncher.TryOpen(uri)));
        var parsed = Markdown.Parse(markdown, Pipeline);
        foreach (var block in parsed)
        {
            AddBlock(document.Blocks, block, context);
        }

        return document;
    }

    /// <summary>
    /// Gets the plain text of a rendered document, e.g. for tests and copying.
    /// </summary>
    public static string GetText(FlowDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);

        return new TextRange(document.ContentStart, document.ContentEnd).Text.Trim();
    }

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
            case ListBlock list:
                blocks.Add(CreateList(list, context));
                break;
            case QuoteBlock quote:
                blocks.Add(CreateQuote(quote, context));
                break;
            case CodeBlock code:
                blocks.Add(CreateCodeBlock(code));
                break;
            case ThematicBreakBlock:
                blocks.Add(CreateRule());
                break;
            case HtmlBlock:
                break;
            case ContainerBlock container:
                foreach (var child in container)
                {
                    AddBlock(blocks, child, context);
                }

                break;
            case LeafBlock leaf when leaf.Inline is not null:
                blocks.Add(CreateParagraph(leaf.Inline, context));
                break;
        }
    }

    private static Paragraph CreateHeading(
        HeadingBlock heading,
        RenderContext context)
    {
        var paragraph = CreateParagraph(heading.Inline, context);
        paragraph.FontWeight = FontWeights.SemiBold;
        paragraph.FontSize = heading.Level switch
        {
            1 => 20,
            2 => 17,
            3 => 15,
            _ => 13,
        };
        paragraph.Margin = new Thickness(0, 10, 0, 4);
        return paragraph;
    }

    private static Paragraph CreateParagraph(
        ContainerInline? inline,
        RenderContext context)
    {
        var paragraph = new Paragraph
        {
            Margin = new Thickness(0, 0, 0, 6),
        };

        if (inline is not null)
        {
            AddInlines(paragraph.Inlines, inline, context);
        }

        return paragraph;
    }

    private static WpfList CreateList(
        ListBlock list,
        RenderContext context)
    {
        var result = new WpfList
        {
            MarkerStyle = list.IsOrdered ? TextMarkerStyle.Decimal : TextMarkerStyle.Disc,
            Margin = new Thickness(0, 0, 0, 6),
            Padding = new Thickness(20, 0, 0, 0),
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

            foreach (var paragraph in item.Blocks.OfType<Paragraph>())
            {
                paragraph.Margin = new Thickness(0, 0, 0, 2);
            }

            result.ListItems.Add(item);
        }

        return result;
    }

    private static Section CreateQuote(
        QuoteBlock quote,
        RenderContext context)
    {
        var section = new Section
        {
            BorderThickness = new Thickness(3, 0, 0, 0),
            Padding = new Thickness(10, 0, 0, 0),
            Margin = new Thickness(0, 0, 0, 6),
        };

        section.SetResourceReference(WpfBlock.BorderBrushProperty, QuoteBrushKey);

        foreach (var child in quote)
        {
            AddBlock(section.Blocks, child, context);
        }

        return section;
    }

    private static Paragraph CreateCodeBlock(CodeBlock code)
    {
        var paragraph = new Paragraph(new Run(code.Lines.ToString().TrimEnd()))
        {
            FontFamily = CodeFontFamily,
            Padding = new Thickness(8, 6, 8, 6),
            Margin = new Thickness(0, 0, 0, 6),
        };

        paragraph.SetResourceReference(TextElement.BackgroundProperty, CodeBackgroundBrushKey);
        return paragraph;
    }

    private static Paragraph CreateRule()
    {
        var paragraph = new Paragraph
        {
            BorderThickness = new Thickness(0, 0, 0, 1),
            Margin = new Thickness(0, 4, 0, 8),
            FontSize = 2,
        };

        paragraph.SetResourceReference(WpfBlock.BorderBrushProperty, QuoteBrushKey);
        return paragraph;
    }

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
                var run = new Run(code.Content)
                {
                    FontFamily = CodeFontFamily,
                };
                run.SetResourceReference(TextElement.BackgroundProperty, CodeBackgroundBrushKey);
                return run;
            case LineBreakInline lineBreak:
                return lineBreak.IsHard
                    ? new LineBreak()
                    : new Run(" ");
            case HtmlEntityInline entity:
                return new Run(entity.Transcoded.ToString());
            case AutolinkInline autolink:
                return CreateLink(autolink.Url, [new Run(autolink.Url)], context);
            case LinkInline { IsImage: true } image:
                return new Run(GetPlainText(image));
            case LinkInline link:
                var span = new Span();
                AddInlines(span.Inlines, link, context);
                return CreateLink(link.GetDynamicUrl?.Invoke() ?? link.Url, [span], context);
            case EmphasisInline emphasis:
                return CreateEmphasis(emphasis, context);
            case HtmlInline:
                return null;
            case ContainerInline nested:
                var nestedSpan = new Span();
                AddInlines(nestedSpan.Inlines, nested, context);
                return nestedSpan;
            default:
                return null;
        }
    }

    private static Span CreateEmphasis(
        EmphasisInline emphasis,
        RenderContext context)
    {
        Span span = emphasis.DelimiterChar switch
        {
            '~' => new Span { TextDecorations = TextDecorations.Strikethrough },
            _ when emphasis.DelimiterCount >= 2 => new Bold(),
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
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp))
        {
            var span = new Span();
            span.Inlines.AddRange(content);
            return span;
        }

        var hyperlink = new Hyperlink
        {
            NavigateUri = uri,
            ToolTip = uri.AbsoluteUri,
        };

        hyperlink.Inlines.AddRange(content);
        hyperlink.SetResourceReference(TextElement.ForegroundProperty, AccentBrushKey);
        hyperlink.Click += (_, _) => context.OnLinkClicked(uri);
        return hyperlink;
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

    private sealed record RenderContext(Action<Uri> OnLinkClicked);
}