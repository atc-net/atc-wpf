namespace Atc.Wpf.Documents.TextFormatters.SourceCode.Format;

/// <summary>
/// XML tokenizer, tokens are designed to match Visual Studio syntax highlighting.
/// </summary>
internal sealed class XmlTokenizer
{
    private string input = string.Empty;
    private int position;
    private XmlTokenizerMode mode = XmlTokenizerMode.OutsideElement;

    /// <summary>
    /// Gets the remaining text.
    /// </summary>
    /// <value>
    /// The remaining text.
    /// </value>
    public string RemainingText => input.Substring(position);

    public static List<XmlToken> Tokenize(string input)
    {
        var tokenizerMode = XmlTokenizerMode.OutsideElement;
        var tokenizer = new XmlTokenizer();
        return tokenizer.Tokenize(input, ref tokenizerMode);
    }

    public List<XmlToken> Tokenize(
        string inputValue,
        ref XmlTokenizerMode tokenizerMode)
    {
        input = inputValue;
        mode = tokenizerMode;
        position = 0;
        var result = Tokenize();
        return result;
    }

    private List<XmlToken> Tokenize()
    {
        var list = new List<XmlToken>();
        XmlToken token;

        do
        {
            var startPosition = position;
            var startMode = mode;
            token = NextToken();

            // Every step reads text or moves to a mode that does; one that does neither would never end.
            if (token.Kind != XmlTokenKind.Eof &&
                position == startPosition &&
                mode == startMode)
            {
                throw new InvalidOperationException($"The XML tokenizer stopped at position {position} in mode {mode}.");
            }

            list.Add(token);
        }
        while (token.Kind != XmlTokenKind.Eof);

        return list;
    }

    private XmlToken NextToken()
    {
        if (position >= input.Length)
        {
            return new XmlToken(XmlTokenKind.Eof, 0);
        }

        var token = mode switch
        {
            XmlTokenizerMode.AfterAttributeEquals => TokenizeAttributeValue(),
            XmlTokenizerMode.AfterAttributeName => TokenizeAfterAttributeName(),
            XmlTokenizerMode.AfterOpen => TokenizeName(XmlTokenKind.ElementName, XmlTokenizerMode.InsideElement),
            XmlTokenizerMode.InsideCData => TokenizeInsideCData(),
            XmlTokenizerMode.InsideComment => TokenizeInsideComment(),
            XmlTokenizerMode.InsideElement => TokenizeInsideElement(),
            XmlTokenizerMode.InsideProcessingInstruction => TokenizeInsideProcessingInstruction(),
            XmlTokenizerMode.OutsideElement => TokenizeOutsideElement(),
            _ => new XmlToken(XmlTokenKind.Eof, 0),
        };

        return token;
    }

    private static bool IsNameCharacter(char character)
    {
        // XML rule: Letter | Digit | '.' | '-' | '_' | ':' | CombiningChar | Extender
        var result = char.IsLetterOrDigit(character) || character == '.' || character == '-' || character == '_' || character == ':';
        return result;
    }

    private XmlToken TokenizeAfterAttributeName()
    {
        if (char.IsWhiteSpace(input[position]))
        {
            return TokenizeElementWhitespace();
        }

        // An attribute without "=" has no value: what follows belongs to the element.
        if (input[position] != '=')
        {
            mode = XmlTokenizerMode.InsideElement;
            return TokenizeInsideElement();
        }

        return TokenizeSimple("=", XmlTokenKind.Equals, XmlTokenizerMode.AfterAttributeEquals);
    }

    private XmlToken TokenizeAttributeValue()
    {
        if (char.IsWhiteSpace(input[position]))
        {
            return TokenizeElementWhitespace();
        }

        int end;
        var quote = input[position];
        if (quote is '"' or '\'')
        {
            // A value without its closing quote runs to the end of the text.
            var closePosition = input.IndexOf(quote, position + 1);
            end = closePosition < 0
                ? input.Length
                : closePosition + 1;
        }
        else
        {
            // A value without quotes runs to the next space or the end of the element.
            end = position;
            while (end < input.Length &&
                   !char.IsWhiteSpace(input[end]) &&
                   input[end] != '>' &&
                   !(input[end] == '/' && end + 1 < input.Length && input[end + 1] == '>'))
            {
                end++;
            }
        }

        var token = new XmlToken(XmlTokenKind.AttributeValue, end - position);
        position = end;
        mode = XmlTokenizerMode.InsideElement;
        return token;
    }

    private XmlToken TokenizeName(
        XmlTokenKind kind,
        XmlTokenizerMode nextMode)
    {
        int i;
        for (i = position; i < input.Length; i++)
        {
            if (!IsNameCharacter(input[i]))
            {
                break;
            }
        }

        var token = new XmlToken(kind, i - position);
        mode = nextMode;
        position = i;
        return token;
    }

    private XmlToken TokenizeElementWhitespace()
    {
        int i;
        for (i = position; i < input.Length; i++)
        {
            if (!char.IsWhiteSpace(input[i]))
            {
                break;
            }
        }

        var token = new XmlToken(XmlTokenKind.ElementWhitespace, i - position);
        position = i;
        return token;
    }

    private bool StartsWith(string text)
    {
        if (position + text.Length > input.Length)
        {
            return false;
        }

        return input.Substring(position, text.Length) == text;
    }

    private XmlToken TokenizeInsideElement()
    {
        if (char.IsWhiteSpace(input[position]))
        {
            return TokenizeElementWhitespace();
        }

        if (StartsWith("/>"))
        {
            return TokenizeSimple("/>", XmlTokenKind.SelfClose, XmlTokenizerMode.OutsideElement);
        }

        if (StartsWith(">"))
        {
            return TokenizeSimple(">", XmlTokenKind.Close, XmlTokenizerMode.OutsideElement);
        }

        // A character no name starts with, such as a stray quote, is taken alone.
        return IsNameCharacter(input[position])
            ? TokenizeName(XmlTokenKind.AttributeName, XmlTokenizerMode.AfterAttributeName)
            : TokenizeSimple(input[position].ToString(), XmlTokenKind.TextContent, XmlTokenizerMode.InsideElement);
    }

    private XmlToken TokenizeText()
    {
        int i;
        for (i = position; i < input.Length; i++)
        {
            if (input[i] == '<' || input[i] == '&')
            {
                break;
            }
        }

        var token = new XmlToken(XmlTokenKind.TextContent, i - position);
        position = i;
        return token;
    }

    private XmlToken TokenizeOutsideElement()
    {
        if (position >= input.Length)
        {
            return new XmlToken(XmlTokenKind.Eof, 0);
        }

        return input[position] switch
        {
            '<' => TokenizeOpen(),
            '&' => TokenizeEntity(),
            _ => TokenizeText(),
        };
    }

    private XmlToken TokenizeSimple(
        string text,
        XmlTokenKind kind,
        XmlTokenizerMode nextMode)
    {
        var token = new XmlToken(kind, text.Length);
        position += text.Length;
        mode = nextMode;
        return token;
    }

    private XmlToken TokenizeOpen()
    {
        if (StartsWith("<!--"))
        {
            return TokenizeSimple("<!--", XmlTokenKind.CommentBegin, XmlTokenizerMode.InsideComment);
        }

        if (StartsWith("<![CDATA["))
        {
            return TokenizeSimple("<![CDATA[", XmlTokenKind.CDataBegin, XmlTokenizerMode.InsideCData);
        }

        if (StartsWith("<?"))
        {
            return TokenizeSimple("<?", XmlTokenKind.OpenProcessingInstruction, XmlTokenizerMode.InsideProcessingInstruction);
        }

        return StartsWith("</")
            ? TokenizeSimple("</", XmlTokenKind.OpenClose, XmlTokenizerMode.AfterOpen)
            : TokenizeSimple("<", XmlTokenKind.Open, XmlTokenizerMode.AfterOpen);
    }

    private XmlToken TokenizeEntity()
    {
        // An entity is & with a name or a number and ;, such as &amp; or &#160;. An & without one is text.
        var end = position + 1;
        while (end < input.Length &&
               (char.IsLetterOrDigit(input[end]) || input[end] == '#'))
        {
            end++;
        }

        if (end == position + 1 ||
            end >= input.Length ||
            input[end] != ';')
        {
            return TokenizeSimple("&", XmlTokenKind.TextContent, XmlTokenizerMode.OutsideElement);
        }

        var token = new XmlToken(XmlTokenKind.Entity, end + 1 - position);
        position = end + 1;
        return token;
    }

    private XmlToken TokenizeInsideProcessingInstruction()
    {
        var index = input.IndexOf("?>", position, StringComparison.Ordinal);
        if (position == index)
        {
            position += "?>".Length;
            mode = XmlTokenizerMode.OutsideElement;
            return new XmlToken(XmlTokenKind.CloseProcessingInstruction, "?>".Length);
        }

        // Without its end, the rest of the text belongs to it.
        if (index < 0)
        {
            index = input.Length;
        }

        var token = new XmlToken(XmlTokenKind.TextContent, index - position);
        position = index;
        return token;
    }

    private XmlToken TokenizeInsideCData()
    {
        var index = input.IndexOf("]]>", position, StringComparison.Ordinal);
        if (position == index)
        {
            position += "]]>".Length;
            mode = XmlTokenizerMode.OutsideElement;
            return new XmlToken(XmlTokenKind.CDataEnd, "]]>".Length);
        }

        // Without its end, the rest of the text belongs to it.
        if (index < 0)
        {
            index = input.Length;
        }

        var token = new XmlToken(XmlTokenKind.TextContent, index - position);
        position = index;
        return token;
    }

    private XmlToken TokenizeInsideComment()
    {
        var index = input.IndexOf("-->", position, StringComparison.Ordinal);
        if (position == index)
        {
            position += "-->".Length;
            mode = XmlTokenizerMode.OutsideElement;
            return new XmlToken(XmlTokenKind.CommentEnd, "-->".Length);
        }

        // Without its end, the rest of the text belongs to it.
        if (index < 0)
        {
            index = input.Length;
        }

        var token = new XmlToken(XmlTokenKind.CommentText, index - position);
        position = index;
        return token;
    }
}