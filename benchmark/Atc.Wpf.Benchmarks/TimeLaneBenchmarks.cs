namespace Atc.Wpf.Benchmarks;

/// <summary>
/// Measures what drawing time lanes costs: 50 lanes of 1 600 × 36 pixels, each with 2 000 values and 500 ranges over
/// a day. <c>Render_50_lanes</c> moves the visible window (so every lane makes its geometries again), lays the lanes
/// out and draws them into a bitmap; <c>Layout_50_lanes</c> does the same without the bitmap, which is the lanes' own
/// work (WPF rasterizes on its render thread). <c>Position_change</c> moves the playhead of one lane: only its playhead
/// layer draws again.
/// </summary>
[MemoryDiagnoser]
public class TimeLaneBenchmarks
{
    private const int LaneCount = 50;
    private const int ValueCount = 2_000;
    private const int RangeCount = 500;
    private const int LaneWidth = 1_600;
    private const int LaneHeight = 36;

    private static readonly DateTimeOffset Day = new(2026, 6, 1, 0, 0, 0, TimeSpan.Zero);

    private readonly List<TimeLane> lanes = [];
    private TimeViewport viewport = null!;
    private StackPanel panel = null!;
    private RenderTargetBitmap bitmap = null!;
    private bool shifted;
    private int seconds;

    [GlobalSetup]
    public void Setup()
    {
        viewport = new TimeViewport(Day, Day.AddDays(1));
        panel = new StackPanel { Width = LaneWidth };

        for (var lane = 0; lane < LaneCount; lane++)
        {
            var timeLane = new TimeLane
            {
                Height = LaneHeight,
                Viewport = viewport,
                Values = Values(lane),
                Ranges = Ranges(lane),
                ValueMaximum = 100,
                ValueScale = ValueScale.SquareRoot,
                RangeBrush = Brushes.LightGray,
                ValueBrush = Brushes.DimGray,
                MissingValueBrush = Brushes.Gainsboro,
                PlayheadBrush = Brushes.Black,
                Position = Day.AddHours(12),
            };
            lanes.Add(timeLane);
            panel.Children.Add(timeLane);
        }

        panel.Measure(new Size(LaneWidth, LaneCount * LaneHeight));
        panel.Arrange(new Rect(0, 0, LaneWidth, LaneCount * LaneHeight));
        panel.UpdateLayout();
        bitmap = new RenderTargetBitmap(LaneWidth, LaneCount * LaneHeight, 96, 96, PixelFormats.Pbgra32);
    }

    [Benchmark]
    [STAThread]
    public int Render_50_lanes()
    {
        // A window of 23 hours, moved by an hour each time: every lane makes its geometries again.
        shifted = !shifted;
        viewport.Show(Day.AddHours(shifted ? 1 : 0), Day.AddHours(shifted ? 24 : 23));
        panel.UpdateLayout();
        bitmap.Clear();
        bitmap.Render(panel);
        return bitmap.PixelWidth;
    }

    [Benchmark]
    [STAThread]
    public int Layout_50_lanes()
    {
        // The same move without the bitmap: the lanes make their geometries and draw (OnRender runs in the layout),
        // but nothing is rasterized.
        shifted = !shifted;
        viewport.Show(Day.AddHours(shifted ? 1 : 0), Day.AddHours(shifted ? 24 : 23));
        panel.UpdateLayout();
        return LaneCount;
    }

    [Benchmark]
    [STAThread]
    public int Position_change()
    {
        seconds = (seconds + 1) % 86_400;
        lanes[0].Position = Day.AddSeconds(seconds);
        panel.UpdateLayout();
        return seconds;
    }

    private static List<TimeValue> Values(int lane)
    {
        var step = TimeSpan.FromDays(1) / ValueCount;
        var values = new List<TimeValue>(ValueCount);

        for (var i = 0; i < ValueCount; i++)
        {
            var start = Day + (step * i);
            var level = ((lane * 37) + (i * 13)) % 101;
            values.Add(new TimeValue(start, start + step, level, HasValue: i % 50 != 0));
        }

        return values;
    }

    private static List<TimeRange> Ranges(int lane)
    {
        var step = TimeSpan.FromDays(1) / RangeCount;
        var ranges = new List<TimeRange>(RangeCount);

        for (var i = 0; i < RangeCount; i++)
        {
            var start = Day + (step * i) + TimeSpan.FromSeconds(lane);
            ranges.Add(new TimeRange(start, start + (step / 3)));
        }

        return ranges;
    }
}