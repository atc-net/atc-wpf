namespace Atc.Wpf.Controls.Tests.DataDisplay;

[Collection(nameof(PackResourceTestGroup))]
public sealed class TimelineItemsSourceTests : IDisposable
{
    private const string Dictionary = "DataDisplay/Timeline.xaml";

    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void ItemsSource_MakesOneTimelineItemPerObject()
    {
        var kickoff = new TimelineTestEvent("Kickoff", Brushes.Orange);
        var release = new TimelineTestEvent("Release", Brushes.Green);
        var template = new DataTemplate();
        var sut = new Timeline
        {
            ItemTemplate = template,
            ItemContainerStyle = EventStyle(),
            ItemsSource = new ObservableCollection<TimelineTestEvent> { kickoff, release },
        };

        Assert.Equal(2, sut.Items.Count);
        Assert.Same(kickoff, sut.Items[0].DataContext);
        Assert.Same(kickoff, sut.Items[0].Content);
        Assert.Same(template, sut.Items[0].ContentTemplate);
        Assert.Same(sut.ItemContainerStyle, sut.Items[0].Style);
        Assert.Same(Brushes.Orange, sut.Items[0].DotBrush);
        Assert.Same(Brushes.Green, sut.Items[1].DotBrush);
        Assert.True(sut.Items[1].IsLast);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void ItemsSource_IsShownWithTheDotsFromTheStyle(AtcLook look)
    {
        var sut = new Timeline
        {
            ItemContainerStyle = EventStyle(),
            ItemsSource = new ObservableCollection<TimelineTestEvent> { new("Kickoff", Brushes.Orange), new("Release") },
        };

        var window = Show(sut, look);

        try
        {
            Assert.Equal(2, Host(sut).Children.Count);
            Assert.Same(Brushes.Orange, Dot(sut, 0).Background);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Add_IsFollowed()
    {
        var source = new ObservableCollection<TimelineTestEvent> { new("a"), new("c") };
        var sut = new Timeline { ItemsSource = source };

        source.Insert(1, new TimelineTestEvent("b"));

        Assert.Equal(["a", "b", "c"], Titles(sut));
        Assert.Same(sut, sut.Items[1].Parent);
    }

    [StaFact]
    public void Remove_IsFollowed()
    {
        var source = new ObservableCollection<TimelineTestEvent> { new("a"), new("b"), new("c") };
        var sut = new Timeline { ItemsSource = source };
        var removed = sut.Items[2];

        source.RemoveAt(2);

        Assert.Equal(["a", "b"], Titles(sut));
        Assert.Null(removed.Parent);
        Assert.True(sut.Items[1].IsLast);
    }

    [StaFact]
    public void Replace_IsFollowed()
    {
        var source = new ObservableCollection<TimelineTestEvent> { new("a"), new("b") };
        var sut = new Timeline { ItemsSource = source };

        source[0] = new TimelineTestEvent("x");

        Assert.Equal(["x", "b"], Titles(sut));
    }

    [StaFact]
    public void Move_IsFollowed_WithTheSameItem()
    {
        var source = new ObservableCollection<TimelineTestEvent> { new("a"), new("b"), new("c") };
        var sut = new Timeline { ItemsSource = source };
        var moved = sut.Items[0];

        source.Move(0, 2);

        Assert.Equal(["b", "c", "a"], Titles(sut));
        Assert.Same(moved, sut.Items[2]);
        Assert.True(moved.IsLast);
    }

    [StaFact]
    public void Reset_IsFollowed()
    {
        var source = new ObservableCollection<TimelineTestEvent> { new("a"), new("b") };
        var sut = new Timeline { ItemsSource = source };
        var first = sut.Items[0];

        source.Clear();

        Assert.Empty(sut.Items);
        Assert.Null(first.Parent);
    }

    [StaFact]
    public void NewItemsSource_MakesTheItemsAgain()
    {
        var sut = new Timeline { ItemsSource = new ObservableCollection<TimelineTestEvent> { new("a") } };

        sut.ItemsSource = new List<TimelineTestEvent> { new("x"), new("y") };

        Assert.Equal(["x", "y"], Titles(sut));

        sut.ItemsSource = null;

        Assert.Empty(sut.Items);

        // The items are the owner's again.
        sut.Items.Add(new TimelineItem { Content = "own" });
        Assert.Single(sut.Items);
    }

    [StaFact]
    public void TemplateAndStyle_ChangedLater_AreGivenToTheMadeItems()
    {
        var sut = new Timeline
        {
            ItemsSource = new ObservableCollection<TimelineTestEvent> { new("a", Brushes.Orange) },
        };
        var item = Assert.Single(sut.Items);
        Assert.Null(item.DotBrush);

        var template = new DataTemplate();
        sut.ItemTemplate = template;
        sut.ItemContainerStyle = EventStyle();

        Assert.Same(item, Assert.Single(sut.Items));
        Assert.Same(template, item.ContentTemplate);
        Assert.Same(Brushes.Orange, item.DotBrush);
    }

    [StaFact]
    public void SameObjectTwice_GetsTwoItems()
    {
        var a = new TimelineTestEvent("a");
        var source = new ObservableCollection<TimelineTestEvent> { a, a };
        var sut = new Timeline { ItemsSource = source };

        Assert.Equal(2, sut.Items.Count);
        Assert.NotSame(sut.Items[0], sut.Items[1]);

        var second = sut.Items[1];
        source.RemoveAt(0);

        Assert.Same(second, Assert.Single(sut.Items));
    }

    [StaFact]
    public void ATimelineItemInTheSource_IsUsedAsItIs()
    {
        var own = new TimelineItem { Content = "own" };
        var sut = new Timeline
        {
            ItemContainerStyle = EventStyle(),
            ItemsSource = new ObservableCollection<object> { own, new TimelineTestEvent("a") },
        };

        Assert.Same(own, sut.Items[0]);
        Assert.Null(own.Style);
        Assert.Equal("own", own.Content);
    }

    [StaFact]
    public void Items_ChangedWhileItemsSourceIsSet_Throws()
    {
        var sut = new Timeline { ItemsSource = new ObservableCollection<TimelineTestEvent> { new("a") } };

        Assert.Throws<InvalidOperationException>(() => sut.Items.Add(new TimelineItem()));
    }

    [StaFact]
    public void ItemsSource_WhileItemsHasItems_Throws()
    {
        var sut = new Timeline();
        sut.Items.Add(new TimelineItem());

        Assert.Throws<InvalidOperationException>(() => sut.ItemsSource = new ObservableCollection<TimelineTestEvent>());
    }

    [StaFact]
    public void MadeItems_AreLogicalChildren_SoTheirContentInheritsTheForeground()
    {
        var text = new TextBlock { Text = "Kickoff" };
        var sut = new Timeline
        {
            Foreground = Brushes.White,
            ItemsSource = new ObservableCollection<object> { text },
        };

        Assert.Same(sut, sut.Items[0].Parent);
        Assert.Same(Brushes.White, text.Foreground);

        sut.Foreground = Brushes.Orange;

        Assert.Same(Brushes.Orange, text.Foreground);
    }

    [StaFact]
    public void ChangeOnAnotherThread_IsAppliedOnTheTimelineThread()
    {
        var source = new ObservableCollection<TimelineTestEvent> { new("a") };
        var sut = new Timeline { ItemsSource = source };

        Task.Run(() => source.Add(new TimelineTestEvent("b"))).GetAwaiter().GetResult();

        DispatcherPump.Idle();

        Assert.Equal(["a", "b"], Titles(sut));
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void ABurstOfAdds_IsLaidOutOnce(AtcLook look)
    {
        var source = new ObservableCollection<TimelineTestEvent> { new("a") };
        var sut = new Timeline { ItemsSource = source };
        var window = Show(sut, look);

        try
        {
            ThemedHost.Pump();
            var before = sut.LayoutCount;

            for (var i = 0; i < 10; i++)
            {
                source.Add(new TimelineTestEvent($"e{i}"));
            }

            ThemedHost.Pump();

            Assert.Equal(before + 1, sut.LayoutCount);
            Assert.Equal(11, Host(sut).Children.Count);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void AChangeFollowedByASynchronousLayout_IsDrawnByThatLayout(
        AtcLook look)
    {
        // An app that prints or renders to a bitmap right after a change lays out synchronously, without the dispatcher.
        var sut = new Timeline();
        sut.Items.Add(new TimelineItem { Content = "a" });
        var window = Show(sut, look);

        try
        {
            ThemedHost.Pump();

            sut.Items.Add(new TimelineItem { Content = "b" });
            sut.DotSize = 20;
            sut.UpdateLayout();

            Assert.Equal(2, Host(sut).Children.Count);
            Assert.Equal(20d, Dot(sut, 1).Width);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void ABurstOfItemsChanges_IsLaidOutOnce(AtcLook look)
    {
        var sut = new Timeline();
        sut.Items.Add(new TimelineItem { Content = "a" });
        var window = Show(sut, look);

        try
        {
            ThemedHost.Pump();
            var before = sut.LayoutCount;

            for (var i = 0; i < 10; i++)
            {
                sut.Items.Add(new TimelineItem { Content = i });
            }

            sut.DotSize = 20;
            ThemedHost.Pump();

            Assert.Equal(before + 1, sut.LayoutCount);
            Assert.Equal(11, Host(sut).Children.Count);
            Assert.Equal(20d, Dot(sut, 10).Width);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void NoLeak_WithALongLivedSource()
    {
        var source = new ObservableCollection<TimelineTestEvent> { new("a") };

        var reference = ControlLeakProbe.Create(() => new Timeline { ItemsSource = source });

        Assert.True(ControlLeakProbe.IsCollected(reference));
        GC.KeepAlive(source);
    }

    private static Style EventStyle()
    {
        var style = new Style(typeof(TimelineItem));
        style.Setters.Add(new Setter(TimelineItem.DotBrushProperty, new Binding(nameof(TimelineTestEvent.Color))));
        return style;
    }

    private static List<string> Titles(Timeline timeline)
        => timeline.Items.Select(x => ((TimelineTestEvent)x.Content).Title).ToList();

    private static StackPanel Host(Timeline timeline)
        => ThemedHost.Part<StackPanel>(timeline, "PART_ItemsHost");

    private static Border Dot(
        Timeline timeline,
        int index)
        => ((Grid)Host(timeline).Children[index]).Children.OfType<Border>().First();

    private static Window Show(
        FrameworkElement content,
        AtcLook look)
        => ThemedHost.Show(
            content,
            ThemedHost.InLook(Dictionary, look),
            (typeof(Timeline), "AtcApps.Styles.Timeline"),
            (typeof(TimelineItem), "AtcApps.Styles.TimelineItem"));
}