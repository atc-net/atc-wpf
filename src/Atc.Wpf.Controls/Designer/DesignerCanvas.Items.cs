namespace Atc.Wpf.Controls.Designer;

/// <content>
/// Items made from data: one <see cref="DesignerItem"/> per object of <see cref="ItemsSource"/>, following the
/// collection's changes.
/// </content>
public partial class DesignerCanvas
{
    /// <summary>
    /// Stands for a <see langword="null"/> object of the source in the maps.
    /// </summary>
    private static readonly object NullItem = new();

    private readonly Dictionary<object, List<DesignerItem>> containersByItem = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<DesignerItem, object> itemsByContainer = [];
    private bool isMakingItems;
    private bool isMakingAllItems;
    private int isRebuildPosted;

    /// <summary>
    /// The objects to make the items from: one <see cref="DesignerItem"/> per object, in the source's order, its
    /// <see cref="FrameworkElement.DataContext"/> and <see cref="ContentControl.Content"/> the object, with
    /// <see cref="ItemTemplate"/>, <see cref="ItemTemplateSelector"/> and <see cref="ItemContainerStyle"/>. An object
    /// that is itself a <see cref="DesignerItem"/> is used as it is. A collection that tells of its changes
    /// (<see cref="INotifyCollectionChanged"/>) is followed: an addition, removal, replacement or move changes only its
    /// elements, a reset makes them all again; a change made on another thread makes them all again on the canvas's
    /// thread. While it is set the children are the canvas's own: changing <see cref="Panel.Children"/> throws, and the
    /// canvas must have no children when it is set.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnItemsSourceChanged))]
    private IEnumerable? itemsSource;

    /// <summary>
    /// The template for the content of each item made from <see cref="ItemsSource"/>.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnItemLookChanged))]
    private DataTemplate? itemTemplate;

    /// <summary>
    /// Chooses the template for the content of each item made from <see cref="ItemsSource"/>.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnItemLookChanged))]
    private DataTemplateSelector? itemTemplateSelector;

    /// <summary>
    /// The style of each item made from <see cref="ItemsSource"/>: bind its <see cref="DesignerItem.Left"/>,
    /// <see cref="DesignerItem.Top"/>, size, <see cref="DesignerItem.Angle"/> and <see cref="DesignerItem.IsSelected"/>
    /// to the object's properties (they bind two-way by default, so a move writes back). Base it on the
    /// <see cref="DesignerItem"/> style of the theme to keep its look.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnItemLookChanged))]
    private Style? itemContainerStyle;

    /// <summary>
    /// Gets the item made from an object of <see cref="ItemsSource"/>: for an object that is there more than once, the
    /// first; for a value (a number, a text), the first item made from an equal value.
    /// </summary>
    /// <param name="item">The object.</param>
    /// <returns>The item, or <see langword="null"/> when no item was made from the object.</returns>
    public DesignerItem? ContainerFromItem(object item)
    {
        ArgumentNullException.ThrowIfNull(item);

        if (containersByItem.TryGetValue(item, out var containers))
        {
            return containers[0];
        }

        if (itemsByContainer.Count == 0)
        {
            return null;
        }

        foreach (var child in Children)
        {
            if (child is DesignerItem container &&
                itemsByContainer.TryGetValue(container, out var source) &&
                Equals(source, item))
            {
                return container;
            }
        }

        return null;
    }

    /// <summary>
    /// Gets the object of <see cref="ItemsSource"/> an item was made from.
    /// </summary>
    /// <param name="container">The item.</param>
    /// <returns>The object (the item itself when the source holds the item), or <see langword="null"/> when the item
    /// was not made from <see cref="ItemsSource"/>.</returns>
    public object? ItemFromContainer(DesignerItem container)
    {
        ArgumentNullException.ThrowIfNull(container);

        return itemsByContainer.TryGetValue(container, out var item) && !ReferenceEquals(item, NullItem)
            ? item
            : null;
    }

    /// <summary>
    /// Throws when the children are changed by anything but the canvas while <see cref="ItemsSource"/> is set.
    /// </summary>
    private void VerifyChildrenChange()
    {
        if (!isMakingItems && ItemsSource is not null)
        {
            throw new InvalidOperationException(
                "DesignerCanvas: Children can't be changed while ItemsSource is used. Change the source instead.");
        }
    }

    private static void OnItemsSourceChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var canvas = (DesignerCanvas)d;

        if (e.OldValue is null && e.NewValue is not null && canvas.Children.Count > 0)
        {
            throw new InvalidOperationException(
                "DesignerCanvas: Children must be empty before ItemsSource is used. Use either Children or ItemsSource.");
        }

        if (e.OldValue is INotifyCollectionChanged oldSource)
        {
            CollectionChangedEventManager.RemoveHandler(oldSource, canvas.OnSourceCollectionChanged);
        }

        if (e.NewValue is INotifyCollectionChanged newSource)
        {
            CollectionChangedEventManager.AddHandler(newSource, canvas.OnSourceCollectionChanged);
        }

        canvas.MakeAllItems();
    }

    private static void OnItemLookChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var canvas = (DesignerCanvas)d;

        foreach (var (container, item) in canvas.itemsByContainer)
        {
            if (!ReferenceEquals(container, item))
            {
                canvas.ApplyItemLook(container);
            }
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
    /// canvas's thread, where the source is read once it is done.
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

        ChangeSelection(() => ApplySourceChange(e));
    }

    private void ApplySourceChange(NotifyCollectionChangedEventArgs e)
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
    }

    private bool TryInsert(
        int index,
        IList? items)
    {
        if (items is null || index < 0 || index > Children.Count)
        {
            return false;
        }

        for (var i = 0; i < items.Count; i++)
        {
            InsertItem(index + i, items[i]);
        }

        return true;
    }

    private bool TryRemove(
        int index,
        IList? items)
    {
        if (items is null || index < 0 || index + items.Count > Children.Count)
        {
            return false;
        }

        for (var i = 0; i < items.Count; i++)
        {
            var container = (DesignerItem)Children[index];
            RunAsCanvas(() => Children.RemoveAt(index));
            Forget(container);
        }

        return true;
    }

    private bool TryMove(
        int oldIndex,
        int newIndex,
        IList? items)
    {
        if (items is not { Count: 1 } ||
            oldIndex < 0 || oldIndex >= Children.Count ||
            newIndex < 0 || newIndex >= Children.Count)
        {
            return false;
        }

        // The same element moves, so its selection and its bindings stay.
        var container = (DesignerItem)Children[oldIndex];
        RunAsCanvas(() =>
        {
            Children.RemoveAt(oldIndex);
            Children.Insert(newIndex, container);
        });

        if (itemsByContainer.TryGetValue(container, out var item))
        {
            SortByPlace(containersByItem[item]);
        }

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
    /// Makes every item again from the source in one pass, raising <see cref="SelectionChanged"/> once.
    /// </summary>
    private void MakeAllItems()
    {
        Interlocked.Exchange(ref isRebuildPosted, 0);

        ChangeSelection(() =>
        {
            isMakingAllItems = true;

            try
            {
                RunAsCanvas(Children.Clear);
                containersByItem.Clear();
                itemsByContainer.Clear();

                if (ItemsSource is not { } source)
                {
                    return;
                }

                List<object?> items;

                try
                {
                    items = [.. source.Cast<object?>()];
                }
                catch (InvalidOperationException)
                {
                    // Changed on another thread while it was read: that change posts another pass.
                    PostMakeAllItems();
                    return;
                }

                for (var i = 0; i < items.Count; i++)
                {
                    InsertItem(i, items[i]);
                }
            }
            finally
            {
                isMakingAllItems = false;
                selectedCount = -1;
                RefreshAllAdorners();
            }
        });
    }

    private void InsertItem(
        int index,
        object? item)
    {
        var container = MakeContainer(item);
        RunAsCanvas(() => Children.Insert(index, container));

        var key = item ?? NullItem;
        itemsByContainer[container] = key;

        if (containersByItem.TryGetValue(key, out var containers))
        {
            containers.Add(container);
            SortByPlace(containers);
        }
        else
        {
            containersByItem[key] = [container];
        }
    }

    private void Forget(DesignerItem container)
    {
        if (!itemsByContainer.Remove(container, out var item) ||
            !containersByItem.TryGetValue(item, out var containers))
        {
            return;
        }

        containers.Remove(container);

        if (containers.Count == 0)
        {
            containersByItem.Remove(item);
        }
    }

    private DesignerItem MakeContainer(object? item)
    {
        if (item is DesignerItem own)
        {
            return own;
        }

        var container = new DesignerItem
        {
            DataContext = item,
            Content = item,
        };

        ApplyItemLook(container);
        return container;
    }

    private void ApplyItemLook(DesignerItem container)
    {
        SetOrClear(container, ContentControl.ContentTemplateProperty, ItemTemplate);
        SetOrClear(container, ContentControl.ContentTemplateSelectorProperty, ItemTemplateSelector);
        SetOrClear(container, StyleProperty, ItemContainerStyle);
    }

    /// <summary>
    /// Keeps the items made from one object in the order of the children, so <see cref="ContainerFromItem"/> gives the
    /// first.
    /// </summary>
    private void SortByPlace(List<DesignerItem> containers)
    {
        if (containers.Count > 1)
        {
            containers.Sort((x, y) => Children.IndexOf(x).CompareTo(Children.IndexOf(y)));
        }
    }

    private void RunAsCanvas(Action change)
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