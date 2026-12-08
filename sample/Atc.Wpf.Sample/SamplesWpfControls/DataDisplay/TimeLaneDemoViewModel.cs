namespace Atc.Wpf.Sample.SamplesWpfControls.DataDisplay;

public partial class TimeLaneDemoViewModel : ViewModelBase
{
    private static readonly TimeSpan Length = TimeSpan.FromMinutes(45);
    private readonly DispatcherTimer playTimer;

    [ObservableProperty]
    private DateTimeOffset? position;

    [ObservableProperty(AfterChangedCallback = nameof(StartOrStopPlaying))]
    private bool isPlaying;

    public TimeLaneDemoViewModel()
    {
        Start = new DateTimeOffset(DateTime.Today.AddHours(14));
        Viewport = new TimeViewport(Start, Start + Length) { MinimumVisibleSpan = TimeSpan.FromMinutes(1) };
        Position = Start;

        var activity = new List<TimeValue>();
        var zones = new List<TimeRange>();

        for (var step = 0; step < (int)(Length.TotalSeconds / 5); step++)
        {
            var at = Start.AddSeconds(step * 5);
            var level = Level(step);
            activity.Add(new TimeValue(at, at.AddSeconds(5), level));

            if (level > 60 && step % 24 == 0)
            {
                zones.Add(new TimeRange(at, at.AddSeconds(30), step % 48 == 0 ? "Door" : "Window", $"{(step % 48 == 0 ? "Door" : "Window")} zone, {level:0} %"));
            }
        }

        Activity = activity;
        Zones = zones;

        playTimer = new DispatcherTimer(DispatcherPriority.Normal) { Interval = TimeSpan.FromMilliseconds(100) };
        playTimer.Tick += (_, _) => Position = (Position ?? Start) + TimeSpan.FromSeconds(5);
    }

    public DateTimeOffset Start { get; }

    public TimeViewport Viewport { get; }

    public IReadOnlyList<TimeValue> Activity { get; }

    public IReadOnlyList<TimeRange> Zones { get; }

    public ObservableCollection<TimeMarker> Bookmarks { get; } = [];

    public IReadOnlyDictionary<string, Brush> ZoneBrushes { get; } = new Dictionary<string, Brush>(StringComparer.Ordinal)
    {
        ["Door"] = Frozen(Color.FromRgb(0x42, 0xA5, 0xF5)),
        ["Window"] = Frozen(Color.FromRgb(0xAB, 0x47, 0xBC)),
    };

    public void AddBookmark(DateTimeOffset at)
        => Bookmarks.Add(new TimeMarker(at, ToolTip: $"Bookmark at {at - Start:hh\\:mm\\:ss}"));

    private static double Level(int step)
    {
        var wave = System.Math.Sin(step / 40d) * 40;
        var noise = (step * 37) % 23;
        return System.Math.Clamp(30 + wave + noise, 0, 100);
    }

    private static SolidColorBrush Frozen(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }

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
}