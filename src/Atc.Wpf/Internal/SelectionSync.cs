namespace Atc.Wpf.Internal;

/// <summary>
/// Keeps one selector's selection and a view model's list in step, for <see cref="SelectionHelper"/>.
/// </summary>
internal sealed class SelectionSync
{
    private readonly Selector selector;
    private IList? list;
    private IEnumerable? itemsSource;
    private bool isSyncing;
    private bool hasWarned;

    public SelectionSync(Selector selector)
    {
        this.selector = selector;
        itemsSource = selector.ItemsSource;
        selector.SelectionChanged += OnSelectionChanged;
        ((INotifyCollectionChanged)selector.Items).CollectionChanged += OnItemsChanged;
    }

    private bool CanSelectMany
        => selector switch
        {
            ListBox listBox => listBox.SelectionMode != SelectionMode.Single,
            DataGrid dataGrid => dataGrid.SelectionMode != DataGridSelectionMode.Single,
            _ => true,
        };

    private IList SelectedItems
        => selector is ListBox listBox
            ? listBox.SelectedItems
            : ((MultiSelector)selector).SelectedItems;

    /// <summary>
    /// Follows another list, or none, and selects what it holds.
    /// </summary>
    /// <param name="newList">The list, or <see langword="null"/>.</param>
    public void Follow(IList? newList)
    {
        if (list is INotifyCollectionChanged oldNotifying)
        {
            CollectionChangedEventManager.RemoveHandler(oldNotifying, OnListChanged);
        }

        list = newList;
        if (list is null)
        {
            return;
        }

        if (list is INotifyCollectionChanged notifying)
        {
            CollectionChangedEventManager.AddHandler(notifying, OnListChanged);
        }

        SelectFromList();
    }

    private static bool IsItem(object? item)
        => item is not null && item != CollectionView.NewItemPlaceholder;

    private void OnSelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        // SelectionChanged bubbles: a combo box in a row is not this control's selection.
        if (!ReferenceEquals(e.OriginalSource, selector) ||
            isSyncing ||
            list is null)
        {
            return;
        }

        // A new items source (another view model's) takes the old items out of the selection: not the user's doing,
        // and the list may still be the old view model's.
        if (!ReferenceEquals(selector.ItemsSource, itemsSource))
        {
            itemsSource = selector.ItemsSource;
            return;
        }

        if (list.IsReadOnly || list.IsFixedSize)
        {
            Warn("the list can't be changed, so the selection isn't written to it");
            return;
        }

        isSyncing = true;

        try
        {
            foreach (var item in e.RemovedItems)
            {
                if (IsItem(item))
                {
                    list.Remove(item);
                }
            }

            foreach (var item in e.AddedItems)
            {
                if (IsItem(item) && !list.Contains(item))
                {
                    list.Add(item);
                }
            }
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidCastException or NotSupportedException or InvalidOperationException)
        {
            Warn($"the selection could not be written to the list. {ex.Message}");
        }
        finally
        {
            isSyncing = false;
        }
    }

    private void OnItemsChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        if (list is null)
        {
            return;
        }

        switch (e.Action)
        {
            case NotifyCollectionChangedAction.Reset:
                // A new items source, a refreshed view or a filter: select what the list holds of the items now.
                itemsSource = selector.ItemsSource;
                SelectFromList();
                break;
            case NotifyCollectionChangedAction.Add when e.NewItems is not null:
                Select(e.NewItems.Cast<object?>().Where(list.Contains).ToList());
                break;
        }
    }

    private void OnListChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        if (isSyncing ||
            !ReferenceEquals(sender, list))
        {
            return;
        }

        // A view model may change its list on another thread; the selection belongs to the control's.
        if (!selector.Dispatcher.CheckAccess())
        {
            _ = selector.Dispatcher.BeginInvoke(SelectFromList);
            return;
        }

        switch (e.Action)
        {
            case NotifyCollectionChangedAction.Add when e.NewItems is not null:
                Select(e.NewItems.Cast<object?>().ToList());
                break;
            case NotifyCollectionChangedAction.Remove when e.OldItems is not null:
                Deselect(e.OldItems);
                break;
            default:
                SelectFromList();
                break;
        }
    }

    private void SelectFromList()
    {
        if (list is null)
        {
            return;
        }

        var present = new HashSet<object>(selector.Items.Cast<object?>().Where(IsItem)!);
        var wanted = list.Cast<object?>().Where(x => IsItem(x) && present.Contains(x!)).ToList();

        isSyncing = true;

        try
        {
            if (!CanSelectMany)
            {
                selector.SelectedItem = wanted.FirstOrDefault();
                return;
            }

            var wantedSet = new HashSet<object>(wanted!);
            var selected = SelectedItems;
            foreach (var item in selected.Cast<object?>().Where(x => x is null || !wantedSet.Contains(x)).ToList())
            {
                selected.Remove(item);
            }

            foreach (var item in wanted)
            {
                if (!selected.Contains(item))
                {
                    selected.Add(item);
                }
            }
        }
        finally
        {
            isSyncing = false;
        }
    }

    private void Select(IReadOnlyList<object?> items)
    {
        isSyncing = true;

        try
        {
            foreach (var item in items)
            {
                if (!IsItem(item) || !selector.Items.Contains(item))
                {
                    continue;
                }

                if (!CanSelectMany)
                {
                    selector.SelectedItem = item;
                }
                else if (!SelectedItems.Contains(item))
                {
                    SelectedItems.Add(item);
                }
            }
        }
        finally
        {
            isSyncing = false;
        }
    }

    private void Deselect(IList items)
    {
        isSyncing = true;

        try
        {
            foreach (var item in items)
            {
                if (CanSelectMany)
                {
                    SelectedItems.Remove(item);
                }
                else if (Equals(selector.SelectedItem, item))
                {
                    selector.SelectedItem = null;
                }
            }
        }
        finally
        {
            isSyncing = false;
        }
    }

    private void Warn(string message)
    {
        if (hasWarned)
        {
            return;
        }

        hasWarned = true;
        Trace.TraceWarning($"{nameof(SelectionHelper)} on {selector.GetType().Name} '{selector.Name}': {message}.");
    }
}