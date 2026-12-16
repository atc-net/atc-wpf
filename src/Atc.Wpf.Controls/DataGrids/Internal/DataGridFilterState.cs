namespace Atc.Wpf.Controls.DataGrids.Internal;

/// <summary>
/// The filter state of one <see cref="DataGrid"/>: the column filters, the search text, the composed view filter and
/// the open pop-up. It is stored on the grid (a private attached property), so it lives exactly as long as the grid.
/// </summary>
/// <remarks>
/// The view filter itself belongs to the view's <see cref="DataGridViewFilterOwner"/>, which combines the filters of
/// every grid on the view with the consumer's own filter and holds this state weakly.
/// </remarks>
internal sealed partial class DataGridFilterState
{
    private readonly DataGrid grid;
    private readonly Dictionary<string, DataGridColumnFilter> filters = new(StringComparer.Ordinal);
    private readonly DataGridEditTransactionDeferral deferral;
    private ICollectionView? view;
    private DataGridViewFilterOwner? owner;
    private string appliedSearchText = string.Empty;
    private DataGridSearchMode appliedSearchMode;
    private IReadOnlyList<string> appliedSearchTerms = [];
    private string?[] searchTextBuffer = [];
    private DispatcherTimer? searchTimer;
    private List<DataGridColumnFilterMatcher> matchers = [];
    private List<DataGridColumnValueAccessor> searchAccessors = [];
    private Popup? popup;
    private DataGridColumn? popupColumn;
    private DataGridFilterPopupContent? popupContent;
    private bool isReapplyQueued;

    public DataGridFilterState(DataGrid grid)
    {
        this.grid = grid;
        view = GetView(grid.ItemsSource);

        grid.Columns.CollectionChanged += OnColumnsChanged;
        grid.Unloaded += OnGridUnloaded;
        grid.PreviewKeyDown += OnGridPreviewKeyDown;
        grid.ContextMenuOpening += OnGridContextMenuOpening;
        deferral = new DataGridEditTransactionDeferral(grid);
        UpdateActiveFlags();
    }

    /// <summary>
    /// Gets a value indicating whether filter work waits for an edit or add transaction of the view to end.
    /// </summary>
    public bool IsApplyPending => deferral.IsPending;

    private bool HasAnything
        => filters.Count > 0 || appliedSearchText.Length > 0;

    /// <summary>
    /// Returns the active column filters, in the order they were set.
    /// </summary>
    public IReadOnlyList<DataGridColumnFilter> GetFilters()
        => filters.Values.ToList();

    /// <summary>
    /// Sets or removes (<paramref name="filter"/> is <see langword="null"/>) the filter of a column and applies.
    /// </summary>
    public void SetFilter(
        string columnKey,
        DataGridColumnFilter? filter)
    {
        if (filter is not null && DataGridColumnFilterMatcher.IsActive(filter))
        {
            filters[columnKey] = filter.ColumnKey == columnKey
                ? filter
                : CopyWithKey(filter, columnKey);
        }
        else if (!filters.Remove(columnKey))
        {
            return;
        }

        Apply();
    }

    /// <summary>
    /// Removes every column filter and applies once.
    /// </summary>
    public void ClearFilters()
    {
        if (filters.Count == 0)
        {
            return;
        }

        filters.Clear();
        Apply();
    }

    /// <summary>
    /// Drops the column filters when the column filter buttons are switched off: without a search the view gets
    /// the consumer's own filter back, else the search alone is applied.
    /// </summary>
    public void DisableColumnFilters()
    {
        ClosePopup();

        if (filters.Count == 0)
        {
            return;
        }

        filters.Clear();

        if (appliedSearchText.Length > 0)
        {
            Apply(commitEdit: false);
            return;
        }

        UpdateActiveFlags();
        RestoreConsumerFilter();
        RaiseFilterChanged();
    }

    /// <summary>
    /// Replaces all column filters (layout load) without applying.
    /// </summary>
    public void ReplaceFilters(IEnumerable<DataGridColumnFilter> newFilters)
    {
        filters.Clear();

        foreach (var filter in newFilters.Where(DataGridColumnFilterMatcher.IsActive))
        {
            filters[filter.ColumnKey] = filter;
        }
    }

    /// <summary>
    /// Translates the texts of a values filter formatted in <paramref name="fromCulture"/> to the grid's culture,
    /// through the rows the grid has (a text no row formats to stays as it is). Other filters are returned as they are.
    /// </summary>
    public DataGridColumnFilter TranslateValues(
        DataGridColumn column,
        DataGridColumnFilter filter,
        CultureInfo fromCulture)
    {
        if (filter.Kind != DataGridColumnFilterKind.Values || filter.Values.Count == 0)
        {
            return filter;
        }

        var to = DataGridColumnValueAccessor.Create(column, DataGridFilter.GetGridCulture(grid));
        var from = DataGridColumnValueAccessor.Create(column, fromCulture);
        if (to is null || from is null)
        {
            return filter;
        }

        var wanted = new HashSet<string>(filter.Values, StringComparer.Ordinal);
        var translated = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var item in GetSourceItems())
        {
            if (item is null)
            {
                continue;
            }

            var raw = to.GetValue(item);
            var saved = from.Format(raw);
            if (wanted.Contains(saved))
            {
                translated.TryAdd(saved, to.Format(raw));

                if (translated.Count == wanted.Count)
                {
                    break;
                }
            }
        }

        return translated.Count == 0
            ? filter
            : DataGridColumnFilter.ForValues(
                filter.ColumnKey,
                filter.Values
                    .Select(x => translated.GetValueOrDefault(x, x))
                    .Distinct(StringComparer.Ordinal));
    }

    /// <summary>
    /// Installs the filter on a view whose refresh is deferred (layout load): assigning the filter marks the view
    /// for the one refresh that ends the deferral. Call <see cref="RaiseFilterChanged"/> after the deferral.
    /// </summary>
    public void ApplyToDeferredView()
    {
        RebuildMatchers();
        UpdateActiveFlags();

        var currentView = EnsureView();
        if (!IsFilterable(currentView))
        {
            return;
        }

        if (HasAnything)
        {
            owner = DataGridViewFilterOwner.GetOrCreate(currentView!);
            owner.ApplyDeferred(this);
        }
        else
        {
            DetachFromOwner();
        }
    }

    /// <summary>
    /// Builds the filter of the view and refreshes it once, then raises <c>FilterChanged</c>. A row the grid is
    /// editing is committed first; while the view is still in an edit or add transaction the refresh waits for it.
    /// </summary>
    public void Apply()
        => Apply(commitEdit: true);

    /// <summary>
    /// Runs work that filters, sorts or refreshes the grid's view (layout load) when the view allows it: a row the
    /// grid is editing is committed first, and while the view is still in an edit or add transaction the work waits
    /// for it (a later call with the same <paramref name="key"/> replaces it).
    /// </summary>
    public void RunViewWork(
        object key,
        Action work)
        => deferral.RunWhenIdle(key, EnsureView(), commitEdit: true, work);

    private void Apply(bool commitEdit)
    {
        RebuildMatchers();
        UpdateActiveFlags();
        deferral.RunWhenIdle(this, EnsureView(), commitEdit, ApplyToView);
    }

    private void ApplyToView()
    {
        var currentView = EnsureView();
        if (IsFilterable(currentView))
        {
            if (HasAnything)
            {
                owner = DataGridViewFilterOwner.GetOrCreate(currentView!);
                owner.Apply(this);
            }
            else
            {
                DetachFromOwner();
            }
        }

        RaiseFilterChanged();
    }

    /// <summary>
    /// Returns whether the grid's source can apply a filter of the column: any column of a predicate-filterable
    /// view, a column of the table of a <see cref="System.Data.DataView"/> source, and nothing of other sources.
    /// </summary>
    public bool IsColumnSupported(DataGridColumn column)
    {
        var currentView = EnsureView();
        if (currentView is null || currentView.CanFilter)
        {
            return true;
        }

        if (DataGridRowFilterBuilder.GetDataView(currentView) is not { Table: { } table })
        {
            return false;
        }

        var accessor = DataGridColumnValueAccessor.Create(column, DataGridFilter.GetGridCulture(grid));
        return accessor is not null && DataGridRowFilterBuilder.GetColumn(table, accessor) is not null;
    }

    /// <summary>
    /// Stops the search timer and closes the pop-up (the grid was unloaded or the behaviour switched off).
    /// </summary>
    public void Stop()
    {
        searchTimer?.Stop();
        ClosePopup();
    }

    /// <summary>
    /// Takes the new <c>ItemsSource</c>: gives the old view its own filter back and applies the filters to the new one.
    /// </summary>
    public void OnItemsSourceChanged()
    {
        ClosePopup();
        var newView = GetView(grid.ItemsSource);
        if (ReferenceEquals(newView, view))
        {
            return;
        }

        RestoreConsumerFilter();
        view = newView;

        if (HasAnything)
        {
            Apply();
        }
        else
        {
            UpdateActiveFlags();
        }
    }

    /// <summary>
    /// Takes this grid's filters off the view (the behaviour is switched off, or the source changed): the other
    /// grids on the view keep theirs, and without any the view gets the consumer's own filter back.
    /// </summary>
    public void RestoreConsumerFilter()
        => DetachFromOwner();

    private static bool IsFilterable(ICollectionView? targetView)
        => targetView is not null &&
           (targetView.CanFilter || DataGridRowFilterBuilder.GetDataView(targetView) is not null);

    private static ICollectionView? GetView(IEnumerable? itemsSource)
        => itemsSource is null
            ? null
            : CollectionViewSource.GetDefaultView(itemsSource);

    private static DataGridColumnFilter CopyWithKey(
        DataGridColumnFilter filter,
        string columnKey)
        => new()
        {
            ColumnKey = columnKey,
            Kind = filter.Kind,
            Values = filter.Values,
            TextOperator = filter.TextOperator,
            Text = filter.Text,
            Minimum = filter.Minimum,
            Maximum = filter.Maximum,
            From = filter.From,
            To = filter.To,
        };

    private void DetachFromOwner()
    {
        var current = owner;
        owner = null;

        if (current is not null)
        {
            deferral.RunWhenIdle(current, current.View, commitEdit: false, () => current.Detach(this));
        }
    }

    private IEnumerable GetSourceItems()
    {
        var currentView = EnsureView();
        if (DataGridRowFilterBuilder.GetDataView(currentView) is { Table: { } table } dataView)
        {
            // The data view itself holds only the rows that pass the filters: read a copy with the consumer's own.
            var consumerRowFilter = DataGridViewFilterOwner.Find(currentView) is { IsRowFilterInstalled: true } viewOwner
                ? viewOwner.ConsumerRowFilter
                : dataView.RowFilter;
            using var copy = new System.Data.DataView(table, consumerRowFilter, dataView.Sort, dataView.RowStateFilter);
            return copy.Cast<object>().ToList();
        }

        return currentView?.SourceCollection ?? grid.Items;
    }

    private ICollectionView? EnsureView()
    {
        var current = GetView(grid.ItemsSource);
        if (!ReferenceEquals(current, view))
        {
            RestoreConsumerFilter();
            view = current;
            UpdateActiveFlags();
        }

        return view;
    }

    private void UpdateActiveFlags()
    {
        foreach (var column in grid.Columns)
        {
            // A source that cannot apply the column's filter shows no active funnel (the button is disabled).
            var isSupported = IsColumnSupported(column);
            DataGridFilter.SetIsColumnFilterSupported(column, isSupported);
            var isActive = isSupported && filters.ContainsKey(DataGridFilter.ResolveColumnKey(column));
            if (DataGridFilter.GetIsColumnFilterActive(column) != isActive)
            {
                column.SetValue(DataGridFilter.IsColumnFilterActivePropertyKey, isActive);
            }
        }
    }

    /// <summary>
    /// Raises <c>FilterChanged</c> on the grid with the active filters, the search text and the row count.
    /// </summary>
    public void RaiseFilterChanged()
    {
        var count = view is CollectionView collectionView
            ? collectionView.Count
            : -1;
        if (count > 0 && view is IEditableCollectionView { NewItemPlaceholderPosition: not NewItemPlaceholderPosition.None })
        {
            // The new-item row of a grid with CanUserAddRows is not a row that passed the filters.
            count--;
        }

        grid.RaiseEvent(
            new DataGridFilterChangedEventArgs(
                DataGridFilter.FilterChangedEvent,
                GetFilters(),
                appliedSearchText,
                count));
    }

    private void OnColumnsChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        if (DataGridFilter.GetIsEnabled(grid) && e.NewItems is not null)
        {
            foreach (DataGridColumn column in e.NewItems)
            {
                DataGridFilter.WrapHeader(column);
            }
        }

        if (e.NewItems is not null)
        {
            UpdateActiveFlags();
        }

        // An added column (e.g. auto-generated after a new ItemsSource) may be one a filter refers to.
        if (e.Action != NotifyCollectionChangedAction.Move && HasAnything && !isReapplyQueued)
        {
            isReapplyQueued = true;
            _ = grid.Dispatcher.BeginInvoke(
                DispatcherPriority.DataBind,
                () =>
                {
                    isReapplyQueued = false;
                    Apply(commitEdit: false);
                });
        }
    }

    private void OnGridUnloaded(
        object sender,
        RoutedEventArgs e)
    {
        if (searchTimer is { IsEnabled: true })
        {
            ApplySearchNow();
        }

        ClosePopup();
    }
}