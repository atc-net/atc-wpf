#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// One dot of a <see cref="Carousel"/>: it shows whether its slide is the one shown, goes to the slide when clicked,
/// takes the keyboard focus (the dot of the shown slide is the dots' tab stop) and is a radio button to UI
/// Automation. It takes the room the old dots took; the area that reacts to the mouse and the focus ring reach
/// beyond it, so a small dot is still easy to hit.
/// </summary>
internal sealed class CarouselIndicator : FrameworkElement
{
    /// <summary>
    /// The smallest square that reacts to the mouse around a dot.
    /// </summary>
    private const double MinimumHitSize = 18;

    /// <summary>
    /// Room between the dot and the focus ring, and the ring's thickness.
    /// </summary>
    private const double FocusRingGap = 2;
    private const double FocusRingThickness = 2;

    private static readonly Brush DefaultInactiveBrush = CreateFrozenBrush(Color.FromArgb(128, 255, 255, 255));

    private bool isSelected;
    private bool showFocusRing;

    public CarouselIndicator(
        Carousel owner,
        int index)
    {
        Owner = owner;
        Index = index;
        Focusable = true;
        Cursor = Cursors.Hand;

        // The ring drawn around the dot replaces the rectangle WPF draws around the element.
        FocusVisualStyle = null;
    }

    /// <summary>
    /// Gets the carousel the dot belongs to.
    /// </summary>
    public Carousel Owner { get; }

    /// <summary>
    /// Gets the index of the dot's slide.
    /// </summary>
    public int Index { get; }

    /// <summary>
    /// Gets or sets a value indicating whether the dot's slide is the one shown.
    /// </summary>
    public bool IsSelected
    {
        get => isSelected;
        set
        {
            if (isSelected == value)
            {
                return;
            }

            isSelected = value;
            InvalidateVisual();
        }
    }

    /// <summary>
    /// Gets a value indicating whether the focus ring is shown: like WPF's own focus visuals, only when the keyboard
    /// moved the focus to the dot.
    /// </summary>
    internal bool IsFocusRingShown => showFocusRing && IsKeyboardFocused;

    /// <summary>
    /// Gets the area that reacts to the mouse, in the dot's own coordinates.
    /// </summary>
    internal Rect HitArea
    {
        get
        {
            var size = System.Math.Max(System.Math.Max(RenderSize.Width, RenderSize.Height), MinimumHitSize);
            return new Rect(
                (RenderSize.Width - size) / 2,
                (RenderSize.Height - size) / 2,
                size,
                size);
        }
    }

    private bool IsInVerticalPanel
        => VisualTreeHelper.GetParent(this) is StackPanel { Orientation: Orientation.Vertical };

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new CarouselIndicatorAutomationPeer(this);

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var dot = DotSize();
        var along = dot + System.Math.Max(0, Owner.IndicatorSpacing);

        return IsInVerticalPanel
            ? new Size(dot, along)
            : new Size(along, dot);
    }

    /// <inheritdoc />
    protected override void OnRender(DrawingContext drawingContext)
    {
        ArgumentNullException.ThrowIfNull(drawingContext);

        var center = new Point(RenderSize.Width / 2, RenderSize.Height / 2);
        var radius = DotSize() / 2;
        var fill = IsSelected
            ? Owner.IndicatorActiveBrush ?? Brushes.White
            : Owner.IndicatorInactiveBrush ?? DefaultInactiveBrush;

        // Hit testing only looks where something is drawn, so the area around the dot is drawn, transparent.
        drawingContext.DrawRectangle(Brushes.Transparent, pen: null, HitArea);
        drawingContext.DrawEllipse(fill, pen: null, center, radius, radius);

        if (IsFocusRingShown)
        {
            var ringRadius = radius + FocusRingGap + (FocusRingThickness / 2);
            var ringBrush = Owner.Foreground ?? Brushes.Black;
            drawingContext.DrawEllipse(brush: null, new Pen(ringBrush, FocusRingThickness), center, ringRadius, ringRadius);
        }
    }

    /// <inheritdoc />
    protected override HitTestResult? HitTestCore(
        PointHitTestParameters hitTestParameters)
    {
        ArgumentNullException.ThrowIfNull(hitTestParameters);

        return HitArea.Contains(hitTestParameters.HitPoint)
            ? new PointHitTestResult(this, hitTestParameters.HitPoint)
            : null;
    }

    /// <inheritdoc />
    protected override void OnGotKeyboardFocus(KeyboardFocusChangedEventArgs e)
    {
        base.OnGotKeyboardFocus(e);

        showFocusRing = InputManager.Current.MostRecentInputDevice is KeyboardDevice;
        InvalidateVisual();
    }

    /// <inheritdoc />
    protected override void OnLostKeyboardFocus(KeyboardFocusChangedEventArgs e)
    {
        base.OnLostKeyboardFocus(e);

        showFocusRing = false;
        InvalidateVisual();
    }

    /// <inheritdoc />
    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        base.OnMouseLeftButtonDown(e);

        // Handled, so the click does not start a drag of the slides.
        e.Handled = true;
        Focus();
        Owner.GoToSlide(Index);
    }

    private static SolidColorBrush CreateFrozenBrush(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }

    private double DotSize()
        => double.IsNaN(Owner.IndicatorSize) || Owner.IndicatorSize < 0
            ? 0
            : Owner.IndicatorSize;
}