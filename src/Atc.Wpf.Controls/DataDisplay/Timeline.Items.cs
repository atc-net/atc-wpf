namespace Atc.Wpf.Controls.DataDisplay;

/// <content>
/// Items made from data: one <see cref="TimelineItem"/> per object of <see cref="ItemsSource"/>, following the
/// collection's changes.
/// </content>
public sealed partial class Timeline
{
    private readonly HashSet<TimelineItem> madeItems = [];
    private bool isMakingItems;
    private bool isMakingAllItems;
    private int isRebuildPosted;

    /// <summary>
    /// The objects to make the items from: one <see cref="TimelineItem"/> per object in <see cref="Items"/>, in the
    /// source's order, its <see cref="FrameworkElement.DataContext"/> and <see cref="ContentControl.Content"/> the
    /// object, with <see cref="ItemTemplate"/> and <see cref="ItemContainerStyle"/>. An object that is itself a
    /// <see cref="TimelineItem"/> is used as it is. A collection that tells of its changes
    /// (<see cref="INotifyCollectionChanged"/>) is followed: an addition, removal, replacement or move changes only its
    /// items, a reset makes them all again; a change made on another thread makes them all again on the timeline's
    /// thread. While it is set the items are the timeline's own: changing <see cref="Items"/> throws, and
    /// <see cref="Items"/> must be empty when it is set.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnItemsSourceChanged))]
    private IEnumerable? itemsSource;

    /// <summary>
    /// The template for the content of each item made from <see cref="ItemsSource"/>.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnItemLookChanged))]
    private DataTemplate? itemTemplate;

    /// <summary>
    /// The style of each item made from <see cref="ItemsSource"/>: bind its <see cref="TimelineItem.DotBrush"/>,
    /// <see cref="TimelineItem.DotContent"/>, <see cref="TimelineItem.OppositeContent"/>,
    /// <see cref="TimelineItem.Position"/> and the others to the object's properties.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnItemLookChanged))]
    private Style? itemContainerStyle;

    /// <summary>
    /// Throws when <see cref="Items"/> is changed by anything but the timeline while <see cref="ItemsSource"/> is set.
    /// </summary>
    private void VerifyItemsChange()
    {
        if (!isMakingItems && ItemsSource is not null)
        {
            throw new InvalidOperationException(
                "Timeline: Items can't be changed while ItemsSource is used. Change the source instead.");
        }
    }

    private static void OnItemsSourceChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var timeline = (Timeline)d;

        if (e.OldValue is null && e.NewValue is not null && timeline.Items.Count > 0)
        {
            throw new InvalidOperationException(
                "Timeline: Items must be empty before ItemsSource is used. Use either Items or ItemsSource.");
        }

        if (e.OldValue is INotifyCollectionChanged oldSource)
        {
            CollectionChangedEventManager.RemoveHandler(oldSource, timeline.OnSourceCollectionChanged);
        }

        if (e.NewValue is INotifyCollectionChanged newSource)
        {
            CollectionChangedEventManager.AddHandler(newSource, timeline.OnSourceCollectionChanged);
        }

        timeline.MakeAllItems();
    }

    private static void OnItemLookChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var timeline = (Timeline)d;

        foreach (var item in timeline.madeItems)
        {
            timeline.ApplyItemLook(item);
        }
    }

    private static void SetOrClear(
        DependencyObject target,
        DependencyProperty property,
        object? value)
    {
        if (value is null)
        {
            target.ClearValue(property);
        }
        else
        {
            target.SetValue(property, value);
        }
    }

    /// <summary>
    /// Raised on the thread that changed the collection: a change from another thread makes the items again on the
    /// timeline's thread, where the source is read once it is done.
    /// </summary>
    private void OnSourceCollectionChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        if (!Dispatcher.CheckAccess())
        {
            PostMakeAllItems();
            return;
        }

        // A posted rebuild reads the whole source, this change included.
        if (!ReferenceEquals(sender, ItemsSource) ||
            Volatile.Read(ref isRebuildPosted) == 1)
        {
            return;
        }

        RunAsTimeline(() =>
        {
            var applied = e.Action switch
            {
                NotifyCollectionChangedAction.Add => TryInsert(e.NewStartingIndex, e.NewItems),
                NotifyCollectionChangedAction.Remove => TryRemove(e.OldStartingIndex, e.OldItems),
                NotifyCollectionChangedAction.Replace => TryRemove(e.OldStartingIndex, e.OldItems) &&
                                                         TryInsert(e.NewStartingIndex, e.NewItems),
                NotifyCollectionChangedAction.Move => TryMove(e.OldStartingIndex, e.NewStartingIndex, e.OldItems),
                _ => false,
            };

            if (!applied)
            {
                MakeAllItems();
            }
        });
    }

    private bool TryInsert(
        int index,
        IList? items)
    {
        if (items is null || index < 0 || index > Items.Count)
        {
            return false;
        }

        for (var i = 0; i < items.Count; i++)
        {
            Items.Insert(index + i, MakeItem(items[i]));
        }

        return true;
    }

    private bool TryRemove(
        int index,
        IList? items)
    {
        if (items is null || index < 0 || index + items.Count > Items.Count)
        {
            return false;
        }

        for (var i = 0; i < items.Count; i++)
        {
            madeItems.Remove(Items[index]);
            Items.RemoveAt(index);
        }

        return true;
    }

    private bool TryMove(
        int oldIndex,
        int newIndex,
        IList? items)
    {
        if (items is not { Count: 1 } ||
            oldIndex < 0 || oldIndex >= Items.Count ||
            newIndex < 0 || newIndex >= Items.Count)
        {
            return false;
        }

        // The same item moves.
        Items.Move(oldIndex, newIndex);
        return true;
    }

    private void PostMakeAllItems()
    {
        if (Interlocked.Exchange(ref isRebuildPosted, 1) == 1)
        {
            return;
        }

        _ = Dispatcher.BeginInvoke(
            DispatcherPriority.DataBind,
            new Action(() =>
            {
                if (Volatile.Read(ref isRebuildPosted) == 1)
                {
                    MakeAllItems();
                }
            }));
    }

    /// <summary>
    /// Makes every item again from the source, giving the logical children and the layout one update at the end.
    /// </summary>
    private void MakeAllItems()
    {
        Interlocked.Exchange(ref isRebuildPosted, 0);

        RunAsTimeline(() =>
        {
            isMakingAllItems = true;

            try
            {
                Items.Clear();
                madeItems.Clear();

                if (ItemsSource is not { } source)
                {
                    return;
                }

                List<object?> objects;

                try
                {
                    objects = [.. source.Cast<object?>()];
                }
                catch (InvalidOperationException)
                {
                    // Changed on another thread while it was read: that change posts another pass.
                    PostMakeAllItems();
                    return;
                }

                foreach (var item in objects)
                {
                    Items.Add(MakeItem(item));
                }
            }
            finally
            {
                isMakingAllItems = false;
                OnItemsChanged();
            }
        });
    }

    private TimelineItem MakeItem(object? item)
    {
        if (item is TimelineItem own)
        {
            return own;
        }

        var made = new TimelineItem
        {
            DataContext = item,
            Content = item,
        };

        ApplyItemLook(made);
        madeItems.Add(made);
        return made;
    }

    private void ApplyItemLook(TimelineItem item)
    {
        SetOrClear(item, ContentControl.ContentTemplateProperty, ItemTemplate);
        SetOrClear(item, StyleProperty, ItemContainerStyle);
    }

    private void RunAsTimeline(Action change)
    {
        var wasMaking = isMakingItems;
        isMakingItems = true;

        try
        {
            change();
        }
        finally
        {
            isMakingItems = wasMaking;
        }
    }
}