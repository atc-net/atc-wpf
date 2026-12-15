namespace Atc.Wpf.Forms.BaseControls;

public partial class ColorPicker
{
    [DependencyProperty(
        DefaultValue = RenderColorIndicatorType.Square)]
    private RenderColorIndicatorType renderColorIndicatorType;

    [DependencyProperty(
        DefaultValue = nameof(Brushes.Black),
        PropertyChangedCallback = nameof(OnColorValueChanged))]
    private Color? colorValue;

    [DependencyProperty(
        DefaultValue = nameof(Brushes.Black),
        PropertyChangedCallback = nameof(OnBrushValueChanged))]
    private SolidColorBrush? brushValue;

    /// <summary>
    /// Gets or sets the hex code of the selected color as shown in the picker.
    /// </summary>
    [DependencyProperty(
        DefaultValueExpression = "Brushes.Black.Color.ToString(GlobalizationConstants.EnglishCultureInfo)",
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault)]
    private string? displayHexCode;

    /// <summary>
    /// Occurs when a color is chosen in the color picker dialog.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<Color>>? ColorChanged;

    /// <summary>
    /// Initializes a new instance of the <see cref="ColorPicker"/> class.
    /// </summary>
    public ColorPicker()
    {
        InitializeComponent();
        UpdateClearButton();

        DataContext = this;
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new ColorPickerAutomationPeer(this);

    private static void OnColorValueChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (ColorPicker)d;

        if (e.NewValue is not Color color)
        {
            return;
        }

        if (control.BrushValue?.Color != color)
        {
            control.SetCurrentValue(BrushValueProperty, new SolidColorBrush(color));
        }

        if (control.DisplayHexCode != color.ToString(GlobalizationConstants.EnglishCultureInfo))
        {
            control.SetCurrentValue(DisplayHexCodeProperty, color.ToString(GlobalizationConstants.EnglishCultureInfo));
        }
    }

    private static void OnBrushValueChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (ColorPicker)d;

        if (e.NewValue is not SolidColorBrush brush)
        {
            return;
        }

        if (control.ColorValue != brush.Color)
        {
            control.SetCurrentValue(ColorValueProperty, brush.Color);
        }

        if (control.DisplayHexCode != brush.Color.ToString(GlobalizationConstants.EnglishCultureInfo))
        {
            control.SetCurrentValue(DisplayHexCodeProperty, brush.Color.ToString(GlobalizationConstants.EnglishCultureInfo));
        }
    }

    private void OnClick(
        object sender,
        RoutedEventArgs e)
    {
        // The dialog accepts a missing owner (no application or no window shown) and then opens unowned.
        var ownerWindow = DialogOwner.Find(this);
        var colorDialog = new ColorPickerDialogBox(
            ownerWindow,
            ColorValue ?? Colors.Transparent);

        var dialogResult = colorDialog.ShowDialog();
        if (!dialogResult.HasValue || !dialogResult.Value)
        {
            return;
        }

        ApplyPickedColor(colorDialog.Color);
    }

    /// <summary>
    /// Occurs when the clear button empties the color (<see cref="ColorChanged"/> carries a color, so it can't say so).
    /// </summary>
    internal event EventHandler? ColorCleared;

    /// <summary>
    /// Empties the color, as the clear button does: no color, no brush, no hex code.
    /// </summary>
    internal void ClearColor()
    {
        SetCurrentValue(ColorValueProperty, value: null);
        SetCurrentValue(BrushValueProperty, value: null);
        SetCurrentValue(DisplayHexCodeProperty, string.Empty);
        ColorCleared?.Invoke(this, EventArgs.Empty);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(
        DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        if (e.Property == TextBoxHelper.ClearTextButtonProperty ||
            e.Property == ColorValueProperty ||
            e.Property == IsEnabledProperty)
        {
            UpdateClearButton();
        }
    }

    /// <summary>
    /// The × is shown only when it would do something: there is a color to empty.
    /// </summary>
    private void UpdateClearButton()
    {
        if (PartClearButton is null)
        {
            return;
        }

        PartClearButton.Visibility = !TextBoxHelper.GetClearTextButton(this)
            ? Visibility.Collapsed
            : ColorValue is null || !IsEnabled
                ? Visibility.Hidden
                : Visibility.Visible;
    }

    private void OnClearClick(
        object sender,
        RoutedEventArgs e)
        => ClearColor();

    /// <summary>
    /// Applies a color chosen in the dialog and raises <see cref="ColorChanged"/>.
    /// SetCurrentValue keeps any binding on the values, such as the one from LabelColorPicker.
    /// </summary>
    internal void ApplyPickedColor(Color color)
    {
        var oldValue = ColorValue ?? Colors.Transparent;
        SetCurrentValue(ColorValueProperty, color);
        SetCurrentValue(BrushValueProperty, new SolidColorBrush(color));

        ColorChanged?.Invoke(
            this,
            new ValueChangedEventArgs<Color>(
                ControlHelper.GetIdentifier(this),
                oldValue,
                color));
    }
}