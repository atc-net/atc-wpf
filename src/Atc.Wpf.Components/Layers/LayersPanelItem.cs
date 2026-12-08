namespace Atc.Wpf.Components.Layers;

/// <summary>
/// One row of a <see cref="LayersPanel"/>: a layer with switches that change it at once (the panel tells its owner),
/// whether its content line is folded open, and its name and elevation being edited in place.
/// </summary>
public sealed class LayersPanelItem : ViewModelBase
{
    private LayersPanelLayer layer;
    private IReadOnlyList<LayersPanelSwitchItem> switches = [];
    private IReadOnlyList<LayersPanelSwitchItem> contentSwitches = [];
    private bool isExpanded;
    private bool isRenaming;
    private string editedName = string.Empty;
    private bool isEditingElevation;
    private string editedElevation = string.Empty;
    private bool hasElevationError;

    /// <summary>
    /// Initializes a new instance of the <see cref="LayersPanelItem"/> class.
    /// </summary>
    /// <param name="panel">The panel.</param>
    /// <param name="layer">The layer.</param>
    internal LayersPanelItem(
        LayersPanelViewModel panel,
        LayersPanelLayer layer)
    {
        Panel = panel;
        this.layer = layer;
        RebuildSwitches();
    }

    /// <summary>
    /// Gets the panel the row is on: what its rows show (<see cref="LayersPanelViewModel.HasLock"/>, …).
    /// </summary>
    public LayersPanelViewModel Panel { get; }

    /// <summary>
    /// Gets the layer as it is now.
    /// </summary>
    public LayersPanelLayer Layer
        => layer;

    /// <summary>
    /// Gets the layer's id.
    /// </summary>
    public string Id
        => layer.Id;

    /// <summary>
    /// Gets the layer's name.
    /// </summary>
    public string Name
        => layer.Name;

    /// <summary>
    /// Gets the owner's own object for the row (see <see cref="LayersPanelLayer.Tag"/>).
    /// </summary>
    public object? Tag
        => layer.Tag;

    /// <summary>
    /// Gets the automation id of the row, for UI tests: the panel's prefix and the layer id, such as <c>Layer_1</c>.
    /// </summary>
    public string AutomationId
        => Panel.AutomationIdPrefix + layer.Id;

    /// <summary>
    /// Gets the automation id of the row's show/hide switch: the row's and <c>_Shown</c>.
    /// </summary>
    public string ShownAutomationId
        => AutomationId + "_Shown";

    /// <summary>
    /// Gets the automation id of the row's lock switch: the row's and <c>_Locked</c>.
    /// </summary>
    public string LockedAutomationId
        => AutomationId + "_Locked";

    /// <summary>
    /// Gets the automation id of the row's pencil: the row's and <c>_Rename</c>; the name box is the row's and <c>_Name</c>.
    /// </summary>
    public string RenameAutomationId
        => AutomationId + "_Rename";

    /// <summary>
    /// Gets the automation id of the box the name is edited in: the row's and <c>_Name</c>.
    /// </summary>
    public string NameAutomationId
        => AutomationId + "_Name";

    /// <summary>
    /// Gets the automation id of the row's elevation: the row's and <c>_Elevation</c>.
    /// </summary>
    public string ElevationAutomationId
        => AutomationId + "_Elevation";

    /// <summary>
    /// Gets the automation id of the switch that folds the content line open: the row's and <c>_Content</c>.
    /// </summary>
    public string ContentAutomationId
        => AutomationId + "_Content";

    /// <summary>
    /// Gets the automation id of the grip that drags the row: the row's and <c>_Grip</c>.
    /// </summary>
    public string GripAutomationId
        => AutomationId + "_Grip";

    /// <summary>
    /// Gets the layer's elevation, in the owner's unit.
    /// </summary>
    public double Elevation
        => layer.Elevation;

    /// <summary>
    /// Gets the layer's elevation as the panel shows it (<see cref="LayersPanelViewModel.FormatElevation"/>).
    /// </summary>
    public string ElevationText
        => Panel.FormatElevation(layer.Elevation);

    /// <summary>
    /// Gets or sets a value indicating whether the layer is shown. Setting it changes the layer and tells the owner.
    /// </summary>
    public bool IsShown
    {
        get => layer.IsShown;
        set => Change(layer with { IsShown = value });
    }

    /// <summary>
    /// Gets or sets a value indicating whether the layer is locked. Setting it changes the layer and tells the owner.
    /// </summary>
    public bool IsLocked
    {
        get => layer.IsLocked;
        set => Change(layer with { IsLocked = value });
    }

    /// <summary>
    /// Gets the owner's switches on this row, in the order of <see cref="LayersPanelViewModel.Switches"/>.
    /// </summary>
    public IReadOnlyList<LayersPanelSwitchItem> Switches
        => switches;

    /// <summary>
    /// Gets the content switches on this row's fold-open line, in the order of
    /// <see cref="LayersPanelViewModel.ContentSwitches"/>.
    /// </summary>
    public IReadOnlyList<LayersPanelSwitchItem> ContentSwitches
        => contentSwitches;

    /// <summary>
    /// Gets a value indicating whether some of the content the panel offers is hidden on this layer: the folded row
    /// hints at it.
    /// </summary>
    public bool HasHiddenContent
        => contentSwitches.Any(x => !x.IsOn);

    /// <summary>
    /// Gets what a screen reader says about the row besides its name: hidden, locked, both, or empty.
    /// </summary>
    public string Status
    {
        get
        {
            var hidden = layer.IsShown ? null : Resources.Miscellaneous.LayerHidden;
            var locked = layer.IsLocked ? Resources.Miscellaneous.LayerLocked : null;

            return (hidden, locked) switch
            {
                (null, null) => string.Empty,
                (not null, null) => hidden,
                (null, not null) => locked,
                _ => hidden + ", " + locked,
            };
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether the row's content line is folded open.
    /// </summary>
    public bool IsExpanded
    {
        get => isExpanded;
        set
        {
            if (isExpanded == value)
            {
                return;
            }

            isExpanded = value;
            RaisePropertyChanged();
        }
    }

    /// <summary>
    /// Gets a value indicating whether the name is being edited on the row.
    /// </summary>
    public bool IsRenaming
    {
        get => isRenaming;
        private set
        {
            if (isRenaming == value)
            {
                return;
            }

            isRenaming = value;
            RaisePropertyChanged();
        }
    }

    /// <summary>
    /// Gets or sets the name as it is being typed, while <see cref="IsRenaming"/>.
    /// </summary>
    public string EditedName
    {
        get => editedName;
        set
        {
            value ??= string.Empty;

            if (string.Equals(editedName, value, StringComparison.Ordinal))
            {
                return;
            }

            editedName = value;
            RaisePropertyChanged();
        }
    }

    /// <summary>
    /// Gets a value indicating whether the elevation is being edited on the row.
    /// </summary>
    public bool IsEditingElevation
    {
        get => isEditingElevation;
        private set
        {
            if (isEditingElevation == value)
            {
                return;
            }

            isEditingElevation = value;
            RaisePropertyChanged();
        }
    }

    /// <summary>
    /// Gets or sets the elevation as it is being typed, while <see cref="IsEditingElevation"/>.
    /// </summary>
    public string EditedElevation
    {
        get => editedElevation;
        set
        {
            value ??= string.Empty;

            if (string.Equals(editedElevation, value, StringComparison.Ordinal))
            {
                return;
            }

            editedElevation = value;
            RaisePropertyChanged();
            HasElevationError = false;
        }
    }

    /// <summary>
    /// Gets a value indicating whether the typed elevation is not a number the panel can read.
    /// </summary>
    public bool HasElevationError
    {
        get => hasElevationError;
        private set
        {
            if (hasElevationError == value)
            {
                return;
            }

            hasElevationError = value;
            RaisePropertyChanged();
        }
    }

    /// <summary>
    /// Gets the command that renames the layer: with the owner's dialog (<see cref="LayersPanelViewModel.AskName"/>),
    /// or else on the row. It can run when the panel renames (<see cref="LayersPanelFeatures.Rename"/>).
    /// </summary>
    public IRelayCommand RenameCommand
        => field ??= new RelayCommand(Rename, () => Panel.HasRename);

    /// <summary>
    /// Gets the command that changes the elevation: with the owner's dialog
    /// (<see cref="LayersPanelViewModel.AskElevation"/>), or else on the row. It can run when the panel edits
    /// elevations (<see cref="LayersPanelFeatures.EditElevation"/>).
    /// </summary>
    public IRelayCommand EditElevationCommand
        => field ??= new RelayCommand(EditElevation, () => Panel.HasEditElevation);

    /// <summary>
    /// Starts editing the name on the row, such as for a layer just added; <see cref="EditedName"/> starts as the name.
    /// </summary>
    public void BeginRename()
    {
        CancelElevation();
        EditedName = layer.Name;
        IsRenaming = true;
    }

    /// <summary>
    /// Ends editing the name and keeps the typed one (trimmed) when it is not empty.
    /// </summary>
    /// <returns><see langword="true"/> when the name changed.</returns>
    public bool CommitRename()
    {
        if (!isRenaming)
        {
            return false;
        }

        IsRenaming = false;
        var name = editedName.Trim();
        return name.Length > 0 && Change(layer with { Name = name });
    }

    /// <summary>
    /// Ends editing the name and keeps the old one.
    /// </summary>
    public void CancelRename()
        => IsRenaming = false;

    /// <summary>
    /// Starts editing the elevation on the row; <see cref="EditedElevation"/> starts as the shown elevation.
    /// </summary>
    public void BeginEditElevation()
    {
        CancelRename();
        EditedElevation = ElevationText;
        HasElevationError = false;
        IsEditingElevation = true;
    }

    /// <summary>
    /// Ends editing the elevation when the typed text is a number (<see cref="LayersPanelViewModel.ParseElevation"/>);
    /// otherwise the editing goes on and <see cref="HasElevationError"/> is set.
    /// </summary>
    /// <returns><see langword="true"/> when the editing ended.</returns>
    public bool CommitElevation()
    {
        if (!isEditingElevation)
        {
            return false;
        }

        if (Panel.ParseElevation(editedElevation) is not { } value ||
            !double.IsFinite(value))
        {
            HasElevationError = true;
            return false;
        }

        IsEditingElevation = false;
        Change(layer with { Elevation = value });
        return true;
    }

    /// <summary>
    /// Ends editing the elevation and keeps the old one.
    /// </summary>
    public void CancelElevation()
    {
        HasElevationError = false;
        IsEditingElevation = false;
    }

    /// <summary>
    /// Shows the layer as the owner has it now.
    /// </summary>
    /// <param name="value">The layer.</param>
    internal void Update(LayersPanelLayer value)
    {
        if (value == layer)
        {
            return;
        }

        layer = value;
        RaiseAll();
    }

    /// <summary>
    /// Makes the switch rows again from the panel's switches.
    /// </summary>
    internal void RebuildSwitches()
    {
        switches = Panel.Switches.Select(x => new LayersPanelSwitchItem(this, x, isContent: false)).ToList();
        contentSwitches = Panel.ContentSwitches.Select(x => new LayersPanelSwitchItem(this, x, isContent: true)).ToList();
        RaisePropertyChanged(nameof(Switches));
        RaisePropertyChanged(nameof(ContentSwitches));
        RaisePropertyChanged(nameof(HasHiddenContent));
    }

    /// <summary>
    /// Raises every property that follows the layer or the panel's settings.
    /// </summary>
    internal void RaiseAll()
    {
        RaisePropertyChanged(nameof(Layer));
        RaisePropertyChanged(nameof(Id));
        RaisePropertyChanged(nameof(Name));
        RaisePropertyChanged(nameof(Tag));
        RaisePropertyChanged(nameof(AutomationId));
        RaisePropertyChanged(nameof(ShownAutomationId));
        RaisePropertyChanged(nameof(LockedAutomationId));
        RaisePropertyChanged(nameof(RenameAutomationId));
        RaisePropertyChanged(nameof(NameAutomationId));
        RaisePropertyChanged(nameof(ElevationAutomationId));
        RaisePropertyChanged(nameof(ContentAutomationId));
        RaisePropertyChanged(nameof(GripAutomationId));
        RaisePropertyChanged(nameof(Elevation));
        RaisePropertyChanged(nameof(ElevationText));
        RaisePropertyChanged(nameof(IsShown));
        RaisePropertyChanged(nameof(IsLocked));
        RaisePropertyChanged(nameof(HasHiddenContent));
        RaisePropertyChanged(nameof(Status));

        foreach (var item in switches)
        {
            item.RaiseAll();
        }

        foreach (var item in contentSwitches)
        {
            item.RaiseAll();
        }
    }

    /// <summary>
    /// Raises CanExecuteChanged of the row's commands.
    /// </summary>
    internal void RaiseCanExecuteChanged()
    {
        RenameCommand.RaiseCanExecuteChanged();
        EditElevationCommand.RaiseCanExecuteChanged();
    }

    /// <summary>
    /// Turns one of the owner's switches on or off on this layer.
    /// </summary>
    /// <param name="key">The switch's key.</param>
    /// <param name="isContent">Whether it is a content switch (on means the content is shown).</param>
    /// <param name="isOn">Whether the switch is on.</param>
    internal void SetSwitch(
        string key,
        bool isContent,
        bool isOn)
        => Change(isContent
            ? layer with { HiddenContent = LayersPanelLayer.With(layer.HiddenContent, key, isIn: !isOn) }
            : layer with { SwitchesOn = LayersPanelLayer.With(layer.SwitchesOn, key, isIn: isOn) });

    private bool Change(LayersPanelLayer value)
    {
        if (value == layer)
        {
            return false;
        }

        Update(value);
        Panel.OnChanged([value]);
        return true;
    }

    private void Rename()
    {
        if (Panel.AskName is not { } askName)
        {
            BeginRename();
            return;
        }

        var name = askName(layer.Name)?.Trim();

        if (!string.IsNullOrEmpty(name))
        {
            Change(layer with { Name = name });
        }
    }

    private void EditElevation()
    {
        if (Panel.AskElevation is not { } askElevation)
        {
            BeginEditElevation();
            return;
        }

        if (askElevation(layer.Elevation) is { } value &&
            double.IsFinite(value))
        {
            Change(layer with { Elevation = value });
        }
    }
}