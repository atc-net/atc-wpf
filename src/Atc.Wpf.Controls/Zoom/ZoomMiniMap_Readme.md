# 🗺️ ZoomMiniMap

A minimap control that shows a scaled overview of `ZoomBox` content with a draggable viewport indicator.

## 🔍 Overview

`ZoomMiniMap` renders a live thumbnail of the content hosted by a `ZoomBox` (or `ZoomScrollViewer`) using a `VisualBrush`, and overlays a rectangle that represents the currently visible viewport. Dragging the rectangle pans the zoomed view, Shift+drag draws a new region to zoom to, and double-clicking snaps the view to the clicked point. It is the overview companion to `ZoomBox` and is used by `ZoomBrowserView`.

## 📍 Namespace

```csharp
using Atc.Wpf.Controls.Zoom;
```

## 🚀 Usage

### Basic Example

Give the minimap its zoom box with `ZoomBox`, as the rulers take theirs. A `ZoomScrollViewer`'s zoom box is its
`ZoomContent`:

```xml
<atc:ZoomScrollViewer x:Name="MyZoom" ZoomInitialPosition="FitScreen">
    <Canvas Width="800" Height="600">
        <!-- Your content here -->
    </Canvas>
</atc:ZoomScrollViewer>

<atc:ZoomMiniMap
    Height="200"
    BorderBrush="{DynamicResource AtcApps.Brushes.Gray6}"
    BorderThickness="1"
    ZoomBox="{Binding ZoomContent, ElementName=MyZoom}" />
```

Without `ZoomBox`, the minimap uses its `DataContext`, which must then be the `ZoomScrollViewer` or the `ZoomBox`
(as before):

```xml
<atc:ZoomMiniMap DataContext="{Binding ElementName=MyZoom}" />
```

### Explicit Visual Element

By default the minimap paints the content of its zoom box (or of the `ContentControl` set as `DataContext`). Use `VisualElement` to point it at a specific element:

```xml
<atc:ZoomMiniMap
    DataContext="{Binding ElementName=MyZoom}"
    VisualElement="{Binding ElementName=MyZoom, Path=Content}" />
```

## ⚙️ Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `ZoomBox` | `ZoomBox?` | `null` | The zoom box the minimap shows and drives. When `null`, the `DataContext` is used: a `ZoomBox`, or a `ZoomScrollViewer`'s zoom box |
| `VisualElement` | `FrameworkElement?` | `null` | Element rendered as the minimap background. When `null`, the content of `ZoomBox` is used, else the `Content` of the `DataContext` (`ContentControl`) |
| `ViewportBorderBrush` | `Brush?` | `null` | Brush for the viewport indicator borders (`null` = the template brush, `AtcApps.Brushes.Accent` by default) |
| `ViewportBorderThickness` | `double?` | `null` | On-screen thickness of the viewport indicator borders (`null` = the control's `BorderThickness`) |

## 🖱️ Mouse Interaction

| Gesture | Action |
|---------|--------|
| Drag | Pans the viewport indicator (and the zoomed view) |
| Shift + Drag | Draws a sizing rectangle and animates the zoom to that region on release |
| Double-click | Snaps (animated) the view to the clicked point |

## 📝 Notes

- `ZoomBox` wins over the `DataContext`. With neither a `ZoomBox` nor a `DataContext` that is a `ZoomBox` or a `ZoomScrollViewer`, mouse interaction is ignored (nothing is thrown)
- The zoom state is saved (`SaveZoom`) before each pan or drag-zoom, so minimap navigation participates in the zoom undo history
- The minimap background is a `VisualBrush` of the content and follows its size changes
- The default template is a `Viewbox` hosting a `Canvas` (`PART_Content`) with a dragging border (`PART_DraggingBorder`) and a hidden sizing border (`PART_SizingBorder`)
- The default template draws the viewport indicator with the `AtcApps.Brushes.Accent` brush; set `ViewportBorderBrush` to override it
- The viewport indicator lives inside a `Viewbox`, so its thickness (`ViewportBorderThickness`, or the control's `BorderThickness` when not set) is scaled to the content size to keep a constant on-screen width

## 🔗 Related Controls

- **ZoomBox** - The zoom and pan control the minimap navigates
- **ZoomScrollViewer** - ScrollViewer wrapper around `ZoomBox`; its `ZoomContent` is the zoom box to give the minimap
- **ZoomRuler** - Rulers that follow the zoom/pan state
- **ZoomBrowserView** - Composite zoom browser that includes a minimap

## 🎮 Sample Application

See the ZoomBox sample in the Atc.Wpf.Sample application under **Wpf.Controls > Zoom > ZoomBox** (MiniMap panel) for interactive examples.
