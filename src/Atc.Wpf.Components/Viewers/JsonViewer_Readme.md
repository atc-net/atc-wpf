# 📋 JsonViewer

A tree-view control for displaying and navigating JSON data with syntax highlighting and theme support.

## 🔍 Overview

`JsonViewer` parses a JSON string and displays it as an expandable/collapsible tree view. It supports light and dark themes, an action bar with copy/expand/collapse buttons, and theme-aware syntax coloring. The viewer automatically responds to application theme changes.

## 📍 Namespace

```csharp
using Atc.Wpf.Components.Viewers;
```

## 🚀 Usage

### Basic Usage

```xml
<viewers:JsonViewer Data="{Binding JsonString}" />
```

### Start Collapsed

```xml
<viewers:JsonViewer Data="{Binding JsonData}" StartExpanded="False" />
```

### Without Action Bar

```xml
<viewers:JsonViewer
    Data="{Binding ResponseJson}"
    ShowActionAndInformationBar="False" />
```

### Suppress Errors

```xml
<!-- Don't show the error for a text that is not JSON (ErrorMessage still holds it) -->
<viewers:JsonViewer
    Data="{Binding RawData}"
    SuppressErrorMessages="True" />
```

### Programmatic Loading

```csharp
jsonViewer.Load(jsonString);
```

## ⚙️ Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Data` | `string` | `null` | JSON string to display |
| `ShowActionAndInformationBar` | `bool` | `true` | Show the toolbar with copy/expand/collapse buttons |
| `SuppressErrorMessages` | `bool` | `false` | Hide the error shown above the tree for a text that is not JSON |
| `ErrorMessage` | `string?` | `null` | Read-only: why the last text could not be shown (not JSON), or `null` while the document is shown |
| `StartExpanded` | `bool` | `true` | Whether the root starts expanded, showing the first level (deeper levels start collapsed; **Expand all** in the context menu opens everything) |
| `ThemeMode` | `ThemeMode` | `Light` | Color theme of this viewer (two-way bindable); viewers side by side can have different modes |

## 🔧 Action Bar

When `ShowActionAndInformationBar` is true, the toolbar provides:

| Button | Action |
|--------|--------|
| Copy | Copy JSON to clipboard |
| Expand all / collapse all | One `IconToggleButton` (`Kind="ExpandAll"`): arrows pointing out when everything is expanded, in when it is collapsed; it starts off, as only the root starts expanded |

## 📝 Notes

- The viewer automatically responds to `ThemeManager.Current.ThemeChanged` events
- Changing `Data` triggers a full re-render; changing `ThemeMode` recolours this viewer's tree and legend in place (the tree items, their expand state and other viewers are left alone). The colours come from `JsonColorSchema.GetBrush(themeMode, nodeType)`, so the process-wide `JsonColorSchema.SetThemeMode` does not change a viewer
- A text that is not JSON empties the tree and shows the error above it (in the theme's danger colour, announced politely to screen readers) unless `SuppressErrorMessages` is true. It never opens a message box, so a `Data` bound to an editor that updates on each key press is fine; the next valid text clears the error
- `ThemeMode` supports two-way binding and journaling

## 🔗 Related Controls

- **TerminalViewer** - Terminal-style output display with colored text

## 🎮 Sample Application

See the JsonViewer sample in the Atc.Wpf.Sample application under **Wpf.Components > Viewers > JsonViewer** for interactive examples.
