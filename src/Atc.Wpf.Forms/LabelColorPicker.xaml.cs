namespace Atc.Wpf.Forms;

public partial class LabelColorPicker : ILabelColorPicker
{
    [DependencyProperty(DefaultValue = RenderColorIndicatorType.Square)]
    private RenderColorIndicatorType renderColorIndicatorType;

    /// <summary>
    /// Whether an × beside the color empties it (a mandatory field then shows its validation message). Off by
    /// default.
    /// </summary>
    [DependencyProperty(DefaultValue = false)]
    private bool showClearTextButton;

    [DependencyProperty(
        DefaultValue = "Black",
        PropertyChangedCallback = nameof(OnColorValueChanged))]
    private Color? colorValue;

    [DependencyProperty(
        DefaultValue = "Black",
        PropertyChangedCallback = nameof(OnBrushValueChanged))]
    private SolidColorBrush? brushValue;

    /// <summary>
    /// Occurs when a color is picked in the inner color picker.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<Color>>? ColorChanged;

    /// <summary>
    /// Initializes a new instance of the <see cref="LabelColorPicker"/> class.
    /// </summary>
    public LabelColorPicker()
    {
        InitializeComponent();

        var colorPickers = this
            .FindChildren<ColorPicker>()
            .ToList();
        if (colorPickers.Count != 1)
        {
            throw new UnexpectedTypeException($"{nameof(LabelColorPicker)} should only contains one {nameof(ColorPicker)}");
        }

        InnerColorPicker = colorPickers[0];
        InnerColorPicker.ColorChanged += OnColorChanged;
        InnerColorPicker.ColorCleared += OnColorCleared;
    }

    internal ColorPicker InnerColorPicker { get; }

    /// <inheritdoc />
    public override bool IsValid()
    {
        Validate();
        return string.IsNullOrEmpty(ValidationText) && !HasDataErrors;
    }

    /// <summary>
    /// The color can be cleared (null), so a mandatory picker needs a value.
    /// </summary>
    private void Validate()
        => ValidationText = IsMandatory && ColorValue is null
            ? Validations.FieldIsRequired
            : string.Empty;

    private static void OnColorValueChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (LabelColorPicker)d;
        control.Validate();

        if (e.NewValue is not Color color)
        {
            return;
        }

        if (control.BrushValue?.Color != color)
        {
            control.SetCurrentValue(
                BrushValueProperty,
                new SolidColorBrush(color));
        }
    }

    private static void OnBrushValueChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (LabelColorPicker)d;

        if (e.NewValue is not SolidColorBrush brush)
        {
            return;
        }

        if (control.ColorValue != brush.Color)
        {
            control.SetCurrentValue(
                ColorValueProperty,
                brush.Color);
        }
    }

    /// <summary>
    /// The clear button of the inner picker empties the color; a mandatory picker then shows its message.
    /// </summary>
    private void OnColorCleared(
        object? sender,
        EventArgs e)
    {
        SetCurrentValue(BrushValueProperty, value: null);
        SetCurrentValue(ColorValueProperty, value: null);
    }

    private void OnColorChanged(
        object? sender,
        ValueChangedEventArgs<Color> e)
    {
        ArgumentNullException.ThrowIfNull(e);

        var oldValue = ColorValue ?? Colors.Transparent;
        var solidColorBrush = SolidColorBrushHelper.GetBrushFromHex(e.NewValue.ToString(GlobalizationConstants.EnglishCultureInfo))!;

        SetCurrentValue(
            BrushValueProperty,
            solidColorBrush);
        SetCurrentValue(
            ColorValueProperty,
            solidColorBrush.Color);

        ColorChanged?.Invoke(
            this,
            new ValueChangedEventArgs<Color>(
                Identifier,
                oldValue,
                solidColorBrush.Color));
    }
}