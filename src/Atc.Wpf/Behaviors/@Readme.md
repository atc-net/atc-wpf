# 🖱️ Behaviors

Two behaviors for views bound to a view model: commands for mouse clicks on any element, and a `ListView` that follows its newest item.

## 📍 Namespace

```csharp
using Atc.Wpf.Behaviors;
```

```xml
xmlns:atcBehaviors="clr-namespace:Atc.Wpf.Behaviors;assembly=Atc.Wpf"
xmlns:i="http://schemas.microsoft.com/xaml/behaviors"
```

The namespace is not in the `atc` XAML namespace; map it with `clr-namespace` as above.

## 🖱️ MouseEventToCommandBehavior

Attached properties that run a view model's command when an element is clicked or double-clicked with the left or right mouse button. It works on any `UIElement`, also one with no `Command` of its own, such as a `Border`, an `Image` or a list row.

```xml
<Border
    atcBehaviors:MouseEventToCommandBehavior.CommandParameter="{Binding}"
    atcBehaviors:MouseEventToCommandBehavior.LeftClickCommand="{Binding SelectCommand}"
    atcBehaviors:MouseEventToCommandBehavior.LeftDoubleClickCommand="{Binding OpenCommand}"
    atcBehaviors:MouseEventToCommandBehavior.RightClickCommand="{Binding ShowMenuCommand}">
    <TextBlock Text="{Binding Name}" />
</Border>
```

| Attached property | Type | Default | Description |
|---|---|---|---|
| `LeftClickCommand` | `ICommand` | `null` | Runs on the release of a left click on the element |
| `LeftDoubleClickCommand` | `ICommand` | `null` | Runs on the second press of a left double-click |
| `RightClickCommand` | `ICommand` | `null` | Runs on the release of a right click on the element |
| `RightDoubleClickCommand` | `ICommand` | `null` | Runs on the second press of a right double-click |
| `CommandParameter` | `object` | `null` | Passed to every command, to `CanExecute` and to `Execute` |

### What counts as a click

- A click is a press and a release on the element, as on a button. The command runs on the release.
- No click when the pointer leaves the element between the press and the release, or moves further than the system's drag distance (`SystemParameters.MinimumHorizontalDragDistance` / `MinimumVerticalDragDistance`): that is the start of a drag.
- A double-click runs the click command once, for its first press, and the double-click command once, on its second press. Two quick clicks never run the click command twice.
- A command runs only when its `CanExecute` is `true`.
- The mouse events are not marked handled, so the element's own handling still runs.

## 📜 AutoScrollListViewBehavior

Scrolls a `ListView` to its last (or first) item when its items change, for a log or a list of messages that follows the newest one.

```xml
<ListView ItemsSource="{Binding LogEntries}">
    <i:Interaction.Behaviors>
        <atcBehaviors:AutoScrollListViewBehavior IsEnabled="{Binding FollowNewest}" ScrollDirection="Bottom" />
    </i:Interaction.Behaviors>
</ListView>
```

| Property | Type | Default | Description |
|---|---|---|---|
| `IsEnabled` | `bool` | `false` | Turns the scrolling on; set it to `True` (or bind it to a "follow" toggle) |
| `ScrollDirection` | `ScrollDirectionType` | `Bottom` | `Bottom` scrolls to the last item, `Top` to the first, for a list with the newest item on top |

### Notes

- It scrolls once per frame, however many changes arrive: the first change posts one scroll at `DispatcherPriority.Background`, after the window has drawn the changes. Adding thousands of items one by one costs one layout pass, not one per item.
- A list with one item or none is not scrolled.

## 🔗 Related

- **DataGridBehaviors** (`Atc.Wpf.Controls`) - Enter and a double-click on a `DataGrid` row run a command for the row's item: [DataGridFilter_Readme.md](../../Atc.Wpf.Controls/DataGrids/DataGridFilter_Readme.md)
- **SelectionHelper** - A multi-select list kept in step with a view model's list: [SelectionHelper_Readme.md](../Helpers/SelectionHelper_Readme.md)
- **DragDropAttach** - Drag and drop between lists: [DragDropAttach_Readme.md](../DragDrop/DragDropAttach_Readme.md)