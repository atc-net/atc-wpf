namespace Atc.Wpf.Controls.Tests.Inputs;

/// <summary>
/// The shipped template in a themed window: the vertical template, ticks, the part to drag the range by and the
/// value tool tips.
/// </summary>
public sealed class RangeSliderTemplateTests
{
    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Horizontal_IsShownWithoutBindingErrors(AtcLook look)
    {
        using var trace = BindingTraceCapture.Start();
        var sut = new RangeSlider { Width = 300, RangeStart = 25, RangeEnd = 75 };

        using var host = OffScreenHost.Show(sut, new OffScreenHostOptions { Look = look });

        trace.ThrowIfAny();
        Assert.Equal(32, sut.ActualHeight);
        Assert.True(Center(host, sut, "PART_LowerThumb").X < Center(host, sut, "PART_UpperThumb").X);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Vertical_IsTallAndHasTheMinimumAtTheBottom(AtcLook look)
    {
        using var trace = BindingTraceCapture.Start();
        var sut = new RangeSlider { Orientation = Orientation.Vertical, RangeStart = 25, RangeEnd = 75 };

        using var host = OffScreenHost.Show(new Grid { Height = 300, Children = { sut } }, new OffScreenHostOptions { Look = look });

        trace.ThrowIfAny();
        Assert.Equal(300, sut.ActualHeight);
        Assert.Equal(32, sut.ActualWidth);

        var lower = Center(host, sut, "PART_LowerThumb");
        var upper = Center(host, sut, "PART_UpperThumb");
        Assert.True(lower.Y > upper.Y, $"The lower thumb ({lower}) should be below the upper thumb ({upper}).");
        Assert.Equal(lower.X, upper.X, 3);
        Assert.Equal(sut.ActualWidth / 2, lower.X, 3);
    }

    [StaTheory]
    [InlineData(Orientation.Horizontal, TickPlacement.None, false, false, AtcLook.Classic)]
    [InlineData(Orientation.Horizontal, TickPlacement.None, false, false, AtcLook.Fluent)]
    [InlineData(Orientation.Horizontal, TickPlacement.TopLeft, true, false, AtcLook.Classic)]
    [InlineData(Orientation.Horizontal, TickPlacement.TopLeft, true, false, AtcLook.Fluent)]
    [InlineData(Orientation.Horizontal, TickPlacement.BottomRight, false, true, AtcLook.Classic)]
    [InlineData(Orientation.Horizontal, TickPlacement.BottomRight, false, true, AtcLook.Fluent)]
    [InlineData(Orientation.Horizontal, TickPlacement.Both, true, true, AtcLook.Classic)]
    [InlineData(Orientation.Horizontal, TickPlacement.Both, true, true, AtcLook.Fluent)]
    [InlineData(Orientation.Vertical, TickPlacement.None, false, false, AtcLook.Classic)]
    [InlineData(Orientation.Vertical, TickPlacement.None, false, false, AtcLook.Fluent)]
    [InlineData(Orientation.Vertical, TickPlacement.TopLeft, true, false, AtcLook.Classic)]
    [InlineData(Orientation.Vertical, TickPlacement.TopLeft, true, false, AtcLook.Fluent)]
    [InlineData(Orientation.Vertical, TickPlacement.BottomRight, false, true, AtcLook.Classic)]
    [InlineData(Orientation.Vertical, TickPlacement.BottomRight, false, true, AtcLook.Fluent)]
    [InlineData(Orientation.Vertical, TickPlacement.Both, true, true, AtcLook.Classic)]
    [InlineData(Orientation.Vertical, TickPlacement.Both, true, true, AtcLook.Fluent)]
    public void Ticks_AreShownWhereTickPlacementSays(
        Orientation orientation,
        TickPlacement placement,
        bool topLeft,
        bool bottomRight,
        AtcLook look)
    {
        using var trace = BindingTraceCapture.Start();
        var sut = new RangeSlider
        {
            Orientation = orientation,
            TickPlacement = placement,
            Minimum = 10,
            Maximum = 60,
            TickFrequency = 5,
            Ticks = [12, 34],
            ThumbSize = 18,
        };

        using var host = OffScreenHost.Show(new Grid { Width = 300, Height = 300, Children = { sut } }, new OffScreenHostOptions { Look = look });

        trace.ThrowIfAny();
        var top = host.Find<TickBar>("TopTick");
        var bottom = host.Find<TickBar>("BottomTick");
        Assert.Equal(topLeft, top.IsVisible);
        Assert.Equal(bottomRight, bottom.IsVisible);

        foreach (var tickBar in new[] { top, bottom })
        {
            Assert.Equal(10, tickBar.Minimum);
            Assert.Equal(60, tickBar.Maximum);
            Assert.Equal(5, tickBar.TickFrequency);
            Assert.Equal(new[] { 12.0, 34.0 }, tickBar.Ticks.ToArray());
            Assert.Equal(18, tickBar.ReservedSpace);
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void RangeThumb_IsShownBetweenTheThumbsAndHiddenWhenRangeDragIsOff(
        AtcLook look)
    {
        var sut = new RangeSlider { Width = 300, RangeStart = 25, RangeEnd = 75 };

        using var host = OffScreenHost.Show(sut, new OffScreenHostOptions { Look = look });

        var rangeThumb = host.Find<Thumb>("PART_RangeThumb");
        Assert.True(rangeThumb.IsVisible);
        Assert.Equal(Center(host, sut, "PART_LowerThumb").X, rangeThumb.TranslatePoint(default, sut).X, 3);
        Assert.Equal(Center(host, sut, "PART_UpperThumb").X, rangeThumb.TranslatePoint(new Point(rangeThumb.ActualWidth, 0), sut).X, 3);

        sut.IsRangeDragEnabled = false;
        host.Settle();

        Assert.False(rangeThumb.IsVisible);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void ValueToolTips_UseToolTipFormatInTheSlidersLanguage(AtcLook look)
    {
        var sut = new RangeSlider
        {
            Maximum = 10_000,
            RangeStart = 1234.5,
            RangeEnd = 5678.26,
            ToolTipFormat = "N1",
            Language = XmlLanguage.GetLanguage("da-DK"),
        };

        using var host = OffScreenHost.Show(sut, new OffScreenHostOptions { Look = look });

        Assert.Equal("1.234,5", ToolTipText(host, "PART_LowerThumb"));
        Assert.Equal("5.678,3", ToolTipText(host, "PART_UpperThumb"));

        sut.RangeStart = 2000;
        sut.ToolTipFormat = "N0";

        Assert.Equal("2.000", ToolTipText(host, "PART_LowerThumb"));
        Assert.Equal("5.678", ToolTipText(host, "PART_UpperThumb"));
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void ValueToolTips_ShowValueToolTipsOff_HasNone(AtcLook look)
    {
        var sut = new RangeSlider { ShowValueToolTips = false };

        using var host = OffScreenHost.Show(sut, new OffScreenHostOptions { Look = look });

        Assert.Null(host.Find<Thumb>("PART_LowerThumb").ToolTip);
        Assert.Null(host.Find<Thumb>("PART_UpperThumb").ToolTip);

        sut.ShowValueToolTips = true;

        Assert.Equal("100", ToolTipText(host, "PART_UpperThumb"));
    }

    private static Point Center(
        OffScreenHost host,
        RangeSlider sut,
        string name)
    {
        var part = host.Find<FrameworkElement>(name);
        return part.TranslatePoint(new Point(part.ActualWidth / 2, part.ActualHeight / 2), sut);
    }

    private static string? ToolTipText(
        OffScreenHost host,
        string name)
        => host.Find<Thumb>(name).ToolTip switch
        {
            ToolTip toolTip => toolTip.Content?.ToString(),
            var other => other?.ToString(),
        };
}