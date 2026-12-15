namespace Atc.Wpf.Controls.Tests.Inputs;

/// <summary>
/// The minimum distance between the two ends, dragging the whole range, PageUp/PageDown and a vertical slider.
/// </summary>
public sealed partial class RangeSliderTests
{
    private const string VerticalPartsTemplate = """
        <ControlTemplate xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                         xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                         TargetType="Control">
            <Canvas x:Name="PART_Track" Width="20">
                <Border x:Name="PART_RangeHighlight" Width="4" />
                <Thumb x:Name="PART_RangeThumb" Width="20" />
                <Thumb x:Name="PART_LowerThumb" Width="20" Height="20" Focusable="True" />
                <Thumb x:Name="PART_UpperThumb" Width="20" Height="20" Focusable="True" />
            </Canvas>
        </ControlTemplate>
        """;

    [StaFact]
    public void MinimumRange_KeepsRangeEndThatFarAboveRangeStart()
    {
        var sut = new RangeSlider { MinimumRange = 10, RangeStart = 40 };

        sut.RangeEnd = 45;

        Assert.Equal(50, sut.RangeEnd);
    }

    [StaFact]
    public void MinimumRange_KeepsRangeStartThatFarBelowTheMaximum()
    {
        var sut = new RangeSlider { MinimumRange = 10 };

        sut.RangeStart = 95;

        Assert.Equal(90, sut.RangeStart);
        Assert.Equal(100, sut.RangeEnd);
    }

    /// <summary>
    /// Like the bounds, the minimum range is value coercion: the end keeps the value it was given and shows it
    /// widened, so the range comes back when the minimum range is lowered again.
    /// </summary>
    [StaFact]
    public void MinimumRange_SetAfterTheRange_WidensItAndGivesItBackWhenLowered()
    {
        var sut = new RangeSlider { RangeStart = 40, RangeEnd = 42 };

        sut.MinimumRange = 10;

        Assert.Equal(40, sut.RangeStart);
        Assert.Equal(50, sut.RangeEnd);

        sut.MinimumRange = 0;

        Assert.Equal(42, sut.RangeEnd);
    }

    [StaFact]
    public void MinimumRange_LargerThanTheBounds_SelectsEverything()
    {
        var sut = new RangeSlider { Maximum = 20, MinimumRange = 50, RangeStart = 5, RangeEnd = 10 };

        Assert.Equal(0, sut.RangeStart);
        Assert.Equal(20, sut.RangeEnd);
    }

    [StaTheory]
    [InlineData(-5)]
    [InlineData(double.NaN)]
    public void MinimumRange_NegativeOrNotANumber_IsZero(double value)
    {
        var sut = new RangeSlider { MinimumRange = value, RangeStart = 30, RangeEnd = 30 };

        Assert.Equal(0, sut.MinimumRange);
        Assert.Equal(30, sut.RangeEnd);
    }

    [StaFact]
    public void TwoWayBinding_RangeEndWidenedByTheMinimumRange_IsWrittenBack()
    {
        var source = new RangeSource { Start = 40, End = 42 };
        var sut = new RangeSlider { MinimumRange = 10 };
        sut.SetBinding(RangeSlider.RangeStartProperty, new Binding(nameof(RangeSource.Start)) { Source = source });
        sut.SetBinding(RangeSlider.RangeEndProperty, new Binding(nameof(RangeSource.End)) { Source = source });
        Flush();

        Assert.Equal(50, sut.RangeEnd);
        Assert.Equal(50, source.End);
    }

    [StaTheory]
    [InlineData("PART_LowerThumb", Key.Right, 35, 40)]
    [InlineData("PART_LowerThumb", Key.End, 35, 40)]
    [InlineData("PART_LowerThumb", Key.PageUp, 35, 40)]
    [InlineData("PART_UpperThumb", Key.Left, 35, 40)]
    [InlineData("PART_UpperThumb", Key.Home, 35, 40)]
    [InlineData("PART_UpperThumb", Key.PageDown, 35, 40)]
    public void Keyboard_StopsAThumbTheMinimumRangeFromTheOther(
        string thumb,
        Key key,
        double expectedStart,
        double expectedEnd)
    {
        var sut = new RangeSlider { MinimumRange = 5, RangeStart = 35, RangeEnd = 40 };

        var window = Show(sut);

        try
        {
            Assert.True(Part<Thumb>(sut, thumb).Focus());

            KeyPress.Send(sut, key);

            Assert.Equal(expectedStart, sut.RangeStart);
            Assert.Equal(expectedEnd, sut.RangeEnd);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void DraggingTheLowerThumbPastTheUpperThumb_StopsTheMinimumRangeBelowIt()
    {
        var sut = new RangeSlider { MinimumRange = 10, RangeStart = 20, RangeEnd = 60 };

        var window = Show(sut);

        try
        {
            Drag(Part<Thumb>(sut, "PART_LowerThumb"), TrackWidth);

            Assert.Equal(50, sut.RangeStart);
            Assert.Equal(60, sut.RangeEnd);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void DraggingTheUpperThumbPastTheLowerThumb_StopsTheMinimumRangeAboveIt()
    {
        var sut = new RangeSlider { MinimumRange = 10, RangeStart = 20, RangeEnd = 60 };

        var window = Show(sut);

        try
        {
            Drag(Part<Thumb>(sut, "PART_UpperThumb"), -TrackWidth);

            Assert.Equal(20, sut.RangeStart);
            Assert.Equal(30, sut.RangeEnd);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void DraggingTheRange_MovesBothEndsByTheSnappedAmountOfTheStart()
    {
        var sut = new RangeSlider { RangeStart = 23, RangeEnd = 48, Step = 5 };

        var window = Show(sut);

        try
        {
            var travel = Part<FrameworkElement>(sut, "PART_Track").ActualWidth - sut.ThumbSize;

            // 11 % of the travel is 11 units: the start goes to 34, snapped to 35, and the end moves as far.
            Drag(Part<Thumb>(sut, "PART_RangeThumb"), 0.11 * travel);

            Assert.Equal(35, sut.RangeStart, 9);
            Assert.Equal(60, sut.RangeEnd, 9);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(1, 80, 100)]
    [InlineData(-1, 0, 20)]
    public void DraggingTheRangePastABound_StopsAtItWithTheRangeKept(
        double direction,
        double expectedStart,
        double expectedEnd)
    {
        var sut = new RangeSlider { RangeStart = 30, RangeEnd = 50 };

        var window = Show(sut);

        try
        {
            Drag(Part<Thumb>(sut, "PART_RangeThumb"), direction * TrackWidth);

            Assert.Equal(expectedStart, sut.RangeStart);
            Assert.Equal(expectedEnd, sut.RangeEnd);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void DraggingTheRange_RaisesRangeChangedOnce()
    {
        var sut = new RangeSlider { RangeStart = 30, RangeEnd = 50 };
        var window = Show(sut);
        var raised = 0;
        sut.RangeChanged += (_, _) => raised++;

        try
        {
            Drag(Part<Thumb>(sut, "PART_RangeThumb"), 0.1 * TrackWidth);

            Assert.Equal(1, raised);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void DraggingTheRange_IsRangeDragEnabledOff_LeavesTheRange()
    {
        var sut = new RangeSlider { RangeStart = 30, RangeEnd = 50, IsRangeDragEnabled = false };

        var window = Show(sut);

        try
        {
            Drag(Part<Thumb>(sut, "PART_RangeThumb"), 0.1 * TrackWidth);

            Assert.Equal(30, sut.RangeStart);
            Assert.Equal(50, sut.RangeEnd);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Rendered_TheRangeThumbCoversTheRangeBetweenTheThumbCentres()
    {
        var sut = new RangeSlider { RangeStart = 25, RangeEnd = 75, ThumbSize = 20 };

        var window = Show(sut);

        try
        {
            var travel = Part<FrameworkElement>(sut, "PART_Track").ActualWidth - sut.ThumbSize;
            var rangeThumb = Part<Thumb>(sut, "PART_RangeThumb");

            Assert.Equal((0.25 * travel) + 10, Canvas.GetLeft(rangeThumb), 3);
            Assert.Equal(0.5 * travel, rangeThumb.Width, 3);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Vertical_PlacesTheMinimumAtTheBottom()
    {
        var sut = new RangeSlider { Orientation = Orientation.Vertical, RangeStart = 25, RangeEnd = 75, ThumbSize = 20 };

        var window = Show(sut);

        try
        {
            var travel = Part<FrameworkElement>(sut, "PART_Track").ActualHeight - sut.ThumbSize;
            var highlight = Part<FrameworkElement>(sut, "PART_RangeHighlight");
            var rangeThumb = Part<Thumb>(sut, "PART_RangeThumb");

            Assert.Equal(0.75 * travel, Canvas.GetTop(Part<Thumb>(sut, "PART_LowerThumb")), 3);
            Assert.Equal(0.25 * travel, Canvas.GetTop(Part<Thumb>(sut, "PART_UpperThumb")), 3);
            Assert.Equal((0.25 * travel) + 10, Canvas.GetTop(highlight), 3);
            Assert.Equal(0.5 * travel, highlight.Height, 3);
            Assert.Equal((0.25 * travel) + 10, Canvas.GetTop(rangeThumb), 3);
            Assert.Equal(0.5 * travel, rangeThumb.Height, 3);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData("PART_LowerThumb", 37, 75)]
    [InlineData("PART_UpperThumb", 25, 87)]
    [InlineData("PART_RangeThumb", 37, 87)]
    public void Vertical_DraggingUp_RaisesTheValues(
        string thumb,
        double expectedStart,
        double expectedEnd)
    {
        var sut = new RangeSlider { Orientation = Orientation.Vertical, RangeStart = 25, RangeEnd = 75 };

        var window = Show(sut);

        try
        {
            var travel = Part<FrameworkElement>(sut, "PART_Track").ActualHeight - sut.ThumbSize;

            DragVertically(Part<Thumb>(sut, thumb), -0.12 * travel);

            Assert.Equal(expectedStart, sut.RangeStart, 9);
            Assert.Equal(expectedEnd, sut.RangeEnd, 9);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(Orientation.Horizontal, AutomationOrientation.Horizontal)]
    [InlineData(Orientation.Vertical, AutomationOrientation.Vertical)]
    public void AutomationPeer_ReportsTheOrientation(
        Orientation orientation,
        AutomationOrientation expected)
    {
        var sut = new RangeSlider { Orientation = orientation };

        var peer = UIElementAutomationPeer.CreatePeerForElement(sut);

        Assert.Equal(expected, peer.GetOrientation());
    }

    private static void DragVertically(
        Thumb thumb,
        double verticalChange)
        => thumb.RaiseEvent(new DragDeltaEventArgs(0, verticalChange) { RoutedEvent = Thumb.DragDeltaEvent });
}