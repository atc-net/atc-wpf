namespace Atc.Wpf.Tests.Documents.TextFormatters;

public sealed class XmlTokenizerTests
{
    /// <summary>
    /// A readme snippet with "..." for the attributes left out: the dots read as a name without "=", and the
    /// tokenizer went back to the start and added tokens until the memory ran out.
    /// </summary>
    [Fact]
    public void Tokenize_AnAttributeWithoutAValue_EndsAndCoversTheText()
        => AssertEndsAndCovers("<DataGrid atc:DataGridFilter.FilterChanged=\"OnFilterChanged\" ... />");

    [Theory]
    [InlineData("<a b />")]
    [InlineData("<a b=\"c")]
    [InlineData("<a b='c")]
    [InlineData("<a b=c d=e>text</a>")]
    [InlineData("<a b = \"c\" />")]
    [InlineData("<a \"b\">")]
    [InlineData("< >")]
    [InlineData("<<")]
    [InlineData("<a b=>")]
    [InlineData("<!-- a comment without its end")]
    [InlineData("<![CDATA[ without its end")]
    [InlineData("<?xml version=\"1.0\"")]
    [InlineData("a & b")]
    [InlineData("a &amp b")]
    [InlineData("&")]
    public void Tokenize_MalformedXml_EndsAndCoversTheText(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        AssertEndsAndCovers(input);
    }

    /// <summary>
    /// Typed XAML is cut off anywhere: every start of a valid document must tokenize too.
    /// </summary>
    [Fact]
    public void Tokenize_EveryStartOfADocument_EndsAndCoversTheText()
    {
        const string xaml = "<?xml version=\"1.0\"?><!-- c --><a x:b=\"1\" c='2'><![CDATA[d]]>e &amp; f<g h=\"i\" /></a>";

        for (var length = 0; length <= xaml.Length; length++)
        {
            AssertEndsAndCovers(xaml[..length]);
        }
    }

    [Fact]
    public void Tokenize_ATokenLongerThan32767Characters_KeepsItsLength()
    {
        var input = "<!--" + new string('x', 40_000) + "-->";

        var tokens = XmlTokenizer.Tokenize(input);

        Assert.Equal(40_000, tokens.Single(token => token.Kind == XmlTokenKind.CommentText).Length);
    }

    [StaFact]
    public void ColorizeXaml_MalformedXml_KeepsTheText()
    {
        const string text = "<DataGrid atc:DataGridFilter.FilterChanged=\"OnFilterChanged\" ... />";

        var document = XamlFormatter.ColorizeXaml(new FlowDocument(), text, ThemeMode.Light);

        Assert.Equal(text, new TextRange(document.ContentStart, document.ContentEnd).Text.TrimEnd());
    }

    private static void AssertEndsAndCovers(string input)
    {
        // On a thread of its own, so a tokenizer that never ends fails the test instead of hanging the run.
        var tokenize = Task.Run(() => XmlTokenizer.Tokenize(input));

        Assert.True(tokenize.Wait(TimeSpan.FromSeconds(2)), $"tokenizing {input} did not end");

        var tokens = tokenize.Result;
        Assert.Equal(XmlTokenKind.Eof, tokens[^1].Kind);
        Assert.All(tokens, token => Assert.True(token.Length >= 0, $"a token of {input} has the length {token.Length}"));
        Assert.Equal(input.Length, tokens.Sum(token => token.Length));
    }
}