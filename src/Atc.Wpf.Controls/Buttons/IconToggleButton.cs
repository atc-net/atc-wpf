namespace Atc.Wpf.Controls.Buttons;

/// <summary>
/// A toggle button that shows its state as an icon – a lock closed or open, an eye open or closed, a pin, a star, … or
/// an icon pair of the application's own (<see cref="Preset"/>) – with or without a label beside it. Its value is a
/// plain true or false (<see cref="IsOn"/>; never a third state). The default labels are translated; labels given by
/// the consumer win. In colour mode each state has a colour of its own; in black and white the icon takes the
/// foreground. The label is also the tooltip (so an icon that isn't understood can be read) and the name screen readers
/// say, so an icon-only toggle in a compact panel still says what it does.
/// </summary>
[DefaultStyleKey]
public partial class IconToggleButton : ToggleButton
{
    private static readonly DependencyPropertyKey ActualIconPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(ActualIcon),
        typeof(Geometry),
        typeof(IconToggleButton),
        new FrameworkPropertyMetadata(defaultValue: null));

    private static readonly DependencyPropertyKey ActualLabelPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(ActualLabel),
        typeof(string),
        typeof(IconToggleButton),
        new FrameworkPropertyMetadata(string.Empty));

    private static readonly DependencyPropertyKey ActualIconBrushPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(ActualIconBrush),
        typeof(Brush),
        typeof(IconToggleButton),
        new FrameworkPropertyMetadata(defaultValue: null));

    private static readonly DependencyPropertyKey ActualIconFillPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(ActualIconFill),
        typeof(Brush),
        typeof(IconToggleButton),
        new FrameworkPropertyMetadata(defaultValue: null));

    private static readonly DependencyPropertyKey IsActualIconDirectionalPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(IsActualIconDirectional),
        typeof(bool),
        typeof(IconToggleButton),
        new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

    /// <summary>Identifies the <see cref="ActualIcon"/> property.</summary>
    public static readonly DependencyProperty ActualIconProperty = ActualIconPropertyKey.DependencyProperty;

    /// <summary>Identifies the <see cref="ActualLabel"/> property.</summary>
    public static readonly DependencyProperty ActualLabelProperty = ActualLabelPropertyKey.DependencyProperty;

    /// <summary>Identifies the <see cref="ActualIconBrush"/> property.</summary>
    public static readonly DependencyProperty ActualIconBrushProperty = ActualIconBrushPropertyKey.DependencyProperty;

    /// <summary>Identifies the <see cref="ActualIconFill"/> property.</summary>
    public static readonly DependencyProperty ActualIconFillProperty = ActualIconFillPropertyKey.DependencyProperty;

    /// <summary>Identifies the <see cref="IsActualIconDirectional"/> property.</summary>
    public static readonly DependencyProperty IsActualIconDirectionalProperty = IsActualIconDirectionalPropertyKey.DependencyProperty;

    /// <summary>Whether the toggle is on (true) or off (false); binds both ways by default.</summary>
    [DependencyProperty(
        DefaultValue = false,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnIsOnChanged))]
    private bool isOn;

    /// <summary>Which built-in icon pair (and default labels) is shown, unless <see cref="Preset"/> is set.</summary>
    [DependencyProperty(
        DefaultValue = IconToggleKind.Visibility,
        PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private IconToggleKind kind;

    /// <summary>An icon pair of the application's own; when set, it is used instead of <see cref="Kind"/>.</summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private IconTogglePreset? preset;

    /// <summary>How the icon is coloured.</summary>
    [DependencyProperty(
        DefaultValue = IconToggleColorMode.Monochrome,
        PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private IconToggleColorMode colorMode;

    /// <summary>Whether the label is shown beside the icon.</summary>
    [DependencyProperty(
        DefaultValue = true,
        PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private bool showLabel;

    /// <summary>Whether the label is the tooltip (unless the consumer sets a tooltip of its own).</summary>
    [DependencyProperty(
        DefaultValue = true,
        PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private bool showToolTip;

    /// <summary>
    /// Whether the button gets an accent background and frame while on, for toggles whose icon is the same on and
    /// off (bold, italic, a regex switch); toggles whose icon shows the state don't need it.
    /// </summary>
    [DependencyProperty(DefaultValue = false)]
    private bool highlightWhenOn;

    /// <summary>The icon's width and height.</summary>
    [DependencyProperty(DefaultValue = 16d)]
    private double iconSize;

    /// <summary>The icon when on (24 × 24, stroked); wins over the preset's.</summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private Geometry? checkedIcon;

    /// <summary>The icon when off; wins over the preset's.</summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private Geometry? uncheckedIcon;

    /// <summary>The label when on; wins over the preset's translated label.</summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private string? checkedLabel;

    /// <summary>The label when off; wins over the preset's translated label.</summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private string? uncheckedLabel;

    /// <summary>The icon's colour when on, in colour mode; wins over the preset's.</summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private Brush? checkedBrush;

    /// <summary>The icon's colour when off, in colour mode; wins over the preset's.</summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private Brush? uncheckedBrush;

    // The tooltip and automation name this control set itself (so ones set by the consumer are left alone).
    private string? ownToolTip;
    private string? ownAutomationName;
    private bool isSyncing;

    static IconToggleButton()
    {
        OverrideDefaultStyleKey();
        StyleCheck.Register(typeof(IconToggleButton));
    }

    /// <summary>Initializes a new instance of the <see cref="IconToggleButton"/> class, off.</summary>
    public IconToggleButton()
    {
        SetCurrentValue(IsCheckedProperty, false);
        Update();
    }

    /// <summary>Gets the icon shown now.</summary>
    public Geometry? ActualIcon
        => (Geometry?)GetValue(ActualIconProperty);

    /// <summary>Gets the label for the state now (shown, the tooltip and the automation name).</summary>
    public string ActualLabel
        => (string)GetValue(ActualLabelProperty);

    /// <summary>Gets the icon's colour now.</summary>
    public Brush? ActualIconBrush
        => (Brush?)GetValue(ActualIconBrushProperty);

    /// <summary>Gets the icon's fill now: its colour for a filled icon (a favorite's star), else null.</summary>
    public Brush? ActualIconFill
        => (Brush?)GetValue(ActualIconFillProperty);

    /// <summary>
    /// Gets a value indicating whether the icon shown points in a direction (the pair's
    /// <see cref="IconTogglePreset.IsDirectional"/>), so it is mirrored right to left; other icons are not.
    /// </summary>
    public bool IsActualIconDirectional
        => (bool)GetValue(IsActualIconDirectionalProperty);

    /// <inheritdoc />
    protected override void OnPropertyChanged(
        DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        if (e.Property == IsCheckedProperty)
        {
            SyncFromIsChecked();
        }
        else if (e.Property == IsThreeStateProperty && IsThreeState)
        {
            // Two states only.
            SetCurrentValue(IsThreeStateProperty, false);
        }
        else if (e.Property == ForegroundProperty)
        {
            Update();
        }
    }

    private static void OnAppearanceChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((IconToggleButton)d).Update();

    private static void OnIsOnChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var toggle = (IconToggleButton)d;
        if (!toggle.isSyncing)
        {
            toggle.isSyncing = true;
            toggle.SetCurrentValue(IsCheckedProperty, (bool)e.NewValue);
            toggle.isSyncing = false;
        }

        toggle.Update();
    }

    // IsChecked (a click, the automation toggle, or a consumer) drives IsOn; null counts as off.
    private void SyncFromIsChecked()
    {
        if (isSyncing)
        {
            return;
        }

        isSyncing = true;
        if (IsChecked is null)
        {
            SetCurrentValue(IsCheckedProperty, false);
        }

        SetCurrentValue(IsOnProperty, IsChecked == true);
        isSyncing = false;
        Update();
    }

    private void Update()
    {
        var on = IsOn;
        var pair = Preset ?? IconTogglePresets.For(Kind);
        var icon = on ? CheckedIcon ?? pair?.OnIcon : UncheckedIcon ?? pair?.OffIcon;
        var label = (on ? CheckedLabel ?? pair?.OnLabel : UncheckedLabel ?? pair?.OffLabel) ?? string.Empty;
        var brush = ColorMode == IconToggleColorMode.Colored
            ? (on ? CheckedBrush ?? pair?.OnBrush : UncheckedBrush ?? pair?.OffBrush) ?? Foreground
            : Foreground;
        var isFilled = pair is not null &&
                       (on ? CheckedIcon is null && pair.IsOnIconFilled : UncheckedIcon is null && pair.IsOffIconFilled);

        SetValue(ActualIconPropertyKey, icon);
        SetValue(ActualLabelPropertyKey, label);
        SetValue(ActualIconBrushPropertyKey, brush);
        SetValue(ActualIconFillPropertyKey, isFilled ? brush : null);
        SetValue(IsActualIconDirectionalPropertyKey, pair?.IsDirectional == true);
        UpdateToolTipAndName(label);
    }

    // The label is the tooltip (so an icon that isn't understood can be read) and the screen readers' name; a tooltip
    // or name set by the consumer is left alone.
    private void UpdateToolTipAndName(string label)
    {
        var text = ShowToolTip && label.Length > 0 ? label : null;
        if (ToolTip is null || ReferenceEquals(ToolTip, ownToolTip))
        {
            ownToolTip = text;
            SetCurrentValue(ToolTipProperty, text);
        }

        var name = AutomationProperties.GetName(this);
        if (string.IsNullOrEmpty(name) || string.Equals(name, ownAutomationName, StringComparison.Ordinal))
        {
            ownAutomationName = label;
            SetCurrentValue(AutomationProperties.NameProperty, label);
        }
    }
}