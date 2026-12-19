# 🗂️ LayersPanel

The layers of a drawing in a list, as drawing programs have it: one row per layer, top first, with an eye to show or
hide it and its name, and what the owner turns on: the layer's color, a lock, the elevation, the owner's own
switches, a line that folds open with a switch per kind of content, and a grip to drag the layer up or down. Each
part can be shown or not, and shown without being changed.

## Overview

- **The panel never owns the layers.** It shows what the owner hands it (`Show`), makes a change on the row at once,
  and tells the owner (`LayersChanged`, `LayersReordered`), which puts it in its own model and its own undo stack and
  may hand the layers back. Rows of layers shown before (by id) are kept and moved into place, so the selection, the
  folded-open lines and the list's rows stay.
- **Show and ReadOnly per part**: `ShowXxx` says whether a part is there, `ReadOnlyXxx` whether it only shows its
  state (see the table below). A read-only toggle keeps its look and its tooltip, but a click, Space or UI Automation
  changes nothing; an edit that is open when its part turns read-only is cancelled. `IsReadOnly` is a view mode: the
  name, lock, elevation, color and order can't be changed, while the eye and the switches keep working.
- **What a lock freezes** (`LockedParts`): by default nothing on the row. The lock is the owner's, for the layer's
  content, and a locked row can be renamed, colored, given another elevation and moved like any other. The owner lists
  the parts a lock freezes (`LayerParts.Name`, `Color`, `Elevation`, `Order`): on a locked row the color square and the
  elevation are only shown, the pencil is dimmed (it stays, so the rows line up) and so is the grip of a row that can't
  move, and an edit that is open when the layer is locked is cancelled.
- **The layer's color** (`ShowColor`): a small square just before the name, with a tooltip that names the
  color and its hex value. A see-through color is drawn over a checkerboard, and a layer without a color of its own is
  an outline, so the square never disappears. Click it to choose a color; right-click it or press Delete for none.
- **The owner's switches**: `Switches` are on every row (such as "show the labels"), `ContentSwitches` on the line
  that folds open (such as "show the tracks", "show the signals"). Each is a `LayerSwitch`: a key and an
  `IconTogglePreset` with the on and off icons and labels, so they follow the app's language. A folded row hints with a
  dot when some of its content is hidden.
- **A narrow pane**: the name keeps at least 80 px. When a row is too narrow for that beside everything, the owner's
  switches and its own buttons (`RowExtrasTemplate`) go to a line under the name; the grip, the eye, the lock, the
  color, the pencil, the elevation and the fold-out stay on the name's line. Nothing is hidden and there is nothing to
  set.
- **A row, left to right**: the grip, the eye, the lock, the color, the name and its pencil, the owner's own buttons
  and switches, the elevation and the fold-out.
- **Moving**: drag a row by its grip; a line shows where it lands, the list scrolls near its edges and Escape puts it
  back. Alt+Up and Alt+Down move the selected layer, and the keyboard focus stays on it. The layers move, the
  elevations stay where they are (`LayerOrdering.Move`): in a building or a model railway the bottom layer stays at
  ground level. Moving is off while a filter is on.
- **Editing on the row**: F2, a double-click on the name or the pencil edits the name in place (Enter or clicking
  elsewhere keeps it, Escape does not); clicking the elevation edits it in place. An owner with dialogs of its own sets
  `AskName` and `AskElevation` instead.
- **Long lists**: a name filter with "No matches" over an empty list, Show all and Hide all for the listed rows, and
  "12 of 140 shown". The list is virtualized.
- **Screen readers and UI tests**: every row is named after its layer and says when it is hidden or locked; every
  switch has an automation id from the row's.

## Namespace

```csharp
using Atc.Wpf.Components.Layers;
```

In XAML: the `atc` namespace (`https://github.com/atc-net/atc-wpf/tree/main/schemas`).

## Usage

### The owner

```csharp
var panel = new LayersPanelViewModel
{
    ShowLock = true,
    ShowElevation = true,
    ShowReorder = true,
    ShowColor = true,
    DefaultColor = Colors.Gray, // what a layer without a color of its own is drawn in
    Switches = [new LayerSwitch("Labels", IconTogglePresets.Text)],
    ContentSwitches =
    [
        new LayerSwitch("Tracks", MyPresets.Tracks),
        new LayerSwitch("Signals", MyPresets.Signals),
    ],
    FormatElevation = x => x.ToString("0.0", CultureInfo.CurrentCulture) + " m",
};

panel.Show(model.Layers.Select(x => new LayersPanelLayer(
    x.Id,
    x.Name,
    x.IsVisible,
    x.IsLocked,
    x.Height,
    SwitchesOn: x.ShowLabels ? new HashSet<string> { "Labels" } : null,
    HiddenContent: x.HiddenKinds,
    Tag: x,
    Color: x.Color)));

// One change from the panel is one undo step; hand the layers back afterwards.
panel.LayersChanged += (_, e) =>
{
    undo.Push(model.Snapshot());
    model.Apply(e.Layers);
    panel.Show(model.ToPanelLayers());
};

panel.LayersReordered += (_, e) =>
{
    undo.Push(model.Snapshot());
    model.Reorder(e.Layers); // every layer, bottom first, with the elevations handed out again
    panel.Show(model.ToPanelLayers());
};
```

### The view

```xml
<atc:LayersPanel ViewModel="{Binding Path=LayersPanel}">
    <atc:LayersPanel.RowExtrasTemplate>
        <!-- The owner's own part of each row, on the layer's Tag: here a button that zooms to the layer. -->
        <DataTemplate>
            <Button Command="{Binding Path=ZoomToCommand}" Content="Zoom" />
        </DataTemplate>
    </atc:LayersPanel.RowExtrasTemplate>
</atc:LayersPanel>
```

Give the panel a height (a cell of a grid, not a `StackPanel`), or the list is not virtualized.

### A new layer, named at once

```csharp
model.AddLayer(...);
panel.Show(model.ToPanelLayers());
var row = panel.Layers.First(x => x.Id == newId);
panel.SelectedLayer = row;
row.BeginRename();
```

### Content kept as a [Flags] enum

An owner that keeps what is on a layer as flags gets the switches and the keys from them, keyed by the flags' names:

```csharp
[Flags]
public enum LayerContent { None = 0, Tracks = 1, Signals = 2, Buildings = 4, Roads = 8 }

panel.ContentSwitches = LayerSwitch.FromFlags(offeredContent, x => MyPresets.For(x)); // one per flag, in their order

new LayersPanelLayer(x.Id, x.Name, HiddenContent: LayersPanelLayer.KeysOf(x.HiddenContent));

// And back, in LayersChanged: keys of other switches are left out
var hidden = LayersPanelLayer.FlagsOf<LayerContent>(layer.HiddenContent);
```

A member that combines flags (`Rails = Tracks | Signals`) stands for each of its own.

### Show, but don't change

```csharp
// A viewer: layers can be shown and hidden, nothing else changes.
panel.IsReadOnly = true;

// Or part by part: the colors are shown, only the owner chooses them.
panel.ShowColor = true;
panel.ReadOnlyColor = true;

// Or per layer: a locked layer keeps its color and its place; its name and elevation can still be changed.
panel.ShowLock = true;
panel.LockedParts = LayerParts.Color | LayerParts.Order;
```

A move hands the elevations out again by place (`LayerOrdering.Move`), so with `Order` or `Elevation` in `LockedParts`
a move that would give a locked layer another place or elevation is refused, also a move of another layer past it: the
grip of a row that can't go anywhere is dimmed, and a dragged row shows no line where it can't land.

### Color

The square shows `LayersPanelLayer.Color`. Its tooltip (and screen-reader name) says "Color: Red (#FF0000)", or the
hex value alone for a color without a name, with the alpha (`#80123457`) when it is see-through. A layer without a
color of its own (`Color = null`) is an outline: in `DefaultColor` with "No color of its own, uses Gray (#808080)", or
in the text color with "No color". When the color can be changed, the tooltip also says to click, and Delete for none.

Choosing a color asks, in this order:

1. `AskColor`: the owner's own picker, with the layer (its name and color); `null` back is cancel.
2. `DialogService`: the app's `IDialogService.ShowColorPicker`, such as an `InWindowDialogService` it already has.
3. Atc's color picker, where `DialogMode` says:
   - `Autodetect` (default): in the window when the panel sits in a dialog box (a window with an owner, or not the
     application's main window) that has a `FlyoutHost`; else a dialog box.
   - `Dialog`: a dialog box owned by the panel's window.
   - `InWindowDialog`: a modal flyout in the `FlyoutHost` nearest the panel, so a panel in the app's own dialog box opens
     no second dialog box over it. Put a `FlyoutHost` over the dialog box's content for it; without one the picker is a
     dialog box (and a warning is traced once).

Atc's picker opens in the window of the panel shown or used last (two panels can show one view model), and it closes
with the panel: a dialog box closed under an open picker changes nothing. A read-only square is an image to UI
Automation, with the same name and id. The answer is reported in `LayersChanged` like any other change, unless the
owner took the layer away meanwhile. "No color" (right-click, or Delete on the square)
reports the layer with `Color = null`; set `AllowNoColor = false` when every layer must have one.

```csharp
panel.AskColor = layer => myColorDialog.Ask(layer.Name, layer.Color ?? trackColor); // Task<Color?>
```

```xml
<!-- A dialog box of the app's own: the picker opens inside it. -->
<Grid>
    <atc:LayersPanel ViewModel="{Binding Path=LayersPanel}" />
    <atc:FlyoutHost />
</Grid>
```

### Dialogs of the owner's own

```csharp
panel.AskName = current => dialogService.ShowInput("Rename layer", "Name", current);
panel.AskElevation = current => myElevationDialog.Ask(current);
panel.ParseElevation = text => Lengths.TryParse(text, out var mm) ? mm : null; // for typing on the row in other units
```

## Properties

### LayersPanel

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `ViewModel` | `LayersPanelViewModel?` | `null` | What the panel shows; when `null`, its `DataContext` if that is a `LayersPanelViewModel` |
| `RowExtrasTemplate` | `DataTemplate?` | `null` | The owner's own buttons at the end of each row, for the layer's `Tag` |

### LayersPanelViewModel

| Member | Type | Description |
|--------|------|-------------|
| `ShowVisibility` / `ReadOnlyVisibility` | `bool` | The eye; `true` / `false` by default. Read-only also hides Show all / Hide all |
| `ShowVisibilityButtons` | `bool` | Show all / Hide all; `true` by default, hidden when the eye is hidden or read-only |
| `VisibilityButtonsDisplay` | `LayersPanelButtonDisplay` | What Show all / Hide all show: `Text` (the default), `Icon` (the eye open or closed, the text its screen-reader name) or `IconAndText`. In every look a tooltip in the app's language says what the button does, also while it can't be clicked |
| `ReadOnlyName` | `bool` | No pencil, no F2, no double-click to rename; the name is always shown |
| `ShowLock` / `ReadOnlyLock` | `bool` | The lock; `false` / `false` by default |
| `ShowElevation` / `ReadOnlyElevation` | `bool` | The elevation; read-only shows it as text without click-to-edit |
| `ShowColor` / `ReadOnlyColor` | `bool` | The color square; read-only keeps it and its tooltip, without the picker |
| `ShowReorder` | `bool` | The grip, dragging and Alt+Up / Alt+Down; `false` by default |
| `ShowSwitches` / `ReadOnlySwitches` | `bool` | The owner's switches; `true` / `false` by default |
| `ShowContent` / `ReadOnlyContent` | `bool` | The line that folds open with the content switches; `true` / `false` by default |
| `ShowFilter`, `ShowSummary` | `bool` | The name filter and "12 of 140 shown"; `true` by default |
| `IsReadOnly` | `bool` | View mode: name, lock, elevation, color and order can't be changed, whatever their own `ReadOnlyXxx` says |
| `LockedParts` | `LayerParts` | What a row's lock freezes: `None` (the default), or any of `Name`, `Color`, `Elevation` and `Order` |
| `HasXxx` / `CanXxx` | `bool` | What the rows show and what can be changed, worked out from the settings (for templates) |
| `DefaultColor` | `Color?` | What a layer without a color of its own is drawn in: its outline, its tooltip, the picker's start |
| `AllowNoColor` | `bool` | Whether a color can be taken away; `true` by default |
| `AskColor` | `Func<LayersPanelLayer, Task<Color?>>?` | The owner's color picker; `null` back is cancel |
| `DialogService` | `IDialogService?` | The app's dialog service for Atc's color picker, when there is no `AskColor` |
| `DialogMode` | `LayersPanelDialogMode` | Where Atc's color picker is shown: `Autodetect`, `Dialog` or `InWindowDialog` |
| `Switches` | `IReadOnlyList<LayerSwitch>` | The owner's switches on every row; the keys must differ |
| `ContentSwitches` | `IReadOnlyList<LayerSwitch>` | The switches on the line that folds open; on means that content is shown |
| `AskName` | `Func<string, string?>?` | The owner's name dialog; without one the name is edited on the row |
| `AskElevation` | `Func<double, double?>?` | The owner's elevation dialog; without one the elevation is edited on the row |
| `FormatElevation` | `Func<double, string>` | How an elevation is shown; a number with up to two decimals by default |
| `ParseElevation` | `Func<string, double?>` | How a typed elevation is read; a number in the current culture, a unit after it left out, by default |
| `AutomationIdPrefix` | `string` | The start of each row's automation id; `Layer_` by default |
| `Filter` | `string` | The name filter; moving is off while it is on |
| `SelectedLayer` | `LayersPanelItem?` | The selected row |
| `Layers` / `LayersView` | `ObservableCollection<LayersPanelItem>` / `ICollectionView` | The rows, top first / as filtered |
| `ShownCount`, `TotalCount`, `ShownSummary` | `int`, `int`, `string` | "12 of 140 shown", in the app's language |
| `ShowAllCommand`, `HideAllCommand` | `IRelayCommand` | For the listed rows; each can run when it changes something |
| `MoveUpCommand`, `MoveDownCommand` | `IRelayCommand` | Move the selected layer; Alt+Up / Alt+Down |
| `ClearFilterCommand` | `IRelayCommand` | Clears the filter |
| `Show(bottomFirst)` | method | Shows the owner's layers; the ids must differ |
| `GetBottomFirst()` | method | The layers as they are now |
| `Move(fromTop, toTop)` | method | Moves a row as dragging does; nothing happens when the move would change what a lock freezes |

### LayersPanelLayer

`LayersPanelLayer(Id, Name, IsShown, IsLocked, Elevation, SwitchesOn, HiddenContent, Tag, Color)`: a record. The key sets are
compared as sets (`null` is the same as empty), so the same layers handed back in new sets change nothing.
`IsSwitchOn(key)` and `IsContentShown(key)` read one switch and one kind of content.

### LayersPanelItem (a row)

`Layer`, `Name`, `IsShown`, `IsLocked` (set to change the layer), `Switches` / `ContentSwitches` (each a
`LayersPanelSwitchItem` with `Key`, `Preset`, `AutomationId`, `IsOn` and `CanChange`),
`IsExpanded`, `HasHiddenContent`, `Status`, `Color`, `ColorText` (the square's tooltip and screen-reader name),
`ColorBrush`, `IsColorSeeThrough`, `OutlineBrush` and `ColorAutomationId` (for the square's template),
`CanRename`, `CanChangeColor`, `CanChangeElevation` and `CanMove` (what can be changed on this row, its lock
included), `RenameCommand`, `EditElevationCommand`, `ChooseColorCommand`, `RemoveColorCommand`, and editing on the row:
`BeginRename`, `CommitRename`, `CancelRename`, `BeginEditElevation`, `CommitElevation`, `CancelElevation`.

## Events

| Event | Args | Description |
|-------|------|-------------|
| `LayersChanged` | `LayersPanelEventArgs` | The user changed one or more layers; the changed layers as they are now |
| `LayersReordered` | `LayersPanelEventArgs` | The user moved a layer; every layer, bottom first |

## Keys

| Key | Does |
|-----|------|
| Alt+Up / Alt+Down | Moves the selected layer up or down |
| F2 | Renames the selected layer |
| Delete / Backspace | On a color square: no color |
| Enter / Escape | Keeps / drops a name or an elevation being typed |
| Escape | Puts a dragged row back |
| Letters | Go to the layer whose name starts with them |

## Automation ids

| Element | Automation id |
|---------|---------------|
| The filter, Show all, Hide all, the count | `LayersPanelFilter`, `LayersPanelShowAll`, `LayersPanelHideAll`, `LayersPanelSummary` |
| The list | `LayersPanelList` |
| A row | `{prefix}{id}`, such as `Layer_1` |
| Its grip, eye, lock, color, name box, pencil, elevation, fold-out | `Layer_1_Grip`, `_Shown`, `_Locked`, `_Color`, `_Name`, `_Rename`, `_Elevation`, `_Content` |
| An owner's switch | `Layer_1_{key}` |
| A content switch | `Layer_1_Content_{key}` |

## Notes

- The drag is the panel's own, not Windows drag and drop: the keyboard still works during it (Escape), and nothing is
  dropped outside the panel.
- The owner keeps the layers' order and elevations: the panel never changes the owner's layers, it reports copies.
- Locking is the owner's to honour on its drawing; the panel only shows and changes the flag.
- The pencil and the parts after the name line up from row to row: the owner's part (`RowExtrasTemplate`) and the
  elevation are as wide as the widest of the rows shown, so a longer text on one row ("12 shapes", "1200.0 mm") moves
  nothing.
- Coming from a layers panel of your own:
  - `Switches` and `ContentSwitches` start empty: nothing is offered (and nothing fails) until the owner sets them.
  - `Features` became `ShowXxx` / `ReadOnlyXxx`: `Lock` is `ShowLock`, `Elevation` without `EditElevation` is
    `ShowElevation` with `ReadOnlyElevation`, `Rename` off is `ReadOnlyName`, `Reorder` is `ShowReorder`. A view mode
    is `IsReadOnly = true`.
  - A color of the layer's own in the row extras can go: set `Color` on the layers and `ShowColor = true`.
  - The rows' automation ids start with `Layer_` (`AutomationIdPrefix`); set the prefix to keep the ids your UI tests
    use.
  - Hand the panel its view model with `ViewModel`. The panel's `DataContext` stays the owner's, so a test or a
    binding that reads the panel's `DataContext` gets the owner's view model.

## Related Controls

- `IconToggleButton`: every switch on a row, with `IconTogglePreset` for the owner's (`src/Atc.Wpf.Controls/Buttons/IconToggleButton_Readme.md`)
- `DesignerCanvas`: a drawing whose items can sit on layers (`src/Atc.Wpf.Controls/Designer/DesignerCanvas_Readme.md`)
- `Toolbox`: the panel to drag new things from (`src/Atc.Wpf.Components/Toolboxes/Toolbox_Readme.md`)
- `EmptyState`: the "No layers yet" and "No matches" texts over the list

## Sample Application

Navigate to **Wpf.Components > Layers > LayersPanel** in the sample application.