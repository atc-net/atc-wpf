namespace Atc.Wpf.Controls.ColorEditing;

public partial class HueSlider
{
    [DependencyProperty(
        DefaultValue = 0.0,
        PropertyChangedCallback = nameof(OnHueChanged))]
    private double hue;

    /// <summary>Initializes a new instance of the <see cref="HueSlider"/> class.</summary>
    public HueSlider()
    {
        InitializeComponent();
    }

    /// <inheritdoc />
    internal override double RangeMaximum => 360;

    /// <inheritdoc />
    internal override double RangeValue
    {
        get => Hue;
        set => Hue = System.Math.Clamp(value, 0, 360);
    }

    /// <inheritdoc />
    internal override string AutomationLabel
        => Atc.Wpf.Controls.Resources.Miscellaneous.Hue;

    /// <inheritdoc />
    protected override void StepBy(int steps)
        => Hue = System.Math.Clamp(Hue + steps, 0, 360);

    /// <inheritdoc />
    protected override void StepToEdge(bool toEnd)
        => Hue = toEnd ? 360 : 0;

    /// <inheritdoc />
    protected override void OnAdornerPositionChanged(double verticalPercent)
    {
        var color = hueGradients.GradientStops.GetColorAtOffset(verticalPercent);
        AdornerColor = color;
        Hue = color.GetHue();
    }

    private static void OnHueChanged(
        DependencyObject o,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (HueSlider)o;
        control.UpdateAdorner((double)e.NewValue);
        control.NotifyValueChanged((double)e.OldValue, (double)e.NewValue);
    }

    private void UpdateAdorner(double hue)
    {
        var percent = hue / 360;

        // Make it so that the arrow doesn't jump back to the top when it goes to the bottom
        // (only for the mouse: a key or the code that sets 0 means the top)
        var mousePos = Mouse.GetPosition(this);
        if (IsPointerUpdate && percent.IsZero() && ActualHeight - mousePos.Y < 1)
        {
            percent = 1;
        }

        AdornerVerticalPercent = percent;
        AdornerColor = ColorHelper.GetColorFromHsv(hue, 1, 1);
    }
}