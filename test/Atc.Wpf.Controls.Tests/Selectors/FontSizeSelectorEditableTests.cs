namespace Atc.Wpf.Controls.Tests.Selectors;

/// <summary>
/// The font size drop-down with <see cref="FontSizeSelector.IsEditable"/> on: a typed size is read in the UI culture
/// when the field is left or Enter is pressed and is added to the list; anything that isn't a size above zero puts the
/// last size back, as does Esc; an emptied field clears the size.
/// </summary>
// The culture tests change the UI culture, which is process-wide, so these tests don't run alongside others.
[Collection(nameof(UiCultureTestGroup))]
public sealed class FontSizeSelectorEditableTests : IDisposable
{
    private readonly CultureInfo originalUiCulture = Atc.Wpf.Translation.CultureManager.UiCulture;

    public FontSizeSelectorEditableTests()
        => Atc.Wpf.Translation.CultureManager.UiCulture = CultureInfo.GetCultureInfo("en-US");

    public void Dispose()
    {
        Atc.Wpf.Translation.CultureManager.UiCulture = originalUiCulture;
        Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();
    }

    [StaFact]
    public void ByDefault_TheDropDownIsNotEditable()
        => Show(
            new FontSizeSelector(),
            (_, comboBox) =>
            {
                Assert.False(comboBox.IsEditable);
            });

    [StaFact]
    public void ATypedSize_IsTakenWhenTheFieldIsLeft_AndListedInItsPlace()
        => Show(
            Editable(selected: 12),
            (sut, comboBox) =>
            {
                Assert.True(comboBox.IsEditable);

                comboBox.Text = "13";

                Assert.Equal(12, sut.SelectedFontSize);

                LeaveField(comboBox);

                Assert.Equal(13, sut.SelectedFontSize);
                Assert.Equal([8d, 12, 13, 18], sut.Items);
                Assert.Equal("13", comboBox.Text);
            });

    [StaFact]
    public void ATypedSize_IsTakenWhenEnterIsPressed()
        => Show(
            Editable(selected: 12),
            (sut, comboBox) =>
            {
                comboBox.Text = "45";

                PressKey(comboBox, Key.Enter);

                Assert.Equal(45, sut.SelectedFontSize);
                Assert.Equal([8d, 12, 18, 45], sut.Items);
            });

    [StaFact]
    public void ATypedListedSize_SelectsIt()
        => Show(
            Editable(selected: 12),
            (sut, comboBox) =>
            {
                comboBox.Text = "18";

                LeaveField(comboBox);

                Assert.Equal(18, sut.SelectedFontSize);
                Assert.Equal([8d, 12, 18], sut.Items);
            });

    [StaFact]
    public void ATypedSize_IsReadInTheUiCulture()
    {
        Atc.Wpf.Translation.CultureManager.UiCulture = CultureInfo.GetCultureInfo("da-DK");

        Show(
            Editable(selected: 12),
            (sut, comboBox) =>
            {
                comboBox.Text = "10,5";

                LeaveField(comboBox);

                Assert.Equal(10.5, sut.SelectedFontSize);
                Assert.Equal("10,5", comboBox.Text);
            });
    }

    [StaFact]
    public void APickedDecimalSize_IsShownInTheUiCulture_AndKeptWhenTheFieldIsLeft()
    {
        Atc.Wpf.Translation.CultureManager.UiCulture = CultureInfo.GetCultureInfo("da-DK");

        Show(
            new FontSizeSelector
            {
                IsEditable = true,
                Sizes = DoubleCollection.Parse("8,10.5,12"),
                SelectedFontSize = 12,
            },
            (sut, comboBox) =>
            {
                comboBox.SelectedItem = 10.5d;
                DoEvents();

                Assert.Equal("10,5", comboBox.Text);

                LeaveField(comboBox);

                Assert.Equal(10.5, sut.SelectedFontSize);
                Assert.Equal("10,5", comboBox.Text);
            });
    }

    [StaFact]
    public void AGroupSeparator_IsNotATypedSize()
    {
        Atc.Wpf.Translation.CultureManager.UiCulture = CultureInfo.GetCultureInfo("da-DK");

        Show(
            Editable(selected: 12),
            (sut, comboBox) =>
            {
                comboBox.Text = "10.5";

                LeaveField(comboBox);

                Assert.Equal(12, sut.SelectedFontSize);
            });
    }

    [StaTheory]
    [InlineData("abc")]
    [InlineData("0")]
    [InlineData("-3")]
    public void TextThatIsNotASizeAboveZero_PutsTheLastSizeBack(string text)
        => Show(
            Editable(selected: 12),
            (sut, comboBox) =>
            {
                comboBox.Text = text;

                LeaveField(comboBox);

                Assert.Equal(12, sut.SelectedFontSize);
                Assert.Equal("12", comboBox.Text);
                Assert.Equal([8d, 12, 18], sut.Items);
            });

    [StaFact]
    public void Escape_PutsTheLastSizeBack()
        => Show(
            Editable(selected: 12),
            (sut, comboBox) =>
            {
                comboBox.Text = "13";

                PressKey(comboBox, Key.Escape);

                Assert.Equal(12, sut.SelectedFontSize);
                Assert.Equal("12", comboBox.Text);

                LeaveField(comboBox);

                Assert.Equal(12, sut.SelectedFontSize);
            });

    [StaFact]
    public void AnEmptiedField_ClearsTheSize()
        => Show(
            Editable(selected: 12),
            (sut, comboBox) =>
            {
                comboBox.Text = string.Empty;

                LeaveField(comboBox);

                Assert.Null(sut.SelectedFontSize);
            });

    [StaFact]
    public void PickingASize_StillSelectsIt()
        => Show(
            Editable(selected: 12),
            (sut, comboBox) =>
            {
                comboBox.SelectedItem = 18d;

                Assert.Equal(18, sut.SelectedFontSize);
                Assert.Equal("18", comboBox.Text);

                sut.SelectedFontSize = 13;

                Assert.Equal(13d, comboBox.SelectedItem);
                Assert.Equal("13", comboBox.Text);
            });

    private static FontSizeSelector Editable(double selected)
        => new()
        {
            IsEditable = true,
            Sizes = DoubleCollection.Parse("8,12,18"),
            SelectedFontSize = selected,
        };

    private static void Show(
        FontSizeSelector sut,
        Action<FontSizeSelector, ComboBox> act)
    {
        var window = new Window
        {
            Content = sut,
            Width = 300,
            Height = 200,
            Left = -10000,
            Top = -10000,
            WindowStyle = WindowStyle.None,
            ShowInTaskbar = false,
            ShowActivated = false,
        };

        try
        {
            window.Show();
            window.UpdateLayout();
            act(sut, sut.FindChildren<ComboBox>().Single());
        }
        finally
        {
            window.Close();
        }
    }

    private static void DoEvents()
        => Dispatcher.CurrentDispatcher.Invoke(static () => { }, DispatcherPriority.ContextIdle);

    private static void LeaveField(ComboBox comboBox)
        => comboBox.RaiseEvent(
            new KeyboardFocusChangedEventArgs(Keyboard.PrimaryDevice, 0, comboBox, newFocus: null)
            {
                RoutedEvent = Keyboard.LostKeyboardFocusEvent,
            });

    private static void PressKey(
        ComboBox comboBox,
        Key key)
        => comboBox.RaiseEvent(
            new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(comboBox)!, 0, key)
            {
                RoutedEvent = Keyboard.PreviewKeyDownEvent,
            });
}