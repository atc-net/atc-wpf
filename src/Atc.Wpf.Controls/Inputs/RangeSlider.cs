namespace Atc.Wpf.Controls.Inputs;

/// <summary>
/// A dual-thumb slider control for selecting a range of values.
/// </summary>
[DefaultStyleKey]
public sealed partial class RangeSlider : Control
{
    [TemplatePartField("PART_Track")]
    private FrameworkElement? track;

    [TemplatePartField("PART_RangeHighlight")]
    private FrameworkElement? rangeHighlight;

    [TemplatePartField("PART_LowerThumb")]
    private Thumb? lowerThumb;

    [TemplatePartField("PART_UpperThumb")]
    private Thumb? upperThumb;

    /// <summary>
    /// An optional thumb between the two thumbs that moves the whole range.
    /// </summary>
    [TemplatePartField("PART_RangeThumb")]
    private Thumb? rangeThumb;

    private bool isSourceUpdateQueued;
    private bool isMovingRange;
    private ToolTip? lowerToolTip;
    private ToolTip? upperToolTip;

    /// <summary>
    /// The minimum value of the range.
    /// </summary>
    [DependencyProperty(DefaultValue = 0.0, PropertyChangedCallback = nameof(OnMinimumChanged))]
    private double minimum;

    /// <summary>
    /// The maximum value of the range.
    /// </summary>
    [DependencyProperty(
        DefaultValue = 100.0,
        PropertyChangedCallback = nameof(OnMaximumChanged),
        GenerateCoerceHook = true)]
    private double maximum;

    /// <summary>
    /// The lower (start) value of the selected range.
    /// </summary>
    [DependencyProperty(
        DefaultValue = 0.0,
        PropertyChangedCallback = nameof(OnRangeStartChanged),
        GenerateCoerceHook = true,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault)]
    private double rangeStart;

    /// <summary>
    /// The upper (end) value of the selected range.
    /// </summary>
    [DependencyProperty(
        DefaultValue = 100.0,
        PropertyChangedCallback = nameof(OnRangeEndChanged),
        GenerateCoerceHook = true,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault)]
    private double rangeEnd;

    /// <summary>
    /// The smallest distance between <see cref="RangeStart"/> and <see cref="RangeEnd"/>: the thumbs stop this far
    /// apart, and a range set closer is widened (at most to the whole of <see cref="Minimum"/> to
    /// <see cref="Maximum"/>). A negative value counts as 0.
    /// </summary>
    [DependencyProperty(
        DefaultValue = 0.0,
        PropertyChangedCallback = nameof(OnMinimumRangeChanged),
        GenerateCoerceHook = true)]
    private double minimumRange;

    /// <summary>
    /// Whether the slider is laid out horizontally (the minimum on the left) or vertically (the minimum at the
    /// bottom).
    /// </summary>
    [DependencyProperty(DefaultValue = Orientation.Horizontal, PropertyChangedCallback = nameof(OnOrientationChanged))]
    private Orientation orientation;

    /// <summary>
    /// Whether the part between the two thumbs can be dragged to move the whole range, keeping its size.
    /// </summary>
    [DependencyProperty(DefaultValue = true)]
    private bool isRangeDragEnabled;

    /// <summary>
    /// Where tick marks are shown: none, above (left of a vertical slider), below (right of it) or both.
    /// </summary>
    [DependencyProperty(DefaultValue = TickPlacement.None)]
    private TickPlacement tickPlacement;

    /// <summary>
    /// The distance between tick marks, from <see cref="Minimum"/>.
    /// </summary>
    [DependencyProperty(DefaultValue = 1.0)]
    private double tickFrequency;

    /// <summary>
    /// The values to show tick marks at, instead of one every <see cref="TickFrequency"/>.
    /// </summary>
    [DependencyProperty]
    private DoubleCollection? ticks;

    /// <summary>
    /// The step increment for value changes.
    /// </summary>
    [DependencyProperty(DefaultValue = 1.0)]
    private double step;

    /// <summary>
    /// Whether each thumb shows its value in a tool tip.
    /// </summary>
    [DependencyProperty(DefaultValue = true, PropertyChangedCallback = nameof(OnValueToolTipChanged))]
    private bool showValueToolTips;

    /// <summary>
    /// The format of the values in the tool tips, in the slider's <see cref="FrameworkElement.Language"/>.
    /// </summary>
    [DependencyProperty(DefaultValue = "N0", PropertyChangedCallback = nameof(OnValueToolTipChanged))]
    private string toolTipFormat;

    /// <summary>
    /// The brush used for the track background.
    /// </summary>
    [DependencyProperty]
    private Brush? trackBackground;

    /// <summary>
    /// The brush used for the range highlight between thumbs.
    /// </summary>
    [DependencyProperty]
    private Brush? rangeHighlightBrush;

    /// <summary>
    /// The brush used for the thumb controls.
    /// </summary>
    [DependencyProperty]
    private Brush? thumbBrush;

    /// <summary>
    /// The brush used for the thumb controls on hover.
    /// </summary>
    [DependencyProperty]
    private Brush? thumbHoverBrush;

    /// <summary>
    /// The brush used for the thumb controls when pressed.
    /// </summary>
    [DependencyProperty]
    private Brush? thumbPressedBrush;

    /// <summary>
    /// The size of the thumb controls.
    /// </summary>
    [DependencyProperty(DefaultValue = 20.0)]
    private double thumbSize;

    /// <summary>
    /// The thickness of the track: its height, or its width when <see cref="Orientation"/> is vertical.
    /// </summary>
    [DependencyProperty(DefaultValue = 4.0)]
    private double trackHeight;

    /// <summary>
    /// Occurs when the range values change.
    /// </summary>
    public event RoutedEventHandler? RangeChanged;

    static RangeSlider()
    {
        OverrideDefaultStyleKey();
        StyleCheck.Register(typeof(RangeSlider));
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new RangeSliderAutomationPeer(this);

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        UnhookThumbEvents();

        ResolveTemplateParts();

        HookThumbEvents();
        UpdateThumbPositions();

        lowerToolTip = null;
        upperToolTip = null;
        UpdateValueToolTips();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(
        DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        if (e.Property == LanguageProperty)
        {
            UpdateValueToolTips();
        }
    }

    /// <inheritdoc />
    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);
        UpdateThumbPositions();
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        base.OnKeyDown(e);

        if (e.Handled)
        {
            return;
        }

        // Check which thumb has keyboard focus
        var focusedElement = Keyboard.FocusedElement;
        var isLowerFocused = ReferenceEquals(focusedElement, lowerThumb);
        var isUpperFocused = ReferenceEquals(focusedElement, upperThumb);

        // If the control itself has focus, default to lower thumb
        if (!isLowerFocused && !isUpperFocused && ReferenceEquals(focusedElement, this))
        {
            isLowerFocused = true;
        }

        if (!isLowerFocused && !isUpperFocused)
        {
            return;
        }

        HandleKeyboardNavigation(e, isLowerFocused, isUpperFocused);
    }

    private void HandleKeyboardNavigation(
        KeyEventArgs e,
        bool isLowerFocused,
        bool isUpperFocused)
    {
        var delta = Step;

        if (Keyboard.Modifiers.HasFlag(ModifierKeys.Shift))
        {
            delta *= 10;
        }

        switch (FlowDirectionKeyHelper.ToLayoutKey(e.Key, FlowDirection))
        {
            case Key.PageDown:
                HandleDecreaseKey(isLowerFocused, isUpperFocused, Step * 10);
                e.Handled = true;
                break;

            case Key.PageUp:
                HandleIncreaseKey(isLowerFocused, isUpperFocused, Step * 10);
                e.Handled = true;
                break;

            case Key.Left:
            case Key.Down:
                HandleDecreaseKey(isLowerFocused, isUpperFocused, delta);
                e.Handled = true;
                break;

            case Key.Right:
            case Key.Up:
                HandleIncreaseKey(isLowerFocused, isUpperFocused, delta);
                e.Handled = true;
                break;

            case Key.Home:
                HandleHomeKey(isLowerFocused, isUpperFocused);
                e.Handled = true;
                break;

            case Key.End:
                HandleEndKey(isLowerFocused, isUpperFocused);
                e.Handled = true;
                break;
        }
    }

    private void HandleDecreaseKey(
        bool isLowerFocused,
        bool isUpperFocused,
        double delta)
    {
        if (isLowerFocused)
        {
            RangeStart = System.Math.Max(Minimum, RangeStart - delta);
        }
        else if (isUpperFocused)
        {
            RangeEnd = System.Math.Max(RangeStart + EffectiveMinimumRange, RangeEnd - delta);
        }
    }

    private void HandleIncreaseKey(
        bool isLowerFocused,
        bool isUpperFocused,
        double delta)
    {
        if (isLowerFocused)
        {
            RangeStart = System.Math.Min(RangeEnd - EffectiveMinimumRange, RangeStart + delta);
        }
        else if (isUpperFocused)
        {
            RangeEnd = System.Math.Min(Maximum, RangeEnd + delta);
        }
    }

    private void HandleHomeKey(
        bool isLowerFocused,
        bool isUpperFocused)
    {
        if (isLowerFocused)
        {
            RangeStart = Minimum;
        }
        else if (isUpperFocused)
        {
            RangeEnd = RangeStart + EffectiveMinimumRange;
        }
    }

    private void HandleEndKey(
        bool isLowerFocused,
        bool isUpperFocused)
    {
        if (isLowerFocused)
        {
            RangeStart = RangeEnd - EffectiveMinimumRange;
        }
        else if (isUpperFocused)
        {
            RangeEnd = Maximum;
        }
    }

    private void UnhookThumbEvents()
    {
        if (lowerThumb is not null)
        {
            lowerThumb.DragStarted -= OnLowerThumbDragStarted;
            lowerThumb.DragDelta -= OnLowerThumbDragDelta;
        }

        if (upperThumb is not null)
        {
            upperThumb.DragStarted -= OnUpperThumbDragStarted;
            upperThumb.DragDelta -= OnUpperThumbDragDelta;
        }

        if (rangeThumb is not null)
        {
            rangeThumb.DragDelta -= OnRangeThumbDragDelta;
        }
    }

    private void HookThumbEvents()
    {
        if (lowerThumb is not null)
        {
            lowerThumb.DragStarted += OnLowerThumbDragStarted;
            lowerThumb.DragDelta += OnLowerThumbDragDelta;
        }

        if (upperThumb is not null)
        {
            upperThumb.DragStarted += OnUpperThumbDragStarted;
            upperThumb.DragDelta += OnUpperThumbDragDelta;
        }

        if (rangeThumb is not null)
        {
            rangeThumb.DragDelta += OnRangeThumbDragDelta;
        }
    }

    private void OnLowerThumbDragStarted(
        object sender,
        DragStartedEventArgs e)
    {
        lowerThumb?.Focus();
    }

    private void OnUpperThumbDragStarted(
        object sender,
        DragStartedEventArgs e)
    {
        upperThumb?.Focus();
    }

    private void OnLowerThumbDragDelta(
        object sender,
        DragDeltaEventArgs e)
    {
        if (!TryGetValueChange(e, out var valueChange))
        {
            return;
        }

        var newValue = SnapToStep(RangeStart + valueChange);
        RangeStart = System.Math.Max(Minimum, System.Math.Min(RangeEnd - EffectiveMinimumRange, newValue));
    }

    private void OnUpperThumbDragDelta(
        object sender,
        DragDeltaEventArgs e)
    {
        if (!TryGetValueChange(e, out var valueChange))
        {
            return;
        }

        var newValue = SnapToStep(RangeEnd + valueChange);
        RangeEnd = System.Math.Max(RangeStart + EffectiveMinimumRange, System.Math.Min(Maximum, newValue));
    }

    /// <summary>
    /// Moves both ends by the same amount: the start snapped to the step, the size of the range kept, and the move
    /// stopped at the bounds. The leading end moves first, so neither is pushed by the other on the way.
    /// </summary>
    private void OnRangeThumbDragDelta(
        object sender,
        DragDeltaEventArgs e)
    {
        if (!IsRangeDragEnabled || !TryGetValueChange(e, out var valueChange))
        {
            return;
        }

        var start = RangeStart;
        var end = RangeEnd;
        var shift = System.Math.Clamp(SnapToStep(start + valueChange) - start, Minimum - start, Maximum - end);

        if (shift == 0 || double.IsNaN(shift))
        {
            return;
        }

        isMovingRange = true;

        try
        {
            if (shift > 0)
            {
                RangeEnd = end + shift;
                RangeStart = start + shift;
            }
            else
            {
                RangeStart = start + shift;
                RangeEnd = end + shift;
            }
        }
        finally
        {
            isMovingRange = false;
        }

        OnRangeChanged();
    }

    /// <summary>
    /// The change in value a drag stands for: along the track, upwards for a vertical slider.
    /// </summary>
    private bool TryGetValueChange(
        DragDeltaEventArgs e,
        out double valueChange)
    {
        var travel = GetTravel();
        var change = Orientation == Orientation.Vertical ? -e.VerticalChange : e.HorizontalChange;
        valueChange = travel > 0 ? change / travel * (Maximum - Minimum) : 0;
        return travel > 0;
    }

    /// <summary>
    /// How far a thumb moves along the track: its length less a thumb.
    /// </summary>
    private double GetTravel()
        => track is null
            ? 0
            : (Orientation == Orientation.Vertical ? track.ActualHeight : track.ActualWidth) - ThumbSize;

    private double EffectiveMinimumRange
        => System.Math.Min(MinimumRange, Maximum - Minimum);

    private double SnapToStep(double value)
    {
        if (Step <= 0)
        {
            return value;
        }

        var steps = System.Math.Round((value - Minimum) / Step);
        return Minimum + (steps * Step);
    }

    private void UpdateThumbPositions()
    {
        if (lowerThumb is null || upperThumb is null || rangeHighlight is null)
        {
            return;
        }

        var travel = GetTravel();
        var range = Maximum - Minimum;

        if (travel <= 0 || range <= 0)
        {
            return;
        }

        var lowerPos = (RangeStart - Minimum) / range * travel;
        var upperPos = (RangeEnd - Minimum) / range * travel;
        var between = System.Math.Max(0, upperPos - lowerPos);

        if (Orientation == Orientation.Vertical)
        {
            // The minimum is at the bottom: a position along the track is counted from there.
            Canvas.SetTop(lowerThumb, travel - lowerPos);
            Canvas.SetTop(upperThumb, travel - upperPos);
            PlaceBetween(rangeHighlight, travel - upperPos + (ThumbSize / 2), between, isVertical: true);
            PlaceBetween(rangeThumb, travel - upperPos + (ThumbSize / 2), between, isVertical: true);
        }
        else
        {
            Canvas.SetLeft(lowerThumb, lowerPos);
            Canvas.SetLeft(upperThumb, upperPos);
            PlaceBetween(rangeHighlight, lowerPos + (ThumbSize / 2), between, isVertical: false);
            PlaceBetween(rangeThumb, lowerPos + (ThumbSize / 2), between, isVertical: false);
        }
    }

    private static void PlaceBetween(
        FrameworkElement? element,
        double offset,
        double length,
        bool isVertical)
    {
        if (element is null)
        {
            return;
        }

        if (isVertical)
        {
            Canvas.SetTop(element, offset);
            element.Height = length;
        }
        else
        {
            Canvas.SetLeft(element, offset);
            element.Width = length;
        }
    }

    /// <summary>
    /// Takes away the positions and lengths set for the other orientation, so a template used for both shows its
    /// own values on the other axis again.
    /// </summary>
    private void ClearPlacement()
    {
        var isVertical = Orientation == Orientation.Vertical;
        var offsetProperty = isVertical ? Canvas.LeftProperty : Canvas.TopProperty;
        var lengthProperty = isVertical ? WidthProperty : HeightProperty;

        lowerThumb?.ClearValue(offsetProperty);
        upperThumb?.ClearValue(offsetProperty);
        rangeHighlight?.ClearValue(offsetProperty);
        rangeHighlight?.ClearValue(lengthProperty);
        rangeThumb?.ClearValue(offsetProperty);
        rangeThumb?.ClearValue(lengthProperty);
    }

    private void UpdateValueToolTips()
    {
        lowerToolTip = SetValueToolTip(lowerThumb, lowerToolTip, RangeStart);
        upperToolTip = SetValueToolTip(upperThumb, upperToolTip, RangeEnd);
    }

    private ToolTip? SetValueToolTip(
        Thumb? thumb,
        ToolTip? toolTip,
        double value)
    {
        if (thumb is null)
        {
            return toolTip;
        }

        if (!ShowValueToolTips)
        {
            thumb.ClearValue(ToolTipProperty);
            return toolTip;
        }

        toolTip ??= new ToolTip();
        toolTip.Content = FormatValue(value);

        if (!ReferenceEquals(thumb.ToolTip, toolTip))
        {
            thumb.ToolTip = toolTip;
        }

        return toolTip;
    }

    private string FormatValue(double value)
    {
        var culture = Language.GetSpecificCulture();

        try
        {
            return value.ToString(ToolTipFormat, culture);
        }
        catch (FormatException)
        {
            return value.ToString(culture);
        }
    }

    private void OnRangeChanged()
        => RangeChanged?.Invoke(this, new RoutedEventArgs());

    /// <summary>
    /// The bounds and the range are kept consistent with WPF value coercion: each property keeps the value it
    /// was given and shows it clamped, so the order the four values are set in (XAML attribute order, bindings)
    /// does not matter, and a range set before its bounds is restored once the bounds allow it.
    /// </summary>
    private partial double CoerceMaximum(double value)
        => System.Math.Max(value, Minimum);

    private partial double CoerceRangeStart(double value)
        => Clamped(value, Minimum, Maximum - EffectiveMinimumRange);

    private partial double CoerceRangeEnd(double value)
        => Clamped(value, System.Math.Max(Minimum, RangeStart) + EffectiveMinimumRange, Maximum);

    private partial double CoerceMinimumRange(double value)
        => value > 0 ? value : 0;

    private double Clamped(
        double value,
        double lowest,
        double highest)
    {
        lowest = System.Math.Min(lowest, highest);

        if (value < lowest || value > highest)
        {
            QueueSourceUpdate();
        }

        return System.Math.Clamp(value, lowest, highest);
    }

    /// <summary>
    /// WPF does not write a coerced value back to a two-way binding, so a bound range that ends up clamped is
    /// written back once data binding has settled; by then bounds bound in the same pass have their values,
    /// so a range that only looked out of bounds while they were missing is left as it is.
    /// </summary>
    private void QueueSourceUpdate()
    {
        if (isSourceUpdateQueued)
        {
            return;
        }

        isSourceUpdateQueued = true;
        _ = Dispatcher.BeginInvoke(
            DispatcherPriority.DataBind,
            () =>
            {
                isSourceUpdateQueued = false;
                UpdateBindingSource(RangeStartProperty);
                UpdateBindingSource(RangeEndProperty);
            });
    }

    private void UpdateBindingSource(DependencyProperty property)
    {
        // UpdateSource() skips a binding that is not dirty; setting the shown value through the binding writes
        // it to the source and keeps the binding.
        if (BindingOperations.GetBindingExpression(this, property) is { ParentBinding.Mode: BindingMode.TwoWay or BindingMode.Default })
        {
            SetValue(property, GetValue(property));
        }
    }

    private static void OnMinimumChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var slider = (RangeSlider)d;
        slider.CoerceValue(MaximumProperty);
        slider.CoerceValue(RangeStartProperty);
        slider.CoerceValue(RangeEndProperty);
        slider.UpdateThumbPositions();
    }

    private static void OnMinimumRangeChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var slider = (RangeSlider)d;
        slider.CoerceValue(RangeStartProperty);
        slider.CoerceValue(RangeEndProperty);
        slider.UpdateThumbPositions();
    }

    private static void OnOrientationChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var slider = (RangeSlider)d;
        slider.ClearPlacement();
        slider.UpdateThumbPositions();
    }

    private static void OnValueToolTipChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((RangeSlider)d).UpdateValueToolTips();

    private static void OnMaximumChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var slider = (RangeSlider)d;
        slider.CoerceValue(RangeStartProperty);
        slider.CoerceValue(RangeEndProperty);
        slider.UpdateThumbPositions();
    }

    private static void OnRangeStartChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is RangeSlider slider)
        {
            slider.CoerceValue(RangeEndProperty);
            slider.UpdateThumbPositions();
            slider.UpdateValueToolTips();

            if (!slider.isMovingRange)
            {
                slider.OnRangeChanged();
            }

            if (FrameworkElementAutomationPeer.FromElement(slider) is RangeSliderAutomationPeer peer)
            {
                peer.RaiseRangeStartPropertyChangedEvent((double)e.OldValue, (double)e.NewValue);
            }
        }
    }

    private static void OnRangeEndChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is RangeSlider slider)
        {
            slider.UpdateThumbPositions();
            slider.UpdateValueToolTips();

            if (!slider.isMovingRange)
            {
                slider.OnRangeChanged();
            }

            if (FrameworkElementAutomationPeer.FromElement(slider) is RangeSliderAutomationPeer peer)
            {
                peer.RaiseRangeEndPropertyChangedEvent((double)e.OldValue, (double)e.NewValue);
            }
        }
    }
}