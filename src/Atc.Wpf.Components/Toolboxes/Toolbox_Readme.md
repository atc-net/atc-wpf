# 🧰 Toolbox

A panel to drag new things from, like Visual Studio's Toolbox: icon tabs, a row of categories, one filter for every
tab, and a grouped list per tab. Drag an item onto a `DesignerCanvas` (or any surface of your own), or double-click it
or press Enter to place it without the mouse.

## Overview

- **Tabs**: one icon per tab, its title as the tooltip and the heading over its list. `ToolboxViewModel.Show` replaces
  the tabs and keeps the open one by its key (a new layout, a new language).
- **Groups**: the list groups by each item's `GroupName` when any item has one.
- **Categories**: a tab can sort its items into kinds (straight and curved track, parts and logic gates), shown as a
  row of icons under its title. Only categories with items are offered, and none when fewer than two are; the first
  choice is "All" in the app's language.
- **Filter**: one text for every tab, so switching tabs keeps what was typed. By default it matches an item's title or
  automation id, ignoring case; a tab can match by a rule of its own. "No matches" shows over an empty list.
- **Looks**: the app gives each item type its look as a `DataTemplate` for the type (or a base type) in the resources
  around the toolbox, the toolbox's own `Resources` too. An item without one shows its title.
- **Drag**: pressing an item and moving past the system's drag distance starts a `ToolboxDragSession` and lets the
  mouse go. The place under the pointer takes the item with `ToolboxDragSession.Take<T>()` when the pointer reaches
  it with the button still down, and runs its own drag from there: with its own preview, snapping and keys (such as R
  to turn the piece being placed). A session nobody takes ends when the button is let go, or with Escape.
- **Keyboard**: a double-click or Enter on an item raises `ItemActivated`, to place it somewhere sensible such as the
  middle of the view.
- **Screen readers and UI tests**: each tab, category, row and the filter has an automation id and a name.

## Namespace

```csharp
using Atc.Wpf.Components.Toolboxes;
```

In XAML: the `atc` namespace (`https://github.com/atc-net/atc-wpf/tree/main/schemas`).

## Usage

### The items and the tabs

```csharp
public sealed class ShapeItem : IToolboxItem
{
    public ShapeItem(string key, string title, string groupName, string kind, Geometry icon)
        => (Key, Title, GroupName, Kind, Icon) = (key, title, groupName, kind, icon);

    public string Key { get; }

    public string AutomationId => "Shape_" + Key;

    public string Title { get; }

    public string? GroupName { get; }

    public string? ToolTip => Title;

    public string Kind { get; }

    public Geometry Icon { get; }
}

var shapes = new ToolboxTab(
    "Shapes",
    "Shapes",
    ShapeIcons.Hexagon,
    [
        new ShapeItem("Rectangle", "Rectangle", "Polygons", "Straight", ShapeIcons.Rectangle),
        new ShapeItem("Circle", "Circle", "Curves", "Round", ShapeIcons.Circle),
    ],
    categories:
    [
        new ToolboxCategory("Straight", "Straight sides", ShapeIcons.Rectangle),
        new ToolboxCategory("Round", "Round sides", ShapeIcons.Circle),
    ],
    categoryOf: item => (item as ShapeItem)?.Kind);

Toolbox = new ToolboxViewModel();
Toolbox.Show([shapes, textTab]);
```

### The toolbox and the look of its items

```xml
<atc:Toolbox
    FilterToolTip="Search by name"
    ItemActivated="OnItemActivated"
    ViewModel="{Binding Path=Toolbox}">
    <atc:Toolbox.Resources>
        <DataTemplate DataType="{x:Type local:ShapeItem}">
            <StackPanel Orientation="Horizontal">
                <Viewbox Width="18" Height="18" Margin="2,2,8,2">
                    <Path
                        Width="24"
                        Height="24"
                        Data="{Binding Path=Icon}"
                        Stroke="{DynamicResource AtcApps.Brushes.Text}"
                        StrokeThickness="2" />
                </Viewbox>
                <TextBlock VerticalAlignment="Center" Text="{Binding Path=Title}" />
            </StackPanel>
        </DataTemplate>
    </atc:Toolbox.Resources>
</atc:Toolbox>
```

Without `ViewModel`, the toolbox shows its `DataContext` when that is a `ToolboxViewModel`; any other data context is
left alone.

### Taking the item on a DesignerCanvas

```csharp
// The pointer reaches the canvas with an item from the toolbox: put it under the pointer and move it from there.
private void OnDrawingMouseMove(object sender, MouseEventArgs e)
{
    if (e.LeftButton != MouseButtonState.Pressed ||
        ToolboxDragSession.Take<ShapeItem>() is not { } shape)
    {
        return;
    }

    var point = e.GetPosition(Drawing);
    var item = new DesignerItem
    {
        Left = point.X - 48,
        Top = point.Y - 48,
        Width = 96,
        Height = 96,
        Content = new Path { Data = shape.Icon, Stretch = Stretch.Uniform, Stroke = Brushes.SteelBlue },
    };

    Drawing.Children.Add(item);
    Drawing.BeginMove(item);
}
```

`DesignerCanvas.BeginMove` selects the item, takes the mouse and moves the item until the button is let go, with
`ItemsMoved` at the end. Escape puts it back where the move began; take it away in a `KeyDown` handler added with
`handledEventsToo` if a cancelled placement should not stay.

### Taking the item into the list a DesignerCanvas is made from

When the canvas is made from a view model's list (`ItemsSource`), add an object to the list instead: the canvas makes
its item at once, and `ContainerFromItem` gives it to move.

```csharp
private void OnDrawingMouseMove(object sender, MouseEventArgs e)
{
    if (e.LeftButton != MouseButtonState.Pressed ||
        ToolboxDragSession.Take<ShapeItem>() is not { } item)
    {
        return;
    }

    var point = e.GetPosition(Drawing);
    var shape = new PlacedShape(item, x: point.X - 48, y: point.Y - 48);
    viewModel.Shapes.Add(shape);

    if (Drawing.ContainerFromItem(shape) is { } designerItem && Drawing.BeginMove(designerItem))
    {
        placing = shape;
    }
}

// Added with handledEventsToo: Escape cancels the placement, so the shape leaves the list again.
private void OnDrawingKeyDown(object sender, KeyEventArgs e)
{
    if (e.Key == Key.Escape && placing is { } shape)
    {
        placing = null;
        viewModel.Shapes.Remove(shape);
    }
}
```

Clear `placing` when the button is let go (`PreviewMouseLeftButtonUp` on the canvas). The canvas's
`ItemContainerStyle` binds the item's `Left` and `Top` to the shape, so the place the user drops it at is written back
to the view model; `ItemFromContainer` gives the shape of an item in `ItemsMoved` or `SelectionChanged`.

### Following the session

```csharp
// A weak event: it never keeps the view model alive.
ToolboxDragSession.Changed += (_, _) => DragHint = ToolboxDragSession.Current?.Title;
```

## Properties

### Toolbox

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `ViewModel` | `ToolboxViewModel?` | `null` | What the toolbox shows; when `null`, its `DataContext` if that is a `ToolboxViewModel` |
| `FilterAutomationId` | `string` | `ToolboxFilter` | The automation id of the filter box |
| `FilterToolTip` | `string?` | `null` | The filter box's tooltip, such as what can be searched for |

### ToolboxViewModel

| Member | Type | Description |
|--------|------|-------------|
| `Tabs` | `ObservableCollection<ToolboxTab>` | The tabs; one added is filtered at once, and the first opens |
| `SelectedTab` | `ToolboxTab?` | The open tab |
| `Filter` | `string` | What is typed in the filter; it applies to every tab |
| `Show(tabs)` | method | Shows these tabs instead; the tab with the open one's key opens, else the first |
| `Open(key)` | method | Opens a tab by its key; `false` when there is none |

### ToolboxTab

| Member | Type | Description |
|--------|------|-------------|
| `Key`, `Title`, `Icon` | `string`, `string`, `Geometry` | The tab; the icon a line drawing in a 24 × 24 box as the built-in icon sets have them |
| `Items` | `ObservableCollection<IToolboxItem>` | The items; the groups and categories follow changes |
| `ItemsView` | `ListCollectionView` | The items as listed: grouped and filtered |
| `Categories` | `IReadOnlyList<ToolboxCategory>` | The categories offered: those with items, none when fewer than two |
| `CategoryChoices` | `IReadOnlyList<ToolboxCategory>` | "All" and then `Categories`, as the row shows them |
| `SelectedCategoryKey` | `string` | The category listed, or `ToolboxTab.AllCategoryKey`; a key the tab does not offer means all |
| `ShownCount` | `int` | How many items the filter and the category let through |
| `ApplyFilter(text)` | method | Filters the list; the view model does it for every tab |

The constructor takes `matches` (an item's own match rule), `categories` and `categoryOf` (an item's category key).

### IToolboxItem

| Member | Type | Description |
|--------|------|-------------|
| `AutomationId` | `string` | The automation id of the item's row |
| `Title` | `string` | The row's name for a screen reader, and what the filter searches |
| `GroupName` | `string?` | The group the item is listed under |
| `ToolTip` | `string?` | The row's tooltip |

### ToolboxCategory

`ToolboxCategory(key, title, icon, text, image)`: a picture (`image`), an icon (a line drawing) or else a short
`text`; the title is the tooltip and the screen-reader name. `DisplayIcon` is what the segment shows: the picture,
or else the icon.

```csharp
// The signals of each railway, with its country's flag
new ToolboxCategory("DSB", "Danske Statsbaner", image: CountryFlags.Get("DK")),
new ToolboxCategory("DB", "Deutsche Bahn", image: CountryFlags.Get("DE")),
```

## Events

| Event | Args | Description |
|-------|------|-------------|
| `ItemDragStarted` | `ToolboxItemEventArgs` | An item starts being dragged out; `ToolboxDragSession.Current` is the item |
| `ItemActivated` | `ToolboxItemEventArgs` | An item is chosen by a double-click or Enter |
| `ToolboxDragSession.Changed` | `EventArgs` | A session starts or ends (static, weak, per UI thread) |

## Automation ids

| Element | Automation id |
|---------|---------------|
| The tab strip | `ToolboxTabs` |
| A tab | `ToolboxTab_{key}` |
| The category row | `ToolboxCategories` |
| A category | `ToolboxCategory_{key}` (and `ToolboxCategory_All`) |
| The filter box | `FilterAutomationId` (`ToolboxFilter`) |
| The list | `ToolboxItems` |
| A row | the item's `AutomationId` |

## Notes

- This is not Windows drag and drop (`DragDrop.DoDragDrop`): during that the target gets no key presses and cannot run
  its own drag with its own preview and snapping. A session never leaves the app.
- A session belongs to the UI thread it started on, as does `ToolboxDragSession.Changed`.
- Give the tabs icons of the same set (the built-in `Atc.Wpf.Controls.Icons`), drawn in the tab's text colour.
- The category row is a `Segmented` from Atc.Wpf.Controls: merge its styles as for any Atc control.
- The rows have their automation ids and names from the start, also in a toolbox a view test lays out without a
  window (with `Measure` and `Arrange`); they take the theme's row look once the toolbox is placed where the theme is.

## Related Controls

- `DesignerCanvas`: the surface to place the items on, with `BeginMove` for an item that arrives under the pointer
  (`src/Atc.Wpf.Controls/Designer/DesignerCanvas_Readme.md`)
- `Segmented`: the category row
- `EmptyState`: the "No matches" text over the list

## Sample Application

Navigate to **Wpf.Components > Toolboxes > Toolbox** in the sample application.