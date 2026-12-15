namespace Atc.Wpf.Components.Progressing;

/// <content>
/// Motion and the minimum display time.
/// </content>
public sealed partial class SplashWindow
{
    private static readonly Duration GlideDuration = new(TimeSpan.FromMilliseconds(400));

    private TimeSpan fadeInDuration;
    private bool smoothProgress;
    private TimeSpan minimumDisplayTime;
    private Stopwatch? shownFor;
    private DispatcherTimer? minimumTimer;
    private bool isMinimumTimeUp;

    /// <summary>
    /// Gets or sets whether Windows shows animations now; replaced in tests.
    /// </summary>
    internal static Func<bool> AnimationsAllowed { get; set; } = () => SystemParameters.ClientAreaAnimation;

    /// <inheritdoc />
    protected override void OnContentRendered(EventArgs e)
    {
        base.OnContentRendered(e);

        shownFor ??= Stopwatch.StartNew();

        if (View.IsMotionEnabled && fadeInDuration > TimeSpan.Zero)
        {
            BeginAnimation(OpacityProperty, new DoubleAnimation(1, new Duration(fadeInDuration)));
        }
    }

    /// <summary>
    /// Shows a percent: on its own thread with motion it glides there when it grows, otherwise it jumps. It jumps
    /// also before the first frame and while hidden, so the splash shows up with the last report.
    /// </summary>
    internal void SetPercent(double value)
    {
        if (View.IsMotionEnabled &&
            smoothProgress &&
            shownFor is not null &&
            IsVisible &&
            value > View.Percent)
        {
            View.BeginAnimation(
                SplashView.PercentProperty,
                new DoubleAnimation(value, GlideDuration) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } });
            return;
        }

        View.BeginAnimation(SplashView.PercentProperty, animation: null);
        View.Percent = value;
    }

    /// <summary>
    /// Motion plays only on its own thread: on the app's thread it would stall while the app is busy.
    /// </summary>
    private void SetUpMotion(
        SplashOptions options,
        bool ownThread)
    {
        fadeInDuration = options.FadeInDuration;
        smoothProgress = options.SmoothProgress;
        minimumDisplayTime = options.MinimumDisplayTime;

        View.IsMotionEnabled = ownThread && AnimationsAllowed();

        if (View.IsMotionEnabled && fadeInDuration > TimeSpan.Zero)
        {
            Opacity = 0;
        }
    }

    /// <summary>
    /// Closed before its minimum time is up, the splash stays in front of the app's windows until then.
    /// </summary>
    private bool HoldsForMinimumTime()
    {
        if (isMinimumTimeUp ||
            closeNow ||
            minimumDisplayTime <= TimeSpan.Zero ||
            !IsVisible ||
            Dispatcher.HasShutdownStarted)
        {
            return false;
        }

        var left = minimumDisplayTime - (shownFor?.Elapsed ?? TimeSpan.Zero);
        if (left <= TimeSpan.Zero)
        {
            return false;
        }

        Topmost = true;
        minimumTimer ??= new DispatcherTimer(left, DispatcherPriority.Normal, OnMinimumTimeUp, Dispatcher);

        return true;
    }

    private void OnMinimumTimeUp(
        object? sender,
        EventArgs e)
    {
        minimumTimer?.Stop();
        isMinimumTimeUp = true;

        if (!isClosed)
        {
            Close();
        }
    }
}