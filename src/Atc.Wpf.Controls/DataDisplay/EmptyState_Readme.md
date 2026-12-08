# 🫙 EmptyState

Says what to do when a list or grid has nothing to show: "No cameras yet, add one", or, when a filter hides every item,
"No camera matches the search". Attached to any `ItemsControl`: `DataGrid`, `ListBox`, `ListView`, `TreeView`, ...

## Overview

An empty list looks broken. `EmptyState` lays content over the items area while the control shows no items, and takes
it away when an item comes:

- **`EmptyState.Content`**: shown while the control has no items. A text, an `EmptyStateMessage` or any content.
- **`EmptyState.FilteredContent`**: shown instead while a filter hides every item: the control shows nothing, but its
  source has items. Without it, `Content` is shown then too.
- **`EmptyStateMessage`**: the ready look, with an icon, a title, a line of help and an optional button.
- **`EmptyState.IsEmpty`**: read-only, for triggers ("hide the toolbar while the list is empty").

The content lies over the items area: below a `DataGrid`'s column headers, which stay. A click on it goes through to
the control (a right-click still opens the grid's context menu); only a button, such as the one of an
`EmptyStateMessage`, takes its click.

## Namespace

```csharp
using Atc.Wpf.Controls.DataDisplay;
```

In XAML: the `atc` namespace (`https://github.com/atc-net/atc-wpf/tree/main/schemas`).

## Usage

### A text

```xml
<ListBox
    ItemsSource="{Binding Path=RecentFiles}"
    atc:EmptyState.Content="{atcTranslation:Resx ResxName=MyApp.Resources.Translations, Key=NoRecentFiles}" />
```

A text is centred, wrapped, in the theme's `AtcApps.Brushes.Gray5` and font size 16.

### Nothing at all, or nothing that matches

```xml
<DataGrid
    ItemsSource="{Binding Path=Cameras}"
    atc:DataGridFilter.IsEnabled="True"
    atc:DataGridFilter.SearchText="{Binding Path=SearchText}"
    atc:EmptyState.Content="No cameras yet"
    atc:EmptyState.FilteredContent="No camera matches the search" />
```

"Filtered" is worked out from what the control shows, so every kind of filter counts: `ICollectionView.Filter`, a
`CollectionViewSource` filter, `DataGridFilter` (column filters and the search) and a `DataView.RowFilter`.

### The ready look, with a button

```xml
<DataGrid ItemsSource="{Binding Path=Cameras}">
    <atc:EmptyState.Content>
        <atc:EmptyStateMessage
            Command="{Binding Path=AddCameraCommand}"
            CommandText="Add a camera"
            Description="Add a camera to see it here."
            Icon="{x:Static atc:MediaIcons.Camera}"
            Title="No cameras yet" />
    </atc:EmptyState.Content>
</DataGrid>
```

The message's bindings use the control's `DataContext`; it also takes the control's `FlowDirection` and `Language`.

### In a style

An element can be shown in one place only, so a style shared by several controls gives a template instead:

```xml
<Style TargetType="ListBox">
    <Setter Property="atc:EmptyState.Content" Value="{Binding Path=EmptyText}" />
    <Setter Property="atc:EmptyState.ContentTemplate">
        <Setter.Value>
            <DataTemplate>
                <atc:EmptyStateMessage Title="{Binding}" />
            </DataTemplate>
        </Setter.Value>
    </Setter>
</Style>
```

### Hide something else while the list is empty

```xml
<StackPanel>
    <StackPanel.Style>
        <Style TargetType="StackPanel">
            <Style.Triggers>
                <DataTrigger Binding="{Binding ElementName=CameraGrid, Path=(atc:EmptyState.IsEmpty)}" Value="True">
                    <Setter Property="Visibility" Value="Collapsed" />
                </DataTrigger>
            </Style.Triggers>
        </Style>
    </StackPanel.Style>
</StackPanel>
```

## EmptyState (attached properties)

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Content` | `object?` | `null` | Shown while the control has no items |
| `FilteredContent` | `object?` | `null` | Shown while a filter hides every item; `Content` when not set |
| `ContentTemplate` | `DataTemplate?` | `null` | Shows `Content` and `FilteredContent`; use it in a shared style |
| `IsEmpty` | `bool` (read-only) | `false` | Whether the control shows no items, also when a filter hides them all. Kept while `Content` or `FilteredContent` is set |

## EmptyStateMessage

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Icon` | `Geometry?` | `null` | The icon above the title, drawn as the built-in icons are (a round stroke in a 24 × 24 box), 48 pixels |
| `Title` | `string?` | `null` | The title, 16 pixels and semi-bold |
| `Description` | `string?` | `null` | A line of help under the title |
| `Command` | `ICommand?` | `null` | The button's command |
| `CommandParameter` | `object?` | `null` | The command's parameter |
| `CommandText` | `string?` | `null` | The button's text; without it, or without `Command`, there is no button |

A part without a value is left out.

## Notes

- The new-item row of a `DataGrid` (`CanUserAddRows`) is not an item: an empty grid with it shows the content. A row
  that is being added is an item.
- The source is followed too, without keeping the control alive (a weak event): an item added behind a filter switches
  from `Content` to `FilteredContent`. A `DataTable` is followed while the control is loaded.
- The content is in the window's adorner layer, clipped to the items area, and is hidden while the control is.
- A list without a scroll viewer in its template gets the content over the whole control. A list in a popup without an
  adorner layer gets none, and so does a `ComboBox` (its items are in its drop-down); `IsEmpty` is kept for both.
- An element given as content to two controls is shown in the first one only; a warning is traced once.

## Related Controls

- `DataGridFilter`: column filters and a search for the `DataGrid` (`src/Atc.Wpf.Controls/DataGrids/DataGridFilter_Readme.md`)
- `Alert`: a message inside the content, not over an empty list
- The built-in icons (`MediaIcons`, `ActionIcons`, ...) for `EmptyStateMessage.Icon`

## Sample Application

Navigate to **Wpf.Controls > DataDisplay > EmptyState** in the sample application.