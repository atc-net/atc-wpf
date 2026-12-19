namespace Atc.Wpf.Controls.Tests.DataDisplay.TimeLanes;

/// <summary>
/// <see cref="TimeLaneShapes"/> turns a lane's data into rectangles on device pixels: ranges per category, merged where
/// they touch and at least the minimum width; one value bar per pixel column, scaled and aggregated; unmeasured
/// blocks; and markers on the middle of a pixel. <see cref="SortedTimeRanges"/> finds the ranges under a point.
/// </summary>
public sealed class TimeLaneShapesTests
{
    private static readonly DateTimeOffset Day = new(2026, 6, 1, 0, 0, 0, TimeSpan.Zero);

    /// <summary>
    /// A day over 600 pixels: 144 seconds a pixel.
    /// </summary>
    private static readonly TimeLaneScale DayScale = new(Day, Day.AddDays(1), 600, 1);

    [Fact]
    public void A_range_is_drawn_from_its_start_to_its_end()
    {
        var shapes = Ranges([Range(6, 9)]);

        var rect = Assert.Single(Assert.Single(shapes).Value);
        Assert.Equal(new Rect(150, 0, 75, 40), rect);
    }

    [Fact]
    public void Touching_ranges_of_a_category_are_one_rectangle_and_each_category_has_its_own()
    {
        var shapes = Ranges([Range(6, 9, "a"), Range(9, 10, "a"), Range(7, 8, "b"), Range(12, 13, "a")]);

        Assert.Equal(["a", "b"], shapes.Select(s => s.Key), StringComparer.Ordinal);
        Assert.Equal([new Rect(150, 0, 100, 40), new Rect(300, 0, 25, 40)], shapes[0].Value);
        Assert.Equal([new Rect(175, 0, 25, 40)], shapes[1].Value);
    }

    [Fact]
    public void A_one_second_range_is_drawn_at_least_the_minimum_width_around_its_middle()
    {
        var start = Day.AddHours(12);
        var shapes = Ranges([new TimeRange(start, start.AddSeconds(1))], minimumWidth: 3);

        var rect = Assert.Single(Assert.Single(shapes).Value);
        Assert.True(rect.Width >= 3, $"{rect.Width}");
        Assert.True(rect.Left <= 298.5 && rect.Right >= 301.5, $"{rect}");
        Assert.Equal(System.Math.Round(rect.Left), rect.Left);
        Assert.Equal(System.Math.Round(rect.Right), rect.Right);
    }

    [Fact]
    public void A_range_longer_than_the_window_is_cut_to_it_and_ranges_outside_are_left_out()
    {
        var shapes = Ranges([
            new TimeRange(Day.AddYears(-5), Day.AddYears(5)),
            new TimeRange(Day.AddDays(-2), Day.AddDays(-1), "before"),
            new TimeRange(Day.AddDays(2), Day.AddDays(3), "after"),
        ]);

        Assert.Equal(new Rect(0, 0, 600, 40), Assert.Single(Assert.Single(shapes).Value));
    }

    [Fact]
    public void A_range_that_ends_before_it_starts_is_a_moment()
    {
        var at = Day.AddHours(12);
        var shapes = Ranges([new TimeRange(at, at.AddHours(-3))], minimumWidth: 3);

        var rect = Assert.Single(Assert.Single(shapes).Value);
        Assert.InRange(rect.Width, 3, 5);
        Assert.InRange(rect.Left, 297, 299);
    }

    [Fact]
    public void Bands_are_drawn_in_their_strip()
    {
        var shapes = TimeLaneShapes.Ranges(new SortedTimeRanges([Range(6, 9)]), DayScale, 3, top: 36, height: 4);

        Assert.Equal(new Rect(150, 36, 75, 4), Assert.Single(Assert.Single(shapes).Value));
    }

    [Fact]
    public void A_value_bar_is_one_column_scaled_to_the_maximum_and_stands_on_the_bottom()
    {
        var (bars, missing) = Values([Value(Day.AddHours(12), 0.5)]);

        Assert.Empty(missing);
        Assert.Equal(new Rect(300, 30, 1, 30), Assert.Single(bars));
    }

    [Fact]
    public void Square_root_heights_lift_the_small_values()
    {
        var linear = Values([Value(Day.AddHours(12), 0.25)], scale: ValueScale.Linear);
        var squareRoot = Values([Value(Day.AddHours(12), 0.25)], scale: ValueScale.SquareRoot);

        Assert.Equal(15, Assert.Single(linear.Bars).Height);
        Assert.Equal(30, Assert.Single(squareRoot.Bars).Height);
    }

    [Fact]
    public void A_value_above_the_maximum_is_full_height_and_a_tiny_value_is_still_a_pixel()
    {
        var (bars, _) = Values([Value(Day.AddHours(6), 5), Value(Day.AddHours(12), 0.0001)], maximum: 2);

        Assert.Equal([60d, 1], bars.Select(b => b.Height));
    }

    [Fact]
    public void A_maximum_of_zero_or_less_counts_as_one()
    {
        var (bars, _) = Values([Value(Day.AddHours(12), 0.5)], maximum: 0);

        Assert.Equal(30, Assert.Single(bars).Height);
    }

    [Fact]
    public void Neighbouring_columns_of_the_same_height_are_one_bar()
    {
        var start = Day.AddHours(12);
        var (bars, _) = Values([new TimeValue(start, start.AddSeconds(144 * 5), 1)]);

        Assert.Equal(new Rect(300, 0, 5, 60), Assert.Single(bars));
    }

    [Fact]
    public void Unmeasured_values_are_blocks_over_the_whole_strip()
    {
        var start = Day.AddHours(12);
        var (bars, missing) = Values([new TimeValue(start, start.AddSeconds(144 * 2), 0, HasValue: false)], top: 4, bottom: 40);

        Assert.Empty(bars);
        Assert.Equal(new Rect(300, 4, 2, 36), Assert.Single(missing));
    }

    [Fact]
    public void A_column_never_goes_past_the_most_columns()
    {
        TimeColumn[]? buffer = null;
        var scale = new TimeLaneScale(Day, Day.AddDays(1), 1e7, 1);

        _ = TimeLaneShapes.Values(new SortedTimeValues([Value(Day.AddHours(12), 1)]), scale, Settings(), 0, 40, ref buffer);

        Assert.NotNull(buffer);
        Assert.Equal(TimeLaneShapes.MaximumColumns, buffer.Length);
    }

    [Fact]
    public void The_columns_are_reused_when_they_are_long_enough()
    {
        TimeColumn[]? buffer = null;

        _ = TimeLaneShapes.Values(new SortedTimeValues([Value(Day.AddHours(12), 1)]), DayScale, Settings(), 0, 40, ref buffer);
        var first = buffer;
        _ = TimeLaneShapes.Values(new SortedTimeValues([Value(Day.AddHours(13), 1)]), DayScale with { Width = 300 }, Settings(), 0, 40, ref buffer);

        Assert.Same(first, buffer);
    }

    [Fact]
    public void Markers_are_on_the_middle_of_a_pixel_per_category()
    {
        var markers = TimeLaneShapes.Markers(
            [new TimeMarker(Day.AddHours(6)), new TimeMarker(Day.AddHours(12), "b"), new TimeMarker(Day.AddDays(2))],
            DayScale);

        Assert.Equal([string.Empty, "b"], markers.Select(m => m.Key), StringComparer.Ordinal);
        Assert.Equal([150.5], markers[0].Value);
        Assert.Equal([300.5], markers[1].Value);
    }

    [Fact]
    public void At_200_percent_a_bar_stands_on_the_bottom_with_its_height_in_device_independent_pixels()
    {
        // 600 pixels wide at 200 %: a value of 0.5 is 60 of the strip's 120 device pixels, 30 device-independent ones.
        var scale = new TimeLaneScale(Day, Day.AddDays(1), 600, 2);
        TimeColumn[]? buffer = null;

        var (bars, _) = TimeLaneShapes.Values(new SortedTimeValues([Value(Day.AddHours(12), 0.5)]), scale, Settings(), 0, 60, ref buffer);

        var bar = Assert.Single(bars);
        Assert.Equal(30, bar.Top, precision: 6);
        Assert.Equal(30, bar.Height, precision: 6);
    }

    [Fact]
    public void Bar_heights_are_whole_device_pixels()
    {
        Assert.Equal(0, TimeLaneShapes.BarPixels(0, 1, ValueScale.Linear, 30));
        Assert.Equal(0, TimeLaneShapes.BarPixels(double.NaN, 1, ValueScale.Linear, 30));
        Assert.Equal(0, TimeLaneShapes.BarPixels(-1, 1, ValueScale.Linear, 30));
        Assert.Equal(1, TimeLaneShapes.BarPixels(0.001, 1, ValueScale.Linear, 30));
        Assert.Equal(20, TimeLaneShapes.BarPixels(0.66, 1, ValueScale.Linear, 30));
    }

    [Fact]
    public void The_ranges_under_a_point_include_a_narrow_range_within_its_minimum_width_and_a_long_early_range()
    {
        var narrow = new TimeRange(Day.AddHours(12), Day.AddHours(12).AddSeconds(1), "narrow");
        var long1 = new TimeRange(Day.AddDays(-30), Day.AddDays(30), "long");
        var later = Range(13, 14, "later");
        var sorted = new SortedTimeRanges([later, narrow, long1]);

        Assert.Equal([long1, narrow], sorted.At(DayScale, 301, 3));
        Assert.Equal([long1], sorted.At(DayScale, 304, 3));
        Assert.Equal([long1, later], sorted.At(DayScale, 330, 3));
    }

    [Fact]
    public void The_first_range_that_may_end_after_a_moment_counts_a_long_earlier_range()
    {
        var sorted = new SortedTimeRanges([Range(0, 20), Range(2, 3), Range(4, 5)]);

        Assert.Equal(0, sorted.FirstEndingAtOrAfter(Day.AddHours(10)));
        Assert.Equal(3, sorted.FirstEndingAtOrAfter(Day.AddHours(21)));
        Assert.Equal(1, sorted.FirstStartingAfter(Day));
        Assert.Equal(3, sorted.FirstStartingAfter(Day.AddHours(4)));
    }

    private static TimeRange Range(
        double fromHour,
        double toHour,
        string? category = null)
        => new(Day.AddHours(fromHour), Day.AddHours(toHour), category);

    private static TimeValue Value(
        DateTimeOffset start,
        double value)
        => new(start, start.AddSeconds(144), value);

    private static TimeLaneValueSettings Settings(
        double maximum = 1,
        ValueScale scale = ValueScale.Linear)
        => new(TimeValueAggregation.Maximum, maximum, scale);

    private static List<KeyValuePair<string, List<Rect>>> Ranges(
        IReadOnlyList<TimeRange> ranges,
        double minimumWidth = 3)
        => TimeLaneShapes.Ranges(new SortedTimeRanges(ranges), DayScale, minimumWidth, 0, 40);

    private static (List<Rect> Bars, List<Rect> Missing) Values(
        IReadOnlyList<TimeValue> values,
        double maximum = 1,
        ValueScale scale = ValueScale.Linear,
        double top = 0,
        double bottom = 60)
    {
        TimeColumn[]? buffer = null;
        return TimeLaneShapes.Values(new SortedTimeValues(values), DayScale, Settings(maximum, scale), top, bottom, ref buffer);
    }
}