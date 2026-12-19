namespace Atc.Wpf.Controls.ColorEditing;

/// <summary>Base class for vertical color sliders that track the mouse with a slider adorner.</summary>
public abstract class SliderBase : UserControl
{
    private readonly SliderPickerAdorner adorner;

    /// <summary>Initializes a new instance of the <see cref="SliderBase"/> class.</summary>
    protected SliderBase()
    {
        adorner = new SliderPickerAdorner(this);
        Focusable = true;
        IsTabStop = true;
        Loaded += OnLoaded;
    }

    /// <summary>Gets the smallest value an assistive technology can set.</summary>
    internal virtual double RangeMinimum => 0;

    /// <summary>Gets the largest value an assistive technology can set.</summary>
    internal virtual double RangeMaximum => 1;

    /// <summary>Gets or sets the value an assistive technology reads and sets.</summary>
    internal virtual double RangeValue
    {
        get => AdornerVerticalPercent;
        set => MoveTo(value);
    }

    /// <summary>Gets a value indicating whether the mouse is moving the slider, as opposed to a key or the code.</summary>
    protected bool IsPointerUpdate { get; private set; }

    /// <summary>Gets the name an assistive technology reads when the app gives none.</summary>
    internal virtual string AutomationLabel => string.Empty;

    /// <summary>Gets or sets the color shown by the slider adorner.</summary>
    protected Color AdornerColor
    {
        get => adorner.Color;
        set => adorner.Color = value;
    }

    /// <summary>Gets or sets the vertical position of the slider adorner, as a fraction of the control height.</summary>
    protected double AdornerVerticalPercent
    {
        get => adorner.VerticalPercent;
        set => adorner.VerticalPercent = value;
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new ColorSliderAutomationPeer(this);

    /// <inheritdoc />
    protected override void OnMouseDown(MouseButtonEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        base.OnMouseDown(e);

        Focus();
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        base.OnKeyDown(e);

        switch (e.Key)
        {
            case Key.Down:
                StepBy(1);
                break;
            case Key.Up:
                StepBy(-1);
                break;
            case Key.PageDown:
                StepBy(10);
                break;
            case Key.PageUp:
                StepBy(-10);
                break;
            case Key.Home:
                StepToEdge(toEnd: false);
                break;
            case Key.End:
                StepToEdge(toEnd: true);
                break;
            default:
                return;
        }

        e.Handled = true;
    }

    /// <inheritdoc />
    protected override void OnMouseMove(MouseEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        base.OnMouseMove(e);

        if (e.LeftButton != MouseButtonState.Pressed)
        {
            return;
        }

        Mouse.Capture(this);

        var mousePosition = e
            .GetPosition(this)
            .Clamp(this);
        UpdateAdorner(mousePosition);
    }

    /// <inheritdoc />
    protected override void OnMouseUp(MouseButtonEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        base.OnMouseUp(e);

        Mouse.Capture(element: null);

        var mousePosition = e
            .GetPosition(this)
            .Clamp(this);
        UpdateAdorner(mousePosition);
    }

    /// <inheritdoc />
    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        ArgumentNullException.ThrowIfNull(sizeInfo);

        base.OnRenderSizeChanged(sizeInfo);

        // The arrows are drawn at their fraction of the slider's height: on the new height after a resize.
        adorner.ElementSize = new Rect(sizeInfo.NewSize);
        adorner.InvalidateVisual();
    }

    /// <summary>Called when the user moves the slider adorner; override to react to the new vertical position (a fraction of the control height).</summary>
    protected virtual void OnAdornerPositionChanged(double verticalPercent)
    {
    }

    /// <summary>Moves the slider by a number of small steps, down for a positive number; a key press makes one or ten.</summary>
    /// <param name="steps">The number of steps.</param>
    protected virtual void StepBy(int steps)
        => MoveTo(AdornerVerticalPercent + (steps * 0.01));

    /// <summary>Moves the slider to its top or bottom.</summary>
    /// <param name="toEnd"><see langword="true"/> for the bottom.</param>
    protected virtual void StepToEdge(bool toEnd)
        => MoveTo(toEnd ? 1 : 0);

    /// <summary>Tells an assistive technology that the value has changed.</summary>
    /// <param name="oldValue">The old value.</param>
    /// <param name="newValue">The new value.</param>
    protected void NotifyValueChanged(
        double oldValue,
        double newValue)
    {
        if (UIElementAutomationPeer.FromElement(this) is ColorSliderAutomationPeer peer)
        {
            peer.RaiseValueChanged(oldValue, newValue);
        }
    }

    private void MoveTo(double verticalPercent)
    {
        var percent = System.Math.Clamp(verticalPercent, 0, 1);
        adorner.VerticalPercent = percent;
        OnAdornerPositionChanged(percent);
    }

    private void UpdateAdorner(Point mousePosition)
    {
        var verticalPercent = mousePosition.Y / ActualHeight;
        adorner.VerticalPercent = verticalPercent;

        IsPointerUpdate = true;

        try
        {
            OnAdornerPositionChanged(verticalPercent);
        }
        finally
        {
            IsPointerUpdate = false;
        }
    }

    private void OnLoaded(
        object sender,
        RoutedEventArgs e)
    {
        var adornerLayer = AdornerLayer.GetAdornerLayer(this);
        adornerLayer?.Add(adorner);
    }
}