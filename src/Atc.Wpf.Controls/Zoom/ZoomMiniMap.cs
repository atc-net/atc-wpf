// ReSharper disable InvertIf

namespace Atc.Wpf.Controls.Zoom;

/// <summary>
/// A minimap control that shows an overview of the ZoomBox content with a draggable viewport indicator.
/// </summary>
[DefaultStyleKey]
public partial class ZoomMiniMap : ContentControl
{
    private Border? dragBorder;
    private Border? sizingBorder;
    private Canvas? viewportCanvas;
    private FrameworkElement? deferredVisualElement;
    private FrameworkElement? backgroundElement;
    private VisualBrush? backgroundBrush;
    private MouseHandlingModeType mouseHandlingMode;
    private Point contentMouseDownPoint;

    [DependencyProperty(PropertyChangedCallback = nameof(OnVisualElementChanged))]
    private FrameworkElement? visualElement;

    /// <summary>
    /// Gets or sets the <see cref="Zoom.ZoomBox"/> this minimap shows and drives. When <see langword="null"/>, the minimap
    /// uses its <c>DataContext</c>: a <see cref="Zoom.ZoomBox"/>, or a <see cref="ZoomScrollViewer"/>'s zoom box.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnZoomBoxChanged))]
    private ZoomBox? zoomBox;

    /// <summary>
    /// Gets or sets the brush used for the viewport indicator border.
    /// When <see langword="null"/>, the default theme brush is used.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnViewportBorderBrushChanged))]
    private Brush? viewportBorderBrush;

    /// <summary>
    /// Gets or sets the on-screen thickness of the viewport indicator border.
    /// When <see langword="null"/>, <see cref="Control.BorderThickness"/> is used.
    /// </summary>
    [DependencyProperty(GeneratePartialHooks = true)]
    private double? viewportBorderThickness;

    static ZoomMiniMap()
    {
        OverrideDefaultStyleKey();
        StyleCheck.Register(typeof(ZoomMiniMap));

        DataContextProperty.OverrideMetadata(
            typeof(ZoomMiniMap),
            new FrameworkPropertyMetadata(OnDataContextChangedCallback));
    }

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        dragBorder = Template.FindName("PART_DraggingBorder", this) as Border;
        sizingBorder = Template.FindName("PART_SizingBorder", this) as Border;
        viewportCanvas = Template.FindName("PART_Content", this) as Canvas;
        ApplyViewportBorderBrush(dragBorder);
        ApplyViewportBorderBrush(sizingBorder);
        UpdateViewportBorderThickness();
        UpdateViewportDataContext();
        SetBackground(VisualElement);
    }

    /// <inheritdoc />
    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);
        UpdateViewportBorderThickness();
    }

    /// <inheritdoc />
    protected override void OnMouseDown(MouseButtonEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        OnMouseLeftButtonDown(e);

        if (dragBorder is null ||
            sizingBorder is null ||
            viewportCanvas is null ||
            TryGetZoomBox() is not { } box)
        {
            return;
        }

        box.SaveZoom();
        mouseHandlingMode = MouseHandlingModeType.Panning;
        contentMouseDownPoint = e.GetPosition(viewportCanvas);

        if ((Keyboard.Modifiers & ModifierKeys.Shift) != ModifierKeys.None)
        {
            mouseHandlingMode = MouseHandlingModeType.DragZooming;
            dragBorder.Visibility = Visibility.Hidden;
            sizingBorder.Visibility = Visibility.Visible;
            Canvas.SetLeft(sizingBorder, contentMouseDownPoint.X);
            Canvas.SetTop(sizingBorder, contentMouseDownPoint.Y);
            sizingBorder.Width = 0;
            sizingBorder.Height = 0;
        }
        else
        {
            mouseHandlingMode = MouseHandlingModeType.Panning;
        }

        viewportCanvas.CaptureMouse();
        e.Handled = true;
    }

    /// <inheritdoc />
    protected override void OnMouseUp(MouseButtonEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        OnMouseLeftButtonUp(e);

        if (viewportCanvas is null ||
            sizingBorder is null ||
            dragBorder is null)
        {
            return;
        }

        if (mouseHandlingMode == MouseHandlingModeType.DragZooming)
        {
            var curContentPoint = e.GetPosition(viewportCanvas);
            var rect = ViewportHelpers.Clip(
                curContentPoint,
                contentMouseDownPoint,
                new Point(0, 0),
                new Point(viewportCanvas.Width, viewportCanvas.Height));
            TryGetZoomBox()?.AnimatedZoomTo(rect);
            dragBorder.Visibility = Visibility.Visible;
            sizingBorder.Visibility = Visibility.Hidden;
        }

        mouseHandlingMode = MouseHandlingModeType.None;
        viewportCanvas.ReleaseMouseCapture();
        e.Handled = true;
    }

    /// <inheritdoc />
    protected override void OnMouseMove(MouseEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        base.OnMouseMove(e);

        if (viewportCanvas is null ||
            sizingBorder is null ||
            dragBorder is null)
        {
            return;
        }

        if (mouseHandlingMode == MouseHandlingModeType.Panning)
        {
            var curContentPoint = e.GetPosition(viewportCanvas);
            var rectangleDragVector = curContentPoint - contentMouseDownPoint;

            contentMouseDownPoint = e.GetPosition(viewportCanvas).Clamp();
            Canvas.SetLeft(dragBorder, Canvas.GetLeft(dragBorder) + rectangleDragVector.X);
            Canvas.SetTop(dragBorder, Canvas.GetTop(dragBorder) + rectangleDragVector.Y);
        }
        else if (mouseHandlingMode == MouseHandlingModeType.DragZooming)
        {
            var curContentPoint = e.GetPosition(viewportCanvas);
            var rect = ViewportHelpers.Clip(curContentPoint, contentMouseDownPoint, new Point(0, 0), new Point(viewportCanvas.Width, viewportCanvas.Height));
            ViewportHelpers.PositionBorderOnCanvas(sizingBorder, rect);
        }

        e.Handled = true;
    }

    /// <inheritdoc />
    protected override void OnMouseDoubleClick(MouseButtonEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        base.OnMouseDoubleClick(e);

        if ((Keyboard.Modifiers & ModifierKeys.Shift) != ModifierKeys.None ||
            TryGetZoomBox() is not { } box)
        {
            return;
        }

        box.SaveZoom();
        box.AnimatedSnapTo(e.GetPosition(viewportCanvas));
    }

    private static void OnVisualElementChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var c = (ZoomMiniMap)d;
        c.SetBackground(e.NewValue as FrameworkElement);
    }

    private static void OnViewportBorderBrushChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var c = (ZoomMiniMap)d;
        c.ApplyViewportBorderBrush(c.dragBorder);
        c.ApplyViewportBorderBrush(c.sizingBorder);
    }

    partial void OnViewportBorderThicknessChanged(
        double? oldValue,
        double? newValue)
        => UpdateViewportBorderThickness();

    /// <summary>
    /// Overrides the template's border brush; clearing the local value restores the template brush.
    /// </summary>
    private void ApplyViewportBorderBrush(Border? border)
    {
        if (border is null)
        {
            return;
        }

        if (ViewportBorderBrush is null)
        {
            border.ClearValue(Border.BorderBrushProperty);
        }
        else
        {
            border.BorderBrush = ViewportBorderBrush;
        }
    }

    /// <summary>
    /// The viewport borders live in content coordinates inside a Viewbox, so the on-screen
    /// thickness (ViewportBorderThickness, or BorderThickness when not set) is scaled to content units.
    /// </summary>
    private void UpdateViewportBorderThickness()
    {
        if (viewportCanvas is null ||
            sizingBorder is null ||
            dragBorder is null ||
            ActualWidth <= 0)
        {
            return;
        }

        var thickness = ViewportBorderThickness is { } uniform
            ? new Thickness(uniform)
            : BorderThickness;
        var scale = viewportCanvas.ActualWidth / ActualWidth;

        sizingBorder.BorderThickness = dragBorder.BorderThickness = new Thickness(
            scale * thickness.Left,
            scale * thickness.Top,
            scale * thickness.Right,
            scale * thickness.Bottom);
    }

    private void SetBackground(FrameworkElement? frameworkElement)
    {
        frameworkElement ??= (ZoomBox?.Content ?? (DataContext as ContentControl)?.Content) as FrameworkElement;
        if (frameworkElement is null)
        {
            ClearBackground();
            return;
        }

        // A VisualBrush lays out a visual that has no parent yet on its own. For right-to-left content
        // that layout mirrors it against the missing (left-to-right) parent, and the mirror stays once
        // the content is attached, so wait until the content is in the visual tree.
        if (VisualTreeHelper.GetParent(frameworkElement) is null)
        {
            DeferSetBackgroundUntilLoaded(frameworkElement);
            return;
        }

        var visualBrush = new VisualBrush
        {
            Visual = frameworkElement,
            ViewboxUnits = BrushMappingMode.RelativeToBoundingBox,
            ViewportUnits = BrushMappingMode.RelativeToBoundingBox,
            TileMode = TileMode.None,
            Stretch = Stretch.Fill,
        };

        backgroundBrush = visualBrush;
        ApplyBackground(frameworkElement);

        // Follow the size of one element at a time; a template re-apply or a new DataContext
        // must not leave the previous element with a handler (and a reference to this minimap).
        if (ReferenceEquals(backgroundElement, frameworkElement))
        {
            return;
        }

        if (backgroundElement is not null)
        {
            backgroundElement.SizeChanged -= OnBackgroundElementSizeChanged;
        }

        backgroundElement = frameworkElement;
        frameworkElement.SizeChanged += OnBackgroundElementSizeChanged;
    }

    /// <summary>
    /// No content to show (the box was cleared and the DataContext is no box): let go of the previous content, so it
    /// neither keeps this minimap alive nor stays painted under a viewport that no longer drives it.
    /// </summary>
    private void ClearBackground()
    {
        if (backgroundElement is not null)
        {
            backgroundElement.SizeChanged -= OnBackgroundElementSizeChanged;
            backgroundElement = null;
        }

        if (deferredVisualElement is not null)
        {
            deferredVisualElement.Loaded -= OnDeferredVisualElementLoaded;
            deferredVisualElement = null;
        }

        backgroundBrush = null;

        if (viewportCanvas is null)
        {
            return;
        }

        viewportCanvas.ClearValue(Panel.BackgroundProperty);
        viewportCanvas.ClearValue(WidthProperty);
        viewportCanvas.ClearValue(HeightProperty);
    }

    private void OnBackgroundElementSizeChanged(
        object sender,
        SizeChangedEventArgs e)
        => ApplyBackground((FrameworkElement)sender);

    private void ApplyBackground(FrameworkElement frameworkElement)
    {
        if (viewportCanvas is null)
        {
            return;
        }

        viewportCanvas.Height = frameworkElement.ActualHeight;
        viewportCanvas.Width = frameworkElement.ActualWidth;
        viewportCanvas.Background = backgroundBrush;
    }

    private void DeferSetBackgroundUntilLoaded(
        FrameworkElement frameworkElement)
    {
        if (ReferenceEquals(deferredVisualElement, frameworkElement))
        {
            return;
        }

        if (deferredVisualElement is not null)
        {
            deferredVisualElement.Loaded -= OnDeferredVisualElementLoaded;
        }

        deferredVisualElement = frameworkElement;
        frameworkElement.Loaded += OnDeferredVisualElementLoaded;
    }

    private void OnDeferredVisualElementLoaded(
        object sender,
        RoutedEventArgs e)
    {
        var frameworkElement = (FrameworkElement)sender;
        frameworkElement.Loaded -= OnDeferredVisualElementLoaded;
        deferredVisualElement = null;
        SetBackground(frameworkElement);
    }

    private static void OnZoomBoxChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var miniMap = (ZoomMiniMap)d;
        miniMap.UpdateViewportDataContext();
        miniMap.SetBackground(miniMap.VisualElement);
    }

    /// <summary>
    /// The template binds the viewport to <c>ZoomContent</c> of its data context: a given <see cref="ZoomBox"/> is set
    /// there (a zoom box's <c>ZoomContent</c> is itself); without one the viewport inherits the minimap's
    /// <c>DataContext</c>, as before.
    /// </summary>
    private void UpdateViewportDataContext()
    {
        if (viewportCanvas is null)
        {
            return;
        }

        if (ZoomBox is { } box)
        {
            viewportCanvas.DataContext = box;
        }
        else
        {
            viewportCanvas.ClearValue(DataContextProperty);
        }
    }

    private static void OnDataContextChangedCallback(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var miniMap = (ZoomMiniMap)d;
        miniMap.SetBackground(miniMap.VisualElement);
    }

    /// <summary>
    /// The zoom control this minimap drives: <see cref="ZoomBox"/> when given, else the DataContext's, or
    /// <see langword="null"/> while the DataContext is something else (e.g. an inherited view model before the binding
    /// resolves) - clicks are then ignored.
    /// </summary>
    private ZoomBox? TryGetZoomBox()
        => ZoomBox ??
           DataContext as ZoomBox ??
           (DataContext as ZoomScrollViewer)?.ZoomContent;
}