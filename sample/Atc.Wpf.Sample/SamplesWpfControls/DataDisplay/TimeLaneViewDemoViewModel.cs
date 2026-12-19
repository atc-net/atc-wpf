namespace Atc.Wpf.Sample.SamplesWpfControls.DataDisplay;

public partial class TimeLaneViewDemoViewModel : ViewModelBase
{
    private static readonly string[] Places = ["Front door", "Garage", "Garden", "Driveway", "Back yard", "Hallway"];
    private static readonly TimeSpan Tick = TimeSpan.FromMilliseconds(100);
    private readonly DispatcherTimer playTimer;

    [ObservableProperty]
    private DateTimeOffset? position;

    [ObservableProperty(AfterChangedCallback = nameof(StartOrStopPlaying))]
    private bool isPlaying;

    [ObservableProperty]
    private double laneHeight = 36;

    [ObservableProperty]
    private ValueScale valueScale = ValueScale.SquareRoot;

    [ObservableProperty]
    private TimeValueAggregation valueAggregation = TimeValueAggregation.Maximum;

    [ObservableProperty]
    private TimeRulerPlacement rulerPlacement = TimeRulerPlacement.Top;

    [ObservableProperty]
    private TimePlayheadFollow playheadFollow = TimePlayheadFollow.Page;

    [ObservableProperty]
    private bool showZoomButtons = true;

    public TimeLaneViewDemoViewModel()
    {
        var day = new DateTimeOffset(DateTime.Today);
        Viewport = new TimeViewport(day, day.AddDays(1)) { MinimumVisibleSpan = TimeSpan.FromMinutes(1) };
        Viewport.Show(day.AddHours(6), day.AddHours(18));
        Position = day.AddHours(9);

        for (var i = 0; i < 12; i++)
        {
            Cameras.Add(Camera(i, day));
        }

        playTimer = new DispatcherTimer(DispatcherPriority.Normal) { Interval = Tick };
        playTimer.Tick += (_, _) => Position = (Position ?? Viewport.VisibleStart) + TimeSpan.FromMinutes(1);
    }

    public TimeViewport Viewport { get; }

    public ObservableCollection<TimeLaneViewDemoCamera> Cameras { get; } = [];

    public IReadOnlyDictionary<string, Brush> CategoryBrushes { get; } = new Dictionary<string, Brush>(StringComparer.Ordinal)
    {
        ["Offline"] = Frozen(Color.FromRgb(0x9E, 0x9E, 0x9E)),
        ["Storage full"] = Frozen(Color.FromRgb(0xE5, 0x73, 0x73)),
        ["Maintenance"] = Frozen(Color.FromRgb(0xFF, 0xB7, 0x4D)),
    };

    public IReadOnlyList<ValueScale> ValueScales { get; } = Enum.GetValues<ValueScale>();

    public IReadOnlyList<TimeValueAggregation> ValueAggregations { get; } = Enum.GetValues<TimeValueAggregation>();

    public IReadOnlyList<TimeRulerPlacement> RulerPlacements { get; } = Enum.GetValues<TimeRulerPlacement>();

    public IReadOnlyList<TimePlayheadFollow> PlayheadFollows { get; } = Enum.GetValues<TimePlayheadFollow>();

    private void StartOrStopPlaying()
    {
        if (IsPlaying)
        {
            playTimer.Start();
        }
        else
        {
            playTimer.Stop();
        }
    }

    [RelayCommand]
    private void PlayPause()
        => IsPlaying = !IsPlaying;

    /// <summary>
    /// The same picture every time: gaps, a busy hour per camera, events where it is busy, two bookmarks.
    /// </summary>
    private static TimeLaneViewDemoCamera Camera(
        int index,
        DateTimeOffset day)
    {
        var gaps = new List<TimeRange>();
        var reasons = new[] { "Offline", "Storage full", "Maintenance" };
        var gapStart = day.AddHours(1 + (index % 5)).AddMinutes(index * 7);
        gaps.Add(new TimeRange(gapStart, gapStart.AddMinutes(25 + (index * 3)), reasons[index % 3], $"{reasons[index % 3]} for {25 + (index * 3)} minutes"));
        var lateGap = day.AddHours(19 + (index % 4));
        gaps.Add(new TimeRange(lateGap, lateGap.AddMinutes(40), reasons[(index + 1) % 3], $"{reasons[(index + 1) % 3]} for 40 minutes"));

        var activity = new List<TimeValue>(8640);
        var events = new List<TimeRange>();
        var peak = 7 + ((index * 5) % 12);

        for (var step = 0; step < 8640; step++)
        {
            var start = day.AddSeconds(step * 10);
            var hour = step / 360d;
            var distance = System.Math.Abs(hour - peak);
            var busy = System.Math.Max(0, 80 - (distance * 30));
            var noise = ((index * 37) + (step * 13)) % 11;
            var level = System.Math.Min(100, busy + noise);
            var analysed = hour is < 3.5 or > 4;
            activity.Add(new TimeValue(start, start.AddSeconds(10), level, analysed));

            if (level > 70 && step % 90 == 0)
            {
                events.Add(new TimeRange(start, start.AddSeconds(40), ToolTip: $"Motion, {level:0} %"));
            }
        }

        var bookmarks = new List<TimeMarker>
        {
            new(day.AddHours(peak).AddMinutes(12), ToolTip: "Delivery"),
            new(day.AddHours(peak + 2).AddMinutes(45), ToolTip: "Checked"),
        };

        return new TimeLaneViewDemoCamera(
            $"{Places[index % Places.Length]} {(index / Places.Length) + 1}",
            gaps,
            activity,
            events,
            bookmarks);
    }

    private static SolidColorBrush Frozen(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }
}