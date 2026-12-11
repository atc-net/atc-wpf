namespace Atc.Wpf.Controls.Tests.Inputs;

/// <summary>
/// The number pattern a box parses typed text with follows the separators of the culture in use, also when only
/// the box's <see cref="FrameworkElement.Language"/> changes.
/// </summary>
public sealed class NumericBoxNumberPatternTests : IDisposable
{
    private const string TemplateXaml =
        "<ControlTemplate " +
        "xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" " +
        "xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\">" +
        "<Grid>" +
        "<TextBox x:Name=\"PART_TextBox\" />" +
        "<RepeatButton x:Name=\"PART_NumericUpButton\" />" +
        "<RepeatButton x:Name=\"PART_NumericDownButton\" />" +
        "</Grid>" +
        "</ControlTemplate>";

    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void Language_ChangedAfterTyping_ParsesWithTheNewGroupSeparator()
    {
        var (sut, textBox) = CreateTemplated();
        sut.Language = XmlLanguage.GetLanguage("en-US");
        TypeText(textBox, "1.5");
        Assert.Equal(1.5d, sut.Value);

        sut.Language = XmlLanguage.GetLanguage("de-CH");
        var groupSeparator = CultureInfo.GetCultureInfo("de-CH").NumberFormat.NumberGroupSeparator;
        Assert.False(string.Equals(",", groupSeparator, StringComparison.Ordinal));
        textBox.Text = string.Empty;
        TypeText(textBox, $"1{groupSeparator}234.5");

        Assert.Equal(1234.5d, sut.Value);
    }

    [StaFact]
    public void Boxes_WithTheSameSeparators_ShareOnePattern()
    {
        var first = new NumericBox { Culture = CultureInfo.GetCultureInfo("da-DK") };
        var second = new NumericBox { Culture = CultureInfo.GetCultureInfo("da-DK") };
        var other = new NumericBox { Culture = CultureInfo.GetCultureInfo("de-CH") };

        Assert.Same(first.GetNumberRegex(), second.GetNumberRegex());
        Assert.NotSame(first.GetNumberRegex(), other.GetNumberRegex());
    }

    [StaFact]
    public void Separators_ThatAreSpecialInAPattern_AreMatchedLiterally()
    {
        var culture = (CultureInfo)CultureInfo.GetCultureInfo("en-US").Clone();
        culture.NumberFormat.NumberGroupSeparator = "]";
        culture.NumberFormat.NumberDecimalSeparator = "^";
        var sut = new NumericBox { Culture = culture };

        var match = sut.GetNumberRegex().Match("x1]234^5x");

        Assert.Equal("1]234^5", match.Value);
    }

    private static (NumericBox NumericBox, TextBox TextBox) CreateTemplated()
    {
        var numericBox = new NumericBox
        {
            Speedup = false,
            Template = (ControlTemplate)XamlReader.Parse(TemplateXaml),
        };

        numericBox.ApplyTemplate();
        var textBox = (TextBox)numericBox.Template.FindName("PART_TextBox", numericBox);
        return (numericBox, textBox);
    }

    private static void TypeText(
        TextBox textBox,
        string text)
    {
        var args = new TextCompositionEventArgs(
            Keyboard.PrimaryDevice,
            new TextComposition(InputManager.Current, textBox, text))
        {
            RoutedEvent = TextCompositionManager.PreviewTextInputEvent,
        };

        textBox.RaiseEvent(args);
        Assert.False(args.Handled, $"PreviewTextInput rejected '{text}'.");
        textBox.Text = text;
    }
}