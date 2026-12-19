namespace Atc.Wpf.Controls.ColorEditing;

public partial class SaturationBrightnessPicker
{
    private readonly PointPickerAdorner adorner;

    [DependencyProperty(
        DefaultValue = 0,
        PropertyChangedCallback = nameof(OnHueChanged))]
    private double hue;

    [DependencyProperty(
        DefaultValue = 0,
        PropertyChangedCallback = nameof(OnSaturationChanged))]
    private double saturation;

    [DependencyProperty(
        DefaultValue = 0,
        PropertyChangedCallback = nameof(OnBrightnessChanged))]
    private double brightness;

    [DependencyProperty(
        DefaultValue = nameof(Colors.Black))]
    private Color colorValue;

    [DependencyProperty(
        DefaultValue = nameof(Colors.Black))]
    private Brush brushValue;

    /// <summary>Initializes a new instance of the <see cref="SaturationBrightnessPicker"/> class.</summary>
    public SaturationBrightnessPicker()
    {
        InitializeComponent();

        Focusable = true;
        IsTabStop = true;
        adorner = new PointPickerAdorner(this);
        Loaded += OnLoaded;
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new SaturationBrightnessPickerAutomationPeer(this);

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

        if (HandleKey(e.Key, Keyboard.Modifiers))
        {
            e.Handled = true;
        }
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

        var pos = e
            .GetPosition(this)
            .Clamp(this);

        Update(pos);
    }

    /// <inheritdoc />
    protected override void OnMouseUp(MouseButtonEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        base.OnMouseUp(e);

        Mouse.Capture(element: null);

        var pos = e
            .GetPosition(this)
            .Clamp(this);

        Update(pos);
    }

    /// <inheritdoc />
    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        ArgumentNullException.ThrowIfNull(sizeInfo);

        base.OnRenderSizeChanged(sizeInfo);

        // The point marks the saturation and brightness: at their place on the new size after a resize.
        adorner.Position = new Point(
            Saturation * sizeInfo.NewSize.Width,
            (1 - Brightness) * sizeInfo.NewSize.Height);
    }

    /// <summary>
    /// Moves the point with a key: the arrows by 1 % (10 % with Shift), Left and Right for the saturation, Up and Down for
    /// the brightness; Home and End set the saturation to 0 and 100 %, Page Down and Page Up the brightness.
    /// </summary>
    /// <param name="key">The key.</param>
    /// <param name="modifiers">The modifier keys held.</param>
    /// <returns><see langword="true"/> when the key moves the point.</returns>
    internal bool HandleKey(
        Key key,
        ModifierKeys modifiers)
    {
        var step = modifiers.HasFlag(ModifierKeys.Shift)
            ? 0.1
            : 0.01;

        switch (key)
        {
            case Key.Right:
                SetSaturation(Saturation + step);
                break;
            case Key.Left:
                SetSaturation(Saturation - step);
                break;
            case Key.Up:
                SetBrightness(Brightness + step);
                break;
            case Key.Down:
                SetBrightness(Brightness - step);
                break;
            case Key.Home:
                SetSaturation(0);
                break;
            case Key.End:
                SetSaturation(1);
                break;
            case Key.PageUp:
                SetBrightness(1);
                break;
            case Key.PageDown:
                SetBrightness(0);
                break;
            default:
                return false;
        }

        return true;
    }

    private void SetSaturation(double value)
        => Saturation = System.Math.Round(System.Math.Clamp(value, 0, 1), 4);

    private void SetBrightness(double value)
        => Brightness = System.Math.Round(System.Math.Clamp(value, 0, 1), 4);

    private void NotifyValueChanged(string oldValue)
    {
        if (UIElementAutomationPeer.FromElement(this) is SaturationBrightnessPickerAutomationPeer peer)
        {
            peer.RaiseValueChanged(oldValue);
        }
    }

    internal static string Describe(
        double saturation,
        double brightness)
        => string.Format(
            CultureManager.UiCulture,
            Atc.Wpf.Controls.Resources.Miscellaneous.SaturationBrightnessValue2,
            saturation.ToString("P0", CultureManager.UiCulture),
            brightness.ToString("P0", CultureManager.UiCulture));

    private void OnLoaded(
        object sender,
        RoutedEventArgs e)
    {
        var adornerLayer = AdornerLayer.GetAdornerLayer(this);
        if (adornerLayer is null)
        {
            return;
        }

        var adorners = adornerLayer.GetAdorners(this);
        if (adorners is not null &&
            adorners.Length > 0)
        {
            foreach (var item in adorners)
            {
                adornerLayer.Remove(item);
            }
        }

        adorner.Position = new Point(
            Saturation * ActualWidth,
            (1 - Brightness) * ActualHeight);

        adornerLayer.Add(adorner);
    }

    private static void OnHueChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((SaturationBrightnessPicker)d).UpdateColor();

    private static void OnSaturationChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (SaturationBrightnessPicker)d;

        var newSaturation = (double)e.NewValue;
        var pos = control.adorner.Position;

        control.adorner.Position = pos with
        {
            X = newSaturation * control.ActualWidth,
        };

        control.UpdateColor();
        control.NotifyValueChanged(Describe((double)e.OldValue, control.Brightness));
    }

    private static void OnBrightnessChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (SaturationBrightnessPicker)d;

        var newBrightness = (double)e.NewValue;
        var pos = control.adorner.Position;

        control.adorner.Position = pos with
        {
            Y = (1 - newBrightness) * control.ActualHeight,
        };

        control.UpdateColor();
        control.NotifyValueChanged(Describe(control.Saturation, (double)e.OldValue));
    }

    private void Update(Point point)
    {
        adorner.Position = point;
        Saturation = point.X / ActualWidth;
        Brightness = 1 - (point.Y / ActualHeight);
    }

    /// <summary>
    /// ColorValue and BrushValue are computed from Hue, Saturation and Brightness: after a click in the area, and
    /// after a value set from code or a binding (such as the hue from a HueSlider).
    /// </summary>
    private void UpdateColor()
    {
        var color = ColorHelper.GetColorFromHsv(
            Hue,
            Saturation,
            Brightness);

        SetCurrentValue(ColorValueProperty, color);
        SetCurrentValue(BrushValueProperty, new SolidColorBrush(color));
    }
}