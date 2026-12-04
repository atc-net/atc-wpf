namespace Atc.Wpf.Forms.Tests.Controls;

/// <summary>
/// ShowClearTextButton on the drop-downs, pickers, selectors and number boxes: off by default (on for the date and time
/// pickers, which always had it), passed to the input's clear button (TextBoxHelper.ClearTextButton), and clearing
/// empties the value (a number becomes 0, a font goes back to the default) so a mandatory field shows its message.
/// </summary>
public sealed class LabelControlClearButtonTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void ShowClearTextButton_IsOff_ExceptOnTheDateAndTimePickers()
    {
        Assert.False(new LabelComboBox().ShowClearTextButton);
        Assert.False(new LabelDecimalBox().ShowClearTextButton);
        Assert.False(new LabelIntegerXyBox().ShowClearTextButton);
        Assert.False(new LabelCountrySelector().ShowClearTextButton);
        Assert.False(new LabelFontFamilySelector().ShowClearTextButton);
        Assert.False(new LabelTimeZonePicker().ShowClearTextButton);
        Assert.False(new LabelColorPicker().ShowClearTextButton);
        Assert.True(new LabelDatePicker().ShowClearTextButton);
        Assert.True(new LabelTimePicker().ShowClearTextButton);
        Assert.True(new LabelDateTimePicker().ShowClearTextButton);
    }

    [StaFact]
    public void ShowClearTextButton_ReachesTheInput_AndBothBoxesOfATwoNumberBox()
    {
        // Each has a value, so there is something to clear.
        var comboBox = new LabelComboBox
        {
            ShowClearTextButton = true,
            Items = new Dictionary<string, string>(StringComparer.Ordinal) { ["DK"] = "Denmark" },
            SelectedKey = "DK",
        };
        var xyBox = new LabelDecimalXyBox { ShowClearTextButton = true, ValueX = 1, ValueY = 2 };
        var selector = new LabelFontFamilySelector { ShowClearTextButton = true, SelectedKey = "Arial" };
        var timeZone = new LabelTimeZonePicker { ShowClearTextButton = true };
        var datePicker = new LabelDatePicker { ShowClearTextButton = false };
        var window = CreateWindow(comboBox, xyBox, selector, timeZone, datePicker);

        try
        {
            window.Show();
            window.UpdateLayout();

            Assert.True(Atc.Wpf.Helpers.TextBoxHelper.GetClearTextButton(comboBox.FindChildren<ComboBox>().Single()));
            Assert.Equal(2, xyBox.FindChildren<DecimalBox>().Count(Atc.Wpf.Helpers.TextBoxHelper.GetClearTextButton));
            Assert.True(Atc.Wpf.Helpers.TextBoxHelper.GetClearTextButton(selector.FindChildren<ComboBox>().Single()));
            Assert.True(Atc.Wpf.Helpers.TextBoxHelper.GetClearTextButton(timeZone.FindChildren<ComboBox>().Single()));
            Assert.All(datePicker.FindChildren<TextBox>(), x => Assert.False(Atc.Wpf.Helpers.TextBoxHelper.GetClearTextButton(x)));

            comboBox.ShowClearTextButton = false;

            Assert.False(Atc.Wpf.Helpers.TextBoxHelper.GetClearTextButton(comboBox.FindChildren<ComboBox>().Single()));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void ClearingAComboBox_EmptiesTheKey_AndAMandatoryFieldAsksForAValue()
    {
        UseEnglishUi();
        var sut = new LabelComboBox
        {
            IsMandatory = true,
            ShowClearTextButton = true,
            Items = new Dictionary<string, string>(StringComparer.Ordinal) { ["DK"] = "Denmark", ["SE"] = "Sweden" },
            SelectedKey = "DK",
        };
        var window = CreateWindow(sut);

        try
        {
            window.Show();
            window.UpdateLayout();

            sut.FindChildren<ComboBox>().Single().SetCurrentValue(Selector.SelectedItemProperty, value: null);

            Assert.True(string.IsNullOrEmpty(sut.SelectedKey));
            Assert.Equal("Field is required", sut.ValidationText);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void ClearingASelector_SaysSo_AndPickingTheSameItemAgainCountsAgain()
    {
        var sut = new FontFamilySelector();
        var window = CreateWindow(sut);

        try
        {
            window.Show();
            window.UpdateLayout();
            var comboBox = sut.FindChildren<ComboBox>().Single();
            comboBox.SelectedIndex = 1;
            var key = sut.SelectedKey;
            var changes = new List<string?>();
            sut.SelectorChanged += (_, e) => changes.Add(e.NewValue);

            comboBox.SetCurrentValue(Selector.SelectedItemProperty, value: null);
            comboBox.SelectedIndex = 1;

            Assert.Equal([null, key], changes);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void ClearingANumber_MakesItZero()
    {
        var sut = new LabelDecimalBox { ShowClearTextButton = true, Value = 5.5m };
        var window = CreateWindow(sut);

        try
        {
            window.Show();
            window.UpdateLayout();

            sut.FindChildren<DecimalBox>().Single().SetCurrentValue(NumericBox.ValueProperty, value: null);

            Assert.Equal(0m, sut.Value);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void ClearingAColor_EmptiesIt_AndAMandatoryFieldAsksForAValue()
    {
        UseEnglishUi();
        var sut = new LabelColorPicker { IsMandatory = true, ShowClearTextButton = true, ColorValue = Colors.Red };

        sut.InnerColorPicker.ClearColor();

        Assert.Null(sut.ColorValue);
        Assert.Null(sut.BrushValue);
        Assert.Equal("Field is required", sut.ValidationText);
    }

    [StaFact]
    public void TheClearButton_IsOnlyOffered_WhenThereIsSomethingToClear()
    {
        var pleaseSelectKey = Atc.Helpers.DropDownFirstItemTypeHelper.GetEnumGuid(DropDownFirstItemType.PleaseSelect).ToString();
        var comboBox = new LabelComboBox
        {
            ShowClearTextButton = true,
            Items = new Dictionary<string, string>(StringComparer.Ordinal) { [pleaseSelectKey] = "Please select", ["DK"] = "Denmark" },
            SelectedKey = pleaseSelectKey,
        };
        var number = new LabelDecimalBox { ShowClearTextButton = true, Value = 0m };
        var color = new LabelColorPicker { ShowClearTextButton = true, ColorValue = Colors.Red };
        var window = CreateWindow(comboBox, number, color);

        try
        {
            window.Show();
            window.UpdateLayout();
            var innerComboBox = comboBox.FindChildren<ComboBox>().Single();
            var innerNumber = number.FindChildren<DecimalBox>().Single();
            var colorClear = color.InnerColorPicker.PartClearButton;

            // A "please select" first item, 0 in a number box (clearing gives 0) and no color: nothing to clear.
            Assert.False(Atc.Wpf.Helpers.TextBoxHelper.GetClearTextButton(innerComboBox));
            Assert.False(Atc.Wpf.Helpers.TextBoxHelper.GetClearTextButton(innerNumber));
            Assert.Equal(Visibility.Visible, colorClear.Visibility);

            comboBox.SelectedKey = "DK";
            number.Value = 3m;
            color.InnerColorPicker.ClearColor();

            Assert.True(Atc.Wpf.Helpers.TextBoxHelper.GetClearTextButton(innerComboBox));
            Assert.True(Atc.Wpf.Helpers.TextBoxHelper.GetClearTextButton(innerNumber));
            Assert.Equal(Visibility.Hidden, colorClear.Visibility);
        }
        finally
        {
            window.Close();
        }
    }

    private static Window CreateWindow(params UIElement[] content)
    {
        var panel = new StackPanel();

        foreach (var element in content)
        {
            panel.Children.Add(element);
        }

        return new Window
        {
            Width = 600,
            Height = 600,
            Left = -10000,
            Top = -10000,
            WindowStartupLocation = WindowStartupLocation.Manual,
            WindowStyle = WindowStyle.None,
            ShowInTaskbar = false,
            ShowActivated = false,
            Content = panel,
        };
    }

    private static void UseEnglishUi()
        => Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");
}