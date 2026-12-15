namespace Atc.Wpf.Controls.Tests.DataDisplay.TimeLanes;

/// <summary>
/// <see cref="TimeValueColumns"/> spreads values over pixel columns: the largest keeps a short peak, the average
/// averages, unmeasured stretches are missing, values outside the window are left out, and a million values are fast.
/// </summary>
public sealed class TimeValueColumnsTests
{
    private static readonly DateTimeOffset Day = new(2026, 6, 1, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public void A_one_second_peak_in_a_day_survives_as_the_largest_value_of_its_column()
    {
        var values = Enumerable.Range(0, 8640)
            .Select(i => new TimeValue(Day.AddSeconds(i * 10), Day.AddSeconds((i * 10) + 10), 1))
            .ToList();
        values[4320] = new TimeValue(Day.AddHours(12), Day.AddHours(12).AddSeconds(1), 100);

        var columns = Fill(values, Day, Day.AddDays(1), 1600, TimeValueAggregation.Maximum);

        Assert.Equal(100, columns[800].Value);
        Assert.Equal(1, columns[799].Value);
        Assert.Equal(1599, columns.Count(c => System.Math.Abs(c.Value - 1) < 1e-9));
        Assert.All(columns, c => Assert.True(c.HasValue));
    }

    [Fact]
    public void The_average_averages_the_measured_values_of_a_column()
    {
        var values = new List<TimeValue>
        {
            new(Day, Day.AddMinutes(1), 10),
            new(Day.AddMinutes(1), Day.AddMinutes(2), 30),
            new(Day.AddMinutes(2), Day.AddMinutes(3), 0, HasValue: false),
            new(Day.AddMinutes(3), Day.AddMinutes(4), 50),
        };

        var average = Fill(values, Day, Day.AddMinutes(4), 2, TimeValueAggregation.Average);
        var maximum = Fill(values, Day, Day.AddMinutes(4), 2, TimeValueAggregation.Maximum);

        Assert.Equal(20, average[0].Value);
        Assert.Equal(50, average[1].Value);
        Assert.True(average[1].HasMissing);
        Assert.Equal(30, maximum[0].Value);
        Assert.False(maximum[0].HasMissing);
    }

    [Fact]
    public void A_column_with_only_unmeasured_values_is_missing_and_an_empty_one_is_neither()
    {
        var values = new List<TimeValue>
        {
            new(Day, Day.AddMinutes(1), 0, HasValue: false),
            new(Day.AddMinutes(2), Day.AddMinutes(3), 5),
            new(Day.AddMinutes(3), Day.AddMinutes(4), double.NaN),
        };

        var columns = Fill(values, Day, Day.AddMinutes(4), 4, TimeValueAggregation.Maximum);

        Assert.True(columns[0].HasMissing);
        Assert.False(columns[0].HasValue);
        Assert.False(columns[1].HasMissing);
        Assert.False(columns[1].HasValue);
        Assert.True(columns[2].HasValue);
        Assert.True(columns[3].HasMissing);
    }

    [Fact]
    public void Values_outside_the_window_are_left_out_and_a_long_one_fills_every_column_it_covers()
    {
        var values = new List<TimeValue>
        {
            new(Day.AddHours(-2), Day.AddHours(-1), 99),
            new(Day.AddHours(-1), Day.AddHours(1).AddMinutes(30), 7),
            new(Day.AddHours(2), Day.AddHours(3), 8),
            new(Day.AddHours(5), Day.AddHours(6), 99),
        };

        var columns = Fill(values, Day, Day.AddHours(4), 4, TimeValueAggregation.Maximum);

        Assert.Equal([7d, 7, 8, 0], columns.Select(c => c.Value));
        Assert.Equal([true, true, true, false], columns.Select(c => c.HasValue));
    }

    [Fact]
    public void A_value_at_one_moment_falls_in_one_column()
    {
        var values = new List<TimeValue> { new(Day.AddMinutes(30), Day.AddMinutes(30), 3) };

        var columns = Fill(values, Day, Day.AddHours(1), 4, TimeValueAggregation.Maximum);

        Assert.Equal([false, false, true, false], columns.Select(c => c.HasValue));
    }

    [Fact]
    public void A_million_values_fill_1600_columns_quickly()
    {
        var values = new TimeValue[1_000_000];

        for (var i = 0; i < values.Length; i++)
        {
            values[i] = new TimeValue(Day.AddMilliseconds(i * 86.4), Day.AddMilliseconds((i + 1) * 86.4), i % 100);
        }

        var sorted = new SortedTimeValues(values);
        var result = new TimeColumn[1600];
        var watch = Stopwatch.StartNew();
        TimeValueColumns.Fill(sorted, Day.AddHours(1), Day.AddHours(23), 1600, TimeValueAggregation.Maximum, result);
        watch.Stop();

        Assert.All(result, c => Assert.Equal(99, c.Value));
        Assert.True(watch.ElapsedMilliseconds < 3000, $"{watch.ElapsedMilliseconds} ms");
    }

    /// <summary>
    /// Values sorted by start don't end in that order: a long value that began earlier still fills the window, also
    /// when a shorter value between them ended before it.
    /// </summary>
    [Fact]
    public void A_long_value_that_began_before_the_window_fills_it_past_a_shorter_one_that_ended()
    {
        var values = new List<TimeValue>
        {
            new(Day, Day.AddMinutes(100), 5),
            new(Day.AddMinutes(10), Day.AddMinutes(20), 3),
        };

        var columns = Fill(values, Day.AddMinutes(50), Day.AddMinutes(60), 2, TimeValueAggregation.Maximum);

        Assert.All(columns, c => Assert.Equal(5, c.Value));
        Assert.All(columns, c => Assert.True(c.HasValue));
    }

    [Fact]
    public void No_values_clear_the_columns_and_an_empty_window_fills_none()
    {
        var result = new TimeColumn[4];
        result[2].HasValue = true;

        Assert.Equal(4, TimeValueColumns.Fill(SortedTimeValues.Empty, Day, Day.AddHours(1), 4, TimeValueAggregation.Maximum, result));
        Assert.All(result, c => Assert.False(c.HasValue));
        Assert.Equal(0, TimeValueColumns.Fill(new SortedTimeValues([new TimeValue(Day, Day.AddHours(1), 1)]), Day, Day, 4, TimeValueAggregation.Maximum, result));
        Assert.Equal(0, TimeValueColumns.Fill(new SortedTimeValues([new TimeValue(Day, Day.AddHours(1), 1)]), Day, Day.AddHours(1), 0, TimeValueAggregation.Maximum, result));
    }

    private static TimeColumn[] Fill(
        IReadOnlyList<TimeValue> values,
        DateTimeOffset start,
        DateTimeOffset end,
        int columns,
        TimeValueAggregation aggregation)
    {
        var result = new TimeColumn[columns];
        Assert.Equal(columns, TimeValueColumns.Fill(new SortedTimeValues(values), start, end, columns, aggregation, result));
        return result;
    }
}