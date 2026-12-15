# ☑️ SelectionHelper

Binds the selection of a multi-select `ListBox`, `ListView` or `DataGrid` to a view model's list.

## 🔍 Overview

`SelectedItems` of a `ListBox` or a `DataGrid` can't be bound, so a view with `SelectionMode="Extended"` usually has a
`SelectionChanged` handler in its code-behind that hands the selection to the view model. `SelectionHelper.SelectedItems`
does that with an attached property:

- **Both ways:** the user's selection goes into the list, and the view model's changes to the list (an
  `ObservableCollection<T>`) select and deselect in the control.
- **The list wins:** when a list is bound, the control selects what it holds, also after a new `DataContext`.
- **Another view model:** a new items source leaves the old view model's list alone: the items that left with it are
  not taken out of it, whichever of the two bindings WPF updates first.
- **No leak:** the list is followed weakly, so a view model that lives on doesn't keep a closed view alive.

## 📍 Namespace

```csharp
using Atc.Wpf.Helpers;
```

In XAML it is in the `atc` namespace (`xmlns:atc="https://github.com/atc-net/atc-wpf/tree/main/schemas"`).

## 🚀 Usage

```xml
<ListBox ItemsSource="{Binding Tiles}"
         SelectionMode="Extended"
         atc:SelectionHelper.SelectedItems="{Binding SelectedTiles}" />

<DataGrid ItemsSource="{Binding Orders}"
          atc:SelectionHelper.SelectedItems="{Binding SelectedOrders}" />
```

```csharp
public ObservableCollection<Tile> SelectedTiles { get; } = [];

public SearchViewModel()
{
    // React to the selection, such as enabling Delete.
    SelectedTiles.CollectionChanged += (_, _) => DeleteCommand.RaiseCanExecuteChanged();
}
```

## 📋 Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `SelectedItems` (attached) | `IList?` | `null` | The view model's list the selection is kept in step with; `null` stops |

## 📝 Notes

- It works on a `ListBox` (and `ListView`) and on a `MultiSelector` such as `DataGrid`. A `DataGrid` keeps its rows in
  step (`SelectionUnit` `FullRow` or `CellOrRowHeader`); the new-item row is never put in the list.
- An item taken out of the items, or hidden by a filter, leaves the selection and the list, as in WPF.
- Items in the list that the control doesn't have stay in the list and are selected when they come.
- With `SelectionMode="Single"` the control selects the first item of the list it has; a pick replaces that item in the
  list.
- A list changed on another thread is shown on the control's thread.
- A `SelectionChanged` from a combo box inside a row is not taken.
- A list that can't change (read-only or fixed size) is shown but not written to; that is traced once per control.

## 🔗 Related

- **DataGridBehaviors** (Atc.Wpf.Controls) - Enter and a double-click run a command for the row's item
- **CheckListBox**, **MultiSelectComboBox** (Atc.Wpf.Controls) - Multi-select controls with a bindable selection of
  their own

## 🎮 Sample Application

See **Wpf > Helpers > SelectionHelper** in the sample application: a ListBox and a DataGrid bound to the same list, which the view model also changes.
