namespace Atc.Wpf.Forms;

public partial class LabelFontPicker : ILabelFontPicker
{
    [DependencyProperty(DefaultValue = "Segoe UI", GeneratePartialHooks = true)]
    private FontFamily? selectedFontFamily;

    /// <summary>
    /// Whether an × beside the font puts it back to the default font. Off by default.
    /// </summary>
    [DependencyProperty(DefaultValue = false)]
    private bool showClearTextButton;

    [DependencyProperty(DefaultValue = FontDescription.DefaultSize)]
    private double selectedFontSize;

    [DependencyProperty]
    private FontWeight selectedFontWeight;

    [DependencyProperty]
    private FontStyle selectedFontStyle;

    [DependencyProperty]
    private FontStretch selectedFontStretch;

    [DependencyProperty(DefaultValue = true)]
    private bool showFontFamily;

    [DependencyProperty(DefaultValue = true)]
    private bool showFontSize;

    [DependencyProperty(DefaultValue = true)]
    private bool showFontWeight;

    [DependencyProperty(DefaultValue = true)]
    private bool showFontStyle;

    [DependencyProperty(DefaultValue = true)]
    private bool showFontStretch;

    [DependencyProperty(DefaultValue = true)]
    private bool showForegroundColor;

    [DependencyProperty(DefaultValue = true)]
    private bool showBackgroundColor;

    [DependencyProperty(DefaultValue = true)]
    private bool showTextDecorations;

    [DependencyProperty(DefaultValue = true)]
    private bool showQuickToggles;

    [DependencyProperty(DefaultValue = true)]
    private bool showPreview;

    [DependencyProperty(DefaultValue = true)]
    private bool isFontFamilyEnabled;

    [DependencyProperty(DefaultValue = true)]
    private bool isFontSizeEnabled;

    [DependencyProperty(DefaultValue = true)]
    private bool isFontWeightEnabled;

    [DependencyProperty(DefaultValue = true)]
    private bool isFontStyleEnabled;

    [DependencyProperty(DefaultValue = true)]
    private bool isFontStretchEnabled;

    [DependencyProperty(DefaultValue = true)]
    private bool isForegroundColorEnabled;

    [DependencyProperty(DefaultValue = true)]
    private bool isBackgroundColorEnabled;

    [DependencyProperty(DefaultValue = true)]
    private bool isTextDecorationsEnabled;

    [DependencyProperty(DefaultValue = FontColorEditorMode.WellKnownColorSelector)]
    private FontColorEditorMode colorEditorMode;

    [DependencyProperty(DefaultValue = "Black")]
    private SolidColorBrush? selectedForegroundBrush;

    [DependencyProperty(DefaultValue = "Transparent")]
    private SolidColorBrush? selectedBackgroundBrush;

    [DependencyProperty]
    private TextDecorationCollection? selectedTextDecorations;

    [DependencyProperty(
        DefaultValue = "The quick brown fox jumps over the lazy dog 0123456789")]
    private string previewText;

    /// <summary>
    /// Occurs when a font is picked in the inner font picker.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<FontDescription>>? FontChanged;

    /// <summary>
    /// Initializes a new instance of the <see cref="LabelFontPicker"/> class.
    /// </summary>
    public LabelFontPicker()
    {
        SetCurrentValue(SelectedFontWeightProperty, FontWeights.Normal);
        SetCurrentValue(SelectedFontStyleProperty, FontStyles.Normal);
        SetCurrentValue(SelectedFontStretchProperty, FontStretches.Normal);

        InitializeComponent();

        var fontPickers = this
            .FindChildren<FontPicker>()
            .ToList();
        if (fontPickers.Count != 1)
        {
            throw new UnexpectedTypeException($"{nameof(LabelFontPicker)} should only contains one {nameof(FontPicker)}");
        }

        fontPickers[0].FontChanged += OnFontChanged;

        Loaded += OnLoaded;
    }

    private void OnLoaded(
        object sender,
        RoutedEventArgs e)
        => ThemeBrushHelper.ApplyDefaults(
            this,
            SelectedForegroundBrushProperty,
            SelectedBackgroundBrushProperty);

    /// <inheritdoc />
    public override bool IsValid()
    {
        Validate();
        return string.IsNullOrEmpty(ValidationText) && !HasDataErrors;
    }

    /// <summary>
    /// The font family can be cleared (null), so a mandatory picker needs a value.
    /// </summary>
    private void Validate()
        => ValidationText = IsMandatory && SelectedFontFamily is null
            ? Validations.FieldIsRequired
            : string.Empty;

    partial void OnSelectedFontFamilyChanged(
        FontFamily? oldValue,
        FontFamily? newValue)
        => Validate();

    private void OnFontChanged(
        object? sender,
        ValueChangedEventArgs<FontDescription> e)
    {
        ArgumentNullException.ThrowIfNull(e);

        FontChanged?.Invoke(
            this,
            new ValueChangedEventArgs<FontDescription>(
                ControlHelper.GetIdentifier(this),
                oldValue: e.OldValue,
                newValue: e.NewValue));
    }
}