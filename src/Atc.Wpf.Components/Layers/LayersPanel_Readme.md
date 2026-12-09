# 🗂️ LayersPanel

The layers of a drawing in a list, as drawing programs have it: one row per layer, top first, with an eye to show or
hide it and its name, and what the owner turns on: rename, a lock, the elevation, the owner's own switches, a line
that folds open with a switch per kind of content, and a grip to drag the layer up or down.

## Overview

- **The panel never owns the layers.** It shows what the owner hands it (`Show`), makes a change on the row at once,
  and tells the owner (`LayersChanged`, `LayersReordered`), which puts it in its own model and its own undo stack and
  may hand the layers back. Rows of layers shown before (by id) are kept and moved into place, so the selection, the
  folded-open lines and the list's rows stay.
- **Features**: `LayersPanelFeatures` chooses what each row has besides the eye and the name: `Rename`, `Lock`,
  `Elevation` (shown), `EditElevation` (clicked to change), `Reorder`, `Switches` and `Content`.
- **The owner's switches**: `Switches` are on every row (such as "show the labels"), `ContentSwitches` on the line
  that folds open (such as "show the tracks", "show the signals"). Each is a `LayerSwitch`: a key and an
  `IconTogglePreset` with the on and off icons and labels, so they follow the app's language. A folded row hints with a
  dot when some of its content is hidden.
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
    Features = LayersPanelFeatures.All,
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
    Tag: x)));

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
        <!-- The owner's own part of each row, on the layer's Tag: here its colour. -->
        <DataTemplate>
            <Border Width="12" Height="12" Background="{Binding Path=Brush}" CornerRadius="2" />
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
| `Features` | `LayersPanelFeatures` | What the rows let the user see and do |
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
| `Move(fromTop, toTop)` | method | Moves a row as dragging does |

### LayersPanelLayer

`LayersPanelLayer(Id, Name, IsShown, IsLocked, Elevation, SwitchesOn, HiddenContent, Tag)`: a record. The key sets are
compared as sets (`null` is the same as empty), so the same layers handed back in new sets change nothing.
`IsSwitchOn(key)` and `IsContentShown(key)` read one switch and one kind of content.

### LayersPanelItem (a row)

`Layer`, `Name`, `IsShown`, `IsLocked` (set to change the layer), `Switches` / `ContentSwitches` (each a
`LayersPanelSwitchItem` with `Key`, `Preset`, `AutomationId` and `IsOn`),
`IsExpanded`, `HasHiddenContent`, `Status`, `RenameCommand`, `EditElevationCommand`, and editing on the row:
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
| Enter / Escape | Keeps / drops a name or an elevation being typed |
| Escape | Puts a dragged row back |
| Letters | Go to the layer whose name starts with them |

## Automation ids

| Element | Automation id |
|---------|---------------|
| The filter, Show all, Hide all, the count | `LayersPanelFilter`, `LayersPanelShowAll`, `LayersPanelHideAll`, `LayersPanelSummary` |
| The list | `LayersPanelList` |
| A row | `{prefix}{id}`, such as `Layer_1` |
| Its eye, lock, pencil, name box, elevation, fold-out, grip | `Layer_1_Shown`, `_Locked`, `_Rename`, `_Name`, `_Elevation`, `_Content`, `_Grip` |
| An owner's switch | `Layer_1_{key}` |
| A content switch | `Layer_1_Content_{key}` |

## Notes

- The drag is the panel's own, not Windows drag and drop: the keyboard still works during it (Escape), and nothing is
  dropped outside the panel.
- The owner keeps the layers' order and elevations: the panel never changes the owner's layers, it reports copies.
- Locking is the owner's to honour on its drawing; the panel only shows and changes the flag.

## Related Controls

- `IconToggleButton`: every switch on a row, with `IconTogglePreset` for the owner's (`src/Atc.Wpf.Controls/Buttons/IconToggleButton_Readme.md`)
- `DesignerCanvas`: a drawing whose items can sit on layers (`src/Atc.Wpf.Controls/Designer/DesignerCanvas_Readme.md`)
- `Toolbox`: the panel to drag new things from (`src/Atc.Wpf.Components/Toolboxes/Toolbox_Readme.md`)
- `EmptyState`: the "No layers yet" and "No matches" texts over the list

## Sample Application

Navigate to **Wpf.Components > Layers > LayersPanel** in the sample application.