namespace Atc.Wpf.Controls.ColorEditing;

public partial class TransparencySlider
{
    [DependencyProperty(
        DefaultValue = nameof(Colors.Red),
        Flags = FrameworkPropertyMetadataOptions.None)]
    private Color color;

    [DependencyProperty(
        DefaultValue = 0,
        PropertyChangedCallback = nameof(OnAlphaChanged))]
    private byte alpha;

    /// <summary>Initializes a new instance of the <see cref="TransparencySlider"/> class.</summary>
    public TransparencySlider()
    {
        InitializeComponent();

        AdornerColor = Colors.Black;
    }

    /// <inheritdoc />
    internal override double RangeMaximum => 255;

    /// <inheritdoc />
    internal override double RangeValue
    {
        get => Alpha;
        set => Alpha = (byte)System.Math.Clamp(System.Math.Round(value), 0, 255);
    }

    /// <inheritdoc />
    internal override string AutomationLabel
        => Atc.Wpf.Controls.Resources.Miscellaneous.Transparency;

    /// <inheritdoc />
    protected override void StepBy(int steps)
        => Alpha = (byte)System.Math.Clamp(Alpha + steps, 0, 255);

    /// <inheritdoc />
    protected override void StepToEdge(bool toEnd)
        => Alpha = toEnd ? (byte)255 : (byte)0;

    private static void OnAlphaChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (TransparencySlider)d;

        control.AdornerVerticalPercent = (byte)e.NewValue / 255D;
        control.NotifyValueChanged((byte)e.OldValue, (byte)e.NewValue);
    }

    /// <inheritdoc />
    protected override void OnAdornerPositionChanged(double verticalPercent)
    {
        Alpha = (byte)(verticalPercent * 255);
    }
}