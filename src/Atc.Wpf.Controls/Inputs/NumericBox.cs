// ReSharper disable SuggestBaseTypeForParameter
// ReSharper disable InconsistentNaming
// ReSharper disable CommentTypo
// ReSharper disable ConvertIfStatementToReturnStatement
namespace Atc.Wpf.Controls.Inputs;

/// <summary>The base numeric input control: a text box with up/down spin buttons, range clamping, formatting and keyboard/mouse-wheel input.</summary>
[SuppressMessage("Performance", "MA0023:Add RegexOptions.ExplicitCapture", Justification = "OK.")]
[StyleTypedProperty(Property = nameof(SpinButtonStyle), StyleTargetType = typeof(ButtonBase))]
[DefaultStyleKey]
public partial class NumericBox : Control
{
    private const string PART_NumericDown = "PART_NumericDownButton";
    private const string PART_NumericUp = "PART_NumericUpButton";
    private const string PART_TextBox = "PART_TextBox";
    private const string PART_ContentHost = "PART_ContentHost";
    private const double DefaultInterval = 1d;
    private const int DefaultDelay = 500;
    private const string RawRegexNumberString = @"[-+]?(?<![0-9][<DecimalSeparator><GroupSeparator>])[<DecimalSeparator><GroupSeparator>]?[0-9]+(?:[<DecimalSeparator><GroupSeparator>\s][0-9]+)*[<DecimalSeparator><GroupSeparator>]?[0-9]?(?:[eE][-+]?[0-9]+)?(?!\.[0-9])";

    private static readonly Regex RegexStringFormatHexadecimal = new(
        @"^(?<complexHEX>.*{\d\s*:[Xx]\d*}.*)?(?<simpleHEX>[Xx]\d*)?$",
        RegexOptions.Compiled,
        TimeSpan.FromSeconds(1));

    /// <summary>
    /// The atomic group keeps each 1-2 digit chunk once it has matched, so a long digit run
    /// followed by a non-hex character fails in linear time instead of backtracking exponentially.
    /// </summary>
    private static readonly Regex RegexHexadecimal = new(
        @"^(?>[a-fA-F0-9]{1,2}\s?)+$",
        RegexOptions.Compiled,
        TimeSpan.FromSeconds(1));

    private static readonly Regex RegexStringFormat = new(
        @"\{0\s*(:(?<format>.*))?\}",
        RegexOptions.Compiled,
        TimeSpan.FromSeconds(1));

    /// <summary>
    /// The number patterns, one per pair of decimal and group separators, shared by every box.
    /// </summary>
    private static readonly ConcurrentDictionary<(string DecimalSeparator, string GroupSeparator), Regex> NumberRegexCache = new();

    private Lazy<PropertyInfo?> handlesMouseWheelScrolling = new();

    /// <summary>
    /// The letter runs of the last <see cref="StringFormat"/> and culture they were worked out for, so a key press
    /// doesn't format sample values again.
    /// </summary>
    private (string Format, CultureInfo Culture, string[] Runs)? formatLetterRuns;
    private double internalIntervalMultiplierForCalculation = DefaultInterval;
    private double internalLargeChange = DefaultInterval * 100;
    private double intervalValueSinceReset;
    private bool manualChange;

    /// <summary>
    /// Set by typed text, editing keys and a paste, so the next text change is known to come from the keyboard.
    /// </summary>
    private bool isKeyboardInput;

    /// <summary>
    /// Set while the control writes the text box itself (formatted value, cleared text), so that
    /// <see cref="OnTextChanged"/> can tell its own writes apart from input: typed keys, a paste, an undo,
    /// a drop, or text set through UI Automation's Value pattern or in code.
    /// </summary>
    private bool isInternalTextUpdate;

    [TemplatePartField(PART_NumericUp)]
    private RepeatButton? repeatUp;

    [TemplatePartField(PART_NumericDown)]
    private RepeatButton? repeatDown;

    [TemplatePartField(PART_TextBox)]
    private TextBox? valueTextBox;

    private ScrollViewer? scrollViewer;

    /// <summary>Occurs when the value is incremented by a spin step.</summary>
    [RoutedEvent(HandlerType = typeof(NumericBoxChangedRoutedEventHandler))]
    private static readonly RoutedEvent valueIncremented;

    /// <summary>Occurs when the value is decremented by a spin step.</summary>
    [RoutedEvent(HandlerType = typeof(NumericBoxChangedRoutedEventHandler))]
    private static readonly RoutedEvent valueDecremented;

    /// <summary>Occurs when the <see cref="Delay"/> value changes.</summary>
    [RoutedEvent]
    private static readonly RoutedEvent delayChanged;

    /// <summary>Occurs when the value reaches <see cref="Maximum"/>.</summary>
    [RoutedEvent]
    private static readonly RoutedEvent maximumReached;

    /// <summary>Occurs when the value reaches <see cref="Minimum"/>.</summary>
    [RoutedEvent]
    private static readonly RoutedEvent minimumReached;

    /// <summary>Occurs when the value changes.</summary>
    [RoutedEvent(HandlerType = typeof(RoutedPropertyChangedEventHandler<double?>))]
    private static readonly RoutedEvent valueChanged;

    [DependencyProperty(
        DefaultValue = DefaultDelay,
        PropertyChangedCallback = nameof(OnDelayPropertyChanged),
        ValidateValueCallback = nameof(ValidateDefaultDelay))]
    private int delay;

    /// <summary>Gets or sets the horizontal alignment of the text in the input box.</summary>
    [DependencyProperty(AddOwnerOf = typeof(TextBox))]
    private TextAlignment textAlignment;

    [DependencyProperty(
        DefaultValue = true,
        PropertyChangedCallback = nameof(OnSpeedupPropertyChanged))]
    private bool speedup;

    /// <summary>Gets or sets a value indicating whether the value is read-only.</summary>
    [DependencyProperty(
        AddOwnerOf = typeof(TextBoxBase),
        DefaultValue = false,
        Flags = FrameworkPropertyMetadataOptions.Inherits,
        PropertyChangedCallback = nameof(OnIsReadOnlyPropertyChanged))]
    private bool isReadOnly;

    [DependencyProperty(
        DefaultValue = "",
        PropertyChangedCallback = nameof(OnStringFormatPropertyChanged),
        CoerceValueCallback = nameof(CoerceStringFormat))]
    private string stringFormat;

    [DependencyProperty(DefaultValue = true)]
    private bool interceptArrowKeys;

    [DependencyProperty(DefaultValue = true)]
    private bool interceptMouseWheel;

    [DependencyProperty(
        DefaultValue = true,
        PropertyChangedCallback = nameof(OnInterceptManualEnterPropertyChanged))]
    private bool interceptManualEnter;

    [DependencyProperty(
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnValuePropertyChanged),
        CoerceValueCallback = nameof(CoerceValueItem1))]
    private double? value;

    [DependencyProperty(
        PropertyChangedCallback = nameof(OnDefaultValuePropertyChanged),
        CoerceValueCallback = nameof(CoerceDefaultValue))]
    private double? defaultValue;

    [DependencyProperty(
        DefaultValue = PropertyDefaultValueConstants.MinValue,
        PropertyChangedCallback = nameof(OnMinimumPropertyChanged))]
    private double minimum;

    [DependencyProperty(
        DefaultValue = PropertyDefaultValueConstants.MaxValue,
        PropertyChangedCallback = nameof(OnMaximumPropertyChanged),
        CoerceValueCallback = nameof(CoerceMaximum))]
    private double maximum;

    [DependencyProperty(
        DefaultValue = DefaultInterval,
        PropertyChangedCallback = nameof(OnIntervalPropertyChanged))]
    private double interval;

    /// <summary>
    /// Whether the mouse wheel changes the value while the pointer is over an unfocused box.
    /// Off by default, so scrolling a form doesn't change every box the pointer passes.
    /// </summary>
    [DependencyProperty(DefaultValue = false)]
    private bool trackMouseWheelWhenMouseOver;

    [DependencyProperty]
    private Style? spinButtonStyle;

    [DependencyProperty(
        DefaultValue = ButtonsAlignmentType.Right,
        Flags = FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsMeasure)]
    private ButtonsAlignmentType buttonsAlignment;

    [DependencyProperty(DefaultValue = false)]
    private bool hideUpDownButtons;

    [DependencyProperty(DefaultValue = "new Thickness(0, -0.5, -0.5, 0)")]
    private Thickness upDownButtonsMargin;

    [DependencyProperty(DefaultValue = 20)]
    private double upDownButtonsWidth;

    [DependencyProperty(DefaultValue = true)]
    private bool upDownButtonsFocusable;

    [DependencyProperty(DefaultValue = false)]
    private bool switchUpDownButtons;

    [DependencyProperty]
    private object? buttonUpContent;

    [DependencyProperty]
    private DataTemplate? buttonUpContentTemplate;

    [DependencyProperty]
    private string? buttonUpContentStringFormat;

    [DependencyProperty]
    private object? buttonDownContent;

    [DependencyProperty]
    private DataTemplate? buttonDownContentTemplate;

    [DependencyProperty]
    private string? buttonDownContentStringFormat;

    [DependencyProperty(PropertyChangedCallback = nameof(OnCulturePropertyChanged))]
    private CultureInfo? culture;

    [DependencyProperty(
        DefaultValue = NumericInput.All,
        PropertyChangedCallback = nameof(OnNumericInputModePropertyChanged))]
    private NumericInput numericInputMode;

    [DependencyProperty(DefaultValue = DecimalPointCorrectionMode.Inherits)]
    private DecimalPointCorrectionMode decimalPointCorrection;

    [DependencyProperty(
        DefaultValue = false,
        PropertyChangedCallback = nameof(OnSnapToMultipleOfIntervalPropertyChanged))]
    private bool snapToMultipleOfInterval;

    [DependencyProperty(DefaultValue = NumberStyles.Any)]
    private NumberStyles parsingNumberStyle;

    [DependencyProperty(
        DefaultValue = "",
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal)]
    private string prefixText;

    [DependencyProperty(
        DefaultValue = "",
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal)]
    private string suffixText;

    private CultureInfo SpecificCultureInfo
        => Culture ?? Language.GetSpecificCulture();

    static NumericBox()
    {
        OverrideDefaultStyleKey();
        StyleCheck.Register(typeof(NumericBox));

        VerticalContentAlignmentProperty.OverrideMetadata(
            typeof(NumericBox),
            new FrameworkPropertyMetadata(VerticalAlignment.Center));

        HorizontalContentAlignmentProperty.OverrideMetadata(
            typeof(NumericBox),
            new FrameworkPropertyMetadata(HorizontalAlignment.Right));

        EventManager.RegisterClassHandler(
            typeof(NumericBox),
            GotFocusEvent,
            new RoutedEventHandler(OnGotFocus));

        // The clear button (TextBoxHelper.ClearTextButton) sends its command to the box itself, which the theme's
        // handler doesn't know how to clear, so the box handles it: as an emptied text (DefaultValue, or no value).
        CommandManager.RegisterClassCommandBinding(
            typeof(NumericBox),
            new CommandBinding(
                AtcAppsCommands.ClearControlCommand,
                OnClearControlExecuted,
                OnClearControlCanExecute));
    }

    /// <summary>Initializes a new instance of the <see cref="NumericBox"/> class.</summary>
    public NumericBox()
    {
        CultureManager.FormatCultureChanged += OnFormatCultureChanged;
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new NumericBoxAutomationPeer(this);

    /// <summary>
    /// Returns the pattern that finds a number in typed text with the separators of the culture in use. It is
    /// shared by every box with the same separators, and follows a change of <see cref="Culture"/> or of the box's
    /// <see cref="FrameworkElement.Language"/>.
    /// </summary>
    internal Regex GetNumberRegex()
    {
        var numberFormat = SpecificCultureInfo.NumberFormat;
        return NumberRegexCache.GetOrAdd(
            (numberFormat.NumberDecimalSeparator, numberFormat.NumberGroupSeparator),
            static key => new Regex(
                RawRegexNumberString
                    .Replace(
                        "<DecimalSeparator>",
                        EscapeForCharacterClass(key.DecimalSeparator),
                        StringComparison.Ordinal)
                    .Replace(
                        "<GroupSeparator>",
                        EscapeForCharacterClass(key.GroupSeparator),
                        StringComparison.Ordinal),
                RegexOptions.Compiled,
                TimeSpan.FromSeconds(1)));
    }

    /// <summary>
    /// Seeds <see cref="Culture"/> with the format culture (<see cref="CultureManager.FormatCulture"/>) as a current
    /// value, so the box starts in the culture the app's numbers are shown in and keeps following it, while a local
    /// value, a style setter or a binding still takes precedence.
    /// </summary>
    private protected void UseFormatCultureUntilSet()
        => SetCurrentValue(
            CultureProperty,
            CultureManager.FormatCulture);

    private static void OnClearControlCanExecute(
        object sender,
        CanExecuteRoutedEventArgs e)
    {
        if (sender is NumericBox box && TextBoxHelper.GetClearTextButton(box))
        {
            e.CanExecute = !box.IsReadOnly;
            e.Handled = true;
        }
    }

    private static void OnClearControlExecuted(
        object sender,
        ExecutedRoutedEventArgs e)
    {
        if (sender is not NumericBox box || !TextBoxHelper.GetClearTextButton(box) || box.IsReadOnly)
        {
            return;
        }

        e.Handled = true;

        if (box.valueTextBox is null)
        {
            box.SetCurrentValue(ValueProperty, box.DefaultValue);
            return;
        }

        // Emptied as by any other non-keyboard input: the text-changed path applies DefaultValue or clears the value.
        box.valueTextBox.Clear();
    }

    private void OnFormatCultureChanged(
        object? sender,
        EventArgs e)
    {
        if (!Dispatcher.CheckAccess())
        {
            _ = Dispatcher.BeginInvoke(new Action(() => FollowFormatCulture(CultureManager.FormatCulture)));
            return;
        }

        FollowFormatCulture(CultureManager.FormatCulture);
    }

    private void FollowFormatCulture(CultureInfo newCulture)
    {
        // Only a Culture nobody has set follows the format culture: a local value, a style setter or a binding is kept.
        // SetCurrentValue leaves the value source at Default, so the box keeps following later switches too.
        if (DependencyPropertyHelper.GetValueSource(this, CultureProperty).BaseValueSource != BaseValueSource.Default)
        {
            return;
        }

        SetCurrentValue(
            CultureProperty,
            newCulture);
    }

    private static void OnDelayPropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (e.OldValue == e.NewValue ||
            e.OldValue is not int oldDelay ||
            e.NewValue is not int newDelay ||
            d is not NumericBox numericBox)
        {
            return;
        }

        numericBox.RaiseChangeDelay();
        numericBox.OnDelayChanged(
            oldDelay,
            newDelay);
    }

    private static void OnSpeedupPropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (e.OldValue == e.NewValue)
        {
            return;
        }

        (d as NumericBox)?.OnSpeedupChanged(
            (bool)e.OldValue,
            (bool)e.NewValue);
    }

    private static void OnIsReadOnlyPropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (e.OldValue == e.NewValue ||
            e.NewValue is not bool isReadOnly)
        {
            return;
        }

        if (d is not NumericBox numericBox)
        {
            return;
        }

        numericBox.ToggleReadOnlyMode(isReadOnly);
    }

    private static void OnStringFormatPropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (e.OldValue == e.NewValue ||
            d is not NumericBox numericBox)
        {
            return;
        }

        if (numericBox.valueTextBox is not null &&
            numericBox.Value.HasValue)
        {
            numericBox.InternalSetText(numericBox.Value);
        }

        if (e.NewValue is not string format ||
            string.IsNullOrEmpty(format) ||
            !RegexStringFormatHexadecimal.IsMatch(format))
        {
            return;
        }

        numericBox.SetCurrentValue(
            ParsingNumberStyleProperty,
            NumberStyles.HexNumber);
        numericBox.SetCurrentValue(
            NumericInputModeProperty,
            numericBox.NumericInputMode | NumericInput.Decimal);
    }

    private static object CoerceStringFormat(
        DependencyObject d,
        object? baseValue)
        => baseValue ?? string.Empty;

    private static void OnInterceptManualEnterPropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (e.OldValue == e.NewValue)
        {
            return;
        }

        if (d is not NumericBox numericBox)
        {
            return;
        }

        numericBox.ToggleReadOnlyMode(numericBox.IsReadOnly);
    }

    private static void OnValuePropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (e.OldValue == e.NewValue)
        {
            return;
        }

        if (d is not NumericBox numericBox)
        {
            return;
        }

        numericBox.OnValueChanged(
            (double?)e.OldValue,
            (double?)e.NewValue);

        // Lets Narrator / NVDA announce values changed by spin, keys, wheel, typing or binding.
        (UIElementAutomationPeer.FromElement(numericBox) as NumericBoxAutomationPeer)?.RaiseValuePropertyChangedEvent(
            (double?)e.OldValue,
            (double?)e.NewValue);
    }

    private static Tuple<double?, bool> CoerceValue(
        DependencyObject d,
        object? baseValue)
    {
        var numericBox = (NumericBox)d;

        if (baseValue is null)
        {
            return new Tuple<double?, bool>(
                numericBox.DefaultValue,
                item2: false);
        }

        var val = ((double?)baseValue).Value;

        if (!numericBox.NumericInputMode.HasFlag(NumericInput.Decimal))
        {
            val = System.Math.Truncate(val);
        }

        if (val < numericBox.Minimum)
        {
            return new Tuple<double?, bool>(
                numericBox.Minimum,
                item2: true);
        }

        if (val > numericBox.Maximum)
        {
            return new Tuple<double?, bool>(
                numericBox.Maximum,
                item2: true);
        }

        return new Tuple<double?, bool>(
            val,
            item2: false);
    }

    private static object? CoerceValueItem1(
        DependencyObject d,
        object? baseValue)
        => CoerceValue(
            d,
            baseValue).Item1;

    private static void OnDefaultValuePropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var numericBox = (NumericBox)d;

        if (!numericBox.Value.HasValue && numericBox.DefaultValue.HasValue)
        {
            numericBox.SetValueTo(numericBox.DefaultValue.Value);
        }
    }

    private static object? CoerceDefaultValue(
        DependencyObject d,
        object? baseValue)
    {
        if (baseValue is not double val)
        {
            return baseValue;
        }

        var minimumValue = ((NumericBox)d).Minimum;
        var maximumValue = ((NumericBox)d).Maximum;

        if (val < minimumValue)
        {
            return minimumValue;
        }

        if (val > maximumValue)
        {
            return maximumValue;
        }

        return baseValue;
    }

    private static void OnMinimumPropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var numericBox = (NumericBox)d;

        numericBox.CoerceValue(MaximumProperty);
        numericBox.CoerceValue(ValueProperty);
        numericBox.CoerceValue(DefaultValueProperty);
        numericBox.OnMinimumChanged(
            (double)e.OldValue,
            (double)e.NewValue);
        numericBox.UpdateSpinButtonsEnabled();
    }

    private static void OnMaximumPropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var numericBox = (NumericBox)d;

        numericBox.CoerceValue(ValueProperty);
        numericBox.CoerceValue(DefaultValueProperty);
        numericBox.OnMaximumChanged(
            (double)e.OldValue,
            (double)e.NewValue);
        numericBox.UpdateSpinButtonsEnabled();
    }

    private static object CoerceMaximum(
        DependencyObject d,
        object value)
    {
        var minimumValue = ((NumericBox)d).Minimum;
        var val = (double)value;
        return val < minimumValue
            ? minimumValue
            : val;
    }

    private static void OnIntervalPropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => (d as NumericBox)?.ResetInternal();

    private static void OnCulturePropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue == e.OldValue ||
            d is not NumericBox numericBox)
        {
            return;
        }

        numericBox.OnValueChanged(
            numericBox.Value,
            numericBox.Value);
    }

    private static void OnNumericInputModePropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (e.OldValue == e.NewValue ||
            e.NewValue is not NumericInput numericInput ||
            d is not NumericBox numericBox ||
            numericBox.Value is null)
        {
            return;
        }

        if (!numericInput.HasFlag(NumericInput.Decimal))
        {
            // SetCurrentValue keeps a binding on Value (a two-way binding still gets the new value).
            numericBox.SetCurrentValue(
                ValueProperty,
                System.Math.Truncate(numericBox.Value.GetValueOrDefault()));
        }
    }

    private static void OnSnapToMultipleOfIntervalPropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (e.OldValue == e.NewValue ||
            e.NewValue is not bool snap ||
            d is not NumericBox numericBox)
        {
            return;
        }

        if (!snap)
        {
            return;
        }

        if (System.Math.Abs(numericBox.Interval) <= 0 ||
            numericBox.Value is not { } val)
        {
            // An empty box stays empty: there is nothing to snap.
            return;
        }

        // SetCurrentValue keeps a binding on Value (a two-way binding still gets the snapped value).
        numericBox.SetCurrentValue(
            ValueProperty,
            System.Math.Round(val / numericBox.Interval) * numericBox.Interval);
    }

    private static void OnGotFocus(
        object sender,
        RoutedEventArgs e)
    {
        if (e.Handled)
        {
            return;
        }

        var numericBox = (NumericBox)sender;
        if (numericBox is { InterceptManualEnter: false, IsReadOnly: false } ||
            !numericBox.Focusable ||
            !Equals(
                e.OriginalSource,
                numericBox))
        {
            return;
        }

        var request = new TraversalRequest(
            (Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift
                ? FocusNavigationDirection.Previous
                : FocusNavigationDirection.Next);

        if (Keyboard.FocusedElement is UIElement elementWithFocus)
        {
            elementWithFocus.MoveFocus(request);
        }
        else
        {
            numericBox.Focus();
        }

        e.Handled = true;
    }

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        ResolveTemplateParts();

        if (repeatUp is null || repeatDown is null || valueTextBox is null)
        {
            throw new InvalidOperationException($"You have missed to specify {PART_NumericUp}, {PART_NumericDown} or {PART_TextBox} in your template!");
        }

        ToggleReadOnlyMode(IsReadOnly);

        repeatUp.Click += (_, _) => { ChangeValueWithSpeedUp(toPositive: true); };
        repeatDown.Click += (_, _) => { ChangeValueWithSpeedUp(toPositive: false); };

        repeatUp.PreviewMouseUp += (_, _) => ResetInternal();
        repeatDown.PreviewMouseUp += (_, _) => ResetInternal();

        OnValueChanged(
            Value,
            Value);

        scrollViewer = null;
    }

    private void ToggleReadOnlyMode(bool isReadOnly)
    {
        UpdateSpinButtonsEnabled();

        if (repeatUp is null || repeatDown is null || valueTextBox is null)
        {
            return;
        }

        // Always detach first: both the IsReadOnly callback and the InterceptManualEnter trigger
        // of the default style end up here, so the handlers must never be attached twice.
        valueTextBox.LostFocus -= OnTextBoxLostFocus;
        valueTextBox.PreviewTextInput -= OnPreviewTextInput;
        valueTextBox.PreviewKeyDown -= OnTextBoxKeyDown;
        valueTextBox.TextChanged -= OnTextChanged;
        DataObject.RemovePastingHandler(
            valueTextBox,
            OnValueTextBoxPaste);

        if (isReadOnly)
        {
            return;
        }

        valueTextBox.LostFocus += OnTextBoxLostFocus;
        valueTextBox.PreviewTextInput += OnPreviewTextInput;
        valueTextBox.PreviewKeyDown += OnTextBoxKeyDown;
        valueTextBox.TextChanged += OnTextChanged;
        DataObject.AddPastingHandler(
            valueTextBox,
            OnValueTextBoxPaste);
    }

    /// <summary>Selects all text in the input box.</summary>
    public void SelectAll()
        => valueTextBox?.SelectAll();

    private void RaiseChangeDelay()
        => RaiseEvent(new RoutedEventArgs(DelayChangedEvent));

    /// <summary>Called when the <see cref="Delay"/> value changes.</summary>
    protected virtual void OnDelayChanged(
        int oldDelay,
        int newDelay)
    {
        // Skip
    }

    /// <summary>Called when the <see cref="Speedup"/> value changes.</summary>
    protected virtual void OnSpeedupChanged(
        bool oldSpeedup,
        bool newSpeedup)
    {
        // Skip
    }

    /// <summary>Called when the <see cref="Maximum"/> value changes.</summary>
    protected virtual void OnMaximumChanged(
        double oldMaximum,
        double newMaximum)
    {
        // Skip
    }

    /// <summary>Called when the <see cref="Minimum"/> value changes.</summary>
    protected virtual void OnMinimumChanged(
        double oldMinimum,
        double newMinimum)
    {
        // Skip
    }

    /// <inheritdoc />
    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        base.OnPreviewKeyDown(e);

        if (!InterceptArrowKeys)
        {
            return;
        }

        switch (e.Key)
        {
            case Key.Up:
                ChangeValueWithSpeedUp(toPositive: true);
                e.Handled = true;
                break;
            case Key.Down:
                ChangeValueWithSpeedUp(toPositive: false);
                e.Handled = true;
                break;
        }
    }

    /// <inheritdoc />
    protected override void OnPreviewKeyUp(KeyEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        base.OnPreviewKeyUp(e);

        if (e.Key is Key.Down or Key.Up)
        {
            ResetInternal();
        }
    }

    /// <inheritdoc />
    protected override void OnPreviewMouseWheel(MouseWheelEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        base.OnPreviewMouseWheel(e);

        // The wheel changes the value only when the box can be edited and is focused (or tracks the
        // wheel on hover). Otherwise the wheel is left alone, so a surrounding page keeps scrolling.
        var consumesWheel = InterceptMouseWheel &&
                            IsEnabled &&
                            !IsReadOnly &&
                            (IsKeyboardFocusWithin || TrackMouseWheelWhenMouseOver);

        if (consumesWheel && e.Delta != 0)
        {
            // One notch is one Interval: the hold-to-accelerate speed-up is for spin buttons and arrow keys only.
            ChangeValueInternal(e.Delta > 0 ? Interval : -Interval);
            e.Handled = true;
        }

        var sv = TryFindScrollViewer();
        if (sv is not null && handlesMouseWheelScrolling.Value is not null)
        {
            handlesMouseWheelScrolling.Value.SetValue(
                sv,
                consumesWheel,
                index: null);
        }
    }

    /// <summary>Handles text input in the input box and rejects input that would not form a valid value.</summary>
    [SuppressMessage("Microsoft.Security", "CA2109:ReviewVisibleEventHandlers", Justification = "OK.")]
    protected void OnPreviewTextInput(
        object sender,
        TextCompositionEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(sender);
        ArgumentNullException.ThrowIfNull(e);

        var textBox = (TextBox)sender;
        var fullText = textBox.Text
            .Remove(
                textBox.SelectionStart,
                textBox.SelectionLength)
            .Insert(
                textBox.CaretIndex,
                e.Text);

        var isInvalid = !ValidateText(
            fullText,
            out var convertedValue);

        if (isInvalid)
        {
            e.Handled = true;
            isKeyboardInput = false;
            return;
        }

        var isValueInvalid = CoerceValue(
            this,
            convertedValue as double?).Item2;
        if (isValueInvalid &&
            convertedValue >= Minimum &&
            convertedValue <= Maximum)
        {
            e.Handled = true;
            isKeyboardInput = false;
            return;
        }

        e.Handled = false;
        isKeyboardInput = true;
    }

    /// <summary>Called when the value changes; updates the displayed text and raises the value changed event.</summary>
    [SuppressMessage("Major Code Smell", "S2589:Boolean expressions should not be gratuitous", Justification = "OK.")]
    [SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK.")]
    protected virtual void OnValueChanged(
        double? oldValue,
        double? newValue)
    {
        UpdateSpinButtonsEnabled();

        if (!manualChange)
        {
            if (!newValue.HasValue)
            {
                SetTextInternally(string.Empty);

                if (!Equals(
                    oldValue,
                    newValue))
                {
                    RaiseEvent(
                        new RoutedPropertyChangedEventArgs<double?>(
                            oldValue,
                            newValue,
                            ValueChangedEvent));
                }

                return;
            }

            if (newValue <= Minimum)
            {
                ResetInternal();

                if (IsLoaded)
                {
                    RaiseEvent(new RoutedEventArgs(MinimumReachedEvent));
                }
            }

            if (newValue >= Maximum)
            {
                ResetInternal();

                if (IsLoaded)
                {
                    RaiseEvent(new RoutedEventArgs(MaximumReachedEvent));
                }
            }

            if (valueTextBox is not null)
            {
                InternalSetText(newValue);
            }
        }

        if (!Equals(
            oldValue,
            newValue))
        {
            RaiseEvent(
                new RoutedPropertyChangedEventArgs<double?>(
                    oldValue,
                    newValue,
                    ValueChangedEvent));
        }
    }

    private static bool ValidateDefaultDelay(object value)
        => value is int intValue
           && Convert.ToInt32(
               intValue,
               GlobalizationConstants.EnglishCultureInfo) >= 0;

    private void InternalSetText(double? newValue)
        => SetTextInternally(
            newValue.HasValue
                ? FormattedValueString(
                    newValue.Value,
                    StringFormat,
                    SpecificCultureInfo)
                : string.Empty);

    private void SetTextInternally(string text)
    {
        if (valueTextBox is null)
        {
            return;
        }

        var wasInternalTextUpdate = isInternalTextUpdate;
        isInternalTextUpdate = true;

        try
        {
            valueTextBox.Text = text;
        }
        finally
        {
            isInternalTextUpdate = wasInternalTextUpdate;
        }
    }

    private static string FormattedValueString(
        double newValue,
        string format,
        CultureInfo culture)
    {
        format = format.Replace(
            "{}",
            string.Empty,
            StringComparison.Ordinal);
        if (string.IsNullOrWhiteSpace(format))
        {
            return newValue.ToString(culture);
        }

        if (TryFormatHexadecimal(
            newValue,
            format,
            culture,
            out var hexValue))
        {
            return hexValue;
        }

        var match = RegexStringFormat.Match(format);
        return match.Success
            ? string.Format(
                culture,
                format,
                newValue)
            : newValue.ToString(
                format,
                culture);
    }

    private static double FormattedValue(
        double newValue,
        string format,
        CultureInfo culture)
    {
        format = format.Replace(
            "{}",
            string.Empty,
            StringComparison.Ordinal);
        if (string.IsNullOrWhiteSpace(format))
        {
            return newValue;
        }

        if (TryFormatHexadecimal(
            newValue,
            format,
            culture,
            out _))
        {
            return newValue;
        }

        var match = RegexStringFormat.Match(format);
        return ConvertStringFormatValue(
            newValue,
            match.Success ? match.Groups["format"].Value : format);
    }

    /// <summary>
    /// The standard percent specifier is case-insensitive ("p", "p0", "p2", ...).
    /// </summary>
    private static bool IsLowerCasePercentSpecifier(string format)
        => format.Length > 0 &&
           format[0] == 'p' &&
           format.Skip(1).All(char.IsAsciiDigit);

    private static double ConvertStringFormatValue(
        double value,
        string format)
    {
        if (format.Contains(
            'P',
            StringComparison.Ordinal) ||
            format.Contains(
                '%',
                StringComparison.Ordinal) ||
            IsLowerCasePercentSpecifier(format))
        {
            value /= 100d;
        }
        else if (format.Contains(
            '‰',
            StringComparison.Ordinal))
        {
            value /= 1000d;
        }

        return value;
    }

    private static bool TryFormatHexadecimal(
        double newValue,
        string format,
        CultureInfo culture,
        [NotNullWhen(true)] out string? output)
    {
        var match = RegexStringFormatHexadecimal.Match(format);
        if (match.Success)
        {
            if (match.Groups["simpleHEX"].Success)
            {
                // HEX DOES SUPPORT INT ONLY.
                output = ((int)newValue).ToString(
                    match.Groups["simpleHEX"].Value,
                    culture);
                return true;
            }

            if (match.Groups["complexHEX"].Success)
            {
                output = string.Format(
                    culture,
                    match.Groups["complexHEX"].Value,
                    (int)newValue);
                return true;
            }
        }

        output = null;
        return false;
    }

    private ScrollViewer? TryFindScrollViewer()
    {
        if (scrollViewer is not null)
        {
            return scrollViewer;
        }

        valueTextBox?.ApplyTemplate();

        scrollViewer = valueTextBox?.Template.FindName(
            PART_ContentHost,
            valueTextBox) as ScrollViewer;
        if (scrollViewer is not null)
        {
            handlesMouseWheelScrolling = new Lazy<PropertyInfo?>(
                () => scrollViewer
                    .GetType()
                    .GetProperties(BindingFlags.NonPublic | BindingFlags.Instance)
                    .SingleOrDefault(i => i.Name == "HandlesMouseWheelScrolling"));
        }

        return scrollViewer;
    }

    private void ChangeValueWithSpeedUp(bool toPositive)
    {
        if (IsReadOnly)
        {
            return;
        }

        double direction = toPositive ? 1 : -1;

        if (Speedup)
        {
            var d = Interval * internalLargeChange;
            if ((intervalValueSinceReset += Interval * internalIntervalMultiplierForCalculation) > d)
            {
                internalLargeChange *= 10;
                internalIntervalMultiplierForCalculation *= 10;
            }

            ChangeValueInternal(direction * internalIntervalMultiplierForCalculation);
        }
        else
        {
            ChangeValueInternal(direction * Interval);
        }
    }

    private void ChangeValueInternal(double interVal)
    {
        if (IsReadOnly)
        {
            return;
        }

        manualChange = false;

        var routedEvent = interVal > 0
            ? new NumericBoxChangedRoutedEventArgs(
                ValueIncrementedEvent,
                interVal)
            : new NumericBoxChangedRoutedEventArgs(
                ValueDecrementedEvent,
                interVal);

        RaiseEvent(routedEvent);

        if (routedEvent.Handled)
        {
            return;
        }

        ChangeValueBy(routedEvent.Interval);

        InternalSetText(Value);

        if (valueTextBox is not null)
        {
            valueTextBox.CaretIndex = valueTextBox.Text.Length;
        }
    }

    private void ChangeValueBy(double difference)
        => SetValueTo(Value.GetValueOrDefault() + difference);

    private void SetValueTo(double newValue)
    {
        var val = newValue;

        if (SnapToMultipleOfInterval && System.Math.Abs(Interval) > 0)
        {
            val = System.Math.Round(newValue / Interval) * Interval;
        }

        if (val > Maximum)
        {
            val = Maximum;
        }
        else if (val < Minimum)
        {
            val = Minimum;
        }

        SetCurrentValue(
            ValueProperty,
            CoerceValue(this, val).Item1);
    }

    /// <summary>
    /// The one place that enables the spin buttons: off while read-only, otherwise on until the value reaches
    /// the matching end of the range.
    /// </summary>
    private void UpdateSpinButtonsEnabled()
    {
        if (repeatUp is not null)
        {
            repeatUp.IsEnabled = !IsReadOnly && (Value is null || Value < Maximum);
        }

        if (repeatDown is not null)
        {
            repeatDown.IsEnabled = !IsReadOnly && (Value is null || Value > Minimum);
        }
    }

    private void OnTextBoxKeyDown(
        object sender,
        KeyEventArgs e)
    {
        isKeyboardInput = isKeyboardInput || e.Key is
            Key.Back or
            Key.Delete or
            Key.Decimal or
            Key.OemComma or
            Key.OemPeriod;

        // Filter the Numpad's decimal-point key only
        if (e.Key != Key.Decimal ||
            DecimalPointCorrection == DecimalPointCorrectionMode.Inherits)
        {
            return;
        }

        // Mark the event as handled, so no further action will take place
        e.Handled = true;

        // Grab the originating TextBox control...
        var textBox = (TextBoxBase)sender;

        // The current correction mode...
        var correctionMode = DecimalPointCorrection;

        // And the culture of the NUD
        var cultureInfo = SpecificCultureInfo;

        // Surrogate the blocked key pressed
        SimulateDecimalPointKeyPress(
            textBox,
            correctionMode,
            cultureInfo);
    }

    private static void SimulateDecimalPointKeyPress(
        TextBoxBase textBox,
        DecimalPointCorrectionMode mode,
        CultureInfo culture)
    {
        var replace = mode switch
        {
            DecimalPointCorrectionMode.Number => culture.NumberFormat.NumberDecimalSeparator,
            DecimalPointCorrectionMode.Currency => culture.NumberFormat.CurrencyDecimalSeparator,
            DecimalPointCorrectionMode.Percent => culture.NumberFormat.PercentDecimalSeparator,
            _ => null,
        };

        if (string.IsNullOrEmpty(replace))
        {
            return;
        }

        var tc = new TextComposition(
            InputManager.Current,
            textBox,
            replace);

        TextCompositionManager.StartComposition(tc);
    }

    private void OnTextBoxLostFocus(
        object? sender,
        RoutedEventArgs e)
    {
        if (valueTextBox is null)
        {
            return;
        }

        manualChange = false;
        isKeyboardInput = false;
        valueTextBox.TextChanged -= OnTextChanged;
        InternalSetText(Value);
        valueTextBox.TextChanged += OnTextChanged;
    }

    private void OnTextChanged(
        object sender,
        TextChangedEventArgs e)
    {
        if (!InterceptManualEnter)
        {
            isKeyboardInput = false;
            return;
        }

        var isFromKeyboard = isKeyboardInput;
        isKeyboardInput = false;

        // While the text is parsed, OnValueChanged must not write the formatted value back over it.
        // Restored (not cleared) because the control's own text writes re-enter here.
        var wasManualChange = manualChange;
        manualChange = true;

        try
        {
            ChangeValueFromTextInput(
                ((TextBox)sender).Text,
                isFromKeyboard);
        }
        finally
        {
            manualChange = wasManualChange;
        }
    }

    private void ChangeValueFromTextInput(
        string text,
        bool isFromKeyboard)
    {
        if (string.IsNullOrEmpty(text))
        {
            if (DefaultValue.HasValue)
            {
                SetValueTo(DefaultValue.Value);

                // A box cleared with the keyboard stays empty while it is edited; cleared any other way
                // (the clear button, code, UI Automation) it shows the default value at once.
                if (!isFromKeyboard)
                {
                    InternalSetText(Value);
                }
            }
            else
            {
                SetCurrentValue(
                    ValueProperty,
                    value: null);
            }
        }
        else if (!isInternalTextUpdate &&
                 ValidateText(
                     text,
                     out var convertedValue))
        {
            // Only parsable text updates the value, and never text the control wrote itself: that is already
            // the formatted value, and parsing it back could round the value (e.g. "N1"). Typed text that
            // doesn't parse yet is an edit in progress (e.g. a half-deleted currency symbol), so the value is
            // kept instead of jumping to DefaultValue; LostFocus restores the formatted text.
            convertedValue = FormattedValue(
                convertedValue,
                StringFormat,
                SpecificCultureInfo);
            SetValueTo(convertedValue);

            if (!isFromKeyboard)
            {
                ApplyNonKeyboardTextLimits(convertedValue);
            }
        }

        UpdateSpinButtonsEnabled();
    }

    /// <summary>
    /// Text that didn't come from the keyboard (UI Automation, code, a drop) gets no LostFocus to tidy it up,
    /// so a value clamped to the range is shown at once and the matching range event is raised.
    /// </summary>
    private void ApplyNonKeyboardTextLimits(double parsedValue)
    {
        if (parsedValue > Maximum)
        {
            InternalSetText(Value);
            RaiseEvent(new RoutedEventArgs(MaximumReachedEvent));
        }
        else if (parsedValue < Minimum)
        {
            InternalSetText(Value);
            RaiseEvent(new RoutedEventArgs(MinimumReachedEvent));
        }
    }

    private void OnValueTextBoxPaste(
        object sender,
        DataObjectPastingEventArgs e)
    {
        var textBox = (TextBox)sender;
        var textPresent = textBox.Text;

        var isText = e.SourceDataObject.GetDataPresent(
            DataFormats.Text,
            autoConvert: true);
        if (!isText)
        {
            e.CancelCommand();
            return;
        }

        var text = e.SourceDataObject.GetData(DataFormats.Text) as string;

        var newText = string.Concat(
            textPresent.Substring(
                0,
                textBox.SelectionStart),
            text,
            textPresent.Substring(textBox.SelectionStart + textBox.SelectionLength));
        if (!ValidateText(
            newText,
            out _))
        {
            e.CancelCommand();
        }
        else
        {
            isKeyboardInput = true;
        }
    }

    private void ResetInternal()
    {
        internalLargeChange = 100 * Interval;
        internalIntervalMultiplierForCalculation = Interval;
        intervalValueSinceReset = 0;
    }

    [SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK.")]
    private bool ValidateText(
        string text,
        out double convertedValue)
    {
        convertedValue = 0d;

        if (text == SpecificCultureInfo.NumberFormat.PositiveSign ||
            text == SpecificCultureInfo.NumberFormat.NegativeSign)
        {
            return true;
        }

        var positiveSignCount = text
            .Where(c => c == SpecificCultureInfo.NumberFormat.PositiveSign[0])
            .Skip(2)
            .Any();

        var negativeSignCount = text
            .Where(c => c == SpecificCultureInfo.NumberFormat.NegativeSign[0])
            .Skip(2)
            .Any();

        if (positiveSignCount || negativeSignCount)
        {
            return false;
        }

        // Hexadecimal input legitimately contains the letters A-F; any other letter is invalid,
        // except the letters the StringFormat itself writes (e.g. "kr.", "zł", "CHF", " kg").
        var allowsHexLetters = ParsingNumberStyle.HasFlag(NumberStyles.AllowHexSpecifier);
        if (!allowsHexLetters)
        {
            text = RemoveFormatLetterRuns(text);
        }

        if (text.Any(c => char.IsLetter(c) && !(allowsHexLetters && char.IsAsciiHexDigit(c))))
        {
            return false;
        }

        var isNumeric = NumericInputMode == NumericInput.Numbers ||
                        ParsingNumberStyle.HasFlag(NumberStyles.AllowHexSpecifier) ||
                        ParsingNumberStyle is NumberStyles.HexNumber or NumberStyles.Integer or NumberStyles.Number;

        var isHex = NumericInputMode == NumericInput.Numbers ||
                    ParsingNumberStyle.HasFlag(NumberStyles.AllowHexSpecifier) ||
                    ParsingNumberStyle == NumberStyles.HexNumber;

        var number = TryGetNumberFromText(
            text,
            isHex);

        if (isNumeric)
        {
            return ConvertNumber(
                number,
                out convertedValue);
        }

        if (number == SpecificCultureInfo.NumberFormat.NumberDecimalSeparator ||
            number == SpecificCultureInfo.NumberFormat.CurrencyDecimalSeparator ||
            number == SpecificCultureInfo.NumberFormat.PercentDecimalSeparator ||
            number == (SpecificCultureInfo.NumberFormat.NegativeSign + SpecificCultureInfo.NumberFormat.NumberDecimalSeparator) ||
            number == (SpecificCultureInfo.NumberFormat.PositiveSign + SpecificCultureInfo.NumberFormat.NumberDecimalSeparator))
        {
            return true;
        }

        return double.TryParse(
            number,
            ParsingNumberStyle,
            SpecificCultureInfo,
            out convertedValue);
    }

    /// <summary>
    /// Removes the runs of letters that the current <see cref="StringFormat"/> writes around the number
    /// (a currency symbol such as "kr" or "zł", or a unit such as "kg"), so an edited formatted text can be parsed.
    /// </summary>
    private string RemoveFormatLetterRuns(string text)
    {
        if (string.IsNullOrWhiteSpace(StringFormat) ||
            !text.Any(char.IsLetter))
        {
            return text;
        }

        foreach (var run in GetFormatLetterRuns(StringFormat, SpecificCultureInfo))
        {
            text = text.Replace(
                run,
                string.Empty,
                StringComparison.Ordinal);
        }

        return text.Trim();
    }

    /// <summary>
    /// Escapes the characters that have a meaning inside a character class (<c>\ ] [ ^ -</c>); the separators are
    /// only ever placed inside one.
    /// </summary>
    private static string EscapeForCharacterClass(string text)
    {
        var builder = new StringBuilder(text.Length * 2);

        foreach (var c in text)
        {
            if (c is '\\' or ']' or '[' or '^' or '-')
            {
                builder.Append('\\');
            }

            builder.Append(c);
        }

        return builder.ToString();
    }

    /// <summary>
    /// Returns the runs of letters the format writes around a number, longest first; worked out once per format
    /// and culture.
    /// </summary>
    private string[] GetFormatLetterRuns(
        string format,
        CultureInfo formatCulture)
    {
        if (formatLetterRuns is { } cached &&
            string.Equals(cached.Format, format, StringComparison.Ordinal) &&
            ReferenceEquals(cached.Culture, formatCulture))
        {
            return cached.Runs;
        }

        var sample = FormattedValueString(1234.5, format, formatCulture) +
                     " " +
                     FormattedValueString(-1234.5, format, formatCulture);

        var letterRuns = new HashSet<string>(StringComparer.Ordinal);
        var start = -1;

        for (var i = 0; i <= sample.Length; i++)
        {
            var isLetter = i < sample.Length && char.IsLetter(sample[i]);
            if (isLetter && start < 0)
            {
                start = i;
            }
            else if (!isLetter && start >= 0)
            {
                var run = sample[start..i];

                // An exponent marker is part of the number, not a literal of the format.
                if (run is not ("E" or "e"))
                {
                    letterRuns.Add(run);
                }

                start = -1;
            }
        }

        var runs = letterRuns
            .OrderByDescending(r => r.Length)
            .ToArray();
        formatLetterRuns = (format, formatCulture, runs);
        return runs;
    }

    private bool ConvertNumber(
        string text,
        out double convertedValue)
    {
        if (text.Any(c => c == SpecificCultureInfo.NumberFormat.NumberDecimalSeparator[0] ||
                          c == SpecificCultureInfo.NumberFormat.PercentDecimalSeparator[0] ||
                          c == SpecificCultureInfo.NumberFormat.CurrencyDecimalSeparator[0]))
        {
            convertedValue = 0d;
            return false;
        }

        if (!long.TryParse(
            text,
            ParsingNumberStyle,
            SpecificCultureInfo,
            out var convertedInt))
        {
            convertedValue = convertedInt;
            return false;
        }

        convertedValue = convertedInt;
        return true;
    }

    private string TryGetNumberFromText(
        string text,
        bool isHex)
    {
        if (isHex)
        {
            var hexMatches = RegexHexadecimal.Matches(text);
            return hexMatches.Count > 0 ? hexMatches[0].Value : text;
        }

        var matches = GetNumberRegex().Matches(text);
        return matches.Count > 0
            ? matches[0].Value
            : text;
    }
}