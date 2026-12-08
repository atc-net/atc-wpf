namespace Atc.Wpf.Controls.Tests.DataDisplay.TimeLanes;

/// <summary>
/// <see cref="TimeRangeNavigator"/> finds the next and previous range over several lanes with a lead-in, skips the
/// range just jumped to, and tells a ranges-only player where to be. <see cref="TimeSorted"/> sorts once.
/// </summary>
public sealed class TimeRangeNavigatorTests
{
    private static readonly DateTimeOffset Day = new(2026, 6, 1, 0, 0, 0, TimeSpan.Zero);
    private static readonly TimeSpan LeadIn = TimeSpan.FromSeconds(2);

    private static readonly IReadOnlyList<TimeRange> Garden =
    [
        new(Day.AddMinutes(30), Day.AddMinutes(31)),
        new(Day.AddMinutes(10), Day.AddMinutes(12)),
    ];

    private static readonly IReadOnlyList<TimeRange> Porch =
    [
        new(Day.AddMinutes(20), Day.AddMinutes(25)),
    ];

    [Fact]
    public void Next_goes_to_the_first_start_after_the_position_over_every_lane()
    {
        Assert.Equal(Day.AddMinutes(10) - LeadIn, TimeRangeNavigator.NextStart([Garden, Porch], Day, LeadIn));
        Assert.Equal(Day.AddMinutes(20) - LeadIn, TimeRangeNavigator.NextStart([Garden, Porch], Day.AddMinutes(10) - LeadIn, LeadIn));
        Assert.Equal(Day.AddMinutes(30) - LeadIn, TimeRangeNavigator.NextStart([Garden, Porch], Day.AddMinutes(21), LeadIn));
        Assert.Null(TimeRangeNavigator.NextStart([Garden, Porch], Day.AddMinutes(30), LeadIn));
        Assert.Null(TimeRangeNavigator.NextStart([], Day, LeadIn));
    }

    [Fact]
    public void Previous_skips_the_range_it_is_at_within_the_slack()
    {
        var slack = TimeSpan.FromSeconds(3);

        // Just after jumping to the porch range: previous is the garden one before it.
        Assert.Equal(Day.AddMinutes(10) - LeadIn, TimeRangeNavigator.PreviousStart([Garden, Porch], Day.AddMinutes(20) - LeadIn + TimeSpan.FromSeconds(1), LeadIn, slack));

        // Well inside the porch range: previous is its own start.
        Assert.Equal(Day.AddMinutes(20) - LeadIn, TimeRangeNavigator.PreviousStart([Garden, Porch], Day.AddMinutes(22), LeadIn, slack));

        Assert.Null(TimeRangeNavigator.PreviousStart([Garden, Porch], Day.AddMinutes(10), LeadIn, slack));
    }

    [Fact]
    public void A_ranges_only_player_plays_on_inside_jumps_between_and_ends_after_the_last()
    {
        var leadOut = TimeSpan.FromSeconds(5);
        var ranges = Garden;

        Assert.Equal(Day.AddMinutes(10) - LeadIn, TimeRangeNavigator.RangesOnlyTarget(ranges, Day, LeadIn, leadOut));
        Assert.Null(TimeRangeNavigator.RangesOnlyTarget(ranges, Day.AddMinutes(10) - LeadIn, LeadIn, leadOut));
        Assert.Null(TimeRangeNavigator.RangesOnlyTarget(ranges, Day.AddMinutes(11), LeadIn, leadOut));
        Assert.Null(TimeRangeNavigator.RangesOnlyTarget(ranges, Day.AddMinutes(12) + leadOut, LeadIn, leadOut));
        Assert.Equal(Day.AddMinutes(30) - LeadIn, TimeRangeNavigator.RangesOnlyTarget(ranges, Day.AddMinutes(13), LeadIn, leadOut));
        Assert.Equal(DateTimeOffset.MaxValue, TimeRangeNavigator.RangesOnlyTarget(ranges, Day.AddMinutes(40), LeadIn, leadOut));
        Assert.Null(TimeRangeNavigator.RangesOnlyTarget([], Day, LeadIn, leadOut));
    }

    [Fact]
    public void A_sorted_list_is_kept_and_an_unsorted_one_is_copied_in_order()
    {
        IReadOnlyList<TimeRange> sorted = [Garden[1], Garden[0]];

        Assert.Same(sorted, TimeSorted.EnsureSorted(sorted, r => r.Start));

        var copy = TimeSorted.EnsureSorted(Garden, r => r.Start);
        Assert.NotSame(Garden, copy);
        Assert.Equal([Day.AddMinutes(10), Day.AddMinutes(30)], copy.Select(r => r.Start));
    }
}