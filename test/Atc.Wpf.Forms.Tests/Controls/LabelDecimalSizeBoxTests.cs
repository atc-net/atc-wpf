namespace Atc.Wpf.Forms.Tests.Controls;

public sealed class LabelDecimalSizeBoxTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void Defaults_SuitASize()
    {
        var sut = new LabelDecimalSizeBox();

        Assert.Equal(0m, sut.ValueWidth);
        Assert.Equal(0m, sut.ValueHeight);
        Assert.Equal(0m, sut.Minimum);
        Assert.Equal(decimal.MaxValue, sut.Maximum);
        Assert.Equal(2, sut.DecimalPlaces);
        Assert.Equal(string.Empty, sut.SuffixText);
        Assert.Equal("×", sut.Separator);
    }

    [StaFact]
    public void MinimumDefault_IsOnlyChangedForTheSizeBox()
        => Assert.Equal(decimal.MinValue, new LabelDecimalXyBox().Minimum);

    [StaFact]
    public void ValueOutsideTheLimits_IsClamped()
    {
        var sut = new LabelDecimalSizeBox { Minimum = 0.5m, Maximum = 10m };

        sut.ValueWidth = 25m;
        sut.ValueHeight = 0.1m;

        Assert.Equal(10m, sut.ValueWidth);
        Assert.Equal(0.5m, sut.ValueHeight);
    }

    [StaFact]
    public void LimitsChanged_ClampTheValuesAgain()
    {
        var sut = new LabelDecimalSizeBox { ValueWidth = 3m, ValueHeight = 50m };

        sut.Maximum = 10m;
        sut.Minimum = 5m;

        Assert.Equal(5m, sut.ValueWidth);
        Assert.Equal(10m, sut.ValueHeight);
    }

    [StaFact]
    public void Settings_AreForwardedToTheInnerSizeBox()
    {
        var sut = CreateMeasured(
            new LabelDecimalSizeBox
            {
                DecimalPlaces = 1,
                Minimum = 0.1m,
                Maximum = 100m,
                SuffixText = "m",
                Separator = "by",
                PrefixTextWidth = "W: ",
                PrefixTextHeight = "H: ",
                HideUpDownButtons = true,
                ValueWidth = 3m,
                ValueHeight = 5.5m,
            });

        var inner = FindLogical<DecimalSizeBox>(sut);

        Assert.Equal(1, inner.DecimalPlaces);
        Assert.Equal(0.1m, inner.Minimum);
        Assert.Equal(100m, inner.Maximum);
        Assert.Equal("m", inner.SuffixText);
        Assert.Equal("by", inner.Separator);
        Assert.Equal("W: ", inner.PrefixTextWidth);
        Assert.Equal("H: ", inner.PrefixTextHeight);
        Assert.True(inner.HideUpDownButtons);
        Assert.Equal(3m, inner.ValueWidth);
        Assert.Equal(5.5m, inner.ValueHeight);
    }

    [StaFact]
    public void InnerSizeBoxEdited_UpdatesTheValue_AndRaisesValueWidthChanged()
    {
        var sut = CreateMeasured(new LabelDecimalSizeBox { ValueWidth = 3m });
        var raised = new List<RoutedPropertyChangedEventArgs<decimal>>();
        sut.AddHandler(
            LabelDecimalSizeBox.ValueWidthChangedEvent,
            new RoutedPropertyChangedEventHandler<decimal>((_, e) => raised.Add(e)));
        var innerBox = FindLogical<DecimalBox>(sut);

        innerBox.Value = 3.25;
        BindingOperations.GetBindingExpression(innerBox, NumericBox.ValueProperty)?.UpdateSource();
        BindingOperations.GetBindingExpression(FindLogical<DecimalSizeBox>(sut), DecimalSizeBox.ValueWidthProperty)?.UpdateSource();

        Assert.Equal(3.25m, sut.ValueWidth);
        Assert.Contains(raised, e => e.OldValue == 3m && e.NewValue == 3.25m);
    }

    [StaFact]
    public void ValueChangedWithoutFocus_DoesNotRaiseLostFocusEvents()
    {
        var sut = new LabelDecimalSizeBox { ValueWidth = 3m, ValueHeight = 5m };
        var raised = false;
        sut.ValueWidthLostFocus += (_, _) => raised = true;
        sut.ValueHeightLostFocus += (_, _) => raised = true;

        sut.ValueWidth = 4m;
        sut.ValueHeight = 6m;

        Assert.False(raised);
    }

    [StaFact]
    public void EditedThenFocusLost_RaisesValueWidthLostFocusOnceWithOldAndNewValue()
    {
        var sut = new LabelDecimalSizeBox { ValueWidth = 3m, ValueHeight = 5m };
        var raisedWidth = new List<ValueChangedEventArgs<decimal?>>();
        var raisedHeight = false;
        sut.ValueWidthLostFocus += (_, e) => raisedWidth.Add(e);
        sut.ValueHeightLostFocus += (_, _) => raisedHeight = true;
        FocusEvents.GotFocus(sut);
        sut.ValueWidth = 2.5m;
        sut.ValueWidth = 2.75m;

        FocusEvents.LostFocus(sut);

        var e = Assert.Single(raisedWidth);
        Assert.Equal(3m, e.OldValue);
        Assert.Equal(2.75m, e.NewValue);
        Assert.False(raisedHeight);
    }

    [StaFact]
    public void Factory_WithRangeAttribute_UsesMinimumAndMaximum()
    {
        var propertyInfo = typeof(RangeModel).GetProperty(nameof(RangeModel.ResolutionWithIntegerRange))!;

        var actual = LabelControlFactory.CreateLabelDecimalSizeBox(
            propertyInfo,
            groupIdentifier: string.Empty,
            isReadOnly: false,
            propertyInfo.PropertyType,
            valueWidth: 3m,
            valueHeight: 5m);

        Assert.Equal(1m, actual.Minimum);
        Assert.Equal(4096m, actual.Maximum);
        Assert.Equal(3m, actual.ValueWidth);
        Assert.Equal(5m, actual.ValueHeight);
    }

    [StaFact]
    public void Factory_WithoutRange_KeepsTheDefaultLimits()
    {
        var propertyInfo = typeof(RangeModel).GetProperty(nameof(RangeModel.WindowSize))!;

        var actual = LabelControlFactory.CreateLabelDecimalSizeBox(
            propertyInfo,
            groupIdentifier: string.Empty,
            isReadOnly: true,
            propertyInfo.PropertyType,
            valueWidth: 0.1m,
            valueHeight: 0.1m);

        Assert.Equal(0m, actual.Minimum);
        Assert.Equal(decimal.MaxValue, actual.Maximum);
        Assert.Equal("Window size", actual.LabelText);
        Assert.False(actual.IsEnabled);
    }

    [StaFact]
    public void GetKeyValues_ReturnsTheSize()
    {
        var control = LabelControlFactory.CreateLabelDecimalSizeBox(
            groupIdentifier: "Layout",
            labelText: "WorldSize",
            isReadOnly: false,
            isMandatory: true,
            inputDataType: typeof(Size),
            valueWidth: 3m,
            valueHeight: 0.1m,
            minimum: null,
            maximum: null);
        var labelControlsForm = new LabelControlsForm();
        labelControlsForm.AddColumn(new List<ILabelControlBase> { control });

        var keyValues = labelControlsForm.GetKeyValues();

        Assert.Equal(new Size(3, 0.1), Assert.Single(keyValues).Value);
        Assert.True(control.IsMandatory);
    }

    private static T CreateMeasured<T>(T control)
        where T : FrameworkElement
    {
        control.Measure(new Size(600, 100));
        control.Arrange(new Rect(0, 0, 600, 100));
        Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.ApplicationIdle, new Action(() => { }));
        return control;
    }

    private static T FindLogical<T>(DependencyObject root)
        where T : DependencyObject
    {
        foreach (var child in LogicalTreeHelper.GetChildren(root).OfType<DependencyObject>())
        {
            if (child is T match)
            {
                return match;
            }

            var found = FindLogicalOrDefault<T>(child);
            if (found is not null)
            {
                return found;
            }
        }

        throw new InvalidOperationException($"No {typeof(T).Name} in the logical tree.");
    }

    private static T? FindLogicalOrDefault<T>(DependencyObject root)
        where T : DependencyObject
    {
        foreach (var child in LogicalTreeHelper.GetChildren(root).OfType<DependencyObject>())
        {
            if (child is T match)
            {
                return match;
            }

            var found = FindLogicalOrDefault<T>(child);
            if (found is not null)
            {
                return found;
            }
        }

        return null;
    }
}