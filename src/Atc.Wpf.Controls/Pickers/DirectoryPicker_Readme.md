# 📁 DirectoryPicker

A text box with a browse button for selecting a single folder.

## 🔍 Overview

`DirectoryPicker` combines an editable `TextBox` that shows the folder path with a browse button that opens the standard Windows `OpenFolderDialog`. The selected folder is exposed as a `DirectoryInfo` through `Value`, and the path text through `DisplayValue`; the two are kept in sync in both directions. The dialog title and start folders are configurable through properties.

## 📍 Namespace

```csharp
using Atc.Wpf.Controls.Pickers;
```

## 🚀 Usage

### Basic Example

```xml
<atc:DirectoryPicker Value="{Binding OutputFolder}" />
```

### Title and Watermark

```xml
<atc:DirectoryPicker
    Title="- Select Directory - "
    WatermarkText="Select a directory"
    ShowClearTextButton="True" />
```

### Start Directory

```xml
<atc:DirectoryPicker
    InitialDirectory="C:\Projects"
    RootDirectory="C:\" />
```

### Handling Changes

```xml
<atc:DirectoryPicker ValueChanged="OnDirectoryChanged" />
```

```csharp
private void OnDirectoryChanged(object sender, RoutedPropertyChangedEventArgs<DirectoryInfo?> e)
{
    var newDirectory = e.NewValue;
}
```

### Recent Folders

Give the picker a `RecentItemsStore` (from `Atc.Wpf.Collections`) and it shows a small arrow next to the browse
button. The arrow opens the recently used folders, newest first, and a "Clear list" entry:

```csharp
public RecentItemsStore RecentFolders { get; } =
    new(Path.Combine(appDataFolder, "recent-folders.json"), capacity: 5);
```

```xml
<atc:DirectoryPicker Value="{Binding Folder}" RecentStore="{Binding RecentFolders}" />
```

- A folder chosen by browsing or from the list is added (and moves to the top); a value set by a binding or typed
  into the text box is not
- A folder that can't be reached now (an offline network share, a removed USB disk) stays in the list, dimmed with a
  tooltip. The list opens at once; the check runs in the background and gives up after 3 seconds
- The arrow is dimmed while the list is empty. `ShowRecent="False"` hides it
- One store can be shared by several pickers and windows; they follow each other's changes

## ⚙️ Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Value` | `DirectoryInfo?` | `null` | The selected folder. Two-way by default |
| `DisplayValue` | `string?` | `null` | The path text shown in the text box. Two-way by default; typing a path updates `Value` |
| `Title` | `string` | `null` | Dialog title. When empty, a localized "Select directory" text is used |
| `DefaultDirectory` | `string` | `""` | Dialog `DefaultDirectory` |
| `InitialDirectory` | `string` | `""` | Dialog `InitialDirectory`. When empty, the current `Value` is used if it exists |
| `RootDirectory` | `string` | `""` | Dialog `RootDirectory` |
| `RecentStore` | `RecentItemsStore?` | `null` | The recently used folders offered in a drop-down next to the browse button; `null` shows none |
| `ShowRecent` | `bool` | `true` | Whether the recent drop-down is shown when `RecentStore` is set |
| `ShowClearTextButton` | `bool` | `false` | Shows a clear button inside the text box |
| `WatermarkText` | `string` | `""` | Watermark shown when the text box is empty |
| `WatermarkAlignment` | `TextAlignment` | `Left` | Alignment of the watermark |
| `WatermarkTrimming` | `TextTrimming` | `None` | Trimming of the watermark |

## 📡 Events

| Event | Type | Description |
|-------|------|-------------|
| `ValueChanged` | Routed (bubble), `RoutedPropertyChangedEventHandler<DirectoryInfo?>` | Raised when `Value` changes |

## 📝 Notes

- The dialog is opened with `Multiselect = false`; only one folder can be selected
- Clearing the text sets `Value` to `null`
- The picker keeps the `DataContext` it inherits, so a plain `{Binding X}` set on it resolves against your view model; its internal layout binds to the picker's own properties
- Includes a dedicated automation peer (`DirectoryPickerAutomationPeer`) for UI automation (the value pattern, and its control type named in the app's language)
- The browse button is named and has a tooltip ("Select a directory" in the app's language) for screen readers

## 🔗 Related Controls

- **FilePicker** - Select a file instead of a folder
- **LabelDirectoryPicker** - Labeled form-control wrapper (`Atc.Wpf.Forms`)

## 🎮 Sample Application

See the DirectoryPicker sample in the Atc.Wpf.Sample application under **Wpf.Controls > Pickers > DirectoryPicker** for interactive examples.
