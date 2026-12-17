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

    public static TheoryData<string, AtcLook> Boxes()
    {
        var data = new TheoryData<string, AtcLook>();

        foreach (var look in new[] { AtcLook.Classic, AtcLook.Fluent })
        {
            data.Add(nameof(NumericBox), look);
            data.Add(nameof(IntegerBox), look);
            data.Add(nameof(DecimalBox), look);
            data.Add(nameof(CurrencyBox), look);
        }

        return data;
    }

    [StaTheory]
    [MemberData(nameof(Boxes))]
    public void TextBoxValuePattern_SetValue_UpdatesTheValue(
        string boxType,
        AtcLook look)
    {
        // Arrange
        var numericBox = Realize(Create(boxType), look);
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
    public void TextBoxValuePattern_SetValue_AboveMaximum_IsClampedAndShownAtOnce(
        string boxType,
        AtcLook look)
    {
        // Arrange
        var numericBox = Realize(Create(boxType), look);
        numericBox.Maximum = 50;
        numericBox.Value = 15;
        var textBox = GetTextBox(numericBox);
        var maximumReached = 0;
        numericBox.MaximumReached += (_, _) => maximumReached++;

        // Act
        GetValuePattern(textBox).SetValue("90");

        // Assert
        Assert.Equal(50d, numericBox.Value);
        Assert.Equal(Format(numericBox, 50), textBox.Text);
        Assert.Equal(1, maximumReached);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void TextBoxValuePattern_SetValue_BelowMinimum_IsClampedAndShownAtOnce(
        AtcLook look)
    {
        // Arrange
        var numericBox = Realize(new NumericBox { Minimum = 10, Value = 15 }, look);
        var textBox = GetTextBox(numericBox);
        var minimumReached = 0;
        numericBox.MinimumReached += (_, _) => minimumReached++;

        // Act
        GetValuePattern(textBox).SetValue("3");

        // Assert
        Assert.Equal(10d, numericBox.Value);
        Assert.Equal("10", textBox.Text);
        Assert.Equal(1, minimumReached);
    }

    [StaTheory]
    [MemberData(nameof(Boxes))]
    public void TextBoxValuePattern_SetValue_NotANumber_KeepsTheValue(
        string boxType,
        AtcLook look)
    {
        // Arrange
        var numericBox = Realize(Create(boxType), look);
        numericBox.Value = 15;
        var textBox = GetTextBox(numericBox);

        // Act
        GetValuePattern(textBox).SetValue("abc");
        LoseFocus(textBox);

        // Assert
        Assert.Equal(15d, numericBox.Value);
        Assert.Equal(Format(numericBox, 15), textBox.Text);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void TextSetInCode_IsTreatedLikeTypedText(AtcLook look)
    {
        // Arrange
        var numericBox = Realize(new NumericBox { Value = 15 }, look);
        var textBox = GetTextBox(numericBox);

        // Act
        textBox.Text = "42";

        // Assert
        Assert.Equal(42d, numericBox.Value);
        Assert.Equal("42", textBox.Text);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void TextClearedInCode_WithDefaultValue_ShowsTheDefaultAtOnce(
        AtcLook look)
    {
        // Arrange
        var numericBox = Realize(new NumericBox { DefaultValue = 2.5, Value = 5 }, look);
        var textBox = GetTextBox(numericBox);

        // Act
        textBox.Text = string.Empty;

        // Assert
        Assert.Equal(2.5d, numericBox.Value);
        Assert.Equal("2.5", textBox.Text);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void TextClearedWithTheKeyboard_WithDefaultValue_StaysEmptyWhileEditing(
        AtcLook look)
    {
        // Arrange
        var numericBox = Realize(new NumericBox { DefaultValue = 2.5, Value = 5 }, look);
        var textBox = GetTextBox(numericBox);

        // Act
        textBox.RaiseEvent(KeyPress.CreateArgs(Keyboard.PreviewKeyDownEvent, Key.Back));
        textBox.Text = string.Empty;

        // Assert
        Assert.Equal(2.5d, numericBox.Value);
        Assert.Equal(string.Empty, textBox.Text);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void FormattedText_WrittenByTheControl_IsNotParsedBack_EvenAfterAKeyWithoutATextChange(
        AtcLook look)
    {
        // Arrange
        var numericBox = Realize(new NumericBox { Value = 1.26 }, look);
        var textBox = GetTextBox(numericBox);

        // Act: Backspace at the start of the text marks keyboard input but changes nothing.
        textBox.RaiseEvent(KeyPress.CreateArgs(Keyboard.PreviewKeyDownEvent, Key.Back));
        numericBox.StringFormat = "N1";

        // Assert
        Assert.Equal(1.26, numericBox.Value);
        Assert.Equal("1.3", textBox.Text);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void InterceptManualEnterOff_TextChangedInCode_ValueChangesStillUpdateTheText(
        AtcLook look)
    {
        // Arrange
        var numericBox = Realize(new NumericBox { Value = 5 }, look);
        var textBox = GetTextBox(numericBox);
        numericBox.InterceptManualEnter = false;

        // Act
        textBox.Text = "7";
        numericBox.Value = 10;

        // Assert
        Assert.Equal(10d, numericBox.Value);
        Assert.Equal("10", textBox.Text);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void FormattedText_WrittenByTheControl_DoesNotRoundTheValue(
        AtcLook look)
    {
        // Arrange
        var numericBox = Realize(new NumericBox { StringFormat = "N1" }, look);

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

    private static NumericBox Realize(
        NumericBox numericBox,
        AtcLook look)
    {
        var dictionary = new ResourceDictionary
        {
            Source = new Uri("pack://application:,,,/Atc.Wpf.Controls;component/" + ThemedHost.InLook("Inputs/NumericBox.xaml", look), UriKind.Absolute),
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