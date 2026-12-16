namespace Atc.Wpf.Controls.DataGrids.Internal;

/// <content>
/// The filter pop-up of a column: opening and closing it, and the distinct values it lists.
/// </content>
internal sealed partial class DataGridFilterState
{
    /// <summary>
    /// Gets the content of the open filter pop-up, or <see langword="null"/>.
    /// </summary>
    public DataGridFilterPopupContent? PopupContent
        => popup is { IsOpen: true } ? popupContent : null;

    /// <summary>
    /// Gets the column of the open filter pop-up, or <see langword="null"/>.
    /// </summary>
    public DataGridColumn? PopupColumn
        => popup is { IsOpen: true } ? popupColumn : null;

    /// <summary>
    /// Gets the open pop-up, or <see langword="null"/>.
    /// </summary>
    public Popup? Popup => popup is { IsOpen: true } ? popup : null;

    /// <summary>
    /// Returns the distinct formatted values of a column over the rows that pass every other filter (the other
    /// columns, the search and the consumer's filter), sorted by their raw value, with blanks last.
    /// </summary>
    public IReadOnlyList<DataGridFilterValue> GetDistinctValues(
        DataGridColumn column,
        out DataGridFilterValueKind kind)
        => GetDistinctValues(column, allTexts: null, out kind);

    /// <summary>
    /// Returns the distinct formatted values of a column over the rows that pass every other filter, and collects
    /// into <paramref name="allTexts"/> the formatted values of every row, filtered or not.
    /// </summary>
    private List<DataGridFilterValue> GetDistinctValues(
        DataGridColumn column,
        HashSet<string>? allTexts,
        out DataGridFilterValueKind kind)
    {
        kind = DataGridFilterValueKind.Text;
        var accessor = DataGridColumnValueAccessor.Create(column, DataGridFilter.GetGridCulture(grid));
        if (accessor is null)
        {
            return [];
        }

        RebuildMatchers();
        var others = matchers.Where(x => !ReferenceEquals(x.Column, column)).ToArray();
        var currentView = EnsureView();
        var viewOwner = DataGridViewFilterOwner.Find(currentView);
        var consumer = viewOwner is null
            ? currentView?.Filter
            : item => viewOwner.PassesOthers(item, this);
        var firstRawByText = new Dictionary<string, object?>(StringComparer.Ordinal);

        foreach (var item in GetSourceItems())
        {
            if (item is null)
            {
                continue;
            }

            if (allTexts is null)
            {
                if (!PassesOthers(item, consumer, others))
                {
                    continue;
                }

                var raw = accessor.GetValue(item);
                firstRawByText.TryAdd(accessor.Format(raw), raw);
            }
            else
            {
                var raw = accessor.GetValue(item);
                var text = accessor.Format(raw);
                allTexts.Add(text);

                if (PassesOthers(item, consumer, others))
                {
                    firstRawByText.TryAdd(text, raw);
                }
            }
        }

        kind = GetValueKind(firstRawByText.Values);
        return SortValues(firstRawByText, DataGridFilter.GetGridCulture(grid));
    }

    /// <summary>
    /// Opens the filter pop-up of a column under <paramref name="placementTarget"/> (the header button, or the grid).
    /// </summary>
    public void OpenPopup(
        DataGridColumn column,
        UIElement? placementTarget)
    {
        ClosePopup();

        var key = DataGridFilter.ResolveColumnKey(column);
        var allTexts = new HashSet<string>(StringComparer.Ordinal);
        var values = GetDistinctValues(column, allTexts, out var kind);
        var current = filters.GetValueOrDefault(key);
        var content = new DataGridFilterPopupContent();
        content.Load(key, values, kind, current, DataGridFilter.GetGridCulture(grid));
        content.SetHiddenValues(GetHiddenValueStates(values, allTexts, current));
        AutomationProperties.SetName(
            content,
            string.Format(CultureInfo.CurrentCulture, Atc.Wpf.Resources.Miscellaneous.FilterColumn1, DataGridFilter.GetColumnTitle(column)));

        content.OkRequested += (_, _) =>
        {
            var filter = content.BuildFilter();
            ClosePopup();
            SetFilter(key, filter);
        };
        content.CancelRequested += (_, _) => ClosePopup();
        content.ClearRequested += (_, _) =>
        {
            ClosePopup();
            SetFilter(key, filter: null);
        };

        var newPopup = new Popup
        {
            Child = content,
            PlacementTarget = placementTarget ?? grid,
            Placement = placementTarget is null ? PlacementMode.Relative : PlacementMode.Bottom,
            StaysOpen = false,
            AllowsTransparency = false,
            Focusable = false,
        };
        newPopup.Closed += OnPopupClosed;

        popup = newPopup;
        popupColumn = column;
        popupContent = content;
        newPopup.IsOpen = true;

        _ = content.Dispatcher.BeginInvoke(DispatcherPriority.Input, content.FocusFirst);

        if (placementTarget is not null && UIElementAutomationPeer.FromElement(placementTarget) is { } peer)
        {
            peer.ResetChildrenCache();
        }
    }

    /// <summary>
    /// Closes the filter pop-up if it is open.
    /// </summary>
    public void ClosePopup()
    {
        if (popup is { IsOpen: true } open)
        {
            open.IsOpen = false;
        }
    }

    /// <summary>
    /// Returns how the values the pop-up does not list (their rows are hidden by other filters) pass the column's
    /// filter: they keep the state they have, so OK on the pop-up changes the listed values only.
    /// </summary>
    private static (IReadOnlyList<string> Included, bool HasExcluded) GetHiddenValueStates(
        IReadOnlyList<DataGridFilterValue> shownValues,
        HashSet<string> allTexts,
        DataGridColumnFilter? current)
    {
        var shown = new HashSet<string>(shownValues.Select(x => x.Text), StringComparer.Ordinal);

        if (current?.Kind != DataGridColumnFilterKind.Values)
        {
            // No values filter yet: every hidden value passes.
            return (allTexts.Where(x => !shown.Contains(x)).ToList(), false);
        }

        // Allowed values without rows (e.g. from a saved layout) are kept as well.
        var allowed = new HashSet<string>(current.Values, StringComparer.Ordinal);
        return (
            current.Values.Where(x => !shown.Contains(x)).Distinct(StringComparer.Ordinal).ToList(),
            allTexts.Any(x => !shown.Contains(x) && !allowed.Contains(x)));
    }

    private static DataGridFilterValueKind GetValueKind(
        IEnumerable<object?> rawValues)
    {
        var kind = (DataGridFilterValueKind?)null;

        foreach (var raw in rawValues)
        {
            if (raw is null || (raw is string s && s.Length == 0))
            {
                continue;
            }

            var rawKind = DataGridColumnFilterMatcher.ToNumber(raw) is not null
                ? DataGridFilterValueKind.Number
                : DataGridColumnFilterMatcher.ToDate(raw) is not null
                    ? DataGridFilterValueKind.Date
                    : DataGridFilterValueKind.Text;

            if (kind is null)
            {
                kind = rawKind;
            }
            else if (kind != rawKind)
            {
                return DataGridFilterValueKind.Text;
            }
        }

        return kind ?? DataGridFilterValueKind.Text;
    }

    private static List<DataGridFilterValue> SortValues(
        Dictionary<string, object?> firstRawByText,
        CultureInfo culture)
    {
        var blankText = Atc.Wpf.Resources.Miscellaneous.Blanks;
        var hasBlank = firstRawByText.Remove(string.Empty);
        var entries = firstRawByText.ToList();

        var rawType = entries.Count > 0 ? entries[0].Value?.GetType() : null;
        var comparable = rawType is not null &&
                         rawType != typeof(string) &&
                         typeof(IComparable).IsAssignableFrom(rawType) &&
                         entries.TrueForAll(x => x.Value?.GetType() == rawType);
        var textComparer = StringComparer.Create(culture, ignoreCase: true);

        entries.Sort((a, b) =>
        {
            var result = comparable
                ? ((IComparable)a.Value!).CompareTo(b.Value)
                : textComparer.Compare(a.Key, b.Key);
            return result != 0
                ? result
                : string.CompareOrdinal(a.Key, b.Key);
        });

        var values = entries
            .Select(x => new DataGridFilterValue(x.Key, x.Key))
            .ToList();

        if (hasBlank)
        {
            values.Add(new DataGridFilterValue(string.Empty, blankText));
        }

        return values;
    }

    private void OnPopupClosed(
        object? sender,
        EventArgs e)
    {
        if (sender is not Popup closed)
        {
            return;
        }

        closed.Closed -= OnPopupClosed;
        var target = closed.PlacementTarget;
        closed.Child = null;

        if (ReferenceEquals(closed, popup))
        {
            popup = null;
            popupColumn = null;
            popupContent = null;
        }

        if (target is DataGridFilterButton button)
        {
            if (UIElementAutomationPeer.FromElement(button) is { } peer)
            {
                peer.ResetChildrenCache();
            }

            if (button.IsVisible)
            {
                button.Focus();
            }
        }
    }
}