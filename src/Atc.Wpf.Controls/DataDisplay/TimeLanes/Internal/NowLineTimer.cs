#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Moves a now line: sets its owner's now property to the current time on an interval, and only while the owner is
/// loaded, so an owner that is gone does not keep a timer running. Shared by <see cref="TimeLane"/> and
/// <see cref="TimeLaneView"/>.
/// </summary>
internal sealed class NowLineTimer
{
    private readonly FrameworkElement owner;
    private readonly DependencyProperty nowProperty;
    private DispatcherTimer? timer;

    /// <summary>
    /// Initializes a new instance of the <see cref="NowLineTimer"/> class.
    /// </summary>
    /// <param name="owner">The control that shows the now line.</param>
    /// <param name="nowProperty">The owner's property that holds the current time.</param>
    public NowLineTimer(
        FrameworkElement owner,
        DependencyProperty nowProperty)
    {
        this.owner = owner;
        this.nowProperty = nowProperty;
    }

    /// <summary>
    /// Gets a value indicating whether the timer runs.
    /// </summary>
    public bool IsRunning
        => timer?.IsEnabled == true;

    /// <summary>
    /// Starts the timer with the interval while the owner is loaded, and stops it otherwise or without an interval.
    /// </summary>
    /// <param name="interval">How often the now line moves; none or zero to keep it still.</param>
    public void Update(TimeSpan? interval)
    {
        if (interval is { } every &&
            every > TimeSpan.Zero &&
            owner.IsLoaded)
        {
            if (timer is null)
            {
                timer = new DispatcherTimer(DispatcherPriority.Normal, owner.Dispatcher);
                timer.Tick += OnTick;
            }

            timer.Interval = every;
            owner.SetCurrentValue(nowProperty, DateTimeOffset.Now);
            timer.Start();
            return;
        }

        timer?.Stop();
    }

    private void OnTick(
        object? sender,
        EventArgs e)
        => owner.SetCurrentValue(nowProperty, DateTimeOffset.Now);
}