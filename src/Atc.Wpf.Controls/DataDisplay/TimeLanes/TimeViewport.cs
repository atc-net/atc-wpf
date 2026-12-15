namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// The time scale that time lanes and a time ruler share: the whole extent (<see cref="Minimum"/> to
/// <see cref="Maximum"/>), the visible window (<see cref="VisibleStart"/> to <see cref="VisibleEnd"/>), the zoom limits,
/// the time zone of the labels, and the mapping between a time and an x position.
/// </summary>
/// <remarks>
/// <para>
/// Every change keeps the visible window inside the extent and between <see cref="MinimumVisibleSpan"/> and
/// <see cref="MaximumVisibleSpan"/>, and raises <see cref="Changed"/> once, after every property is set, so a control
/// redraws once. A window that shows the whole extent keeps showing it when the extent changes (a live view that
/// grows); a zoomed window stays where it is.
/// </para>
/// <para>
/// <see cref="VisibleStartSeconds"/>, <see cref="VisibleEndSeconds"/> and <see cref="ExtentSeconds"/> give the window
/// as seconds from <see cref="Minimum"/>, for a <c>RangeSlider</c> (its values are numbers). Setting one end moves
/// only that end, unless the window would be smaller than <see cref="MinimumVisibleSpan"/>.
/// </para>
/// <para>
/// <see cref="Settled"/> comes once the window has stopped changing for <see cref="SettleDelay"/>: after a drag, a
/// wheel turn or a slider move, the moment to read data for the new window.
/// </para>
/// <para>
/// Change it on one thread at a time; the controls that show it redraw on their own thread.
/// </para>
/// </remarks>
public sealed class TimeViewport : ObservableObject
{
    private DateTimeOffset extentStart;
    private DateTimeOffset extentEnd;
    private DateTimeOffset windowStart;
    private DateTimeOffset windowEnd;
    private TimeSpan minimumVisibleSpan = TimeSpan.FromSeconds(10);
    private TimeSpan? maximumVisibleSpan;
    private TimeZoneInfo timeZone = TimeZoneInfo.Local;
    private TimeSpan settleDelay = TimeSpan.FromMilliseconds(300);
    private DispatcherTimer? settleTimer;

    /// <summary>
    /// Initializes a new instance of the <see cref="TimeViewport"/> class that shows today, from local midnight to
    /// the next.
    /// </summary>
    public TimeViewport()
    {
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);
        extentStart = new DateTimeOffset(today, TimeZoneInfo.Local.GetUtcOffset(today));
        extentEnd = new DateTimeOffset(tomorrow, TimeZoneInfo.Local.GetUtcOffset(tomorrow));
        windowStart = extentStart;
        windowEnd = extentEnd;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TimeViewport"/> class that shows the whole of an extent.
    /// </summary>
    /// <param name="minimum">The start of the extent.</param>
    /// <param name="maximum">The end of the extent; not before <paramref name="minimum"/>.</param>
    /// <exception cref="ArgumentException"><paramref name="maximum"/> is before <paramref name="minimum"/>.</exception>
    public TimeViewport(
        DateTimeOffset minimum,
        DateTimeOffset maximum)
    {
        if (maximum < minimum)
        {
            throw new ArgumentException("The end of the extent is before its start.", nameof(maximum));
        }

        extentStart = minimum;
        extentEnd = maximum;
        (windowStart, windowEnd) = Fit(minimum, maximum, minimum, maximum);
    }

    /// <summary>
    /// Occurs once after a change to the extent, the visible window or the time zone.
    /// </summary>
    public event EventHandler? Changed;

    /// <summary>
    /// Occurs once the extent, the visible window and the time zone have not changed for <see cref="SettleDelay"/>,
    /// such as when a drag, a wheel turn or a slider move stops: the moment to read the data for the new window. It
    /// comes on the thread of the changes, through its dispatcher; a change on a thread without a dispatcher, or with
    /// a delay of zero, raises it at once after <see cref="Changed"/>.
    /// </summary>
    public event EventHandler? Settled;

    /// <summary>
    /// Gets or sets how long the viewport must stay unchanged before <see cref="Settled"/> comes; 300 ms by default.
    /// <see cref="TimeSpan.Zero"/> raises <see cref="Settled"/> with every change.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The value is negative.</exception>
    public TimeSpan SettleDelay
    {
        get => settleDelay;
        set
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, TimeSpan.Zero);

            if (value == settleDelay)
            {
                return;
            }

            settleDelay = value;
            RaisePropertyChanged(nameof(SettleDelay));
        }
    }

    /// <summary>
    /// Gets or sets the start of the extent. Setting it past <see cref="Maximum"/> moves <see cref="Maximum"/> with it.
    /// </summary>
    public DateTimeOffset Minimum
    {
        get => extentStart;
        set => SetExtent(value, value > extentEnd ? value : extentEnd);
    }

    /// <summary>
    /// Gets or sets the end of the extent. Setting it before <see cref="Minimum"/> moves <see cref="Minimum"/> with it.
    /// </summary>
    public DateTimeOffset Maximum
    {
        get => extentEnd;
        set => SetExtent(value < extentStart ? value : extentStart, value);
    }

    /// <summary>
    /// Gets or sets the start of the visible window. Setting it moves only the start, unless the window would be
    /// smaller than <see cref="MinimumVisibleSpan"/> or larger than <see cref="MaximumVisibleSpan"/>.
    /// </summary>
    public DateTimeOffset VisibleStart
    {
        get => windowStart;
        set => SetVisibleStart(value);
    }

    /// <summary>
    /// Gets or sets the end of the visible window. Setting it moves only the end, unless the window would be smaller
    /// than <see cref="MinimumVisibleSpan"/> or larger than <see cref="MaximumVisibleSpan"/>.
    /// </summary>
    public DateTimeOffset VisibleEnd
    {
        get => windowEnd;
        set => SetVisibleEnd(value);
    }

    /// <summary>
    /// Gets the length of the extent.
    /// </summary>
    public TimeSpan Extent => extentEnd - extentStart;

    /// <summary>
    /// Gets the length of the visible window.
    /// </summary>
    public TimeSpan VisibleSpan => windowEnd - windowStart;

    /// <summary>
    /// Gets a value indicating whether the visible window is smaller than the extent.
    /// </summary>
    public bool IsZoomed => VisibleSpan < Extent;

    /// <summary>
    /// Gets the length of the extent in seconds, the maximum of a <c>RangeSlider</c> bound to the window.
    /// </summary>
    public double ExtentSeconds => Extent.TotalSeconds;

    /// <summary>
    /// Gets or sets the start of the visible window as seconds from <see cref="Minimum"/>.
    /// </summary>
    public double VisibleStartSeconds
    {
        get => (windowStart - extentStart).TotalSeconds;
        set
        {
            if (double.IsFinite(value))
            {
                SetVisibleStart(AddClamped(extentStart, FromSeconds(value)));
            }
        }
    }

    /// <summary>
    /// Gets or sets the end of the visible window as seconds from <see cref="Minimum"/>.
    /// </summary>
    public double VisibleEndSeconds
    {
        get => (windowEnd - extentStart).TotalSeconds;
        set
        {
            if (double.IsFinite(value))
            {
                SetVisibleEnd(AddClamped(extentStart, FromSeconds(value)));
            }
        }
    }

    /// <summary>
    /// Gets or sets the smallest visible window: how far in a zoom goes. 10 seconds by default; an extent smaller
    /// than it is shown whole.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The value is negative.</exception>
    public TimeSpan MinimumVisibleSpan
    {
        get => minimumVisibleSpan;
        set
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, TimeSpan.Zero);

            if (value == minimumVisibleSpan)
            {
                return;
            }

            minimumVisibleSpan = value;
            RaisePropertyChanged(nameof(MinimumVisibleSpan));
            Commit(extentStart, extentEnd, Fit(windowStart, windowEnd, extentStart, extentEnd));
        }
    }

    /// <summary>
    /// Gets or sets the largest visible window: how far out a zoom goes. <see langword="null"/> (the default) is the
    /// whole extent.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The value is not positive.</exception>
    public TimeSpan? MaximumVisibleSpan
    {
        get => maximumVisibleSpan;
        set
        {
            if (value <= TimeSpan.Zero)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "The largest visible window must be longer than zero.");
            }

            if (value == maximumVisibleSpan)
            {
                return;
            }

            maximumVisibleSpan = value;
            RaisePropertyChanged(nameof(MaximumVisibleSpan));
            Commit(extentStart, extentEnd, Fit(windowStart, windowEnd, extentStart, extentEnd));
        }
    }

    /// <summary>
    /// Gets or sets the time zone of the clock labels: whole hours and midnights are those of this zone.
    /// <see cref="TimeZoneInfo.Local"/> by default.
    /// </summary>
    /// <exception cref="ArgumentNullException">The value is <see langword="null"/>.</exception>
    public TimeZoneInfo TimeZone
    {
        get => timeZone;
        set
        {
            ArgumentNullException.ThrowIfNull(value);

            if (ReferenceEquals(value, timeZone))
            {
                return;
            }

            timeZone = value;
            RaisePropertyChanged(nameof(TimeZone));
            OnChanged();
        }
    }

    /// <summary>
    /// Sets the extent in one change. A window that showed the whole extent shows the whole new one; a zoomed window
    /// is kept inside it.
    /// </summary>
    /// <param name="newMinimum">The start of the extent.</param>
    /// <param name="newMaximum">The end of the extent; not before <paramref name="newMinimum"/>.</param>
    /// <exception cref="ArgumentException"><paramref name="newMaximum"/> is before <paramref name="newMinimum"/>.</exception>
    public void SetExtent(
        DateTimeOffset newMinimum,
        DateTimeOffset newMaximum)
    {
        if (newMaximum < newMinimum)
        {
            throw new ArgumentException("The end of the extent is before its start.", nameof(newMaximum));
        }

        var window = IsZoomed
            ? Fit(windowStart, windowEnd, newMinimum, newMaximum)
            : Fit(newMinimum, newMaximum, newMinimum, newMaximum);
        Commit(newMinimum, newMaximum, window);
    }

    /// <summary>
    /// Shows a window, kept inside the extent and the span limits: a window that is too small grows about its middle.
    /// </summary>
    /// <param name="start">The start of the window.</param>
    /// <param name="end">The end of the window.</param>
    public void Show(
        DateTimeOffset start,
        DateTimeOffset end)
        => Commit(extentStart, extentEnd, Fit(start, end, extentStart, extentEnd));

    /// <summary>
    /// Zooms about a moment, which keeps its place in the window (unless the window meets an end of the extent).
    /// </summary>
    /// <param name="focus">The moment to zoom about, such as the time under the mouse.</param>
    /// <param name="factor">The new span divided by the current one: below 1 zooms in, above 1 zooms out.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="factor"/> is not a positive number.</exception>
    public void ZoomAbout(
        DateTimeOffset focus,
        double factor)
    {
        if (!(factor > 0) || double.IsInfinity(factor))
        {
            throw new ArgumentOutOfRangeException(nameof(factor), factor, "The zoom factor must be a positive number.");
        }

        var span = VisibleSpan;
        var (lowest, highest) = SpanLimits(Extent);
        var target = TimeSpan.FromTicks((long)System.Math.Clamp(span.Ticks * factor, lowest.Ticks, highest.Ticks));
        var fraction = span > TimeSpan.Zero
            ? System.Math.Clamp((focus - windowStart) / span, 0, 1)
            : 0.5;
        var start = AddClamped(focus, -TimeSpan.FromTicks((long)(target.Ticks * fraction)));
        Commit(extentStart, extentEnd, Shift(start, AddClamped(start, target), extentStart, extentEnd));
    }

    /// <summary>
    /// Moves the window by a time, never past an end of the extent.
    /// </summary>
    /// <param name="delta">How far to move: positive is later.</param>
    public void Pan(TimeSpan delta)
        => Commit(extentStart, extentEnd, Shift(AddClamped(windowStart, delta), AddClamped(windowEnd, delta), extentStart, extentEnd));

    /// <summary>
    /// Shows the whole extent (or as much of it as <see cref="MaximumVisibleSpan"/> allows, about its middle).
    /// </summary>
    public void Reset()
        => Commit(extentStart, extentEnd, Fit(extentStart, extentEnd, extentStart, extentEnd));

    /// <summary>
    /// Moves the window so a moment, such as a playhead, is in it.
    /// </summary>
    /// <param name="time">The moment.</param>
    /// <param name="follow">
    /// <see cref="TimePlayheadFollow.Page"/>: when the moment is outside the window, the window jumps so it starts at
    /// the moment. <see cref="TimePlayheadFollow.Center"/>: the moment goes to the middle.
    /// <see cref="TimePlayheadFollow.None"/>: nothing moves.
    /// </param>
    public void EnsureVisible(
        DateTimeOffset time,
        TimePlayheadFollow follow)
    {
        var span = VisibleSpan;

        switch (follow)
        {
            case TimePlayheadFollow.Page when time < windowStart || time > windowEnd:
                Commit(extentStart, extentEnd, Shift(time, AddClamped(time, span), extentStart, extentEnd));
                break;
            case TimePlayheadFollow.Center:
            {
                var start = AddClamped(time, -(span / 2));
                Commit(extentStart, extentEnd, Shift(start, AddClamped(start, span), extentStart, extentEnd));
                break;
            }
        }
    }

    /// <summary>
    /// Gets the x position of a moment in an element of a width that shows the visible window.
    /// </summary>
    /// <param name="time">The moment.</param>
    /// <param name="width">The width of the element.</param>
    /// <returns>The x position; outside 0 to <paramref name="width"/> for a moment outside the window.</returns>
    public double ToX(
        DateTimeOffset time,
        double width)
    {
        var span = VisibleSpan;
        return span > TimeSpan.Zero
            ? width * ((time - windowStart) / span)
            : 0;
    }

    /// <summary>
    /// Gets the moment at an x position in an element of a width that shows the visible window.
    /// </summary>
    /// <param name="x">The x position.</param>
    /// <param name="width">The width of the element.</param>
    /// <returns>The moment.</returns>
    public DateTimeOffset ToTime(
        double x,
        double width)
    {
        var span = VisibleSpan;

        if (!(width > 0) || span <= TimeSpan.Zero || !double.IsFinite(x))
        {
            return windowStart;
        }

        var ticks = System.Math.Round(span.Ticks * (x / width));
        return AddClamped(windowStart, TimeSpan.FromTicks((long)System.Math.Clamp(ticks, long.MinValue / 2d, long.MaxValue / 2d)));
    }

    /// <summary>
    /// A moment plus a time, held at the ends of DateTimeOffset.
    /// </summary>
    private static DateTimeOffset AddClamped(
        DateTimeOffset time,
        TimeSpan delta)
    {
        var ticks = time.UtcTicks + (double)delta.Ticks;

        if (ticks <= DateTimeOffset.MinValue.UtcTicks)
        {
            return DateTimeOffset.MinValue;
        }

        if (ticks >= DateTimeOffset.MaxValue.UtcTicks)
        {
            return DateTimeOffset.MaxValue;
        }

        return time.Add(delta);
    }

    private static DateTimeOffset Clamp(
        DateTimeOffset value,
        DateTimeOffset low,
        DateTimeOffset high)
    {
        if (value < low)
        {
            return low;
        }

        return value > high ? high : value;
    }

    private static TimeSpan FromSeconds(double seconds)
        => TimeSpan.FromTicks((long)System.Math.Clamp(seconds * TimeSpan.TicksPerSecond, long.MinValue / 2d, long.MaxValue / 2d));

    /// <summary>
    /// Moves a window into the extent without changing its span, unless it is larger than the extent.
    /// </summary>
    private static (DateTimeOffset Start, DateTimeOffset End) Shift(
        DateTimeOffset start,
        DateTimeOffset end,
        DateTimeOffset low,
        DateTimeOffset high)
    {
        if (start < low)
        {
            end = AddClamped(end, low - start);
            start = low;
        }

        if (end > high)
        {
            start = AddClamped(start, -(end - high));
            end = high;
        }

        return (start < low ? low : start, end);
    }

    private (TimeSpan Lowest, TimeSpan Highest) SpanLimits(TimeSpan extent)
    {
        var lowest = minimumVisibleSpan < extent ? minimumVisibleSpan : extent;
        var highest = maximumVisibleSpan is { } span && span < extent ? span : extent;
        return (lowest, highest < lowest ? lowest : highest);
    }

    /// <summary>
    /// A window inside the extent and the span limits; one that must grow or shrink keeps its middle.
    /// </summary>
    private (DateTimeOffset Start, DateTimeOffset End) Fit(
        DateTimeOffset start,
        DateTimeOffset end,
        DateTimeOffset low,
        DateTimeOffset high)
    {
        if (end < start)
        {
            (start, end) = (end, start);
        }

        var (lowest, highest) = SpanLimits(high - low);
        var span = end - start;

        if (span < lowest || span > highest)
        {
            var target = span < lowest ? lowest : highest;
            var middle = AddClamped(start, span / 2);
            start = AddClamped(middle, -(target / 2));
            end = AddClamped(start, target);
        }

        return Shift(start, end, low, high);
    }

    private void SetVisibleStart(DateTimeOffset value)
    {
        var (lowest, highest) = SpanLimits(Extent);
        var start = Clamp(value, extentStart, extentEnd);
        var end = windowEnd;

        // The window is never shorter than the lowest span inside the extent, so its end leaves room for it.
        if (end - start < lowest)
        {
            start = AddClamped(end, -lowest);
        }
        else if (end - start > highest)
        {
            start = AddClamped(end, -highest);
        }

        Commit(extentStart, extentEnd, (start, end));
    }

    private void SetVisibleEnd(DateTimeOffset value)
    {
        var (lowest, highest) = SpanLimits(Extent);
        var end = Clamp(value, extentStart, extentEnd);
        var start = windowStart;

        // The window is never shorter than the lowest span inside the extent, so its start leaves room for it.
        if (end - start < lowest)
        {
            end = AddClamped(start, lowest);
        }
        else if (end - start > highest)
        {
            end = AddClamped(start, highest);
        }

        Commit(extentStart, extentEnd, (start, end));
    }

    private void Commit(
        DateTimeOffset newMinimum,
        DateTimeOffset newMaximum,
        (DateTimeOffset Start, DateTimeOffset End) window)
    {
        var extentChanged = newMinimum != extentStart || newMaximum != extentEnd;
        var minimumChanged = newMinimum != extentStart;
        var maximumChanged = newMaximum != extentEnd;
        var startChanged = window.Start != windowStart;
        var endChanged = window.End != windowEnd;

        if (!extentChanged && !startChanged && !endChanged)
        {
            return;
        }

        extentStart = newMinimum;
        extentEnd = newMaximum;
        windowStart = window.Start;
        windowEnd = window.End;

        if (minimumChanged)
        {
            RaisePropertyChanged(nameof(Minimum));
        }

        if (maximumChanged)
        {
            RaisePropertyChanged(nameof(Maximum));
        }

        if (extentChanged)
        {
            RaisePropertyChanged(nameof(Extent));
            RaisePropertyChanged(nameof(ExtentSeconds));
        }

        if (startChanged)
        {
            RaisePropertyChanged(nameof(VisibleStart));
        }

        if (endChanged)
        {
            RaisePropertyChanged(nameof(VisibleEnd));
        }

        if (startChanged || minimumChanged)
        {
            RaisePropertyChanged(nameof(VisibleStartSeconds));
        }

        if (endChanged || minimumChanged)
        {
            RaisePropertyChanged(nameof(VisibleEndSeconds));
        }

        RaisePropertyChanged(nameof(VisibleSpan));
        RaisePropertyChanged(nameof(IsZoomed));
        OnChanged();
    }

    private void OnChanged()
    {
        Changed?.Invoke(this, EventArgs.Empty);

        // Every change starts the wait again; the timer runs on the dispatcher of the thread that changes the viewport.
        settleTimer?.Stop();
        var dispatcher = Dispatcher.FromThread(Thread.CurrentThread);

        if (settleDelay == TimeSpan.Zero ||
            dispatcher is null)
        {
            Settled?.Invoke(this, EventArgs.Empty);
            return;
        }

        if (settleTimer is null ||
            settleTimer.Dispatcher != dispatcher)
        {
            settleTimer = new DispatcherTimer(DispatcherPriority.Background, dispatcher);
            settleTimer.Tick += OnSettleTimerTick;
        }

        settleTimer.Interval = settleDelay;
        settleTimer.Start();
    }

    private void OnSettleTimerTick(
        object? sender,
        EventArgs e)
    {
        settleTimer?.Stop();
        Settled?.Invoke(this, EventArgs.Empty);
    }
}