# 🧭 NavigationView

An application shell with a collapsible navigation pane, a back button and a content area, wired to `INavigationService`.

## 🔍 Overview

`NavigationView` shows `MenuItems` at the top of the pane and `FooterMenuItems` (for example Settings) at the bottom. The hamburger button switches between the open pane (icons and labels) and the compact pane (icons only).

- An item's own `MenuItems` are shown under it, indented, while it is expanded: click it, or press Right, to open it
- `Header` is shown above the content, for example the name of the page
- `PaneDisplayMode` puts the pane beside the content (`Left`, the default), keeps it compact or hidden and opens it over the content (`LeftCompact`, `LeftMinimal`), or follows the width of the view (`Auto`)
- `ShowSearchBox` shows a search box at the top of the pane that filters the items by `SearchText`

Set `NavigationService` and the view drives and follows it:

- Invoking an item with a `TargetViewModelType` navigates to that ViewModel, passing the item's `NavigationParameters`
- The service's current ViewModel is shown as `Content`; map each ViewModel to a view with a `DataTemplate`
- Back, forward and navigation from code select the item that targets the new ViewModel (or clear the selection when no item does)
- A navigation blocked by an `INavigationGuard` keeps the previous selection, without raising `SelectionChanged`
- The back button is enabled while the service can go back

Without a service, `NavigationView` is a selection control: handle `SelectionChanged` or `ItemInvoked` and set `Content` yourself.

## 📍 Namespace

```csharp
using Atc.Wpf.Controls.Navigation;
using Atc.Wpf.Navigation; // INavigationService, NavigationService
```

## 🚀 Usage

### Shell bound to a navigation service

```xml
<UserControl.Resources>
    <DataTemplate DataType="{x:Type vm:HomeViewModel}">
        <views:HomeView />
    </DataTemplate>
    <DataTemplate DataType="{x:Type vm:SettingsViewModel}">
        <views:SettingsView />
    </DataTemplate>
</UserControl.Resources>

<atc:NavigationView NavigationService="{Binding NavigationService}" PaneTitle="My application">
    <atc:NavigationViewItem Content="Home" TargetViewModelType="{x:Type vm:HomeViewModel}">
        <atc:NavigationViewItem.Icon>
            <TextBlock FontFamily="Segoe MDL2 Assets" Text="&#xE80F;" />
        </atc:NavigationViewItem.Icon>
    </atc:NavigationViewItem>

    <atc:NavigationView.FooterMenuItems>
        <atc:NavigationViewItem Content="Settings" TargetViewModelType="{x:Type vm:SettingsViewModel}" />
    </atc:NavigationView.FooterMenuItems>
</atc:NavigationView>
```

```csharp
public MainWindowViewModel()
{
    NavigationService = new NavigationService(type => serviceProvider.GetRequiredService(type));
    NavigationService.NavigateTo<HomeViewModel>();
}

public INavigationService NavigationService { get; }
```

### Item that runs an action instead of navigating

```xml
<atc:NavigationViewItem
    Command="{Binding ShowAboutCommand}"
    Content="About"
    SelectsOnInvoked="False" />
```

### Child items

An item with child items opens and closes when it is invoked. Set `SelectsOnInvoked="False"` when it only groups its child items; give it a `TargetViewModelType` when it is a page of its own as well.

```xml
<atc:NavigationViewItem Content="Devices" SelectsOnInvoked="False">
    <atc:NavigationViewItem.MenuItems>
        <atc:NavigationViewItem Content="Cameras" TargetViewModelType="{x:Type vm:CamerasViewModel}" />
        <atc:NavigationViewItem Content="Sensors" TargetViewModelType="{x:Type vm:SensorsViewModel}" />
    </atc:NavigationViewItem.MenuItems>
</atc:NavigationViewItem>
```

### Header, adaptive pane and search

```xml
<atc:NavigationView
    Header="{Binding RelativeSource={RelativeSource Self}, Path=SelectedItem.Content}"
    NavigationService="{Binding NavigationService}"
    PaneDisplayMode="Auto"
    ShowSearchBox="True">
    ...
</atc:NavigationView>
```

With `Auto` the pane is hidden below `CompactModeThresholdWidth` (641), compact below `ExpandedModeThresholdWidth` (1008) and beside the content from there; `DisplayMode` tells which one it is now.

## ⚙️ Properties

### NavigationView

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `MenuItems` | `ObservableCollection<NavigationViewItem>` | empty | Items at the top of the pane (content property) |
| `FooterMenuItems` | `ObservableCollection<NavigationViewItem>` | empty | Items at the bottom of the pane |
| `SelectedItem` | `NavigationViewItem?` | `null` | The selected item from either collection (two-way) |
| `NavigationService` | `INavigationService?` | `null` | The service the view drives and follows |
| `Content` | `object?` | `null` | The content area; with a service, the current ViewModel |
| `ContentTemplate` | `DataTemplate?` | `null` | Template for `Content` |
| `ContentTemplateSelector` | `DataTemplateSelector?` | `null` | Template selector for `Content` |
| `Header` | `object?` | `null` | Shown above the content; the header row is hidden while it is `null` (but in the minimal display mode, which puts the pane's buttons there) |
| `HeaderTemplate` | `DataTemplate?` | `null` | Template for `Header` |
| `PaneTitle` | `object?` | `null` | Title next to the hamburger button, hidden when the pane is compact |
| `IsPaneOpen` | `bool` | `true` | Open (icons and labels) or compact (icons only) pane (two-way); in the compact and minimal display modes the open pane lies over the content |
| `PaneDisplayMode` | `NavigationViewPaneDisplayMode` | `Left` | `Left`, `LeftCompact`, `LeftMinimal` or `Auto` |
| `DisplayMode` | `NavigationViewDisplayMode` | `Expanded` | How the pane is shown now: `Expanded`, `Compact` or `Minimal` (read-only). The pane opens when it turns `Expanded` and closes when it turns `Compact` or `Minimal` |
| `CompactModeThresholdWidth` | `double` | `641` | With `Auto`, the width from which the pane is compact instead of hidden |
| `ExpandedModeThresholdWidth` | `double` | `1008` | With `Auto`, the width from which the pane is beside the content |
| `ShowSearchBox` | `bool` | `false` | Shows a search box at the top of the pane; in the compact pane a search button opens the pane and puts the focus in it |
| `SearchText` | `string?` | `null` | Filters the menu items, ignoring case (two-way); filters also with an app's own search box |
| `OpenPaneLength` | `double` | `240` | Pane width when open |
| `CompactPaneLength` | `double` | `48` | Pane width when compact; also sizes the icon column |
| `IsBackButtonVisible` | `bool` | `true` | Shows the back button |
| `IsBackEnabled` | `bool` | `false` | Whether the service can go back; set by the view |
| `PaneBackground` | `Brush?` | theme `Gray10` | Pane background |

### NavigationViewItem

`NavigationViewItem` is a `ButtonBase`, so `Command`, `CommandParameter` and `Click` are available too.

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Content` | `object?` | `null` | The label |
| `Icon` | `object?` | `null` | Shown in the icon column, also when the pane is compact |
| `TargetViewModelType` | `Type?` | `null` | ViewModel to navigate to when invoked |
| `NavigationParameters` | `NavigationParameters?` | `null` | Parameters passed with that navigation |
| `SelectsOnInvoked` | `bool` | `true` | Set to `false` for items that only run an action or only group their child items |
| `IsSelected` | `bool` | `false` | Set by the view |
| `MenuItems` | `ObservableCollection<NavigationViewItem>` | empty | Child items, shown under the item while it is expanded and the pane is open |
| `IsExpanded` | `bool` | `false` | Whether the child items are shown (two-way) |
| `HasMenuItems` | `bool` | `false` | Whether the item has child items (read-only) |
| `Depth` | `int` | `0` | 0 for a top item, 1 for its child items, and so on; set by the view (read-only) |
| `IsChildSelected` | `bool` | `false` | A selected item under this one can't be seen, so this one shows the selection mark; set by the view (read-only) |

## 🔔 Events and methods

| Member | Description |
|--------|-------------|
| `SelectionChanged` | `SelectedItem` changed (`OldItem`, `NewItem`) |
| `ItemInvoked` | An item was invoked, also when it does not select or navigate; raised before the selection changes |
| `GoBack()` | Navigates back through the service; returns `false` when it cannot |

## 📝 Notes

- The Up and Down arrows move the focus between the items that are shown, from the menu into the footer, without wrapping around; Home and End go to the first and the last item. Moving the focus does not select; Enter or Space invokes the focused item
- Right opens a closed item with child items, and on an open one goes to its first child item; Left closes an open item, and on a child item goes to its parent. Right to left the two arrows swap. Opening and closing does not select
- Child items are shown only while the pane is open: in the compact pane, invoking an item with child items opens the pane with it expanded. Navigation from code does not open the items above the item it selects; the nearest item above it that is shown has the selection mark instead (`IsChildSelected`)
- A child item the app hid with `Visibility` stays hidden when its parent opens: the view hides child items on top of their own `Visibility`. The child items of an item the app hides or disables are hidden or disabled with it, as the view lists child items in the same panel as their parent, not inside it
- In the compact and minimal display modes the open pane closes again when an item without child items is invoked, on Escape (the focus goes to the button that opens the pane) or on a click beside it, and when `Auto` crosses a threshold. In the minimal display mode the back button and the hamburger button are in the header row
- The search shows the menu items whose text (as for the tooltip below) holds `SearchText`, ignoring case in the language of the UI (`CultureManager.UiCulture`), with the items above them, and shows a match under its parent also when the parent is not expanded; `IsExpanded` is left alone, also when Enter invokes a parent. The footer items are not filtered. In the search box Enter invokes the first match that is shown, Down goes to the first item shown and Escape clears the text
- To UI Automation the view is a pane with the Selection pattern (one selected item) and each item a list item with Invoke and SelectionItem; a new selection raises ElementSelected on the item. An item with child items has the ExpandCollapse pattern too (an item without has none), and each item tells its place among the items it is listed with (`PositionInSet`, `SizeOfSet`)
- In the compact pane (`IsPaneOpen="False"`) an item without a tooltip of its own shows its text (`Content` when it is a string, otherwise `AutomationProperties.Name`) as a tooltip
- Two items may target the same ViewModel type; navigation from code then selects the first one, unless the selected item already targets it
- The view listens to the service's `Navigated` event weakly while `NavigationService` is set, so a long-lived (singleton) service does not keep a closed view alive; there is nothing to clear
- Template parts: `PART_MenuItemsHost` and `PART_FooterMenuItemsHost` (panels; child items are hosted in the same panel, after their parent), `PART_BackButton`, `PART_HeaderBackButton`, `PART_PaneToggleButton`, `PART_HeaderPaneToggleButton` and `PART_SearchButton` (`ButtonBase`), `PART_SearchBox` (`TextBox`), `PART_LightDismissLayer` (takes a click beside the pane over the content), plus `PART_Pane`, `PART_PaneSpace`, `PART_HeaderRow`, `PART_Header` and `PART_SearchRow` in the default template. The item's template has `PART_Indent`, whose width the item sets to 16 per level

## 🔗 Related Controls

- **INavigationService / NavigationService** - ViewModel navigation with history and guards (`docs/Navigation/@Readme.md`)
- **Breadcrumb** - Shows a navigation path
- **Segmented** - Switches between a few views inline

## 🎮 Sample Application

See **Wpf.Controls > Navigation > NavigationView** in the sample application.