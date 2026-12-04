namespace Atc.Wpf.Controls.Tests.Selectors;

/// <summary>
/// The font size drop-down: the common sizes, or the application's own list (ascending, no duplicates, no sizes of zero
/// or less); a selected size that isn't listed is added so it shows; the change and a clear are reported.
/// </summary>
public sealed class FontSizeSelectorTests : WpfTestBase
{
    [StaFact]
    public void ByDefault_TheCommonSizesAreListed()
    {
        var sut = new FontSizeSelector();

        Assert.Equal(FontSizeSelector.DefaultSizes, sut.Items);
        Assert.Equal([8d, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72], FontSizeSelector.DefaultSizes);
        Assert.Null(sut.SelectedFontSize);
    }

    [StaFact]
    public void AnOwnList_ReplacesTheCommonSizes_Sorted_WithoutDuplicatesOrSizesOfZeroOrLess()
    {
        var sut = new FontSizeSelector { Sizes = DoubleCollection.Parse("24,8,12,18,24,32,0,-4") };

        Assert.Equal([8d, 12, 18, 24, 32], sut.Items);

        sut.Sizes = null;

        Assert.Equal(FontSizeSelector.DefaultSizes, sut.Items);
    }

    [StaFact]
    public void ASizeThatIsNotListed_IsAddedInItsPlace_AndStaysWhenTheListChanges()
    {
        var sut = new FontSizeSelector { Sizes = DoubleCollection.Parse("8,12,18") };

        sut.SelectedFontSize = 13;

        Assert.Equal([8d, 12, 13, 18], sut.Items);

        sut.Sizes = DoubleCollection.Parse("10,20");

        Assert.Equal([10d, 13, 20], sut.Items);
        Assert.Equal(13, sut.SelectedFontSize);
    }

    [StaFact]
    public void AChange_IsReported_WithTheOldAndNewSize()
    {
        var sut = new FontSizeSelector { SelectedFontSize = 12 };
        ValueChangedEventArgs<double?>? changed = null;
        sut.SelectorChanged += (_, e) => changed = e;

        sut.SelectedFontSize = 18;

        Assert.NotNull(changed);
        Assert.Equal(12, changed.OldValue);
        Assert.Equal(18, changed.NewValue);
    }

    [StaFact]
    public void TheDropDown_ShowsTheSelectedSize_AndClearingItEmptiesTheSize()
    {
        var sut = new FontSizeSelector { Sizes = DoubleCollection.Parse("8,12,18"), SelectedFontSize = 13 };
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
            var comboBox = sut.FindChildren<ComboBox>().Single();

            Assert.Equal(13d, comboBox.SelectedItem);

            comboBox.SelectedItem = 18d;

            Assert.Equal(18, sut.SelectedFontSize);

            comboBox.SetCurrentValue(Selector.SelectedItemProperty, value: null);

            Assert.Null(sut.SelectedFontSize);
        }
        finally
        {
            window.Close();
        }
    }
}