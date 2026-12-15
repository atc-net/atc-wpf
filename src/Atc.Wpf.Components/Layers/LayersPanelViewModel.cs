namespace Atc.Wpf.Components.Layers;

/// <summary>
/// The view model of a <see cref="LayersPanel"/>: one row per layer, top first, with the parts its settings show
/// (<see cref="ShowLock"/>, <see cref="ReadOnlyLock"/> and the others; <see cref="IsReadOnly"/> for view mode). The panel never owns the layers: a change is made on the row at once and reported to
/// the owner (<see cref="LayersChanged"/>, <see cref="LayersReordered"/>), which puts it in its own model (and its own
/// undo stack) and may hand the layers back with <see cref="Show"/>; rows, the selection and folded-open lines are kept.
/// </summary>
/// <remarks>
/// A name filter narrows the rows for long lists; moving is off while it is on, and <see cref="ShowAllCommand"/> and
/// <see cref="HideAllCommand"/> change only the rows it lets through.
/// </remarks>
public sealed class LayersPanelViewModel : ViewModelBase
{
    private bool showVisibility = true;
    private bool readOnlyVisibility;
    private bool showVisibilityButtons = true;
    private LayersPanelButtonDisplay visibilityButtonsDisplay;
    private bool readOnlyName;
    private bool showLock;
    private bool readOnlyLock;
    private bool showElevation;
    private bool readOnlyElevation;
    private bool showReorder;
    private bool showSwitches = true;
    private bool readOnlySwitches;
    private bool showContent = true;
    private bool readOnlyContent;
    private bool showFilter = true;
    private bool showSummary = true;
    private bool isReadOnly;
    private LayerParts lockedParts;
    private bool showColor;
    private bool readOnlyColor;
    private Color? defaultColor;
    private bool allowNoColor = true;
    private LayersPanelDialogMode dialogMode;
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
    /// Gets or sets a value indicating whether each row has its eye, the switch that shows and hides the layer. <see langword="true"/> by default.
    /// </summary>
    public bool ShowVisibility
    {
        get => showVisibility;
        set => SetSetting(ref showVisibility, value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether the eye only shows whether the layer is shown: a click changes nothing, and Show all / Hide all are hidden.
    /// </summary>
    public bool ReadOnlyVisibility
    {
        get => readOnlyVisibility;
        set => SetSetting(ref readOnlyVisibility, value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether Show all and Hide all are shown above the rows (only while the eye can be changed). <see langword="true"/> by default.
    /// </summary>
    public bool ShowVisibilityButtons
    {
        get => showVisibilityButtons;
        set => SetSetting(ref showVisibilityButtons, value);
    }

    /// <summary>
    /// Gets or sets what Show all and Hide all show: their text (the default), the eye alone with the text as its
    /// screen-reader name, or both. In every look a tooltip says what the button does.
    /// </summary>
    public LayersPanelButtonDisplay VisibilityButtonsDisplay
    {
        get => visibilityButtonsDisplay;
        set
        {
            if (visibilityButtonsDisplay == value)
            {
                return;
            }

            visibilityButtonsDisplay = value;
            RaisePropertyChanged();
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether the names can't be changed: no pencil, no F2, no double-click to rename.
    /// </summary>
    public bool ReadOnlyName
    {
        get => readOnlyName;
        set => SetSetting(ref readOnlyName, value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether each row has a lock switch.
    /// </summary>
    public bool ShowLock
    {
        get => showLock;
        set => SetSetting(ref showLock, value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether the lock only shows whether the layer is locked.
    /// </summary>
    public bool ReadOnlyLock
    {
        get => readOnlyLock;
        set => SetSetting(ref readOnlyLock, value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether each row shows its elevation.
    /// </summary>
    public bool ShowElevation
    {
        get => showElevation;
        set => SetSetting(ref showElevation, value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether the elevation is only shown, not clicked to change it.
    /// </summary>
    public bool ReadOnlyElevation
    {
        get => readOnlyElevation;
        set => SetSetting(ref readOnlyElevation, value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether the layers can be moved: a grip on each row to drag it, and Alt+Up / Alt+Down for the selected row.
    /// </summary>
    public bool ShowReorder
    {
        get => showReorder;
        set => SetSetting(ref showReorder, value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether each row has the owner's switches (<see cref="Switches"/>), when there are some. <see langword="true"/> by default.
    /// </summary>
    public bool ShowSwitches
    {
        get => showSwitches;
        set => SetSetting(ref showSwitches, value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether the owner's switches only show their state.
    /// </summary>
    public bool ReadOnlySwitches
    {
        get => readOnlySwitches;
        set => SetSetting(ref readOnlySwitches, value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether each row has a line that folds open with the content switches (<see cref="ContentSwitches"/>), when there are some. <see langword="true"/> by default.
    /// </summary>
    public bool ShowContent
    {
        get => showContent;
        set => SetSetting(ref showContent, value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether the content switches only show their state; the line still folds open.
    /// </summary>
    public bool ReadOnlyContent
    {
        get => readOnlyContent;
        set => SetSetting(ref readOnlyContent, value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether the name filter is shown above the rows. <see langword="true"/> by default.
    /// </summary>
    public bool ShowFilter
    {
        get => showFilter;
        set => SetSetting(ref showFilter, value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether the summary ("12 of 140 shown") is shown above the rows. <see langword="true"/> by default.
    /// </summary>
    public bool ShowSummary
    {
        get => showSummary;
        set => SetSetting(ref showSummary, value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether nothing that changes the layers can be changed: the name, the lock, the
    /// elevation, the color and the order are fixed (the grip is hidden), whatever their own read-only settings say.
    /// The eye, Show all / Hide all and the switches keep working; make them read-only with their own settings.
    /// </summary>
    public bool IsReadOnly
    {
        get => isReadOnly;
        set => SetSetting(ref isReadOnly, value);
    }

    /// <summary>
    /// Gets or sets what a row's lock (<see cref="LayersPanelLayer.IsLocked"/>) freezes on the row: the parts of a locked
    /// layer that can't be changed on the panel. <see cref="LayerParts.None"/> by default: the lock is the owner's, for
    /// the layer's content, and a locked row can be changed like any other. With <see cref="LayerParts.Order"/> or
    /// <see cref="LayerParts.Elevation"/>, a move that would give a locked layer another place or elevation is refused,
    /// also a move of another layer past it.
    /// </summary>
    public LayerParts LockedParts
    {
        get => lockedParts;
        set
        {
            if (lockedParts == value)
            {
                return;
            }

            lockedParts = value;
            RaisePropertyChanged();
            RaiseSettings();
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether each row shows the layer's color (<see cref="LayersPanelLayer.Color"/>)
    /// as a small square just before the name, with a tooltip that names it.
    /// </summary>
    public bool ShowColor
    {
        get => showColor;
        set => SetSetting(ref showColor, value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether the color is only shown: no picker, no "No color".
    /// </summary>
    public bool ReadOnlyColor
    {
        get => readOnlyColor;
        set => SetSetting(ref readOnlyColor, value);
    }

    /// <summary>
    /// Gets or sets the color a layer without a color of its own is drawn in, such as the drawing's color: the square
    /// of such a layer is an outline in it, its tooltip names it, and the picker starts from it.
    /// <see langword="null"/> by default.
    /// </summary>
    public Color? DefaultColor
    {
        get => defaultColor;
        set
        {
            if (Nullable.Equals(defaultColor, value))
            {
                return;
            }

            defaultColor = value;
            RaisePropertyChanged();
            RaiseRows();
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether a layer's color can be taken away (right-click, "No color", or Delete on
    /// the square). <see langword="true"/> by default; <see langword="false"/> when every layer must have a color.
    /// </summary>
    public bool AllowNoColor
    {
        get => allowNoColor;
        set
        {
            if (allowNoColor == value)
            {
                return;
            }

            allowNoColor = value;
            RaisePropertyChanged();
            RaiseRows();
            RaiseCanExecuteChanged();
        }
    }

    /// <summary>
    /// Gets or sets the owner's color picker: the layer in (its name and its color), the new color out
    /// (<see langword="null"/> when cancelled). Without one, <see cref="DialogService"/> picks, or else Atc's color
    /// picker where <see cref="DialogMode"/> says.
    /// </summary>
    public Func<LayersPanelLayer, Task<Color?>>? AskColor { get; set; }

    /// <summary>
    /// Gets or sets the app's dialog service for the color picker (<see cref="IDialogService.ShowColorPicker"/>), such
    /// as an <see cref="InWindowDialogService"/> it already has; used when there is no <see cref="AskColor"/>.
    /// </summary>
    public IDialogService? DialogService { get; set; }

    /// <summary>
    /// Gets or sets where Atc's color picker is shown when there is neither <see cref="AskColor"/> nor
    /// <see cref="DialogService"/>. <see cref="LayersPanelDialogMode.Autodetect"/> by default.
    /// </summary>
    public LayersPanelDialogMode DialogMode
    {
        get => dialogMode;
        set
        {
            if (dialogMode == value)
            {
                return;
            }

            dialogMode = value;
            RaisePropertyChanged();
        }
    }

    /// <summary>
    /// Gets or sets the owner's switches on each row (see <see cref="ShowSwitches"/>), in the order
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
    /// Gets or sets the switches on each row's fold-open line (see <see cref="ShowContent"/>): one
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
    /// Gets a value indicating whether rows have their eye (<see cref="ShowVisibility"/>).
    /// </summary>
    public bool HasVisibility
        => showVisibility;

    /// <summary>
    /// Gets a value indicating whether the eye can be clicked to show or hide a layer.
    /// </summary>
    public bool CanChangeVisibility
        => showVisibility && !readOnlyVisibility;

    /// <summary>
    /// Gets a value indicating whether Show all and Hide all are shown.
    /// </summary>
    public bool HasVisibilityButtons
        => showVisibilityButtons && CanChangeVisibility;

    /// <summary>
    /// Gets a value indicating whether rows can be renamed.
    /// </summary>
    public bool CanRename
        => !readOnlyName && !isReadOnly;

    /// <summary>
    /// Gets a value indicating whether rows have a lock switch.
    /// </summary>
    public bool HasLock
        => showLock;

    /// <summary>
    /// Gets a value indicating whether the lock can be clicked to lock or unlock a layer.
    /// </summary>
    public bool CanChangeLock
        => showLock && !readOnlyLock && !isReadOnly;

    /// <summary>
    /// Gets a value indicating whether rows show their elevation.
    /// </summary>
    public bool HasElevation
        => showElevation;

    /// <summary>
    /// Gets a value indicating whether a row's elevation can be clicked to change it.
    /// </summary>
    public bool CanChangeElevation
        => showElevation && !readOnlyElevation && !isReadOnly;

    /// <summary>
    /// Gets a value indicating whether rows have a grip to drag them and Alt+Up / Alt+Down move them.
    /// </summary>
    public bool HasReorder
        => showReorder && !isReadOnly;

    /// <summary>
    /// Gets a value indicating whether rows can be moved now: the panel reorders and no filter is on.
    /// </summary>
    public bool CanReorder
        => HasReorder && !IsFiltered;

    /// <summary>
    /// Gets a value indicating whether rows show the owner's switches (and there are some).
    /// </summary>
    public bool HasSwitches
        => showSwitches && switches.Count > 0;

    /// <summary>
    /// Gets a value indicating whether the owner's switches can be clicked.
    /// </summary>
    public bool CanChangeSwitches
        => HasSwitches && !readOnlySwitches;

    /// <summary>
    /// Gets a value indicating whether rows have a content line (and there are content switches).
    /// </summary>
    public bool HasContent
        => showContent && contentSwitches.Count > 0;

    /// <summary>
    /// Gets a value indicating whether the content switches can be clicked.
    /// </summary>
    public bool CanChangeContent
        => HasContent && !readOnlyContent;

    /// <summary>
    /// Gets a value indicating whether rows show the layer's color.
    /// </summary>
    public bool HasColor
        => showColor;

    /// <summary>
    /// Gets a value indicating whether a layer's color can be chosen or taken away.
    /// </summary>
    public bool CanChangeColor
        => showColor && !readOnlyColor && !isReadOnly;

    /// <summary>
    /// Gets a value indicating whether the name filter is shown.
    /// </summary>
    public bool HasFilter
        => showFilter;

    /// <summary>
    /// Gets a value indicating whether the summary is shown.
    /// </summary>
    public bool HasSummary
        => showSummary;

    /// <summary>
    /// Gets the command that shows every listed layer; it can run when one of them is hidden.
    /// </summary>
    public IRelayCommand ShowAllCommand
        => field ??= new RelayCommand(() => SetAllShown(isShown: true), () => CanChangeVisibility && ListedLayers().Any(x => !x.IsShown));

    /// <summary>
    /// Gets the command that hides every listed layer; it can run when one of them is shown.
    /// </summary>
    public IRelayCommand HideAllCommand
        => field ??= new RelayCommand(() => SetAllShown(isShown: false), () => CanChangeVisibility && ListedLayers().Any(x => x.IsShown));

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
    /// (<see cref="LayerOrdering.Move"/>). Nothing happens while moving is not possible (<see cref="CanReorder"/>), or
    /// when the move would give a locked layer another place or elevation that its lock freezes (<see cref="LockedParts"/>).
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

        if (!CanMove(fromTop, toTop) ||
            MovedOrNull(fromTop, toTop) is not { } moved)
        {
            return;
        }

        var item = Layers[fromTop];
        Show(moved);
        SelectedLayer = item;
        LayersReordered?.Invoke(this, new LayersPanelEventArgs(moved));
    }

    /// <summary>
    /// Gets or sets the color picker of the view showing this view model: it knows the window, so it can show Atc's
    /// picker as a dialog box or in the window (<see cref="DialogMode"/>).
    /// </summary>
    internal Func<LayersPanelLayer, Task<Color?>>? ViewColorPicker { get; set; }

    /// <summary>
    /// Asks for a new color for a layer: <see cref="AskColor"/>, else <see cref="DialogService"/>, else the view's
    /// picker, else Atc's picker as a dialog box.
    /// </summary>
    /// <param name="layer">The layer.</param>
    /// <returns>The new color, or <see langword="null"/> when cancelled.</returns>
    internal Task<Color?> PickColorAsync(LayersPanelLayer layer)
    {
        if (AskColor is { } askColor)
        {
            return askColor(layer);
        }

        if (DialogService is { } dialogService)
        {
            return dialogService.ShowColorPicker(ColorPickerTitle(layer), layer.Color ?? defaultColor);
        }

        return ViewColorPicker is { } viewColorPicker
            ? viewColorPicker(layer)
            : new Dialogs.DialogService().ShowColorPicker(ColorPickerTitle(layer), layer.Color ?? defaultColor);
    }

    /// <summary>
    /// Gets the title of the color picker for a layer: "Color of" and its name, in the app's language.
    /// </summary>
    /// <param name="layer">The layer.</param>
    /// <returns>The title.</returns>
    internal static string ColorPickerTitle(LayersPanelLayer layer)
        => string.Format(CultureInfo.CurrentCulture, Resources.Miscellaneous.LayerColorOf1, layer.Name);

    /// <summary>
    /// Gets a value indicating whether a part of a layer is frozen by its lock (<see cref="LockedParts"/>).
    /// </summary>
    /// <param name="layer">The layer.</param>
    /// <param name="part">The part.</param>
    /// <returns><see langword="true"/> when the layer is locked and its lock freezes the part.</returns>
    internal bool IsFrozen(
        LayersPanelLayer layer,
        LayerParts part)
        => layer.IsLocked && (lockedParts & part) != LayerParts.None;

    /// <summary>
    /// Gets a value indicating whether a row can be moved from one place to another now: the panel reorders
    /// (<see cref="CanReorder"/>), and the move gives no locked layer another place or elevation its lock freezes.
    /// </summary>
    /// <param name="fromTop">Where the row is now, counted from the top.</param>
    /// <param name="toTop">Where it goes, counted from the top.</param>
    /// <returns><see langword="true"/> when the move can be made.</returns>
    internal bool CanMove(
        int fromTop,
        int toTop)
    {
        var count = Layers.Count;

        if (!CanReorder ||
            fromTop == toTop ||
            fromTop < 0 ||
            toTop < 0 ||
            fromTop >= count ||
            toTop >= count)
        {
            return false;
        }

        return (lockedParts & (LayerParts.Order | LayerParts.Elevation)) == LayerParts.None ||
               !Layers.Any(x => x.IsLocked) ||
               MovedOrNull(fromTop, toTop) is not null;
    }

    /// <summary>
    /// Gets a value indicating whether a row can be moved now: rows can be moved (<see cref="CanReorder"/>), and while a
    /// lock freezes a place or an elevation (<see cref="LockedParts"/>), one place up or down is a move that can be made
    /// (<see cref="CanMove(int, int)"/>).
    /// </summary>
    /// <param name="row">The row.</param>
    /// <returns><see langword="true"/> when the row can be moved.</returns>
    internal bool CanMoveRow(LayersPanelItem row)
    {
        if (!CanReorder)
        {
            return false;
        }

        if ((lockedParts & (LayerParts.Order | LayerParts.Elevation)) == LayerParts.None ||
            !Layers.Any(x => x.IsLocked))
        {
            return true;
        }

        var index = Layers.IndexOf(row);
        return index >= 0 &&
               (CanMove(index, index - 1) || CanMove(index, index + 1));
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

    /// <summary>
    /// A number in the current culture; a unit after it (letters, spaces) is left out.
    /// </summary>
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
        if (!CanChangeVisibility)
        {
            return;
        }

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
        if (selectedLayer is null)
        {
            return false;
        }

        var index = Layers.IndexOf(selectedLayer);
        return index >= 0 && CanMove(index, index + step);
    }

    /// <summary>
    /// The layers after a move, bottom first; null when the move would give a locked layer another place or elevation
    /// that its lock freezes.
    /// </summary>
    private IReadOnlyList<LayersPanelLayer>? MovedOrNull(
        int fromTop,
        int toTop)
    {
        var count = Layers.Count;
        var before = GetBottomFirst();
        var moved = LayerOrdering.Move(before, count - 1 - fromTop, count - 1 - toTop);
        var places = new Dictionary<string, int>(StringComparer.Ordinal);

        for (var i = 0; i < before.Count; i++)
        {
            places[before[i].Id] = i;
        }

        for (var i = 0; i < moved.Count; i++)
        {
            var layer = moved[i];

            if (!layer.IsLocked)
            {
                continue;
            }

            var was = places[layer.Id];

            if ((IsFrozen(layer, LayerParts.Order) && was != i) ||
                (IsFrozen(layer, LayerParts.Elevation) && !EqualityComparer<double>.Default.Equals(before[was].Elevation, layer.Elevation)))
            {
                return null;
            }
        }

        return moved;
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
        RaisePropertyChanged(nameof(CanChangeSwitches));
        RaisePropertyChanged(nameof(HasContent));
        RaisePropertyChanged(nameof(CanChangeContent));

        foreach (var item in Layers)
        {
            item.RebuildSwitches();
        }
    }

    private void SetSetting(
        ref bool setting,
        bool value,
        [CallerMemberName] string? propertyName = null)
    {
        if (setting == value)
        {
            return;
        }

        setting = value;
        RaisePropertyChanged(propertyName);
        RaiseSettings();
    }

    /// <summary>
    /// Every value the settings decide, then the edits that can't go on: a name or an elevation being typed when it
    /// can no longer be changed is dropped, not kept.
    /// </summary>
    private void RaiseSettings()
    {
        RaisePropertyChanged(nameof(HasVisibility));
        RaisePropertyChanged(nameof(CanChangeVisibility));
        RaisePropertyChanged(nameof(HasVisibilityButtons));
        RaisePropertyChanged(nameof(CanRename));
        RaisePropertyChanged(nameof(HasLock));
        RaisePropertyChanged(nameof(CanChangeLock));
        RaisePropertyChanged(nameof(HasElevation));
        RaisePropertyChanged(nameof(CanChangeElevation));
        RaisePropertyChanged(nameof(HasReorder));
        RaisePropertyChanged(nameof(CanReorder));
        RaisePropertyChanged(nameof(HasSwitches));
        RaisePropertyChanged(nameof(CanChangeSwitches));
        RaisePropertyChanged(nameof(HasContent));
        RaisePropertyChanged(nameof(CanChangeContent));
        RaisePropertyChanged(nameof(HasFilter));
        RaisePropertyChanged(nameof(HasSummary));
        RaisePropertyChanged(nameof(HasColor));
        RaisePropertyChanged(nameof(CanChangeColor));

        foreach (var item in Layers)
        {
            item.RaiseAll();

            if (!item.CanRename)
            {
                item.CancelRename();
            }

            if (!item.CanChangeElevation)
            {
                item.CancelElevation();
            }
        }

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