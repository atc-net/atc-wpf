# ✏️ DesignerCanvas

A surface of items the user selects, moves, resizes and turns: for a diagram, a floor plan, a switchboard or a form
designer. Put it in a `ZoomBox` to zoom and pan, with `ZoomGridOverlay` for a grid and `ZoomRuler` for rulers.

## Overview

`DesignerCanvas` is a `Canvas` of `DesignerItem`s. Each item is content at a place (`Left`, `Top`), of a size
(`Width`, `Height`) and at an angle (`Angle`, about its centre):

- **Select**: a click selects an item, Shift and a click add it, Ctrl and a click add or remove it, Alt and a click
  pick one item out of its group. A drag on the empty canvas draws a rubber band round the items to select (with
  Shift it keeps the selection). A click on the empty canvas clears the selection.
- **Move**: drag a selected item; every selected item moves with it. `GridSnapSize` snaps the dragged item to a grid,
  `SnapPosition` lets the owner snap it to anything (the end of a neighbouring piece); Alt leaves snapping out.
- **Resize and turn**: the one selected item shows eight resize handles and a round rotate handle above it. Shift
  keeps the proportions on a corner, or snaps the angle to `RotationSnapAngle` (15°). A turned item resizes along its
  own sides, and the side or corner opposite the handle stays where it is.
- **Keys**: the arrows move the selection by one unit (a grid step with `GridSnapSize`), Shift ten times as far;
  Ctrl+A selects all; Escape cancels a drag (everything goes back) or clears the selection.
- **Groups**: items with the same `GroupId` are selected and moved together; a `ParentGroupId` makes a group of
  groups. An item with `IsGroup` stands for its group (a frame round it): its `Id` is the group's id.
- **Lock and permissions**: a locked item (`IsLocked`) is shown but never selected or changed; `AllowMove`,
  `AllowResize` and `AllowRotate` turn each change off for one item. `IsEditingMode="False"` shows the drawing only.
- **Undo**: `ItemsMoved`, `ItemsResized` and `ItemsRotated` come once when a change ends, with each item's bounds and
  angle before and after, ready for an undo stack.
- **Zoom**: the handles and outlines keep their size on screen at any zoom, also while a `ZoomBox` zooms and pans.
  A canvas outside the box whose scale follows it (a mirror, an overlay layer) names it with `ZoomBox`.
- **From a view model's list**: `ItemsSource` makes one item per object and follows the list's changes, with
  `ItemTemplate` for the content and `ItemContainerStyle` to bind the place, size, angle and selection.
- **Screen readers** get a list of items that can be selected, and moved, resized and turned through the Transform
  pattern.

## Namespace

```csharp
using Atc.Wpf.Controls.Designer;
```

In XAML: the `atc` namespace (`https://github.com/atc-net/atc-wpf/tree/main/schemas`).

## Usage

### A canvas in a zoom box

```xml
<atc:ZoomBox>
    <atc:DesignerCanvas
        Width="2000"
        Height="1200"
        GridSnapSize="10"
        ItemsMoved="OnItemsMoved">
        <atc:DesignerItem
            Left="100"
            Top="80"
            Width="160"
            Height="90"
            ShowMeasurements="True">
            <Border Background="{DynamicResource AtcApps.Brushes.Accent}" CornerRadius="6" />
        </atc:DesignerItem>
        <atc:DesignerItem
            Left="320"
            Top="200"
            Width="120"
            Height="120"
            Angle="30">
            <Ellipse Fill="{DynamicResource AtcApps.Brushes.Gray5}" />
        </atc:DesignerItem>
    </atc:DesignerCanvas>
</atc:ZoomBox>
```

Give the canvas a size: with one it keeps its items inside it (`ClampToBounds`); without one only the left and the top
are limits. In a `ZoomBox`, Space and a drag, and Ctrl and a drag on the empty canvas, still pan the zoom box, and
Ctrl+Shift and a click still zoom.

### Bind the place to a view model

```xml
<atc:DesignerItem
    Left="{Binding Path=X}"
    Top="{Binding Path=Y}"
    Width="{Binding Path=Width, Mode=TwoWay}"
    Height="{Binding Path=Height, Mode=TwoWay}"
    Angle="{Binding Path=Angle}"
    IsSelected="{Binding Path=IsSelected}" />
```

`Left`, `Top`, `Angle` and `IsSelected` bind two-way by default; `Width` and `Height` need `Mode=TwoWay`. The canvas
changes them with `SetCurrentValue`, so a binding stays and its source is updated. `Canvas.Left` and `Canvas.Top`
follow `Left` and `Top`: set those, not the attached ones.

### Make the items from a view model's list

```xml
<atc:DesignerCanvas
    Width="2000"
    Height="1200"
    ItemsSource="{Binding Path=Shapes}">
    <atc:DesignerCanvas.ItemContainerStyle>
        <Style BasedOn="{StaticResource AtcApps.Styles.DesignerItem}" TargetType="{x:Type atc:DesignerItem}">
            <Setter Property="Left" Value="{Binding Path=X}" />
            <Setter Property="Top" Value="{Binding Path=Y}" />
            <Setter Property="Width" Value="{Binding Path=Width, Mode=TwoWay}" />
            <Setter Property="Height" Value="{Binding Path=Height, Mode=TwoWay}" />
            <Setter Property="Angle" Value="{Binding Path=Angle}" />
            <Setter Property="IsSelected" Value="{Binding Path=IsSelected}" />
        </Style>
    </atc:DesignerCanvas.ItemContainerStyle>
    <atc:DesignerCanvas.ItemTemplate>
        <DataTemplate>
            <Border Background="{DynamicResource AtcApps.Brushes.Accent}" CornerRadius="6">
                <TextBlock Text="{Binding Path=Name}" />
            </Border>
        </DataTemplate>
    </atc:DesignerCanvas.ItemTemplate>
</atc:DesignerCanvas>
```

Each object of `ItemsSource` gets a `DesignerItem` whose `DataContext` and `Content` are the object; an object that
is a `DesignerItem` itself is used as it is. A list that tells of its changes (an `ObservableCollection<T>`) is
followed: an addition, removal or replacement changes only its own items, a move keeps the same item (selected or
not), a reset or a new list makes them all again and raises `SelectionChanged` at most once. A change made on another
thread makes the items again on the canvas's thread. `ItemTemplateSelector` chooses a template per object.

`ContainerFromItem(shape)` gives the item made from an object (the first, when the list holds it twice) and
`ItemFromContainer(item)` the object again, for instance for the items in `SelectionChanged`. While `ItemsSource` is
set the children are the canvas's: change the list, not `Children` (that throws). The canvas must have no children
when `ItemsSource` is set.

### Put the changes on an undo stack

```csharp
private void OnItemsMoved(object? sender, DesignerItemsChangedEventArgs e)
{
    // Each change has the item and its bounds before and after: enough to undo and redo the move.
    var changes = e.Changes;
    undoStack.Push(new UndoEntry(
        Undo: () => Place(changes, x => x.OldBounds),
        Redo: () => Place(changes, x => x.NewBounds)));
}

private static void Place(
    IReadOnlyList<DesignerItemChange> changes,
    Func<DesignerItemChange, Rect> bounds)
{
    foreach (var change in changes)
    {
        change.Item.Left = bounds(change).Left;
        change.Item.Top = bounds(change).Top;
    }
}
```

`undoStack` and `UndoEntry` stand for the app's own undo stack, such as one from `Atc.Wpf.UndoRedo`.

### The owner's own snapping

```csharp
canvas.SnapPosition = (item, proposed) => trackPlan.NearestConnector(item, proposed) ?? proposed;
```

The function gets the item the user drags and its proposed top left, and returns the top left to use; the other
selected items move by the same amount.

## Properties

### DesignerCanvas

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `IsEditingMode` | `bool` | `true` | `false` shows the drawing only: nothing is selected or changed, and no handles are drawn |
| `AllowSelection` | `bool` | `true` | Whether clicks, the rubber band and Ctrl+A select; items selected in code can still be changed |
| `GridSnapSize` | `double` | `0` | The grid a move snaps the dragged item's top left to, and a resize an upright item's sides; `0` for none |
| `SnapPosition` | `Func<DesignerItem, Point, Point>?` | `null` | The owner's snapping while an item is dragged |
| `RotationSnapAngle` | `double` | `15` | The step the angle snaps to while Shift is held during a turn |
| `ClampToBounds` | `bool` | `true` | Whether a move keeps the items inside the canvas, by their turned bounds |
| `HandleSize` | `double` | `8` | The size of a handle on screen, at any zoom |
| `ZoomBox` | `ZoomBox?` | `null` | The zoom box whose zoom and pan move the handles, for a canvas that is not inside it; `null` uses the zoom box the canvas sits in, also through a `ZoomScrollViewer` |
| `SelectionBrush` | `Brush?` | `AtcApps.Brushes.Accent` | The outline, the handles' edges and the measurements |
| `HandleFillBrush` | `Brush?` | `AtcApps.Brushes.ThemeBackground` | Inside the handles and behind the measurements |
| `RubberBandBrush` | `Brush?` | `AtcApps.Brushes.SelectionOverlayBorder` | The rubber band's edge |
| `RubberBandFillBrush` | `Brush?` | `AtcApps.Brushes.SelectionOverlayBackground` | Inside the rubber band |
| `DesignerItems` | `IEnumerable<DesignerItem>` | | The items, in the order of the children (read-only) |
| `SelectedDesignerItems` | `IEnumerable<DesignerItem>` | | The selected items, in the order of the children (read-only) |
| `HasSelectedDesignerItems` | `bool` | `false` | Whether any item is selected (read-only dependency property) |
| `PointerPosition` | `Point?` | `null` | The pointer over the canvas in canvas units; `null` when it is elsewhere (read-only dependency property) |
| `ItemsSource` | `IEnumerable?` | `null` | The objects to make the items from; the list's changes are followed |
| `ItemTemplate` | `DataTemplate?` | `null` | The content of each item made from `ItemsSource` |
| `ItemTemplateSelector` | `DataTemplateSelector?` | `null` | Chooses the template for each item made from `ItemsSource` |
| `ItemContainerStyle` | `Style?` | `null` | The style of each item made from `ItemsSource`: bind the place, size, angle and selection here |

### DesignerItem

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Left`, `Top` | `double` | `0` | The place on the canvas, in canvas units; binds two-way by default |
| `Angle` | `double` | `0` | Degrees about the centre, clockwise; a turn by hand ends in [0, 360); binds two-way by default |
| `Id` | `Guid` | new | The item's identity |
| `IsSelected` | `bool` | `false` | Whether the item is selected; binds two-way by default |
| `IsLocked` | `bool` | `false` | Shown, but never selected or changed |
| `AllowMove`, `AllowResize`, `AllowRotate` | `bool` | `true` | Whether the user may make each change |
| `ShowMeasurements` | `bool` | `false` | The size under the selected item and the angle above it, in the app's format culture |
| `GroupId`, `ParentGroupId` | `Guid` | `Guid.Empty` | The group and the group of groups the item is selected and moved with |
| `IsGroup` | `bool` | `false` | The item stands for the group whose id is its `Id` |
| `Bounds` | `Rect` | | The place and size before the turn (read-only) |
| `OwnerCanvas` | `DesignerCanvas?` | | The canvas the item is on (read-only) |

## Methods

| Method | Description |
|--------|-------------|
| `SelectAll()` | Selects every item that is not locked |
| `DeselectAll()` | Deselects every item |
| `Select(item, addToSelection)` | Selects an item and its group, as a click (or Shift and a click) does |
| `BeginMove(item)` | Moves an item put under the pointer while the button is down (one from a `Toolbox`) until the button is let go; `false` when it can't move |
| `GroupOf(item)` | The item and the rest of its group, without locked items |
| `ContainerFromItem(item)` | The `DesignerItem` made from an object of `ItemsSource` (the first, for an object that is there twice); `null` when none |
| `ItemFromContainer(container)` | The object of `ItemsSource` an item was made from; `null` for an item that was not |
| `DesignerItem.IsInGroup(groupId)` | Whether the item is selected and moved with that group: directly, through its parent group, or as the group's own item |

## Events

| Event | Args | Description |
|-------|------|-------------|
| `SelectionChanged` | `DesignerSelectionChangedEventArgs` | `AddedItems`, `RemovedItems`, `SelectedItems`; once per click, key or call, and while a rubber band changes the selection |
| `ItemsMoved` | `DesignerItemsChangedEventArgs` | When a move ends (a drag, an arrow key, UI Automation): a `DesignerItemChange` per item that moved |
| `ItemsResized` | `DesignerItemsChangedEventArgs` | When a resize ends: `OldBounds` and `NewBounds` |
| `ItemsRotated` | `DesignerItemsChangedEventArgs` | When a turn ends: `OldAngle` and `NewAngle` |
| `PointerPositionChanged` | `RoutedPropertyChangedEventArgs<Point?>` | The pointer moved over the canvas, or left it |

All are routed events that bubble: two canvases in one window never hear each other.

## Keyboard

| Key | Action |
|-----|--------|
| Arrows | Move the selection by one unit, or one grid step (swapped right to left) |
| Shift + arrows | Ten times as far |
| Ctrl+A | Select every item that is not locked |
| Escape | Cancel the drag (everything goes back), or clear the selection |
| Shift (while resizing) | Keep the proportions on a corner |
| Shift (while turning) | Snap the angle to `RotationSnapAngle` |
| Alt (while dragging) | Leave the grid and `SnapPosition` out |

## Notes

- The whole item takes clicks through its transparent `Background`; set `Background="{x:Null}"` so only what its
  content draws does (a thin line, a ring).
- An item without a `Width` or `Height` takes its content's size, and gets one of its own when it is resized.
- The canvas draws no grid and has no size of its own: `ZoomGridOverlay` draws the grid and the owner sets
  `Width` and `Height`.
- Thousands of items are slow in WPF. For a large drawing, draw the background as one picture (an `Image` or an
  element of your own with `IsHitTestVisible="False"`) under the items, and keep `DesignerItem`s for what the user
  edits.
- With `ItemsSource`, a new list or a reset makes every item again and lays out the handles once; an addition or a
  removal touches only its own items.
- Right to left, the canvas mirrors as a whole; the left arrow still moves to the left on screen.
- The handles are drawn on an adorner layer: the window (or a `ZoomBox`'s parent) needs one, as every window has.
- Losing the mouse capture (another window, a dialog) ends a drag where it is, and reports it.

## Related Controls

- `ZoomBox`: zoom and pan round the canvas (`src/Atc.Wpf.Controls/Zoom/ZoomBox_Readme.md`)
- `ZoomGridOverlay` and `ZoomRuler`: a grid and rulers in real units
- `Atc.Wpf.UndoRedo`: an undo stack for the changes the events report
- `Toolbox`: a panel to drag new items from onto the canvas (`src/Atc.Wpf.Components/Toolboxes/Toolbox_Readme.md`)

## Sample Application

Navigate to **Wpf.Controls > Designer > DesignerCanvas** in the sample application. The drawing of
**Wpf.Components > Toolboxes > Toolbox** is made from a view model's list with `ItemsSource`.