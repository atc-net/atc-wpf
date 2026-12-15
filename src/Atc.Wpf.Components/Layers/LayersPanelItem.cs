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
    private bool isPickingColor;
    private bool? shownCanMove;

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
    /// Gets the automation id of the color square: <see cref="AutomationId"/> followed by <c>_Color</c>.
    /// </summary>
    public string ColorAutomationId
        => AutomationId + "_Color";

    /// <summary>
    /// Gets the layer's color, or <see langword="null"/> when it has none of its own.
    /// </summary>
    public Color? Color
        => layer.Color;

    /// <summary>
    /// Gets the fill of the color square: the layer's color, or <see langword="null"/> when it has none of its own.
    /// </summary>
    public Brush? ColorBrush
        => layer.Color is { } color
            ? Frozen(color)
            : null;

    /// <summary>
    /// Gets a value indicating whether the layer's color lets what is under it show through, so the square shows it
    /// over a checkerboard.
    /// </summary>
    public bool IsColorSeeThrough
        => layer.Color is { A: < byte.MaxValue };

    /// <summary>
    /// Gets the outline of the color square of a layer without a color of its own: the
    /// <see cref="LayersPanelViewModel.DefaultColor"/>, or <see langword="null"/> for the theme's text color.
    /// </summary>
    public Brush? OutlineBrush
        => layer.Color is null && Panel.DefaultColor is { } fallback
            ? Frozen(fallback)
            : null;

    /// <summary>
    /// Gets the color square's tooltip and screen-reader name in the app's language: the color's name and hex value,
    /// "No color", or the default color the layer uses; when it can be changed, how.
    /// </summary>
    public string ColorText
    {
        get
        {
            var culture = CultureManager.UiCulture;
            var text = layer.Color is { } color
                ? string.Format(culture, Resources.Miscellaneous.LayerColor1, Describe(color, culture))
                : Panel.DefaultColor is { } fallback
                    ? string.Format(culture, Resources.Miscellaneous.LayerNoOwnColor1, Describe(fallback, culture))
                    : Resources.Miscellaneous.LayerNoColor;

            if (!CanChangeColor)
            {
                return text;
            }

            text += Environment.NewLine + Resources.Miscellaneous.ClickToChooseLayerColor;

            return CanRemoveColor()
                ? text + Environment.NewLine + Resources.Miscellaneous.DeleteForNoLayerColor
                : text;
        }
    }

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
    /// Gets or sets a value indicating whether the layer is shown. Setting it changes the layer and tells the owner,
    /// unless the eye can't be changed (<see cref="LayersPanelViewModel.CanChangeVisibility"/>).
    /// </summary>
    public bool IsShown
    {
        get => layer.IsShown;
        set => ChangeOrRefuse(Panel.CanChangeVisibility, layer with { IsShown = value });
    }

    /// <summary>
    /// Gets or sets a value indicating whether the layer is locked. Setting it changes the layer and tells the owner,
    /// unless the lock can't be changed (<see cref="LayersPanelViewModel.CanChangeLock"/>).
    /// </summary>
    public bool IsLocked
    {
        get => layer.IsLocked;
        set => ChangeOrRefuse(Panel.CanChangeLock, layer with { IsLocked = value });
    }

    /// <summary>
    /// Gets a value indicating whether the name can be changed on this row: names can be changed
    /// (<see cref="LayersPanelViewModel.CanRename"/>), and the row's lock does not freeze it
    /// (<see cref="LayersPanelViewModel.LockedParts"/>).
    /// </summary>
    public bool CanRename
        => Panel.CanRename && !Panel.IsFrozen(layer, LayerParts.Name);

    /// <summary>
    /// Gets a value indicating whether the color can be chosen or taken away on this row: colors can be changed
    /// (<see cref="LayersPanelViewModel.CanChangeColor"/>), and the row's lock does not freeze it
    /// (<see cref="LayersPanelViewModel.LockedParts"/>).
    /// </summary>
    public bool CanChangeColor
        => Panel.CanChangeColor && !Panel.IsFrozen(layer, LayerParts.Color);

    /// <summary>
    /// Gets a value indicating whether the elevation can be changed on this row: the panel edits elevations
    /// (<see cref="LayersPanelViewModel.CanChangeElevation"/>), and the row's lock does not freeze it
    /// (<see cref="LayersPanelViewModel.LockedParts"/>).
    /// </summary>
    public bool CanChangeElevation
        => Panel.CanChangeElevation && !Panel.IsFrozen(layer, LayerParts.Elevation);

    /// <summary>
    /// Gets a value indicating whether the row can be moved now, one place up or down: rows can be moved
    /// (<see cref="LayersPanelViewModel.CanReorder"/>), and the move gives no locked layer another place or elevation
    /// that its lock freezes (<see cref="LayersPanelViewModel.LockedParts"/>).
    /// </summary>
    public bool CanMove
        => Panel.CanMoveRow(this);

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
    /// or else on the row. It can run when the name can be changed on this row (<see cref="CanRename"/>).
    /// </summary>
    public IRelayCommand RenameCommand
        => field ??= new RelayCommand(Rename, () => CanRename);

    /// <summary>
    /// Gets the command that changes the elevation: with the owner's dialog
    /// (<see cref="LayersPanelViewModel.AskElevation"/>), or else on the row. It can run when the elevation can be
    /// changed on this row (<see cref="CanChangeElevation"/>).
    /// </summary>
    public IRelayCommand EditElevationCommand
        => field ??= new RelayCommand(EditElevation, () => CanChangeElevation);

    /// <summary>
    /// Gets the command that asks for a new color (<see cref="LayersPanelViewModel.AskColor"/>, the app's dialog
    /// service, or Atc's color picker). It can run when the color can be changed on this row
    /// (<see cref="CanChangeColor"/>) and no picker of this row is open.
    /// </summary>
    public IRelayCommandAsync ChooseColorCommand
        => field ??= new RelayCommandAsync(ChooseColorAsync, () => CanChangeColor && !isPickingColor);

    /// <summary>
    /// Gets the command that takes the layer's color away. It can run when the layer has a color, the color can be
    /// changed on this row (<see cref="CanChangeColor"/>), and the owner allows a layer without one
    /// (<see cref="LayersPanelViewModel.AllowNoColor"/>).
    /// </summary>
    public IRelayCommand RemoveColorCommand
        => field ??= new RelayCommand(RemoveColor, CanRemoveColor);

    /// <summary>
    /// Starts editing the name on the row, such as for a layer just added; <see cref="EditedName"/> starts as the name.
    /// Nothing happens when the name can't be changed on this row (<see cref="CanRename"/>).
    /// </summary>
    public void BeginRename()
    {
        if (!CanRename)
        {
            return;
        }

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
    /// Starts editing the elevation on the row; <see cref="EditedElevation"/> starts as the shown elevation. Nothing
    /// happens when the elevation can't be changed on this row (<see cref="CanChangeElevation"/>).
    /// </summary>
    public void BeginEditElevation()
    {
        if (!CanChangeElevation)
        {
            return;
        }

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

        var wasLocked = layer.IsLocked;
        layer = value;
        RaiseAll();

        if (wasLocked == value.IsLocked)
        {
            return;
        }

        // A lock that came on ends the edits it freezes.
        if (!CanRename)
        {
            CancelRename();
        }

        if (!CanChangeElevation)
        {
            CancelElevation();
        }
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
        RaisePropertyChanged(nameof(ColorAutomationId));
        RaisePropertyChanged(nameof(Color));
        RaisePropertyChanged(nameof(ColorText));
        RaisePropertyChanged(nameof(ColorBrush));
        RaisePropertyChanged(nameof(IsColorSeeThrough));
        RaisePropertyChanged(nameof(OutlineBrush));
        RaisePropertyChanged(nameof(Elevation));
        RaisePropertyChanged(nameof(ElevationText));
        RaisePropertyChanged(nameof(IsShown));
        RaisePropertyChanged(nameof(IsLocked));
        RaisePropertyChanged(nameof(CanRename));
        RaisePropertyChanged(nameof(CanChangeColor));
        RaisePropertyChanged(nameof(CanChangeElevation));
        RaiseCanMove();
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
    /// Raises CanExecuteChanged of the row's commands, and <see cref="CanMove"/> when it changed: it follows the other
    /// layers too.
    /// </summary>
    internal void RaiseCanExecuteChanged()
    {
        if (shownCanMove != CanMove)
        {
            RaiseCanMove();
        }

        RenameCommand.RaiseCanExecuteChanged();
        EditElevationCommand.RaiseCanExecuteChanged();
        ChooseColorCommand.RaiseCanExecuteChanged();
        RemoveColorCommand.RaiseCanExecuteChanged();
    }

    /// <summary>
    /// Turns one of the owner's switches or content switches on or off on this layer, when it can be changed.
    /// </summary>
    /// <param name="key">The switch's key.</param>
    /// <param name="isContent">Whether it is a content switch (on means the content is shown).</param>
    /// <param name="isOn">Whether it is to be on.</param>
    /// <returns><see langword="true"/> when the layer changed.</returns>
    internal bool SetSwitch(
        string key,
        bool isContent,
        bool isOn)
        => (isContent ? Panel.CanChangeContent : Panel.CanChangeSwitches) &&
           Change(isContent
               ? layer with { HiddenContent = LayersPanelLayer.With(layer.HiddenContent, key, isIn: !isOn) }
               : layer with { SwitchesOn = LayersPanelLayer.With(layer.SwitchesOn, key, isIn: isOn) });

    /// <summary>
    /// A part that can't be changed keeps the layer as it is, and says so again, so a switch bound to it (also one
    /// toggled through UI Automation) flips back.
    /// </summary>
    private void ChangeOrRefuse(
        bool canChange,
        LayersPanelLayer value,
        [CallerMemberName] string? propertyName = null)
    {
        if (canChange)
        {
            Change(value);
        }
        else
        {
            RaisePropertyChanged(propertyName);
        }
    }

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

    /// <summary>
    /// A color by its name and hex value, or the hex value alone; with the alpha only when it is not opaque.
    /// </summary>
    private static string Describe(
        Color color,
        CultureInfo culture)
    {
        var hex = color.A == byte.MaxValue
            ? $"#{color.R:X2}{color.G:X2}{color.B:X2}"
            : $"#{color.A:X2}{color.R:X2}{color.G:X2}{color.B:X2}";

        return color.GetColorName(culture) is { Length: > 0 } name
            ? $"{name} ({hex})"
            : hex;
    }

    private static SolidColorBrush Frozen(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }

    private void RaiseCanMove()
    {
        shownCanMove = CanMove;
        RaisePropertyChanged(nameof(CanMove));
    }

    private bool CanRemoveColor()
        => CanChangeColor && Panel.AllowNoColor && layer.Color is not null;

    private void RemoveColor()
    {
        if (CanRemoveColor())
        {
            Change(layer with { Color = null });
        }
    }

    /// <summary>
    /// The answer is put on the layer as it is when the picker closes: the owner may have handed it back meanwhile.
    /// </summary>
    private async Task ChooseColorAsync()
    {
        if (isPickingColor || !CanChangeColor)
        {
            return;
        }

        isPickingColor = true;
        ChooseColorCommand.RaiseCanExecuteChanged();

        try
        {
            Color? picked;

            try
            {
                picked = await Panel.PickColorAsync(layer).ConfigureAwait(true);
            }
            catch (OperationCanceledException)
            {
                // The picker closed with its panel (a dialog box closed under it): no new color.
                picked = null;
            }

            // Only for a layer the owner still has, and while its color can be changed (it may have been locked).
            if (picked is { } color &&
                CanChangeColor &&
                Panel.Layers.Contains(this))
            {
                Change(layer with { Color = color });
            }
        }
        finally
        {
            isPickingColor = false;
            ChooseColorCommand.RaiseCanExecuteChanged();
        }
    }

    private void Rename()
    {
        if (!CanRename)
        {
            return;
        }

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
        if (!CanChangeElevation)
        {
            return;
        }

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