# 📝 Text Formatters

Formatters that put a text into a `FlowDocument` and read it back: as RTF, as plain text, or as JSON, XAML or C# coloured for a light or a dark theme. `RichTextBoxEx` (in `Atc.Wpf.Controls`) uses one to show its `Text`.

## 📍 Namespace

```csharp
using Atc.Wpf.Documents.TextFormatters;
```

```xml
xmlns:atcTextFormatters="clr-namespace:Atc.Wpf.Documents.TextFormatters;assembly=Atc.Wpf"
```

## 🚀 Usage

```xml
<atc:RichTextBoxEx
    IsReadOnly="True"
    Text="{Binding ResponseJson}"
    TextFormatter="{x:Static atcTextFormatters:JsonFormatter.Instance}" />
```

```csharp
var document = new FlowDocument();
JsonFormatter.Instance.SetText(document, json, ThemeMode.Dark);
var shown = JsonFormatter.Instance.GetText(document);
```

## 📋 The formatters

| Formatter | `SetText` shows | `GetText` gives | Shared instance |
|---|---|---|---|
| `RtfFormatter` | RTF as formatted text (the default of `RichTextBoxEx`); an empty text clears the document, and text that is not RTF throws `InvalidDataException` | The document as RTF | `new RtfFormatter()` |
| `PlainTextFormatter` | The text as it is | The document's text | `new PlainTextFormatter()` |
| `JsonFormatter` | JSON indented and coloured; text that is not JSON as plain text | The document's text | `JsonFormatter.Instance` |
| `XamlFormatter` | XAML or XML coloured; malformed or cut-off XML keeps its text | The document's text | `XamlFormatter.Instance` |
| `CSharpFormatter` | C# coloured | The document's text | `CSharpFormatter.Instance` |

`ITextFormatter` is the interface they share:

| Member | Description |
|---|---|
| `SetText(FlowDocument document, string text, ThemeMode themeMode)` | Replaces the document's content with the text; `themeMode` (`Light` or `Dark`) picks the colours |
| `GetText(FlowDocument document)` | Reads the document's content back as a text |

### Notes

- `JsonFormatter.ColorizeJson(document, text, themeMode)` and `XamlFormatter.ColorizeXaml(document, text, themeMode)` colour a document without a formatter instance.
- `SetText` of the coloured formatters sets the document's `PageWidth` to 2500, so long lines are not wrapped.
- `GetText` of a coloured formatter gives the text as shown, such as the JSON with its new indentation, not the text that was set.
- Write your own `ITextFormatter` for another format and set it as `RichTextBoxEx.TextFormatter`.

## 🔗 Related

- **RichTextBoxEx** - A `RichTextBox` with a bindable `Text`: [RichTextBoxEx_Readme.md](../../../Atc.Wpf.Controls/Inputs/RichTextBoxEx_Readme.md)
- **JsonViewer** (`Atc.Wpf.Components`) - JSON as a tree you can fold: [JsonViewer_Readme.md](../../../Atc.Wpf.Components/Viewers/JsonViewer_Readme.md)
