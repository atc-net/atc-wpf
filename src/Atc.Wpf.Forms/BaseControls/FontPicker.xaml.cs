namespace Atc.Wpf.Forms.BaseControls;

public partial class FontPicker
{
    [DependencyProperty(
        DefaultValue = "Segoe UI",
        GeneratePartialHooks = true)]
    private FontFamily? selectedFontFamily;

    [DependencyProperty(
        DefaultValue = FontDescription.DefaultSize,
        GeneratePartialHooks = true)]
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
    /// Gets or sets the summary text shown in the picker, such as the font family and size in points.
    /// </summary>
    [DependencyProperty(
        DefaultValue = "",
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault)]
    private string? displayText;

    /// <summary>
    /// Occurs when a font is chosen in the font picker dialog.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<FontDescription>>? FontChanged;

    /// <summary>
    /// Initializes a new instance of the <see cref="FontPicker"/> class.
    /// </summary>
    public FontPicker()
    {
        SetCurrentValue(SelectedFontWeightProperty, FontWeights.Normal);
        SetCurrentValue(SelectedFontStyleProperty, FontStyles.Normal);
        SetCurrentValue(SelectedFontStretchProperty, FontStretches.Normal);

        InitializeComponent();
        UpdateClearButton();

        Loaded += OnLoaded;
    }

    /// <summary>
    /// Creates a <see cref="FontDescription"/> from the currently selected font settings.
    /// </summary>
    /// <returns>A new <see cref="FontDescription"/> describing the selected font.</returns>
    [SuppressMessage("Performance", "CA1024:Use properties where appropriate", Justification = "Returns a new instance per call.")]
    public FontDescription GetFontDescription()
        => new(
            SelectedFontFamily ?? new FontFamily("Segoe UI"),
            SelectedFontSize,
            SelectedFontWeight,
            SelectedFontStyle,
            SelectedFontStretch,
            SelectedForegroundBrush,
            SelectedBackgroundBrush,
            SelectedTextDecorations);

    /// <summary>
    /// Applies the settings of a <see cref="FontDescription"/> to the selected font properties.
    /// </summary>
    /// <param name="fontDescription">The font description to apply.</param>
    public void SetFontDescription(FontDescription fontDescription)
    {
        ArgumentNullException.ThrowIfNull(fontDescription);

        SetCurrentValue(SelectedFontFamilyProperty, fontDescription.Family);
        SetCurrentValue(SelectedFontSizeProperty, fontDescription.Size);
        SetCurrentValue(SelectedFontWeightProperty, fontDescription.Weight);
        SetCurrentValue(SelectedFontStyleProperty, fontDescription.Style);
        SetCurrentValue(SelectedFontStretchProperty, fontDescription.Stretch);

        if (fontDescription.Foreground is not null)
        {
            SetCurrentValue(SelectedForegroundBrushProperty, fontDescription.Foreground);
        }

        if (fontDescription.Background is not null)
        {
            SetCurrentValue(SelectedBackgroundBrushProperty, fontDescription.Background);
        }

        if (fontDescription.TextDecorations is not null)
        {
            SetCurrentValue(SelectedTextDecorationsProperty, fontDescription.TextDecorations);
        }
    }

    private void OnLoaded(
        object sender,
        RoutedEventArgs e)
    {
        ThemeBrushHelper.ApplyDefaults(
            this,
            SelectedForegroundBrushProperty,
            SelectedBackgroundBrushProperty);
        UpdateDisplayText();
    }

    partial void OnSelectedFontFamilyChanged(
        FontFamily? oldValue,
        FontFamily? newValue)
        => UpdateDisplayText();

    partial void OnSelectedFontSizeChanged(
        double oldValue,
        double newValue)
        => UpdateDisplayText();

    private void UpdateDisplayText()
    {
        var family = SelectedFontFamily?.Source ?? string.Empty;
        var size = SelectedFontSize.ToString("0.#", GlobalizationConstants.EnglishCultureInfo);

        var text = string.IsNullOrEmpty(family)
            ? string.Empty
            : $"{family}  {size}pt";

        SetCurrentValue(DisplayTextProperty, text);
    }

    /// <summary>
    /// Puts the font back to the picker's defaults (Segoe UI at the default size, normal weight, style and stretch,
    /// the theme's colors, no decorations), as the clear button does, and raises <see cref="FontChanged"/>.
    /// </summary>
    internal void ResetFont()
    {
        var oldFont = GetFontDescription();
        SetCurrentValue(SelectedFontFamilyProperty, new FontFamily("Segoe UI"));
        SetCurrentValue(SelectedFontSizeProperty, FontDescription.DefaultSize);
        SetCurrentValue(SelectedFontWeightProperty, FontWeights.Normal);
        SetCurrentValue(SelectedFontStyleProperty, FontStyles.Normal);
        SetCurrentValue(SelectedFontStretchProperty, FontStretches.Normal);
        SetCurrentValue(SelectedTextDecorationsProperty, value: null);
        SetCurrentValue(SelectedForegroundBrushProperty, TryFindResource("AtcApps.Brushes.ThemeForeground") as SolidColorBrush);
        SetCurrentValue(SelectedBackgroundBrushProperty, TryFindResource("AtcApps.Brushes.ThemeBackground") as SolidColorBrush);
        UpdateDisplayText();

        FontChanged?.Invoke(
            this,
            new ValueChangedEventArgs<FontDescription>(
                ControlHelper.GetIdentifier(this),
                oldValue: oldFont,
                newValue: GetFontDescription()));
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(
        DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        if (e.Property == TextBoxHelper.ClearTextButtonProperty ||
            e.Property == IsEnabledProperty ||
            e.Property == SelectedFontFamilyProperty ||
            e.Property == SelectedFontSizeProperty ||
            e.Property == SelectedFontWeightProperty ||
            e.Property == SelectedFontStyleProperty ||
            e.Property == SelectedFontStretchProperty ||
            e.Property == SelectedTextDecorationsProperty)
        {
            UpdateClearButton();
        }
    }

    /// <summary>
    /// Gets a value indicating whether the font is the picker's default font (what <see cref="ResetFont"/> gives),
    /// leaving the colors aside: they follow the theme.
    /// </summary>
    internal bool IsDefaultFont
        => string.Equals(SelectedFontFamily?.Source, "Segoe UI", StringComparison.Ordinal) &&
           SelectedFontSize.IsEqual(FontDescription.DefaultSize) &&
           SelectedFontWeight == FontWeights.Normal &&
           SelectedFontStyle == FontStyles.Normal &&
           SelectedFontStretch == FontStretches.Normal &&
           (SelectedTextDecorations is null || SelectedTextDecorations.Count == 0);

    // The × is shown only when it would do something: the font isn't the default font already.
    private void UpdateClearButton()
    {
        if (PartClearButton is null)
        {
            return;
        }

        PartClearButton.Visibility = !TextBoxHelper.GetClearTextButton(this)
            ? Visibility.Collapsed
            : IsDefaultFont || !IsEnabled
                ? Visibility.Hidden
                : Visibility.Visible;
    }

    private void OnClearClick(
        object sender,
        RoutedEventArgs e)
        => ResetFont();

    private void OnEditClick(
        object sender,
        RoutedEventArgs e)
    {
        var ownerWindow = Window.GetWindow(this)
            ?? Application.Current?.MainWindow
            ?? throw new InvalidOperationException(
                "FontPicker could not determine an owner window for the FontPickerDialogBox.");

        var dialog = new FontPickerDialogBox(
            ownerWindow,
            GetFontDescription())
        {
            ShowFontFamily = ShowFontFamily,
            ShowFontSize = ShowFontSize,
            ShowFontWeight = ShowFontWeight,
            ShowFontStyle = ShowFontStyle,
            ShowFontStretch = ShowFontStretch,
            ShowForegroundColor = ShowForegroundColor,
            ShowBackgroundColor = ShowBackgroundColor,
            ShowTextDecorations = ShowTextDecorations,
            ShowQuickToggles = ShowQuickToggles,
            ShowPreview = ShowPreview,
            IsFontFamilyEnabled = IsFontFamilyEnabled,
            IsFontSizeEnabled = IsFontSizeEnabled,
            IsFontWeightEnabled = IsFontWeightEnabled,
            IsFontStyleEnabled = IsFontStyleEnabled,
            IsFontStretchEnabled = IsFontStretchEnabled,
            IsForegroundColorEnabled = IsForegroundColorEnabled,
            IsBackgroundColorEnabled = IsBackgroundColorEnabled,
            IsTextDecorationsEnabled = IsTextDecorationsEnabled,
            ColorEditorMode = ColorEditorMode,
            SelectedForegroundBrush = SelectedForegroundBrush,
            SelectedBackgroundBrush = SelectedBackgroundBrush,
            SelectedTextDecorations = SelectedTextDecorations,
            PreviewText = PreviewText,
        };

        var dialogResult = dialog.ShowDialog();
        if (!dialogResult.HasValue || !dialogResult.Value)
        {
            return;
        }

        var newFont = dialog.SelectedFontDescription;
        if (newFont is null)
        {
            return;
        }

        var oldFont = GetFontDescription();
        SetFontDescription(newFont);
        UpdateDisplayText();

        FontChanged?.Invoke(
            this,
            new ValueChangedEventArgs<FontDescription>(
                ControlHelper.GetIdentifier(this),
                oldValue: oldFont,
                newValue: newFont));
    }
}