namespace Atc.Wpf.Testing.Internal;

/// <summary>
/// The host window's content: lays the view out at the size asked for, or at the view's own size where none was asked
/// for, whatever size the screen lets the window have. A window can't be bigger than the screen allows (it cuts its
/// size, and writes the cut size back into its <see cref="FrameworkElement.Width"/> and
/// <see cref="FrameworkElement.Height"/>), so a view laid out at the window's size would be cut off where the screen
/// ends; this way the picture of the view is whole, and the view's layout is the same on every screen.
/// </summary>
internal sealed class OffScreenRoot : Decorator
{
    private static readonly DependencyPropertyDescriptor WidthDescriptor
        = DependencyPropertyDescriptor.FromProperty(WidthProperty, typeof(Window));

    private static readonly DependencyPropertyDescriptor HeightDescriptor
        = DependencyPropertyDescriptor.FromProperty(HeightProperty, typeof(Window));

    private readonly Window window;
    private double askedWidth;
    private double askedHeight;
    private bool isFollowingWindow;

    /// <summary>
    /// Initializes a new instance of the <see cref="OffScreenRoot"/> class.
    /// </summary>
    /// <param name="window">The host window.</param>
    /// <param name="width">The view's width, or <see langword="null"/> for its own (or the window's).</param>
    /// <param name="height">The view's height, or <see langword="null"/> for its own (or the window's).</param>
    public OffScreenRoot(
        Window window,
        double? width,
        double? height)
    {
        this.window = window;
        askedWidth = width ?? double.NaN;
        askedHeight = height ?? double.NaN;

        WidthDescriptor.AddValueChanged(window, OnWindowWidthChanged);
        HeightDescriptor.AddValueChanged(window, OnWindowHeightChanged);
        window.Closed += OnWindowClosed;
    }

    /// <summary>
    /// From now on, a new <see cref="FrameworkElement.Width"/> or <see cref="FrameworkElement.Height"/> given to the
    /// window (by the test) is the view's size; the window's own write-backs while it is shown are left out.
    /// </summary>
    public void FollowWindowSize()
        => isFollowingWindow = true;

    /// <inheritdoc />
    protected override Size MeasureOverride(Size constraint)
    {
        Child?.Measure(AskedFor(constraint));
        return ViewSize(constraint);
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size arrangeSize)
    {
        var size = ViewSize(arrangeSize);
        Child?.Arrange(new Rect(size));
        return size;
    }

    private Size AskedFor(Size available)
    {
        var width = window.SizeToContent is SizeToContent.Width or SizeToContent.WidthAndHeight
            ? double.PositiveInfinity
            : double.IsNaN(askedWidth) ? available.Width : askedWidth;
        var height = window.SizeToContent is SizeToContent.Height or SizeToContent.WidthAndHeight
            ? double.PositiveInfinity
            : double.IsNaN(askedHeight) ? available.Height : askedHeight;
        return new Size(width, height);
    }

    private Size ViewSize(Size available)
    {
        var askedFor = AskedFor(available);
        return new Size(
            double.IsInfinity(askedFor.Width) ? Child?.DesiredSize.Width ?? 0 : askedFor.Width,
            double.IsInfinity(askedFor.Height) ? Child?.DesiredSize.Height ?? 0 : askedFor.Height);
    }

    private void OnWindowWidthChanged(
        object? sender,
        EventArgs e)
    {
        if (isFollowingWindow)
        {
            askedWidth = window.Width;
            InvalidateMeasure();
        }
    }

    private void OnWindowHeightChanged(
        object? sender,
        EventArgs e)
    {
        if (isFollowingWindow)
        {
            askedHeight = window.Height;
            InvalidateMeasure();
        }
    }

    private void OnWindowClosed(
        object? sender,
        EventArgs e)
    {
        WidthDescriptor.RemoveValueChanged(window, OnWindowWidthChanged);
        HeightDescriptor.RemoveValueChanged(window, OnWindowHeightChanged);
        window.Closed -= OnWindowClosed;
    }
}