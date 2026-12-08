namespace Atc.Wpf.Components.Layers;

/// <summary>
/// The view model of a <see cref="LayersPanel"/>: one row per layer, top first, with the switches its
/// <see cref="Features"/> allow. The panel never owns the layers: a change is made on the row at once and reported to
/// the owner (<see cref="LayersChanged"/>, <see cref="LayersReordered"/>), which puts it in its own model (and its own
/// undo stack) and may hand the layers back with <see cref="Show"/>; rows, the selection and folded-open lines are kept.
/// </summary>
/// <remarks>
/// A name filter narrows the rows for long lists; moving is off while it is on, and <see cref="ShowAllCommand"/> and
/// <see cref="HideAllCommand"/> change only the rows it lets through.
/// </remarks>
public sealed class LayersPanelViewModel : ViewModelBase
{
    private LayersPanelFeatures features;
    private IReadOnlyList<LayerSwitch> switches = [];
    private IReadOnlyList<LayerSwitch> contentSwitches = [];
    private Func<double, string> formatElevation = DefaultFormatElevation;
    private Func<string, double?> parseElevation = DefaultParseElevation;
    private string automationIdPrefix = "Layer_";
    private string filter = string.Empty;
    private LayersPanelItem? selectedLayer;

    /// <summary>
    /// Initializes a new instance of the <see cref="LayersPanelViewModel"/> class.
    /// </summary>
    public LayersPanelViewModel()
    {
        LayersView = new ListCollectionView(Layers) { Filter = MatchesFilter };
        CultureManager.UiCultureChanged += OnUiCultureChanged;
    }

    /// <summary>
    /// Occurs when the user changed one or more layers: a switch, a name, an elevation, show all or hide all. The
    /// layers as they are now; one change for the owner's undo stack.
    /// </summary>
    public event EventHandler<LayersPanelEventArgs>? LayersChanged;

    /// <summary>
    /// Occurs when the user moved a layer: every layer, bottom first, with the elevations handed out again
    /// (<see cref="LayerOrdering.Move"/>).
    /// </summary>
    public event EventHandler<LayersPanelEventArgs>? LayersReordered;

    /// <summary>
    /// Gets the rows, top first.
    /// </summary>
    public ObservableCollection<LayersPanelItem> Layers { get; } = [];

    /// <summary>
    /// Gets the rows the filter lets through, for the list.
    /// </summary>
    public ICollectionView LayersView { get; }

    /// <summary>
    /// Gets or sets what the rows let the user see and do.
    /// </summary>
    public LayersPanelFeatures Features
    {
        get => features;
        set
        {
            if (features == value)
            {
                return;
            }

            features = value;
            RaiseFeatures();
        }
    }

    /// <summary>
    /// Gets or sets the owner's switches on each row (with <see cref="LayersPanelFeatures.Switches"/>), in the order
    /// they are shown; the keys must differ.
    /// </summary>
    public IReadOnlyList<LayerSwitch> Switches
    {
        get => switches;
        set
        {
            switches = Checked(value);
            RebuildSwitches();
        }
    }

    /// <summary>
    /// Gets or sets the switches on each row's fold-open line (with <see cref="LayersPanelFeatures.Content"/>): one
    /// per kind of content on the layer, on when it is shown; the keys must differ.
    /// </summary>
    public IReadOnlyList<LayerSwitch> ContentSwitches
    {
        get => contentSwitches;
        set
        {
            contentSwitches = Checked(value);
            RebuildSwitches();
        }
    }

    /// <summary>
    /// Gets or sets the owner's name dialog: the current name in, the new name out (<see langword="null"/> when
    /// cancelled). Without one, the name is edited on the row.
    /// </summary>
    public Func<string, string?>? AskName { get; set; }

    /// <summary>
    /// Gets or sets the owner's elevation dialog: the current elevation in, the new one out (<see langword="null"/>
    /// when cancelled). Without one, the elevation is edited on the row.
    /// </summary>
    public Func<double, double?>? AskElevation { get; set; }

    /// <summary>
    /// Gets or sets how an elevation is shown, such as through the app's length units; by default the number in the
    /// current culture with up to two decimals.
    /// </summary>
    public Func<double, string> FormatElevation
    {
        get => formatElevation;
        set
        {
            formatElevation = value ?? DefaultFormatElevation;
            RaiseRows();
        }
    }

    /// <summary>
    /// Gets or sets how a typed elevation is read (<see langword="null"/> when it isn't one). By default a number in the
    /// current culture, with any unit after it left out (<c>12.5 mm</c> is 12.5): set it when
    /// <see cref="FormatElevation"/> shows another unit than the layers have.
    /// </summary>
    public Func<string, double?> ParseElevation
    {
        get => parseElevation;
        set => parseElevation = value ?? DefaultParseElevation;
    }

    /// <summary>
    /// Gets or sets the start of each row's automation id, for UI tests: the layer id follows (<c>Layer_1</c>), and each
    /// switch adds its own part (<c>Layer_1_Shown</c>). <c>Layer_</c> by default.
    /// </summary>
    public string AutomationIdPrefix
    {
        get => automationIdPrefix;
        set
        {
            automationIdPrefix = value ?? string.Empty;
            RaiseRows();
        }
    }

    /// <summary>
    /// Gets or sets the name filter: the rows whose name contains it, ignoring case; empty lists every row.
    /// </summary>
    public string Filter
    {
        get => filter;
        set
        {
            value ??= string.Empty;

            if (string.Equals(filter, value, StringComparison.Ordinal))
            {
                return;
            }

            filter = value;
            RaisePropertyChanged();
            RaisePropertyChanged(nameof(IsFiltered));
            RaisePropertyChanged(nameof(CanReorder));
            LayersView.Refresh();
            RaiseCanExecuteChanged();
        }
    }

    /// <summary>
    /// Gets a value indicating whether a filter is on.
    /// </summary>
    public bool IsFiltered
        => filter.Length > 0;

    /// <summary>
    /// Gets or sets the selected row.
    /// </summary>
    public LayersPanelItem? SelectedLayer
    {
        get => selectedLayer;
        set
        {
            if (ReferenceEquals(selectedLayer, value))
            {
                return;
            }

            selectedLayer = value;
            RaisePropertyChanged();
            RaiseCanExecuteChanged();
        }
    }

    /// <summary>
    /// Gets how many layers are shown.
    /// </summary>
    public int ShownCount
        => Layers.Count(x => x.IsShown);

    /// <summary>
    /// Gets how many layers there are.
    /// </summary>
    public int TotalCount
        => Layers.Count;

    /// <summary>
    /// Gets how many layers are shown of how many, such as "12 of 140 shown", in the app's language.
    /// </summary>
    public string ShownSummary
        => string.Format(CultureInfo.CurrentCulture, Resources.Miscellaneous.LayersShownCount2, ShownCount, TotalCount);

    /// <summary>
    /// Gets a value indicating whether there are layers to list.
    /// </summary>
    public bool HasLayers
        => Layers.Count > 0;

    /// <summary>
    /// Gets a value indicating whether rows can be renamed.
    /// </summary>
    public bool HasRename
        => features.HasFlag(LayersPanelFeatures.Rename);

    /// <summary>
    /// Gets a value indicating whether rows have a lock switch.
    /// </summary>
    public bool HasLock
        => features.HasFlag(LayersPanelFeatures.Lock);

    /// <summary>
    /// Gets a value indicating whether rows show their elevation.
    /// </summary>
    public bool HasElevation
        => (features & (LayersPanelFeatures.Elevation | LayersPanelFeatures.EditElevation)) != LayersPanelFeatures.None;

    /// <summary>
    /// Gets a value indicating whether a row's elevation can be clicked to change it.
    /// </summary>
    public bool HasEditElevation
        => features.HasFlag(LayersPanelFeatures.EditElevation);

    /// <summary>
    /// Gets a value indicating whether rows have a grip to drag them.
    /// </summary>
    public bool HasReorder
        => features.HasFlag(LayersPanelFeatures.Reorder);

    /// <summary>
    /// Gets a value indicating whether rows can be moved now: the panel reorders and no filter is on.
    /// </summary>
    public bool CanReorder
        => HasReorder && !IsFiltered;

    /// <summary>
    /// Gets a value indicating whether rows show the owner's switches (and there are some).
    /// </summary>
    public bool HasSwitches
        => features.HasFlag(LayersPanelFeatures.Switches) && switches.Count > 0;

    /// <summary>
    /// Gets a value indicating whether rows have a content line (and there are content switches).
    /// </summary>
    public bool HasContent
        => features.HasFlag(LayersPanelFeatures.Content) && contentSwitches.Count > 0;

    /// <summary>
    /// Gets the command that shows every listed layer; it can run when one of them is hidden.
    /// </summary>
    public IRelayCommand ShowAllCommand
        => field ??= new RelayCommand(() => SetAllShown(isShown: true), () => ListedLayers().Any(x => !x.IsShown));

    /// <summary>
    /// Gets the command that hides every listed layer; it can run when one of them is shown.
    /// </summary>
    public IRelayCommand HideAllCommand
        => field ??= new RelayCommand(() => SetAllShown(isShown: false), () => ListedLayers().Any(x => x.IsShown));

    /// <summary>
    /// Gets the command that moves the selected layer one up; it can run when the layer is not the top one and moving
    /// is possible (<see cref="CanReorder"/>).
    /// </summary>
    public IRelayCommand MoveUpCommand
        => field ??= new RelayCommand(() => MoveSelected(-1), () => CanMoveSelected(-1));

    /// <summary>
    /// Gets the command that moves the selected layer one down; it can run when the layer is not the bottom one and
    /// moving is possible (<see cref="CanReorder"/>).
    /// </summary>
    public IRelayCommand MoveDownCommand
        => field ??= new RelayCommand(() => MoveSelected(1), () => CanMoveSelected(1));

    /// <summary>
    /// Gets the command that clears the filter; it can run when a filter is on.
    /// </summary>
    public IRelayCommand ClearFilterCommand
        => field ??= new RelayCommand(() => Filter = string.Empty, () => IsFiltered);

    /// <summary>
    /// Shows the owner's layers. Rows of layers that were shown before (by id) are kept and moved into place, so their
    /// selection, folded-open line and list rows stay; the rest are added or taken away.
    /// </summary>
    /// <param name="bottomFirst">The layers, bottom first; their ids must differ.</param>
    /// <exception cref="ArgumentException">Two layers have the same id.</exception>
    public void Show(IEnumerable<LayersPanelLayer> bottomFirst)
    {
        ArgumentNullException.ThrowIfNull(bottomFirst);

        var topFirst = bottomFirst.Reverse().ToList();
        var ids = new HashSet<string>(StringComparer.Ordinal);

        foreach (var layer in topFirst)
        {
            if (!ids.Add(layer.Id))
            {
                throw new ArgumentException($"Two layers have the id '{layer.Id}'.", nameof(bottomFirst));
            }
        }

        for (var i = Layers.Count - 1; i >= 0; i--)
        {
            if (!ids.Contains(Layers[i].Id))
            {
                Layers.RemoveAt(i);
            }
        }

        var kept = Layers.ToDictionary(x => x.Id, StringComparer.Ordinal);

        for (var i = 0; i < topFirst.Count; i++)
        {
            var layer = topFirst[i];

            if (kept.TryGetValue(layer.Id, out var item))
            {
                item.Update(layer);
                var at = Layers.IndexOf(item);

                if (at != i)
                {
                    Layers.Move(at, i);
                }
            }
            else
            {
                Layers.Insert(i, new LayersPanelItem(this, layer));
            }
        }

        if (selectedLayer is not null && !Layers.Contains(selectedLayer))
        {
            SelectedLayer = null;
        }

        RaiseCounts();
        RaiseCanExecuteChanged();
    }

    /// <summary>
    /// Gets the layers as they are now, bottom first.
    /// </summary>
    /// <returns>A copy of the layers, bottom first.</returns>
    public IReadOnlyList<LayersPanelLayer> GetBottomFirst()
        => Layers
            .Reverse()
            .Select(x => x.Layer)
            .ToList();

    /// <summary>
    /// Moves a row by its place in the list (top first), as dragging does: the layers move, the elevations stay
    /// (<see cref="LayerOrdering.Move"/>). Nothing happens while moving is not possible (<see cref="CanReorder"/>).
    /// </summary>
    /// <param name="fromTop">Where the row is now, counted from the top.</param>
    /// <param name="toTop">Where it goes, counted from the top.</param>
    public void Move(
        int fromTop,
        int toTop)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(fromTop);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(fromTop, Layers.Count);
        ArgumentOutOfRangeException.ThrowIfNegative(toTop);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(toTop, Layers.Count);

        if (!CanReorder || fromTop == toTop)
        {
            return;
        }

        var count = Layers.Count;
        var item = Layers[fromTop];
        var moved = LayerOrdering.Move(GetBottomFirst(), count - 1 - fromTop, count - 1 - toTop);
        Show(moved);
        SelectedLayer = item;
        LayersReordered?.Invoke(this, new LayersPanelEventArgs(moved));
    }

    /// <summary>
    /// Reports changed layers to the owner and updates the counts.
    /// </summary>
    /// <param name="changed">The changed layers.</param>
    internal void OnChanged(IReadOnlyList<LayersPanelLayer> changed)
    {
        RaiseCounts();
        RaiseCanExecuteChanged();
        LayersChanged?.Invoke(this, new LayersPanelEventArgs(changed));
    }

    private static string DefaultFormatElevation(double value)
        => value.ToString("0.##", CultureInfo.CurrentCulture);

    // A number in the current culture; a unit after it (letters, spaces) is left out.
    private static double? DefaultParseElevation(string text)
    {
        var trimmed = text?.Trim() ?? string.Empty;

        while (trimmed.Length > 0)
        {
            if (double.TryParse(trimmed, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out var value))
            {
                return value;
            }

            if (char.IsDigit(trimmed[^1]))
            {
                return null;
            }

            trimmed = trimmed[..^1].TrimEnd();
        }

        return null;
    }

    private static IReadOnlyList<LayerSwitch> Checked(
        IReadOnlyList<LayerSwitch>? value)
    {
        var list = value?.ToList() ?? [];

        if (list.Select(x => x.Key).Distinct(StringComparer.Ordinal).Count() != list.Count)
        {
            throw new ArgumentException("Two switches have the same key.", nameof(value));
        }

        return list;
    }

    private bool MatchesFilter(object item)
        => filter.Length == 0 ||
           (item is LayersPanelItem row && row.Name.Contains(filter, StringComparison.CurrentCultureIgnoreCase));

    private IEnumerable<LayersPanelItem> ListedLayers()
        => LayersView.Cast<LayersPanelItem>();

    private void SetAllShown(bool isShown)
    {
        var rows = ListedLayers()
            .Where(x => x.IsShown != isShown)
            .ToList();

        if (rows.Count == 0)
        {
            return;
        }

        foreach (var row in rows)
        {
            row.Update(row.Layer with { IsShown = isShown });
        }

        OnChanged(rows.Select(x => x.Layer).ToList());
    }

    private bool CanMoveSelected(int step)
    {
        if (!CanReorder || selectedLayer is null)
        {
            return false;
        }

        var index = Layers.IndexOf(selectedLayer);
        return index >= 0 && index + step >= 0 && index + step < Layers.Count;
    }

    private void MoveSelected(int step)
    {
        if (!CanMoveSelected(step))
        {
            return;
        }

        var index = Layers.IndexOf(selectedLayer!);
        Move(index, index + step);
    }

    private void RebuildSwitches()
    {
        RaisePropertyChanged(nameof(Switches));
        RaisePropertyChanged(nameof(ContentSwitches));
        RaisePropertyChanged(nameof(HasSwitches));
        RaisePropertyChanged(nameof(HasContent));

        foreach (var item in Layers)
        {
            item.RebuildSwitches();
        }
    }

    private void RaiseFeatures()
    {
        RaisePropertyChanged(nameof(Features));
        RaisePropertyChanged(nameof(HasRename));
        RaisePropertyChanged(nameof(HasLock));
        RaisePropertyChanged(nameof(HasElevation));
        RaisePropertyChanged(nameof(HasEditElevation));
        RaisePropertyChanged(nameof(HasReorder));
        RaisePropertyChanged(nameof(CanReorder));
        RaisePropertyChanged(nameof(HasSwitches));
        RaisePropertyChanged(nameof(HasContent));
        RaiseCanExecuteChanged();
    }

    private void RaiseRows()
    {
        foreach (var item in Layers)
        {
            item.RaiseAll();
        }
    }

    private void RaiseCounts()
    {
        RaisePropertyChanged(nameof(ShownCount));
        RaisePropertyChanged(nameof(TotalCount));
        RaisePropertyChanged(nameof(ShownSummary));
        RaisePropertyChanged(nameof(HasLayers));
    }

    private void RaiseCanExecuteChanged()
    {
        ShowAllCommand.RaiseCanExecuteChanged();
        HideAllCommand.RaiseCanExecuteChanged();
        MoveUpCommand.RaiseCanExecuteChanged();
        MoveDownCommand.RaiseCanExecuteChanged();
        ClearFilterCommand.RaiseCanExecuteChanged();

        foreach (var item in Layers)
        {
            item.RaiseCanExecuteChanged();
        }
    }

    private void OnUiCultureChanged(
        object? sender,
        UiCultureEventArgs e)
    {
        RaisePropertyChanged(nameof(ShownSummary));
        RaiseRows();
    }
}