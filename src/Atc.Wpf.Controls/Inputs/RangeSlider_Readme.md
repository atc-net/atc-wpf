# 📏 RangeSlider

A dual-thumb slider for selecting a value range within a minimum and maximum.

## 🔍 Overview

`RangeSlider` provides two draggable thumbs on a track for selecting a range of values (e.g., a price range or date range). It lays out horizontally or vertically, supports step snapping, a minimum distance between the thumbs, dragging the whole range by the part between the thumbs, tick marks, value tooltips, customizable track and thumb styling, and full keyboard navigation with Shift and PageUp/PageDown for larger moves. The highlighted range between the two thumbs is visually distinct.

## 📍 Namespace

```csharp
using Atc.Wpf.Controls.Inputs;
```

## 🚀 Usage

### Basic Range Slider

```xml
<inputs:RangeSlider
    Minimum="0"
    Maximum="100"
    RangeStart="{Binding MinPrice}"
    RangeEnd="{Binding MaxPrice}" />
```

### With Step Snapping

```xml
<inputs:RangeSlider
    Minimum="0"
    Maximum="1000"
    Step="50"
    RangeStart="200"
    RangeEnd="800" />
```

### Vertical, with a Minimum Range and Ticks

```xml
<!-- The minimum at the bottom; the thumbs stay at least 10 apart; a tick every 25 on both sides -->
<inputs:RangeSlider
    Height="240"
    Orientation="Vertical"
    Minimum="0"
    Maximum="100"
    MinimumRange="10"
    TickPlacement="Both"
    TickFrequency="25"
    RangeStart="{Binding From}"
    RangeEnd="{Binding To}" />
```

Drag the part between the thumbs to move the whole range; it keeps its size and stops at `Minimum` and `Maximum`. Set `IsRangeDragEnabled="False"` to leave only the thumbs.

### Custom Formatting

```xml
<!-- Currency format in tooltips -->
<inputs:RangeSlider
    Minimum="0"
    Maximum="500"
    RangeStart="100"
    RangeEnd="400"
    ToolTipFormat="C0"
    ShowValueToolTips="True" />
```

### 🎨 Custom Styling

```xml
<inputs:RangeSlider
    Minimum="0"
    Maximum="100"
    RangeStart="25"
    RangeEnd="75"
    TrackBackground="LightGray"
    RangeHighlightBrush="DodgerBlue"
    ThumbBrush="White"
    ThumbHoverBrush="AliceBlue"
    ThumbPressedBrush="LightBlue"
    ThumbSize="24"
    TrackHeight="6" />
```

## ⚙️ Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Minimum` | `double` | `0.0` | Minimum allowed value |
| `Maximum` | `double` | `100.0` | Maximum allowed value |
| `RangeStart` | `double` | `0.0` | Lower bound of selected range (two-way bindable) |
| `RangeEnd` | `double` | `100.0` | Upper bound of selected range (two-way bindable) |
| `MinimumRange` | `double` | `0.0` | Smallest distance between `RangeStart` and `RangeEnd`; a negative value counts as 0 |
| `Step` | `double` | `1.0` | Snap increment for values |
| `Orientation` | `Orientation` | `Horizontal` | `Horizontal` (minimum on the left) or `Vertical` (minimum at the bottom) |
| `IsRangeDragEnabled` | `bool` | `true` | Whether the part between the thumbs can be dragged to move the whole range |
| `TickPlacement` | `TickPlacement` | `None` | Tick marks above (left of a vertical slider), below (right of it), both or none |
| `TickFrequency` | `double` | `1.0` | Distance between tick marks, from `Minimum` |
| `Ticks` | `DoubleCollection?` | `null` | Values to show tick marks at, instead of one every `TickFrequency` |
| `ShowValueToolTips` | `bool` | `true` | Show each thumb's value in a tooltip |
| `ToolTipFormat` | `string` | `"N0"` | .NET format string for the tooltip values, in the slider's `Language` |
| `TrackBackground` | `Brush?` | `null` | Background brush for the track |
| `RangeHighlightBrush` | `Brush?` | `null` | Brush for the highlighted range area |
| `ThumbBrush` | `Brush?` | `null` | Default thumb color |
| `ThumbHoverBrush` | `Brush?` | `null` | Thumb color on hover |
| `ThumbPressedBrush` | `Brush?` | `null` | Thumb color when pressed |
| `ThumbSize` | `double` | `20.0` | Diameter of thumb controls |
| `TrackHeight` | `double` | `4.0` | Thickness of the track bar (its width when vertical) |

## 📡 Events

| Event | Type | Description |
|-------|------|-------------|
| `RangeChanged` | `RoutedEventHandler` | Raised when either RangeStart or RangeEnd changes |

## ⌨️ Keyboard Navigation

| Key | Action |
|-----|--------|
| `Left` / `Down` | Decrease focused thumb by one step |
| `Right` / `Up` | Increase focused thumb by one step |
| `Shift + Arrow` | Move by 10x step increment |
| `PageUp` / `PageDown` | Increase / decrease the focused thumb by 10x step increment |
| `Home` | Set focused thumb to minimum (lower thumb) or as close to the lower thumb as `MinimumRange` allows (upper thumb) |
| `End` | Set focused thumb as close to the upper thumb as `MinimumRange` allows (lower thumb) or to maximum (upper thumb) |

## 📝 Notes

- `RangeEnd` is always coerced to be at least `MinimumRange` above `RangeStart` (`MinimumRange` is at most the whole of `Minimum` to `Maximum`), and the thumbs stop that far apart when dragged or moved with the keyboard
- Both range values are clamped within `Minimum` and `Maximum`, and `Maximum` is never below `Minimum`
- The clamping is WPF value coercion: each property keeps the value it was given, so the order in which `Minimum`, `Maximum`, `MinimumRange`, `RangeStart` and `RangeEnd` are set (XAML attribute order, bindings) does not matter. A two-way bound range that stays out of bounds once data binding has settled is written back to the source clamped
- Values snap to the nearest `Step` increment during drag
- Dragging the whole range snaps its start to the step and moves the end as far, so the range keeps its size; `RangeChanged` is raised once per move
- A vertical slider has its minimum at the bottom; arrow Up and PageUp increase the focused thumb. The default style gives it a width of 32 and a minimum height of 100 (set `Height` or let it stretch)
- Tick marks are drawn with WPF's `TickBar`, in the slider's `Foreground`, and line up with the centres of the thumbs
- The template parts are `PART_Track`, `PART_RangeHighlight`, `PART_LowerThumb`, `PART_UpperThumb` and the optional `PART_RangeThumb` (the part between the thumbs to drag); the thumb brushes are bound from the slider, so the template works also where the theme is in a window's resources
- Click a thumb to give it keyboard focus, then use arrow keys
- Both `RangeStart` and `RangeEnd` support two-way binding by default

## 🔗 Related Controls

- **Rating** - Interactive value selection
- **ToggleSwitch** - Binary on/off selection

## 🎮 Sample Application

See the RangeSlider sample in the Atc.Wpf.Sample application under **Wpf.Controls > Inputs > RangeSlider** for interactive examples.
