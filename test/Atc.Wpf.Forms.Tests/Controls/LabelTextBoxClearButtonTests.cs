namespace Atc.Wpf.Forms.Tests.Controls;

/// <summary>
/// A mandatory <see cref="LabelTextBox"/> emptied by its own clear button waits with "Field is required" until the
/// focus leaves; emptied any other way (typed away, or by another control's clear button) it asks for a value at once.
/// </summary>
public sealed class LabelTextBoxClearButtonTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void ItsOwnClearButton_EmptiesAMandatoryField_WithoutAskingForAValueYet()
    {
        // Arrange
        UseEnglishUi();
        var sut = CreateMandatoryField("abc");
        using var host = OffScreenHost.Show(sut);
        sut.Text = "a";
        Assert.Equal("Min. length: 2", sut.ValidationText);

        // Act
        Click(host, ClearButtonOf(InnerTextBox(sut)));

        // Assert
        Assert.Equal(string.Empty, sut.Text);
        Assert.Equal(string.Empty, sut.ValidationText);
    }

    [StaFact]
    public void TextTypedAway_IsNotTakenForTheClearButton()
    {
        // Arrange
        UseEnglishUi();
        var sut = CreateMandatoryField("abc");
        using var host = OffScreenHost.Show(sut);
        var textBox = InnerTextBox(sut);

        // Act: the text selected and deleted, as the keyboard does.
        textBox.SelectAll();
        KeyPress.Send(textBox, System.Windows.Input.Key.Back);
        host.Settle();

        // Assert
        Assert.Equal(string.Empty, sut.Text);
        Assert.Equal("Field is required", sut.ValidationText);
    }

    /// <summary>
    /// The field follows a search box's text: the search box's clear button empties it, but it is not this field's own.
    /// </summary>
    [StaFact]
    public void AnotherControlsClearButton_IsNotTakenForThisFieldsOwn()
    {
        // Arrange
        UseEnglishUi();
        var searchBox = new TextBox { Text = "abc", Width = 200 };
        Atc.Wpf.Helpers.TextBoxHelper.SetClearTextButton(searchBox, value: true);
        var sut = CreateMandatoryField(text: null);
        sut.SetBinding(
            LabelTextBox.TextProperty,
            new Binding(nameof(TextBox.Text)) { Source = searchBox, Mode = BindingMode.OneWay });
        var panel = new StackPanel();
        panel.Children.Add(searchBox);
        panel.Children.Add(sut);
        using var host = OffScreenHost.Show(panel);
        Assert.Equal("abc", sut.Text);

        // Act
        Click(host, ClearButtonOf(searchBox));

        // Assert
        Assert.Equal(string.Empty, searchBox.Text);
        Assert.Equal(string.Empty, sut.Text);
        Assert.Equal("Field is required", sut.ValidationText);
    }

    private static LabelTextBox CreateMandatoryField(string? text)
    {
        var field = new LabelTextBox
        {
            LabelText = "Name",
            IsMandatory = true,
            MinLength = 2,
            TriggerOnlyOnLostFocus = false,
            Width = 300,
        };

        if (text is not null)
        {
            field.Text = text;
        }

        return field;
    }

    private static TextBox InnerTextBox(LabelTextBox field)
        => field.FindChildren<TextBox>().Single();

    private static Button ClearButtonOf(TextBox textBox)
        => textBox.FindChildren<Button>(forceUsingTheVisualTreeHelper: true)
            .Single(x => string.Equals(x.Name, "PART_ClearTextButton", StringComparison.Ordinal));

    /// <summary>
    /// The clear buttons ask whether they can clear again, as after any input in an app, then one is clicked.
    /// </summary>
    private static void Click(
        OffScreenHost host,
        Button button)
    {
        System.Windows.Input.CommandManager.InvalidateRequerySuggested();
        host.Settle();

        ((IInvokeProvider)new ButtonAutomationPeer(button).GetPattern(PatternInterface.Invoke)!).Invoke();
        host.Settle();
    }

    private static void UseEnglishUi()
        => Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");
}