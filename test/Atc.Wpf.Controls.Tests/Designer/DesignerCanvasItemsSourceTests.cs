namespace Atc.Wpf.Controls.Tests.Designer;

public sealed class DesignerCanvasItemsSourceTests : WpfTestBase
{
    [StaFact]
    public void ItemsSource_MakesOneDesignerItemPerObject()
    {
        var a = new DesignerTestShape("a", 10, 20);
        var b = new DesignerTestShape("b", 100, 40);
        var template = new DataTemplate();
        var canvas = new DesignerCanvas
        {
            ItemTemplate = template,
            ItemContainerStyle = ShapeStyle(),
            ItemsSource = new ObservableCollection<DesignerTestShape> { a, b },
        };

        var items = canvas.DesignerItems.ToList();

        Assert.Equal(2, items.Count);
        Assert.Same(a, items[0].DataContext);
        Assert.Same(a, items[0].Content);
        Assert.Same(template, items[0].ContentTemplate);
        Assert.Same(canvas.ItemContainerStyle, items[0].Style);
        Assert.Equal(new Rect(10, 20, 40, 30), items[0].Bounds);
        Assert.Same(b, items[1].DataContext);
        Assert.Equal(new Rect(100, 40, 40, 30), items[1].Bounds);
    }

    [StaFact]
    public void ItemTemplateSelector_IsGivenToTheMadeElements()
    {
        var selector = new DataTemplateSelector();
        var canvas = new DesignerCanvas
        {
            ItemTemplateSelector = selector,
            ItemsSource = new ObservableCollection<DesignerTestShape> { new("a", 0, 0) },
        };

        Assert.Same(selector, Assert.Single(canvas.DesignerItems).ContentTemplateSelector);
    }

    [StaFact]
    public void TemplateAndStyle_ChangedLater_AreGivenToTheMadeElements()
    {
        var canvas = new DesignerCanvas
        {
            ItemsSource = new ObservableCollection<DesignerTestShape> { new("a", 5, 6) },
        };
        var item = Assert.Single(canvas.DesignerItems);
        Assert.Null(item.ContentTemplate);

        var template = new DataTemplate();
        canvas.ItemTemplate = template;
        canvas.ItemContainerStyle = ShapeStyle();

        Assert.Same(item, Assert.Single(canvas.DesignerItems));
        Assert.Same(template, item.ContentTemplate);
        Assert.Equal(new Rect(5, 6, 40, 30), item.Bounds);
    }

    [StaFact]
    public void Add_IsFollowed()
    {
        var source = new ObservableCollection<DesignerTestShape> { new("a", 0, 0), new("c", 0, 0) };
        var canvas = new DesignerCanvas { ItemsSource = source };
        var b = new DesignerTestShape("b", 0, 0);

        source.Insert(1, b);

        Assert.Equal(["a", "b", "c"], Names(canvas));
        Assert.Same(b, canvas.ItemFromContainer(canvas.DesignerItems.ElementAt(1)));
    }

    [StaFact]
    public void Remove_IsFollowed()
    {
        var source = new ObservableCollection<DesignerTestShape> { new("a", 0, 0), new("b", 0, 0), new("c", 0, 0) };
        var canvas = new DesignerCanvas { ItemsSource = source };
        var removed = canvas.ContainerFromItem(source[1]);

        source.RemoveAt(1);

        Assert.Equal(["a", "c"], Names(canvas));
        Assert.DoesNotContain(removed, canvas.DesignerItems);
        Assert.Null(canvas.ItemFromContainer(removed!));
    }

    [StaFact]
    public void Replace_IsFollowed()
    {
        var source = new ObservableCollection<DesignerTestShape> { new("a", 0, 0), new("b", 0, 0) };
        var canvas = new DesignerCanvas { ItemsSource = source };
        var old = source[1];
        var replacement = new DesignerTestShape("x", 0, 0);

        source[1] = replacement;

        Assert.Equal(["a", "x"], Names(canvas));
        Assert.Null(canvas.ContainerFromItem(old));
        Assert.Same(replacement, canvas.ContainerFromItem(replacement)!.DataContext);
    }

    [StaFact]
    public void Move_IsFollowed_WithTheSameElementAndItsSelection()
    {
        var source = new ObservableCollection<DesignerTestShape> { new("a", 0, 0), new("b", 0, 0), new("c", 0, 0) };
        var canvas = new DesignerCanvas { ItemsSource = source };
        var moved = canvas.ContainerFromItem(source[0])!;
        canvas.Select(moved);
        var events = 0;
        canvas.SelectionChanged += (_, _) => events++;

        source.Move(0, 2);

        Assert.Equal(["b", "c", "a"], Names(canvas));
        Assert.Same(moved, canvas.DesignerItems.Last());
        Assert.True(moved.IsSelected);
        Assert.Equal(0, events);
    }

    [StaFact]
    public void Reset_IsFollowed()
    {
        var source = new ResettingList { new DesignerTestShape("a", 0, 0), new DesignerTestShape("b", 0, 0) };
        var canvas = new DesignerCanvas { ItemsSource = source };

        source.RemoveAt(0);
        source.Add(new DesignerTestShape("c", 0, 0));
        source.RaiseReset();

        Assert.Equal(["b", "c"], Names(canvas));

        source.Clear();
        source.RaiseReset();

        Assert.Empty(canvas.DesignerItems);
    }

    [StaFact]
    public void NoItemsSource_TakesTheMadeElementsAway()
    {
        var canvas = new DesignerCanvas
        {
            ItemsSource = new ObservableCollection<DesignerTestShape> { new("a", 0, 0) },
        };

        canvas.ItemsSource = null;

        Assert.Empty(canvas.Children);

        // The children are the owner's again.
        canvas.Children.Add(new DesignerItem());
        Assert.Single(canvas.Children);
    }

    [StaFact]
    public void NewItemsSource_MakesTheElementsAgainAndRaisesSelectionChangedOnce()
    {
        var first = new ObservableCollection<DesignerTestShape> { new("a", 10, 10) { IsSelected = true }, new("b", 100, 10) };
        var second = new ObservableCollection<DesignerTestShape> { new("c", 10, 100) { IsSelected = true }, new("d", 100, 100) };
        var canvas = NewHostedCanvas(first);
        var window = Host(canvas);
        var events = new List<DesignerSelectionChangedEventArgs>();

        try
        {
            var old = canvas.ContainerFromItem(first[0])!;
            Assert.Equal([old], canvas.SelectedDesignerItems);
            canvas.SelectionChanged += (_, e) => events.Add(e);

            canvas.ItemsSource = second;

            var made = canvas.ContainerFromItem(second[0])!;
            Assert.Equal(["c", "d"], Names(canvas));
            var change = Assert.Single(events);
            Assert.Equal([made], change.AddedItems);
            Assert.Equal([old], change.RemovedItems);
            Assert.Equal([made], canvas.SelectedDesignerItems);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void ContainerFromItem_And_ItemFromContainer_AreInverse()
    {
        var source = new ObservableCollection<DesignerTestShape> { new("a", 0, 0), new("b", 0, 0) };
        var canvas = new DesignerCanvas { ItemsSource = source };

        foreach (var shape in source)
        {
            var container = canvas.ContainerFromItem(shape);
            Assert.NotNull(container);
            Assert.Same(shape, canvas.ItemFromContainer(container));
        }

        Assert.Null(canvas.ContainerFromItem(new DesignerTestShape("other", 0, 0)));
        Assert.Null(canvas.ItemFromContainer(new DesignerItem()));
    }

    [StaFact]
    public void ContainerFromItem_FindsAnEqualValue()
    {
        var canvas = new DesignerCanvas { ItemsSource = new ObservableCollection<int> { 1, 2, 3 } };

        Assert.Same(canvas.DesignerItems.ElementAt(1), canvas.ContainerFromItem(2));
        Assert.Equal(2, canvas.ItemFromContainer(canvas.DesignerItems.ElementAt(1)));
    }

    [StaFact]
    public void SameObjectTwice_GetsTwoElements()
    {
        var a = new DesignerTestShape("a", 0, 0);
        var source = new ObservableCollection<DesignerTestShape> { a, a, new("b", 0, 0) };
        var canvas = new DesignerCanvas { ItemsSource = source };
        var items = canvas.DesignerItems.ToList();

        Assert.Equal(3, items.Count);
        Assert.NotSame(items[0], items[1]);
        Assert.Same(items[0], canvas.ContainerFromItem(a));
        Assert.Same(a, canvas.ItemFromContainer(items[1]));

        // Taking one occurrence away takes one element away.
        source.RemoveAt(0);

        Assert.Equal(["a", "b"], Names(canvas));
        Assert.Same(items[1], canvas.ContainerFromItem(a));
        Assert.Null(canvas.ItemFromContainer(items[0]));

        source.RemoveAt(0);

        Assert.Null(canvas.ContainerFromItem(a));
    }

    [StaFact]
    public void ADesignerItemInTheSource_IsUsedAsItIs()
    {
        var own = new DesignerItem { Left = 7, Top = 8 };
        var canvas = new DesignerCanvas
        {
            ItemContainerStyle = ShapeStyle(),
            ItemsSource = new ObservableCollection<object> { own, new DesignerTestShape("a", 0, 0) },
        };

        Assert.Same(own, canvas.DesignerItems.First());
        Assert.Null(own.Style);
        Assert.Same(own, canvas.ContainerFromItem(own));
        Assert.Same(own, canvas.ItemFromContainer(own));
    }

    [StaFact]
    public void ChildrenAdd_WhileItemsSourceIsSet_Throws()
    {
        var canvas = new DesignerCanvas
        {
            ItemsSource = new ObservableCollection<DesignerTestShape> { new("a", 0, 0) },
        };

        Assert.Throws<InvalidOperationException>(() => canvas.Children.Add(new DesignerItem()));
    }

    [StaFact]
    public void ItemsSource_WhileTheCanvasHasChildren_Throws()
    {
        var canvas = new DesignerCanvas();
        canvas.Children.Add(new DesignerItem());

        Assert.Throws<InvalidOperationException>(() => canvas.ItemsSource = new ObservableCollection<DesignerTestShape>());
    }

    [StaFact]
    public void ChangeOnAnotherThread_IsAppliedOnTheCanvasThread()
    {
        var source = new ObservableCollection<DesignerTestShape> { new("a", 0, 0) };
        var canvas = new DesignerCanvas { ItemsSource = source };

        // The worker's change must not touch the canvas, nor throw on the worker.
        Task.Run(() => source.Add(new DesignerTestShape("b", 0, 0))).GetAwaiter().GetResult();
        Task.Run(() => source.RemoveAt(0)).GetAwaiter().GetResult();

        DispatcherPump.Idle();

        Assert.Equal(["b"], Names(canvas));
        Assert.Same(source[0], canvas.ItemFromContainer(Assert.Single(canvas.DesignerItems)));
    }

    [StaFact]
    public void BeginMove_ForAMadeItem_Moves()
    {
        var shape = new DesignerTestShape("a", 300, 100);
        var source = new ObservableCollection<DesignerTestShape>();
        var canvas = NewHostedCanvas(source);
        var window = Host(canvas);

        try
        {
            // As a toolbox drop does: the object goes into the list, then its element is moved.
            source.Add(shape);
            var item = canvas.ContainerFromItem(shape)!;
            ThemedHost.Pump();

            Assert.True(canvas.BeginMoveAt(item, new Point(320, 115)));
            canvas.Drag(new Point(350, 135), ModifierKeys.None);
            canvas.Release();

            Assert.Equal(330, shape.X, 6);
            Assert.Equal(120, shape.Y, 6);

            // Escape puts it back; the owner then takes the object out of its list.
            Assert.True(canvas.BeginMoveAt(item, new Point(340, 130)));
            canvas.Drag(new Point(400, 200), ModifierKeys.None);
            Assert.True(canvas.CancelDrag());
            Assert.Equal(330, shape.X, 6);

            source.Remove(shape);
            Assert.Empty(canvas.DesignerItems);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void SelectionChanged_GivesTheMadeElements()
    {
        var source = new ObservableCollection<DesignerTestShape> { new("a", 10, 10), new("b", 100, 10) };
        var canvas = NewHostedCanvas(source);
        var window = Host(canvas);
        var events = new List<DesignerSelectionChangedEventArgs>();
        canvas.SelectionChanged += (_, e) => events.Add(e);

        try
        {
            // Based on the theme's item style, the whole box takes the click.
            canvas.ItemContainerStyle = ShapeStyle((Style)canvas.FindResource(typeof(DesignerItem)));
            ThemedHost.Pump();

            _ = canvas.Press(new Point(135, 35), ModifierKeys.None);
            canvas.Release();

            var item = Assert.Single(Assert.Single(events).AddedItems);
            Assert.Same(source[1], canvas.ItemFromContainer(item));
            Assert.Same(source[1], item.DataContext);
            Assert.True(source[1].IsSelected);

            // Taking the selected object out of the list reports its element as deselected.
            source.RemoveAt(1);

            Assert.Equal(2, events.Count);
            Assert.Equal([item], events[1].RemovedItems);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void ListWithoutChangeEvents_IsMadeOnce()
    {
        var source = new List<DesignerTestShape> { new("a", 0, 0), new("b", 0, 0) };
        var canvas = new DesignerCanvas { ItemsSource = source };

        source.Add(new DesignerTestShape("c", 0, 0));

        Assert.Equal(["a", "b"], Names(canvas));
    }

    [StaFact]
    public void NoLeak_WithALongLivedSource()
    {
        var source = new ObservableCollection<DesignerTestShape> { new("a", 0, 0) };

        var reference = ControlLeakProbe.Create(() => new DesignerCanvas { ItemsSource = source });

        Assert.True(ControlLeakProbe.IsCollected(reference));
        GC.KeepAlive(source);
    }

    private static Style ShapeStyle(Style? basedOn = null)
    {
        var style = new Style(typeof(DesignerItem), basedOn);
        style.Setters.Add(new Setter(DesignerItem.LeftProperty, new Binding(nameof(DesignerTestShape.X))));
        style.Setters.Add(new Setter(DesignerItem.TopProperty, new Binding(nameof(DesignerTestShape.Y))));
        style.Setters.Add(new Setter(DesignerItem.IsSelectedProperty, new Binding(nameof(DesignerTestShape.IsSelected))));
        style.Setters.Add(new Setter(FrameworkElement.WidthProperty, 40d));
        style.Setters.Add(new Setter(FrameworkElement.HeightProperty, 30d));
        return style;
    }

    private static DesignerCanvas NewHostedCanvas(IEnumerable source)
        => new()
        {
            Width = 500,
            Height = 250,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            ItemContainerStyle = ShapeStyle(),
            ItemsSource = source,
        };

    private static List<string> Names(DesignerCanvas canvas)
        => canvas.DesignerItems.Select(x => ((DesignerTestShape)canvas.ItemFromContainer(x)!).Name).ToList();

    private static Window Host(FrameworkElement content)
        => ThemedHost.Show(
            content,
            "Designer/DesignerCanvas.xaml",
            (typeof(DesignerCanvas), "AtcApps.Styles.DesignerCanvas"),
            (typeof(DesignerItem), "AtcApps.Styles.DesignerItem"));

    /// <summary>
    /// A list that tells only of a reset, as some sources do after a bulk change.
    /// </summary>
    private sealed class ResettingList : Collection<DesignerTestShape>, INotifyCollectionChanged
    {
        public event NotifyCollectionChangedEventHandler? CollectionChanged;

        public void RaiseReset()
            => CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
    }
}