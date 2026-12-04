namespace Atc.Wpf.Forms.Tests.Controls;

/// <summary>
/// The labeled font size drop-down: a translated default label, the own size list and the editable mode passed on, the
/// size passed both ways, and a mandatory field without a size reported as invalid.
/// </summary>
public sealed class LabelFontSizeSelectorTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void TheLabel_IsFontSize_ByDefault()
    {
        Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");

        var sut = new LabelFontSizeSelector();

        Assert.Equal("Font Size", sut.LabelText);
        Assert.False(sut.ShowClearTextButton);
        Assert.False(sut.IsEditable);
    }

    [StaFact]
    public void AMandatoryFieldWithoutASize_IsInvalid_AndASizeMakesItValid()
    {
        Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");
        var sut = new LabelFontSizeSelector { IsMandatory = true };
        ValueChangedEventArgs<double?>? changed = null;
        sut.SelectorChanged += (_, e) => changed = e;

        Assert.False(sut.IsValid());
        Assert.Equal("Field is required", sut.ValidationText);

        sut.SelectedFontSize = 12;

        Assert.True(sut.IsValid());
        Assert.NotNull(changed);
        Assert.Equal(12, changed.NewValue);
    }

    [StaFact]
    public void TheOwnSizes_AndTheSize_ReachTheDropDown_AndAPickComesBack()
    {
        var sut = new LabelFontSizeSelector
        {
            Sizes = DoubleCollection.Parse("8,12,18,24,32"),
            SelectedFontSize = 18,
            ShowClearTextButton = true,
            IsEditable = true,
        };
        var window = new Window
        {
            Content = sut,
            Width = 400,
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
            var selector = sut.FindChildren<FontSizeSelector>().Single();

            Assert.Equal([8d, 12, 18, 24, 32], selector.Items);
            Assert.Equal(18, selector.SelectedFontSize);
            Assert.True(Atc.Wpf.Helpers.TextBoxHelper.GetClearTextButton(selector));
            Assert.True(selector.IsEditable);

            selector.SelectedFontSize = 24;

            Assert.Equal(24, sut.SelectedFontSize);
        }
        finally
        {
            window.Close();
        }
    }
}