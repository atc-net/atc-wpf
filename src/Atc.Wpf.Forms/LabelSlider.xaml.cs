namespace Atc.Wpf.Forms;

public partial class LabelSlider : ILabelSlider
{
    [DependencyProperty(
        DefaultValue = 0,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal)]
    private int minimum;

    [DependencyProperty(
        DefaultValue = 100,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal)]
    private int maximum;

    [DependencyProperty(
        DefaultValue = AutoToolTipPlacement.TopLeft,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal)]
    private AutoToolTipPlacement autoToolTipPlacement;

    [DependencyProperty(DefaultValue = 5)]
    private int tickFrequency;

    [DependencyProperty(
        DefaultValue = TickPlacement.BottomRight,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal)]
    private TickPlacement tickPlacement;

    [DependencyProperty(
        DefaultValue = 0,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal,
        PropertyChangedCallback = nameof(OnValueChanged),
        IsAnimationProhibited = true,
        DefaultUpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged)]
    private int value;

    /// <summary>
    /// Occurs when the slider <c>Value</c> changes.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<int?>>? ValueChanged;

    /// <summary>
    /// Initializes a new instance of the <see cref="LabelSlider"/> class.
    /// </summary>
    public LabelSlider()
    {
        InitializeComponent();
    }

    /// <inheritdoc />
    public override bool IsValid()
    {
        ValidateValue(
            new DependencyPropertyChangedEventArgs(ValueProperty, Value, Value),
            this,
            raiseEvents: false);
        return string.IsNullOrEmpty(ValidationText) && !HasDataErrors;
    }

    private static void OnValueChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (LabelSlider)d;

        ValidateValue(e, control, raiseEvents: true);
    }

    private static void ValidateValue(
        DependencyPropertyChangedEventArgs e,
        LabelSlider control,
        bool raiseEvents)
    {
        if (e.NewValue is not int newValue)
        {
            control.ValidationText = Validations.ValueShouldBeAInteger;
            return;
        }

        control.ValidationText = string.Empty;

        if (e.OldValue is not int oldValue)
        {
            return;
        }

        if (raiseEvents)
        {
            control.ValueChanged?.Invoke(
                control,
                new ValueChangedEventArgs<int?>(
                    control.Identifier,
                    oldValue,
                    newValue));
        }
    }
}