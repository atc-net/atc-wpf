namespace Atc.Wpf.Forms.Tests.Controls;

/// <summary>
/// The date and time pickers tell their own changes apart without reading the call stack: a clear by their own clear
/// button (AtcAppsCommands.IsClearing) and the text they write for a new value. A method of the app's with the same
/// name as one of theirs changes nothing.
/// </summary>
[Collection(nameof(FormatCultureTestGroup))]
public sealed class LabelDateAndTimePickerOwnChangesTests : IDisposable
{
    private static readonly CultureInfo EnUs = CultureInfo.GetCultureInfo("en-US");
    private static readonly DateTime ChristmasEve = new(2026, 12, 24, 14, 30, 0, DateTimeKind.Unspecified);

    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void LabelDatePicker_text_set_by_an_app_method_named_ClearControl_is_kept_and_read()
    {
        var text = new LabelDatePicker { CustomCulture = EnUs, SelectedDate = ChristmasEve.Date }.Text;
        var sut = new LabelDatePicker { CustomCulture = EnUs };

        ClearControl(() => sut.Text = text);

        Assert.Equal(text, sut.Text);
        Assert.Equal(ChristmasEve.Date, sut.SelectedDate);
    }

    [StaFact]
    public void LabelDatePicker_text_set_by_an_app_method_named_OnSelectedDateChanged_is_read()
    {
        var text = new LabelDatePicker { CustomCulture = EnUs, SelectedDate = ChristmasEve.Date }.Text;
        var sut = new LabelDatePicker { CustomCulture = EnUs };

        OnSelectedDateChanged(() => sut.Text = text);

        Assert.Equal(ChristmasEve.Date, sut.SelectedDate);
    }

    [StaFact]
    public void LabelTimePicker_text_set_by_an_app_method_named_ClearControl_is_kept_and_read()
    {
        var text = new LabelTimePicker { CustomCulture = EnUs, SelectedTime = ChristmasEve }.Text;
        var sut = new LabelTimePicker { CustomCulture = EnUs };

        ClearControl(() => sut.Text = text);

        Assert.Equal(text, sut.Text);
        Assert.Equal(ChristmasEve.TimeOfDay, sut.SelectedTime?.TimeOfDay);
    }

    [StaFact]
    public void LabelTimePicker_text_set_by_an_app_method_named_OnSelectedTimeChanged_is_read()
    {
        var text = new LabelTimePicker { CustomCulture = EnUs, SelectedTime = ChristmasEve }.Text;
        var sut = new LabelTimePicker { CustomCulture = EnUs };

        OnSelectedTimeChanged(() => sut.Text = text);

        Assert.Equal(ChristmasEve.TimeOfDay, sut.SelectedTime?.TimeOfDay);
    }

    [StaFact]
    public void LabelDateTimePicker_texts_set_by_an_app_method_named_ClearControl_are_kept_and_read()
    {
        var source = new LabelDateTimePicker { CustomCulture = EnUs, SelectedDate = ChristmasEve };
        var sut = new LabelDateTimePicker { CustomCulture = EnUs };

        sut.TextTime = source.TextTime;
        ClearControl(() => sut.TextDate = source.TextDate);

        Assert.Equal(source.TextDate, sut.TextDate);
        Assert.Equal(source.TextTime, sut.TextTime);
        Assert.Equal(ChristmasEve, sut.SelectedDate);
    }

    [StaFact]
    public void LabelDateTimePicker_texts_set_by_an_app_method_named_OnSelectedDateChanged_are_read()
    {
        var source = new LabelDateTimePicker { CustomCulture = EnUs, SelectedDate = ChristmasEve };
        var sut = new LabelDateTimePicker { CustomCulture = EnUs };

        sut.TextTime = source.TextTime;
        OnSelectedDateChanged(() => sut.TextDate = source.TextDate);

        Assert.Equal(ChristmasEve, sut.SelectedDate);
    }

    [StaFact]
    public void A_value_set_from_code_writes_its_text_without_the_lost_focus_events()
    {
        var datePicker = new LabelDatePicker { CustomCulture = EnUs };
        var timePicker = new LabelTimePicker { CustomCulture = EnUs };
        var dateTimePicker = new LabelDateTimePicker { CustomCulture = EnUs };
        var events = 0;
        datePicker.LostFocusValid += (_, _) => events++;
        datePicker.LostFocusInvalid += (_, _) => events++;
        timePicker.LostFocusValid += (_, _) => events++;
        timePicker.LostFocusInvalid += (_, _) => events++;
        dateTimePicker.LostFocusValid += (_, _) => events++;
        dateTimePicker.LostFocusInvalid += (_, _) => events++;

        datePicker.SelectedDate = ChristmasEve.Date;
        timePicker.SelectedTime = ChristmasEve;
        dateTimePicker.SelectedDate = ChristmasEve;

        Assert.Equal(0, events);
        Assert.False(string.IsNullOrEmpty(datePicker.Text));
        Assert.False(string.IsNullOrEmpty(timePicker.Text));
        Assert.False(string.IsNullOrEmpty(dateTimePicker.TextDate));
        Assert.False(string.IsNullOrEmpty(dateTimePicker.TextTime));
        Assert.Equal(ChristmasEve.Date, datePicker.SelectedDate);
        Assert.Equal(ChristmasEve, timePicker.SelectedTime);
        Assert.Equal(ChristmasEve, dateTimePicker.SelectedDate);
    }

    [StaFact]
    public void The_clear_button_empties_the_picker_and_on_a_date_and_time_picker_both_boxes()
    {
        var datePicker = new LabelDatePicker { CustomCulture = EnUs, SelectedDate = ChristmasEve.Date };
        var timePicker = new LabelTimePicker { CustomCulture = EnUs, SelectedTime = ChristmasEve };
        var dateTimePicker = new LabelDateTimePicker { CustomCulture = EnUs, SelectedDate = ChristmasEve };
        var window = CreateWindow(datePicker, timePicker, dateTimePicker);

        try
        {
            window.Show();
            window.UpdateLayout();

            PressClearButton(BoxBoundTo(datePicker, nameof(LabelDatePicker.Text)));
            PressClearButton(BoxBoundTo(timePicker, nameof(LabelTimePicker.Text)));
            PressClearButton(BoxBoundTo(dateTimePicker, nameof(LabelDateTimePicker.TextDate)));

            Assert.Equal(string.Empty, datePicker.Text);
            Assert.Null(datePicker.SelectedDate);
            Assert.Equal(string.Empty, timePicker.Text);
            Assert.Null(timePicker.SelectedTime);
            Assert.Equal(string.Empty, dateTimePicker.TextDate);
            Assert.Equal(string.Empty, dateTimePicker.TextTime);
            Assert.Null(dateTimePicker.SelectedDate);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// Named as the pickers' own methods are, to show that a method of the app's with that name is not taken for theirs.
    /// </summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static void ClearControl(Action action)
        => action();

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static void OnSelectedDateChanged(Action action)
        => action();

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static void OnSelectedTimeChanged(Action action)
        => action();

    private static TextBox BoxBoundTo(
        FrameworkElement picker,
        string propertyName)
        => picker
            .FindChildren<TextBox>()
            .Single(x => string.Equals(
                x.GetBindingExpression(TextBox.TextProperty)?.ParentBinding.Path.Path,
                propertyName,
                StringComparison.Ordinal));

    private static void PressClearButton(TextBox box)
        => ((System.Windows.Input.RoutedCommand)Atc.Wpf.Theming.Helpers.AtcAppsCommands.ClearControlCommand).Execute(parameter: null, box);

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
}