namespace Atc.Wpf.Controls.Tests.Inputs;

[Collection(nameof(PackResourceTestGroup))]
public sealed class NumericBoxTextInputTests : IDisposable
{
    public NumericBoxTextInputTests()
    {
        // pack://application URIs need the Application type initialized.
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
    }

    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    public static TheoryData<string> Boxes()
        => new()
        {
            nameof(NumericBox),
            nameof(IntegerBox),
            nameof(DecimalBox),
            nameof(CurrencyBox),
        };

    [StaTheory]
    [MemberData(nameof(Boxes))]
    public void TextBoxValuePattern_SetValue_UpdatesTheValue(string boxType)
    {
        // Arrange
        var numericBox = Realize(Create(boxType));
        numericBox.Value = 15;
        var textBox = GetTextBox(numericBox);

        // Act
        GetValuePattern(textBox).SetValue("20");
        LoseFocus(textBox);

        // Assert
        Assert.Equal(20d, numericBox.Value);
        Assert.Equal(Format(numericBox, 20), textBox.Text);
    }

    [StaTheory]
    [MemberData(nameof(Boxes))]
    public void TextBoxValuePattern_SetValue_OutOfRange_IsClampedLikeTypedText(
        string boxType)
    {
        // Arrange
        var numericBox = Realize(Create(boxType));
        numericBox.Maximum = 50;
        numericBox.Value = 15;
        var textBox = GetTextBox(numericBox);

        // Act
        GetValuePattern(textBox).SetValue("90");
        LoseFocus(textBox);

        // Assert
        Assert.Equal(50d, numericBox.Value);
        Assert.Equal(Format(numericBox, 50), textBox.Text);
    }

    [StaTheory]
    [MemberData(nameof(Boxes))]
    public void TextBoxValuePattern_SetValue_NotANumber_KeepsTheValue(
        string boxType)
    {
        // Arrange
        var numericBox = Realize(Create(boxType));
        numericBox.Value = 15;
        var textBox = GetTextBox(numericBox);

        // Act
        GetValuePattern(textBox).SetValue("abc");
        LoseFocus(textBox);

        // Assert
        Assert.Equal(15d, numericBox.Value);
        Assert.Equal(Format(numericBox, 15), textBox.Text);
    }

    [StaFact]
    public void TextSetInCode_IsTreatedLikeTypedText()
    {
        // Arrange
        var numericBox = Realize(new NumericBox { Value = 15 });
        var textBox = GetTextBox(numericBox);

        // Act
        textBox.Text = "42";

        // Assert
        Assert.Equal(42d, numericBox.Value);
        Assert.Equal("42", textBox.Text);
    }

    [StaFact]
    public void FormattedText_WrittenByTheControl_DoesNotRoundTheValue()
    {
        // Arrange
        var numericBox = Realize(new NumericBox { StringFormat = "N1" });

        // Act
        numericBox.Value = 1.26;
        LoseFocus(GetTextBox(numericBox));

        // Assert
        Assert.Equal(1.26, numericBox.Value);
    }

    private static NumericBox Create(string boxType)
        => boxType switch
        {
            nameof(IntegerBox) => new IntegerBox(),
            nameof(DecimalBox) => new DecimalBox(),
            nameof(CurrencyBox) => new CurrencyBox(),
            _ => new NumericBox(),
        };

    private static string Format(
        NumericBox numericBox,
        double value)
        => string.IsNullOrEmpty(numericBox.StringFormat)
            ? value.ToString(CultureInfo.InvariantCulture)
            : value.ToString(numericBox.StringFormat, CultureInfo.InvariantCulture);

    private static TextBox GetTextBox(NumericBox numericBox)
        => (TextBox)numericBox.Template.FindName("PART_TextBox", numericBox);

    private static IValueProvider GetValuePattern(TextBox textBox)
        => (IValueProvider)UIElementAutomationPeer
            .CreatePeerForElement(textBox)
            .GetPattern(PatternInterface.Value);

    private static void LoseFocus(TextBox textBox)
        => textBox.RaiseEvent(new RoutedEventArgs(UIElement.LostFocusEvent, textBox));

    private static NumericBox Realize(NumericBox numericBox)
    {
        var dictionary = new ResourceDictionary
        {
            Source = new Uri("pack://application:,,,/Atc.Wpf.Controls;component/Inputs/NumericBox.xaml", UriKind.Absolute),
        };
        numericBox.Culture = CultureInfo.InvariantCulture;
        numericBox.Style = (Style)dictionary["AtcApps.Styles.NumericBox"];
        numericBox.ApplyTemplate();
        numericBox.Measure(new Size(200, 30));
        numericBox.Arrange(new Rect(0, 0, 200, 30));
        numericBox.UpdateLayout();
        return numericBox;
    }
}