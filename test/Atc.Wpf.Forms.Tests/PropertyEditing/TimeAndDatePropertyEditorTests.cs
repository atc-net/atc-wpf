namespace Atc.Wpf.Forms.Tests.PropertyEditing;

public sealed class TimeAndDatePropertyEditorTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    public static TheoryData<string> TimeSpansThatMustSurviveATabThrough
        => new()
        {
            "1.02:00:00",
            "-00:30:00",
            "00:00:01.5000000",
            "-3.04:05:06.0070000",
        };

    [StaTheory]
    [MemberData(nameof(TimeSpansThatMustSurviveATabThrough))]
    public void TimeSpanEditor_TabbingThrough_KeepsTheValue(string value)
    {
        // Arrange
        var original = TimeSpan.Parse(value, CultureInfo.InvariantCulture);
        var model = new Times { Duration = original };
        var (textBox, _) = CreateTimeEditor(model, nameof(Times.Duration));

        // Act
        textBox.RaiseEvent(new RoutedEventArgs(UIElement.LostFocusEvent));

        // Assert
        Assert.Equal(original, model.Duration);
    }

    [StaFact]
    public void TimeSpanEditor_ShowsDaysSignAndFractions()
    {
        // Arrange
        var model = new Times { Duration = new TimeSpan(-1, -2, -3, -4, -500) };

        // Act
        var (textBox, _) = CreateTimeEditor(model, nameof(Times.Duration));

        // Assert
        Assert.Equal("-1.02:03:04.5000000", textBox.Text);
    }

    [StaFact]
    public void TimeSpanEditor_TypedValueWithDays_IsWritten()
    {
        // Arrange
        var model = new Times();
        var (textBox, _) = CreateTimeEditor(model, nameof(Times.Duration));

        // Act
        textBox.Text = "2.03:04:05";
        textBox.RaiseEvent(new RoutedEventArgs(UIElement.LostFocusEvent));

        // Assert
        Assert.Equal(new TimeSpan(2, 3, 4, 5), model.Duration);
    }

    [StaFact]
    public void TimeSpanEditor_NullableClearedText_WritesNull()
    {
        // Arrange
        var model = new Times { OptionalDuration = TimeSpan.FromMinutes(5) };
        var (textBox, _) = CreateTimeEditor(model, nameof(Times.OptionalDuration));

        // Act
        textBox.Text = string.Empty;
        textBox.RaiseEvent(new RoutedEventArgs(UIElement.LostFocusEvent));

        // Assert
        Assert.Null(model.OptionalDuration);
    }

    [StaFact]
    public void TimeSpanEditor_NonNullableClearedText_KeepsTheValueAndShowsItAgain()
    {
        // Arrange
        var model = new Times { Duration = TimeSpan.FromMinutes(5) };
        var (textBox, _) = CreateTimeEditor(model, nameof(Times.Duration));

        // Act
        textBox.Text = string.Empty;
        textBox.RaiseEvent(new RoutedEventArgs(UIElement.LostFocusEvent));

        // Assert
        Assert.Equal(TimeSpan.FromMinutes(5), model.Duration);
        Assert.Equal("00:05:00", textBox.Text);
    }

    [StaFact]
    public void TimeOnlyEditor_TabbingThrough_KeepsFractions()
    {
        // Arrange
        var original = new TimeOnly(13, 45, 10, 250);
        var model = new Times { Clock = original };
        var (textBox, _) = CreateTimeEditor(model, nameof(Times.Clock));

        // Act
        textBox.RaiseEvent(new RoutedEventArgs(UIElement.LostFocusEvent));

        // Assert
        Assert.Equal(original, model.Clock);
    }

    [StaFact]
    public void TimeOnlyEditor_TypedValue_IsWritten()
    {
        // Arrange
        var model = new Times { Clock = new TimeOnly(8, 0) };
        var (textBox, _) = CreateTimeEditor(model, nameof(Times.Clock));

        // Act
        textBox.Text = "17:30:15";
        textBox.RaiseEvent(new RoutedEventArgs(UIElement.LostFocusEvent));

        // Assert
        Assert.Equal(new TimeOnly(17, 30, 15), model.Clock);
    }

    [StaFact]
    public void DateTimeEditor_PickingADate_KeepsTheTimeOfDayAndKind()
    {
        // Arrange
        var model = new Dates { When = new DateTime(2026, 3, 4, 13, 45, 10, DateTimeKind.Utc) };
        var datePicker = CreateDateEditor(model, nameof(Dates.When));

        // Act
        datePicker.SelectedDate = new DateTime(2026, 5, 6, 0, 0, 0, DateTimeKind.Unspecified);

        // Assert
        Assert.Equal(new DateTime(2026, 5, 6, 13, 45, 10, DateTimeKind.Utc), model.When);
        Assert.Equal(DateTimeKind.Utc, model.When.Kind);
    }

    [StaFact]
    public void DateTimeOffsetEditor_PickingADate_KeepsTheTimeOfDayAndTheOffset()
    {
        // Arrange
        var offset = TimeSpan.FromHours(5);
        var model = new Dates { Stamp = new DateTimeOffset(2026, 3, 4, 13, 45, 10, offset) };
        var datePicker = CreateDateEditor(model, nameof(Dates.Stamp));

        // Act
        datePicker.SelectedDate = new DateTime(2026, 5, 6, 0, 0, 0, DateTimeKind.Unspecified);

        // Assert
        Assert.Equal(new DateTimeOffset(2026, 5, 6, 13, 45, 10, offset), model.Stamp);
        Assert.Equal(offset, model.Stamp.Offset);
    }

    [StaFact]
    public void DateTimeEditor_ValueChangedOnTheModel_IsNotWrittenBackWithoutItsTime()
    {
        // Arrange
        var model = new Dates { When = new DateTime(2026, 3, 4, 13, 45, 10, DateTimeKind.Local) };
        var propertyInfo = typeof(Dates).GetProperty(nameof(Dates.When))!;
        var item = new PropertyGridItem(propertyInfo, model, []);
        var sut = new DateTimePropertyEditor();
        var datePicker = (DatePicker)sut.CreateEditor(item);
        sut.BindToProperty(datePicker, item);
        var changed = new DateTime(2027, 1, 2, 7, 8, 9, DateTimeKind.Local);

        // Act
        item.Value = changed;

        // Assert
        Assert.Equal(changed, model.When);
        Assert.Equal(changed, item.Value);
        Assert.Equal(changed.Date, datePicker.SelectedDate?.Date);
    }

    [StaFact]
    public void DateOnlyEditor_PickingADate_WritesTheDate()
    {
        // Arrange
        var model = new Dates { Day = new DateOnly(2026, 3, 4) };
        var datePicker = CreateDateEditor(model, nameof(Dates.Day));

        // Act
        datePicker.SelectedDate = new DateTime(2026, 5, 6, 0, 0, 0, DateTimeKind.Unspecified);

        // Assert
        Assert.Equal(new DateOnly(2026, 5, 6), model.Day);
    }

    private static (TextBox TextBox, PropertyGridItem Item) CreateTimeEditor(
        Times model,
        string propertyName)
    {
        var propertyInfo = typeof(Times).GetProperty(propertyName)!;
        var item = new PropertyGridItem(propertyInfo, model, []);
        var sut = new TimeOnlyPropertyEditor();
        var textBox = (TextBox)sut.CreateEditor(item);
        sut.BindToProperty(textBox, item);
        return (textBox, item);
    }

    private static DatePicker CreateDateEditor(
        Dates model,
        string propertyName)
    {
        var propertyInfo = typeof(Dates).GetProperty(propertyName)!;
        var item = new PropertyGridItem(propertyInfo, model, []);
        var sut = new DateTimePropertyEditor();
        var datePicker = (DatePicker)sut.CreateEditor(item);
        sut.BindToProperty(datePicker, item);
        return datePicker;
    }

    private sealed class Times
    {
        public TimeSpan Duration { get; set; }

        public TimeSpan? OptionalDuration { get; set; }

        public TimeOnly Clock { get; set; }
    }

    private sealed class Dates
    {
        public DateTime When { get; set; }

        public DateTimeOffset Stamp { get; set; }

        public DateOnly Day { get; set; }
    }
}