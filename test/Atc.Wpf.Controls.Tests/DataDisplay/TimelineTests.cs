namespace Atc.Wpf.Controls.Tests.DataDisplay;

[Collection(nameof(PackResourceTestGroup))]
public sealed class TimelineTests : IDisposable
{
    private const string Dictionary = "DataDisplay/Timeline.xaml";

    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void TimelineDotSize_SizesTheDotsOfItemsWithoutTheirOwn(AtcLook look)
    {
        var sut = new Timeline { DotSize = 16 };
        sut.Items.Add(new TimelineItem { Content = "Kickoff" });

        var window = Show(sut, look);

        try
        {
            Assert.Equal(16d, Dot(sut, 0).Width);
            Assert.Equal(16d, Dot(sut, 0).Height);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void ItemDotSize_WinsOverTheTimelines(AtcLook look)
    {
        var sut = new Timeline { DotSize = 16 };
        sut.Items.Add(new TimelineItem { Content = "Kickoff", DotSize = 8 });
        sut.Items.Add(new TimelineItem { Content = "Release" });

        var window = Show(sut, look);

        try
        {
            Assert.Equal(8d, Dot(sut, 0).Width);
            Assert.Equal(16d, Dot(sut, 1).Width);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void ItemChanges_AreShown(AtcLook look)
    {
        var item = new TimelineItem { Content = "Kickoff" };
        var sut = new Timeline();
        sut.Items.Add(item);

        var window = Show(sut, look);

        try
        {
            item.DotBrush = Brushes.Orange;
            item.DotSize = 20;
            item.Content = "Started";
            ThemedHost.Pump();

            Assert.Same(Brushes.Orange, Dot(sut, 0).Background);
            Assert.Equal(20d, Dot(sut, 0).Width);
            Assert.Equal("Started", Content(sut, 0).Content);
        }
        finally
        {
            window.Close();
        }
    }

    private static Border Dot(
        Timeline timeline,
        int index)
        => Row(timeline, index).Children.OfType<Border>().First();

    private static ContentPresenter Content(
        Timeline timeline,
        int index)
        => Row(timeline, index).Children.OfType<ContentPresenter>().First();

    private static Grid Row(
        Timeline timeline,
        int index)
    {
        var host = ThemedHost.Part<StackPanel>(timeline, "PART_ItemsHost");
        return (Grid)host.Children[index];
    }

    private static Window Show(
        FrameworkElement content,
        AtcLook look)
        => ThemedHost.Show(
            content,
            ThemedHost.InLook(Dictionary, look),
            (typeof(Timeline), "AtcApps.Styles.Timeline"),
            (typeof(TimelineItem), "AtcApps.Styles.TimelineItem"));
}