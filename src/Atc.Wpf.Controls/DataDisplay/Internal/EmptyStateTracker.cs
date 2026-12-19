#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Follows one <see cref="ItemsControl"/> for <see cref="EmptyState"/>: whether it shows items, and whether its
/// source has some (then a filter hides them), and lays the content over it while it is loaded.
/// </summary>
internal sealed class EmptyStateTracker
{
    private readonly ItemsControl control;
    private EmptyStateKind kind;
    private EmptyStateAdorner? adorner;
    private UIElement? adornedElement;
    private INotifyCollectionChanged? watchedSource;
    private System.Data.DataTable? watchedTable;
    private bool isReattachQueued;
    private bool isUpdateQueued;
    private bool isStopped;

    public EmptyStateTracker(ItemsControl control)
    {
        this.control = control;

        control.Loaded += OnLoaded;
        control.Unloaded += OnUnloaded;
        control.IsVisibleChanged += OnIsVisibleChanged;
        ((INotifyCollectionChanged)control.Items).CollectionChanged += OnItemsChanged;

        WatchSource();
        kind = ComputeKind();
        EmptyState.SetIsEmpty(control, kind != EmptyStateKind.None);
        ShowState();
    }

    /// <summary>
    /// Gets what the control shows now.
    /// </summary>
    public EmptyStateKind Kind => kind;

    /// <summary>
    /// Gets the adorner while it is in an adorner layer.
    /// </summary>
    internal EmptyStateAdorner? Adorner => adorner;

    public void OnSettingsChanged()
    {
        Update(settingsChanged: true);
    }

    public void Stop()
    {
        isStopped = true;
        control.Loaded -= OnLoaded;
        control.Unloaded -= OnUnloaded;
        control.IsVisibleChanged -= OnIsVisibleChanged;
        ((INotifyCollectionChanged)control.Items).CollectionChanged -= OnItemsChanged;
        WatchSource(source: null);
        WatchTable(table: null);
        RemoveAdorner();
        EmptyState.ClearIsEmpty(control);
    }

    private static object? UnwrapSource(object? itemsSource)
    {
        var source = itemsSource is ICollectionView view
            ? view.SourceCollection
            : itemsSource;

        return source is IListSource listSource && !listSource.ContainsListCollection
            ? listSource.GetList()
            : source;
    }

    private static bool HasItems(object? source)
    {
        switch (source)
        {
            case null:
                return false;
            case System.Data.DataView dataView:
                // The view itself is filtered (RowFilter, or a collection view's CustomFilter): ask its table.
                return dataView.Table is { } table && HasCurrentRows(table);
            case ICollection collection:
                return collection.Count > 0;
            case IEnumerable enumerable:
                var enumerator = enumerable.GetEnumerator();

                try
                {
                    return enumerator.MoveNext();
                }
                finally
                {
                    (enumerator as IDisposable)?.Dispose();
                }

            default:
                return false;
        }
    }

    private static bool HasCurrentRows(System.Data.DataTable table)
    {
        foreach (System.Data.DataRow row in table.Rows)
        {
            if (row.RowState is not (System.Data.DataRowState.Deleted or System.Data.DataRowState.Detached))
            {
                return true;
            }
        }

        return false;
    }

    private EmptyStateKind ComputeKind()
    {
        try
        {
            foreach (var item in control.Items)
            {
                // The new-item row of a DataGrid is not an item; an item being added is.
                if (!ReferenceEquals(item, CollectionView.NewItemPlaceholder))
                {
                    return EmptyStateKind.None;
                }
            }
        }
        catch (InvalidOperationException)
        {
            // The view is in a DeferRefresh: it raises Reset when it ends.
            return kind;
        }

        return control.ItemsSource is not null && HasItems(UnwrapSource(control.ItemsSource))
            ? EmptyStateKind.Filtered
            : EmptyStateKind.Empty;
    }

    private void Update(bool settingsChanged = false)
    {
        if (isStopped)
        {
            return;
        }

        var newKind = ComputeKind();

        if (newKind == kind && !settingsChanged)
        {
            return;
        }

        kind = newKind;
        EmptyState.SetIsEmpty(control, kind != EmptyStateKind.None);
        ShowState();
    }

    private void ShowState()
    {
        if (!control.IsLoaded)
        {
            return;
        }

        var content = kind switch
        {
            EmptyStateKind.Empty => EmptyState.GetContent(control),
            EmptyStateKind.Filtered => EmptyState.GetFilteredContent(control) ?? EmptyState.GetContent(control),
            _ => null,
        };

        if (content is null)
        {
            adorner?.Clear();
            return;
        }

        if (!EnsureAdorner())
        {
            return;
        }

        adorner!.Show(content, EmptyState.GetContentTemplate(control));
        adorner.Visibility = control.IsVisible ? Visibility.Visible : Visibility.Collapsed;
    }

    private bool EnsureAdorner()
    {
        if (adorner is not null &&
            adornedElement is not null &&
            (ReferenceEquals(adornedElement, control) || adornedElement.IsDescendantOf(control)))
        {
            return true;
        }

        RemoveAdorner();

        // A combo box shows its items in a drop-down: content over the closed box would hide its value.
        if (control is ComboBox)
        {
            return false;
        }

        _ = control.ApplyTemplate();
        var target = (UIElement?)FindItemsViewport(control) ?? control;

        if (AdornerLayer.GetAdornerLayer(target) is not { } layer)
        {
            // In a popup without an adorner decorator, for example: nothing to lay the content over.
            return false;
        }

        adorner = new EmptyStateAdorner(target, control);
        layer.Add(adorner);
        adornedElement = target;

        if (!ReferenceEquals(target, control) && target is FrameworkElement element)
        {
            element.Unloaded += OnAdornedElementUnloaded;
        }

        return true;
    }

    private void RemoveAdorner()
    {
        if (adornedElement is FrameworkElement element && !ReferenceEquals(element, control))
        {
            element.Unloaded -= OnAdornedElementUnloaded;
        }

        if (adorner is not null)
        {
            adorner.Clear();

            if (VisualTreeHelper.GetParent(adorner) is AdornerLayer layer)
            {
                layer.Remove(adorner);
            }
        }

        adorner = null;
        adornedElement = null;
    }

    /// <summary>
    /// The scroll viewer's viewport of the items: below a data grid's column headers. Breadth first, and not into
    /// the items, so a scroll viewer inside a row or a cell is not taken for it.
    /// </summary>
    private static ScrollContentPresenter? FindItemsViewport(ItemsControl root)
    {
        var queue = new Queue<DependencyObject>();
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            if (current is ScrollContentPresenter presenter)
            {
                return presenter;
            }

            if (current is ItemsPresenter)
            {
                continue;
            }

            for (var i = 0; i < VisualTreeHelper.GetChildrenCount(current); i++)
            {
                queue.Enqueue(VisualTreeHelper.GetChild(current, i));
            }
        }

        return null;
    }

    private void WatchSource()
    {
        var source = UnwrapSource(control.ItemsSource);
        WatchSource(source as INotifyCollectionChanged);
        WatchTable(control.IsLoaded && source is System.Data.DataView dataView ? dataView.Table : null);
    }

    private void WatchSource(INotifyCollectionChanged? source)
    {
        if (ReferenceEquals(source, watchedSource))
        {
            return;
        }

        if (watchedSource is not null)
        {
            CollectionChangedEventManager.RemoveHandler(watchedSource, OnSourceChanged);
        }

        watchedSource = source;

        // Weak: the source may live longer than the control.
        if (watchedSource is not null)
        {
            CollectionChangedEventManager.AddHandler(watchedSource, OnSourceChanged);
        }
    }

    /// <summary>
    /// Only while the control is loaded: a table's events would keep the control alive.
    /// </summary>
    private void WatchTable(System.Data.DataTable? table)
    {
        if (ReferenceEquals(table, watchedTable))
        {
            return;
        }

        if (watchedTable is not null)
        {
            watchedTable.RowChanged -= OnTableRowChanged;
            watchedTable.RowDeleted -= OnTableRowChanged;
            watchedTable.TableCleared -= OnTableCleared;
        }

        watchedTable = table;

        if (watchedTable is not null)
        {
            watchedTable.RowChanged += OnTableRowChanged;
            watchedTable.RowDeleted += OnTableRowChanged;
            watchedTable.TableCleared += OnTableCleared;
        }
    }

    private void OnItemsChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            // Also raised when ItemsSource changes.
            WatchSource();
        }

        Update();
    }

    private void OnSourceChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
        => UpdateOnUiThread();

    private void OnTableRowChanged(
        object sender,
        System.Data.DataRowChangeEventArgs e)
        => UpdateOnUiThread();

    private void OnTableCleared(
        object sender,
        System.Data.DataTableClearEventArgs e)
        => UpdateOnUiThread();

    /// <summary>
    /// A source changed on another thread (with collection synchronization) is followed on the control's thread.
    /// </summary>
    private void UpdateOnUiThread()
    {
        if (control.Dispatcher.CheckAccess())
        {
            Update();
            return;
        }

        if (isUpdateQueued)
        {
            return;
        }

        isUpdateQueued = true;
        _ = control.Dispatcher.BeginInvoke(
            DispatcherPriority.Background,
            () =>
            {
                isUpdateQueued = false;
                Update();
            });
    }

    private void OnLoaded(
        object sender,
        RoutedEventArgs e)
    {
        WatchSource();
        Update(settingsChanged: true);
    }

    private void OnUnloaded(
        object sender,
        RoutedEventArgs e)
    {
        WatchTable(table: null);
        RemoveAdorner();
    }

    private void OnIsVisibleChanged(
        object sender,
        DependencyPropertyChangedEventArgs e)
    {
        if (adorner is not null)
        {
            adorner.Visibility = control.IsVisible ? Visibility.Visible : Visibility.Collapsed;
        }
    }

    /// <summary>
    /// A new template replaced the viewport while the control stays: lay the content over the new one.
    /// </summary>
    private void OnAdornedElementUnloaded(
        object sender,
        RoutedEventArgs e)
    {
        if (isReattachQueued)
        {
            return;
        }

        isReattachQueued = true;
        _ = control.Dispatcher.BeginInvoke(
            DispatcherPriority.Loaded,
            () =>
            {
                isReattachQueued = false;

                if (isStopped || !control.IsLoaded)
                {
                    return;
                }

                RemoveAdorner();
                ShowState();
            });
    }
}