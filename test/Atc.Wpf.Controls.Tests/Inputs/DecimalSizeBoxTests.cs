namespace Atc.Wpf.Controls.Tests.Inputs;

/// <summary>
/// The culture tests change the UI culture, which is process-wide, so these tests don't run alongside others.
/// </summary>
[Collection(nameof(UiCultureTestGroup))]
public sealed class DecimalSizeBoxTests : IDisposable
{
    private const string TemplateXaml =
        "<ControlTemplate " +
        "xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" " +
        "xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\">" +
        "<Grid>" +
        "<TextBox x:Name=\"PART_TextBox\" />" +
        "<RepeatButton x:Name=\"PART_NumericUpButton\" />" +
        "<RepeatButton x:Name=\"PART_NumericDownButton\" />" +
        "</Grid>" +
        "</ControlTemplate>";

    private readonly CultureInfo originalUiCulture = Atc.Wpf.Translation.CultureManager.UiCulture;

    public DecimalSizeBoxTests()
        => Atc.Wpf.Translation.CultureManager.UiCulture = CultureInfo.GetCultureInfo("en-US");

    public void Dispose()
    {
        Atc.Wpf.Translation.CultureManager.UiCulture = originalUiCulture;
        Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();
    }

    [StaFact]
    public void Defaults_SuitASize()
    {
        var sut = new DecimalSizeBox();

        Assert.Equal(0m, sut.ValueWidth);
        Assert.Equal(0m, sut.ValueHeight);
        Assert.Equal(0m, sut.Minimum);
        Assert.Equal(decimal.MaxValue, sut.Maximum);
        Assert.Equal(2, sut.DecimalPlaces);
        Assert.Equal(string.Empty, sut.SuffixText);
        Assert.Equal("×", sut.Separator);
        Assert.Equal(string.Empty, sut.PrefixTextWidth);
        Assert.Equal(string.Empty, sut.PrefixTextHeight);
        Assert.False(sut.HideUpDownButtons);
    }

    [StaTheory]
    [InlineData(nameof(DecimalSizeBox.ValueWidthProperty))]
    [InlineData(nameof(DecimalSizeBox.ValueHeightProperty))]
    public void ValueProperty_BindsTwoWay_AndUpdatesTheSourceOnLostFocus(
        string fieldName)
    {
        var property = (DependencyProperty)typeof(DecimalSizeBox).GetField(fieldName)!.GetValue(null)!;

        var metadata = Assert.IsType<FrameworkPropertyMetadata>(property.GetMetadata(typeof(DecimalSizeBox)));

        Assert.True(metadata.BindsTwoWayByDefault);
        Assert.True(metadata.IsAnimationProhibited);
        Assert.Equal(UpdateSourceTrigger.LostFocus, metadata.DefaultUpdateSourceTrigger);
    }

    [StaFact]
    public void Settings_AreForwardedToBothInnerBoxes_AndTheSeparator()
    {
        var sut = CreateMeasured(
            new DecimalSizeBox
            {
                DecimalPlaces = 3,
                Minimum = 0.5m,
                Maximum = 10m,
                SuffixText = "m",
                Separator = "by",
                PrefixTextWidth = "W: ",
                PrefixTextHeight = "H: ",
                HideUpDownButtons = true,
            });

        var (width, height) = InnerBoxes(sut);

        foreach (var box in new[] { width, height })
        {
            Assert.Equal(3, box.DecimalPlaces);
            Assert.Equal(0.5, box.Minimum);
            Assert.Equal(10, box.Maximum);
            Assert.Equal("m", box.SuffixText);
            Assert.True(box.HideUpDownButtons);
        }

        Assert.Equal("W: ", width.PrefixText);
        Assert.Equal("H: ", height.PrefixText);
        Assert.Equal("by", SeparatorText(sut).Text);
    }

    [StaTheory]
    [InlineData("da-DK", "3,00", "0,10")]
    [InlineData("en-US", "3.00", "0.10")]
    public void Values_AreShownWithTheDecimalPlaces_AndTheUiCultureSeparator(
        string cultureName,
        string expectedWidth,
        string expectedHeight)
    {
        Atc.Wpf.Translation.CultureManager.UiCulture = CultureInfo.GetCultureInfo(cultureName);

        var sut = CreateMeasured(
            new DecimalSizeBox
            {
                SuffixText = "m",
                ValueWidth = 3m,
                ValueHeight = 0.1m,
            });

        var (width, height) = InnerBoxes(sut);

        Assert.Equal(expectedWidth, TextOf(width));
        Assert.Equal(expectedHeight, TextOf(height));
        Assert.Equal(3m, sut.ValueWidth);
        Assert.Equal(0.1m, sut.ValueHeight);
    }

    [StaFact]
    public void InnerBoxEdited_UpdatesTheValue_AndKeepsTheDecimals()
    {
        var sut = CreateMeasured(new DecimalSizeBox { ValueWidth = 3m, ValueHeight = 5m });
        var (width, height) = InnerBoxes(sut);

        width.Value = 2.75;
        UpdateSource(width);
        height.Value = 0.1;
        UpdateSource(height);

        Assert.Equal(2.75m, sut.ValueWidth);
        Assert.Equal(0.1m, sut.ValueHeight);
    }

    [StaFact]
    public void ValueAboveMaximum_IsClampedToTheMaximum_InTheControlAndTheInnerBox()
    {
        var sut = CreateMeasured(new DecimalSizeBox { Maximum = 10m, ValueWidth = 3m });
        var (width, _) = InnerBoxes(sut);

        sut.ValueWidth = 25m;

        Assert.Equal(10m, sut.ValueWidth);
        Assert.Equal(10, width.Value);
    }

    [StaFact]
    public void ValueBelowMinimum_IsClampedToTheMinimum_InTheControlAndTheInnerBox()
    {
        var sut = CreateMeasured(new DecimalSizeBox { Minimum = 0.5m, ValueHeight = 3m });
        var (_, height) = InnerBoxes(sut);

        sut.ValueHeight = 0.1m;

        Assert.Equal(0.5m, sut.ValueHeight);
        Assert.Equal(0.5, height.Value);
    }

    [StaFact]
    public void LimitsChanged_ClampTheValuesAgain()
    {
        var sut = new DecimalSizeBox { ValueWidth = 3m, ValueHeight = 50m };

        sut.Maximum = 10m;
        sut.Minimum = 5m;

        Assert.Equal(5m, sut.ValueWidth);
        Assert.Equal(10m, sut.ValueHeight);
    }

    [StaFact]
    public void BoundValueAboveMaximum_IsShownClamped()
    {
        var source = new SizeSource { Width = 250m, Height = 5m };
        var sut = new DecimalSizeBox { Maximum = 100m, DataContext = source };
        sut.SetBinding(DecimalSizeBox.ValueWidthProperty, new Binding(nameof(SizeSource.Width)));
        CreateMeasured(sut);
        var (width, _) = InnerBoxes(sut);

        Assert.Equal(100m, sut.ValueWidth);
        Assert.Equal(100, width.Value);
        Assert.Equal("100.00", TextOf(width));
    }

    [StaFact]
    public void BoundValues_FlowBothWays()
    {
        var source = new SizeSource { Width = 3m, Height = 5m };
        var sut = new DecimalSizeBox { DataContext = source };
        sut.SetBinding(DecimalSizeBox.ValueWidthProperty, new Binding(nameof(SizeSource.Width)));
        sut.SetBinding(DecimalSizeBox.ValueHeightProperty, new Binding(nameof(SizeSource.Height)));
        CreateMeasured(sut);
        var (width, height) = InnerBoxes(sut);

        Assert.Equal(3, width.Value);
        Assert.Equal(5, height.Value);

        source.Width = 4.5m;
        Assert.Equal(4.5, width.Value);

        height.Value = 6.25;
        UpdateSource(height);
        BindingOperations.GetBindingExpression(sut, DecimalSizeBox.ValueHeightProperty)!.UpdateSource();

        Assert.Equal(6.25m, source.Height);
    }

    [StaFact]
    public void InnerBoxChanged_RaisesValueWidthChanged_WithDecimalValues()
    {
        var sut = CreateMeasured(new DecimalSizeBox { ValueWidth = 3m });
        var raised = new List<RoutedPropertyChangedEventArgs<decimal>>();
        sut.AddHandler(
            DecimalSizeBox.ValueWidthChangedEvent,
            new RoutedPropertyChangedEventHandler<decimal>((_, e) => raised.Add(e)));
        var (width, _) = InnerBoxes(sut);

        width.Value = 3.5;

        var e = Assert.Single(raised);
        Assert.Equal(3m, e.OldValue);
        Assert.Equal(3.5m, e.NewValue);
    }

    [StaFact]
    public void ValueChangedWithoutFocus_DoesNotRaiseLostFocusEvents()
    {
        var sut = new DecimalSizeBox { ValueWidth = 3m, ValueHeight = 5m };
        var raised = false;
        sut.ValueWidthLostFocus += (_, _) => raised = true;
        sut.ValueHeightLostFocus += (_, _) => raised = true;

        sut.ValueWidth = 4m;
        sut.ValueHeight = 6m;

        Assert.False(raised);
    }

    [StaFact]
    public void InnerBoxLosesFocusAfterAChange_RaisesValueHeightLostFocusOnceWithOldAndNewValue()
    {
        var sut = CreateMeasured(new DecimalSizeBox { ValueWidth = 3m, ValueHeight = 5m });
        var raisedHeight = new List<ValueChangedEventArgs<decimal?>>();
        var raisedWidth = false;
        sut.ValueHeightLostFocus += (_, e) => raisedHeight.Add(e);
        sut.ValueWidthLostFocus += (_, _) => raisedWidth = true;
        var (_, height) = InnerBoxes(sut);
        GotFocus(height);
        sut.ValueHeight = 5.5m;
        sut.ValueHeight = 5.25m;

        LostFocus(height);

        var e = Assert.Single(raisedHeight);
        Assert.Equal(5m, e.OldValue);
        Assert.Equal(5.25m, e.NewValue);
        Assert.False(raisedWidth);
    }

    private static DecimalSizeBox CreateMeasured(DecimalSizeBox control)
    {
        var (width, height) = InnerBoxes(control);
        foreach (var box in new[] { width, height })
        {
            box.Speedup = false;
            box.Template = (ControlTemplate)XamlReader.Parse(TemplateXaml);
            box.ApplyTemplate();

            // DecimalBox applies its DecimalPlaces format when it is loaded.
            box.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent));
        }

        control.Measure(new Size(400, 100));
        control.Arrange(new Rect(0, 0, 400, 100));
        Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.ApplicationIdle, new Action(() => { }));
        return control;
    }

    private static (DecimalBox Width, DecimalBox Height) InnerBoxes(
        DecimalSizeBox control)
    {
        var boxes = LogicalTreeHelper
            .GetChildren((DependencyObject)control.Content)
            .OfType<DecimalBox>()
            .ToArray();
        return (boxes[0], boxes[1]);
    }

    private static TextBlock SeparatorText(DecimalSizeBox control)
        => LogicalTreeHelper
            .GetChildren((DependencyObject)control.Content)
            .OfType<TextBlock>()
            .Single();

    private static string TextOf(NumericBox box)
        => ((TextBox)box.Template.FindName("PART_TextBox", box)).Text;

    private static void UpdateSource(NumericBox box)
        => BindingOperations.GetBindingExpression(box, NumericBox.ValueProperty)?.UpdateSource();

    private static void GotFocus(UIElement editor)
        => editor.RaiseEvent(new RoutedEventArgs(UIElement.GotFocusEvent, editor));

    private static void LostFocus(UIElement editor)
        => editor.RaiseEvent(new RoutedEventArgs(UIElement.LostFocusEvent, editor));

    private sealed class SizeSource : INotifyPropertyChanged
    {
        private decimal width;
        private decimal height;

        public event PropertyChangedEventHandler? PropertyChanged;

        public decimal Width
        {
            get => width;
            set
            {
                width = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Width)));
            }
        }

        public decimal Height
        {
            get => height;
            set
            {
                height = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Height)));
            }
        }
    }
}