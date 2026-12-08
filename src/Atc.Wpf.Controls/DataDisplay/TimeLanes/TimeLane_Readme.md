# 🎚️ TimeLane

One lane of time: background ranges (such as gaps in a recording), measured values as bars, bands (such as motion
events), markers (such as bookmarks), a playhead and a now line. On its own it is a recording's activity strip; in a
`TimeLaneView` it is one row of many.

## Overview

- **Four kinds of data**, each a list of plain records:
  - `Ranges` (`TimeRange`): drawn over the full height, a brush per category.
  - `Values` (`TimeValue`): bars scaled to `ValueMaximum`, linear or square root; a value that was not measured is a
    dim block.
  - `Bands` (`TimeRange`): a thin strip at the bottom (or the top).
  - `Markers` (`TimeMarker`): a line with a small triangle.
- **Fast with a lot of data**: the lists are sorted once per change; only the visible window is drawn, with one bar
  per device pixel (the largest or the average of the values under it), in frozen geometries kept until the data, the
  window, the size or the DPI change. The playhead and the now line are on a layer of their own: moving them draws two
  lines.
- **Mouse**: a click seeks, a drag pans, the wheel zooms about the mouse, Shift and the wheel pan, a tool tip follows
  the mouse with what lies under it, a right-click opens the menu you give for that point.
- **Keys**: see below.
- **Screen readers** get a slider: its value is the playhead in seconds from the start, setting it seeks.

## Namespace

```csharp
using Atc.Wpf.Controls.DataDisplay;
```

In XAML: the `atc` namespace (`https://github.com/atc-net/atc-wpf/tree/main/schemas`).

## Usage

### A recording's activity strip

```xml
<atc:TimeRuler LabelMode="Elapsed" Viewport="{Binding Path=Viewport}" />
<atc:TimeLane
    Height="48"
    AutomationProperties.Name="Recording activity"
    Bands="{Binding Path=Zones}"
    CategoryBrushes="{Binding Path=ZoneBrushes}"
    HoverToolTipOpening="OnHoverToolTipOpening"
    LabelMode="Elapsed"
    PlayheadFollow="Page"
    Position="{Binding Path=Position}"
    TimeContextMenuOpening="OnTimeContextMenuOpening"
    ValueMaximum="100"
    ValueScale="SquareRoot"
    Values="{Binding Path=Activity}"
    Viewport="{Binding Path=Viewport}" />
```

```csharp
public TimeViewport Viewport { get; } = new(start, start + length) { MinimumVisibleSpan = TimeSpan.FromMinutes(1) };
```

### Hover content and a context menu per point

```csharp
private void OnHoverToolTipOpening(object sender, TimeLaneHoverEventArgs e)
    => e.Content = e.Hit.Value is { HasValue: true } value ? $"Activity {value.Value:0} %" : "Not analysed";

private void OnTimeContextMenuOpening(object sender, TimeLaneContextMenuEventArgs e)
{
    var play = new MenuItem { Header = "Play from here" };
    play.Click += (_, _) => Play(e.Hit.Time);
    e.Menu = new ContextMenu { Items = { play } };
}
```

A `HoverToolTipTemplate` applied to the `TimeLaneHit` is the other way to shape the tool tip. Without either, the tool
tip is the time and the `ToolTip` text of each range, band and marker under the mouse.

## Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Viewport` | `TimeViewport?` | `null` | The time scale; share it with a ruler and other lanes |
| `Ranges` | `IReadOnlyList<TimeRange>?` | `null` | Background ranges, full height |
| `Values` | `IReadOnlyList<TimeValue>?` | `null` | Values drawn as bars |
| `Bands` | `IReadOnlyList<TimeRange>?` | `null` | Bands, a strip of `BandHeight` |
| `Markers` | `IReadOnlyList<TimeMarker>?` | `null` | Markers |
| `ValueMaximum` | `double` | `1` | The value of a full-height bar |
| `ValueScale` | `ValueScale` | `Linear` | `Linear`, or `SquareRoot` so a small value still shows |
| `ValueAggregation` | `TimeValueAggregation` | `Maximum` | The largest or the average of the values under one pixel |
| `BandPlacement` | `TimeBandPlacement` | `Bottom` | The band strip at the bottom or the top |
| `BandHeight` | `double` | `4` | The height of the band strip |
| `MinimumRangeWidth` | `double` | `3` | The narrowest a range or band is drawn, so a one-second event still shows |
| `Position` | `DateTimeOffset?` | `null` | The playhead (two-way); `null` draws none |
| `Now` | `DateTimeOffset?` | `null` | The now line |
| `NowRefreshInterval` | `TimeSpan?` | `null` | When set, `Now` is the current time, refreshed while the lane is loaded |
| `PlayheadFollow` | `TimePlayheadFollow` | `None` | `Page` or `Center` keep the playhead in the window |
| `SeekCommand` | `ICommand?` | `null` | Run with the `DateTimeOffset` of a click; without one a click sets `Position` |
| `NavigationLeadIn` | `TimeSpan` | `1 s` | How far before a band Ctrl+Left and Ctrl+Right put the playhead |
| `LabelMode` | `TimeRulerLabelMode` | `Clock` | How the hover tool tip writes the time |
| `RangeBrush` | `Brush?` | `AtcApps.Brushes.Gray8` | The brush of the ranges |
| `BandBrush` | `Brush?` | `AtcApps.Brushes.Accent` | The brush of the bands |
| `ValueBrush` | `Brush?` | `AtcApps.Brushes.Gray6` | The brush of the value bars |
| `MissingValueBrush` | `Brush?` | `AtcApps.Brushes.Gray.SemiTransparent` | The brush of the values not measured |
| `MarkerBrush` | `Brush?` | `AtcApps.Brushes.Accent` | The brush of the markers |
| `PlayheadBrush` | `Brush?` | `AtcApps.Brushes.ThemeForeground` | The brush of the playhead |
| `NowBrush` | `Brush?` | `AtcApps.Brushes.Danger` | The brush of the now line |
| `CategoryBrushes` | `IReadOnlyDictionary<string, Brush>?` | `null` | A brush per category for ranges, bands and markers |
| `Header` | `object?` | `null` | The header, and the name screen readers hear without `AutomationProperties.Name` |
| `HeaderWidth` | `double` | `0` | The width of the header column; `0` shows no header |
| `HeaderTemplate` | `DataTemplate?` | `null` | The template of the header |
| `HoverToolTipTemplate` | `DataTemplate?` | `null` | The template of the hover tool tip, applied to the `TimeLaneHit` |
| `IsSeekEnabled`, `IsZoomEnabled`, `IsPanEnabled`, `IsHoverToolTipEnabled`, `IsKeyboardEnabled` | `bool` | `true` | Switch each kind of input off |
| `WheelZoomModifiers` | `ModifierKeys` | `None` | The keys the wheel zooms with; a `TimeLaneView` sets Ctrl |

| Command | Description |
|---------|-------------|
| `ZoomInCommand`, `ZoomOutCommand` | Zoom about the playhead (or the middle) |
| `ResetZoomCommand` | Show the whole extent |
| `NextRangeCommand`, `PreviousRangeCommand` | Seek to the next or previous band, `NavigationLeadIn` before it |

| Method | Description |
|--------|-------------|
| `HitTest(point)` | What lies under a point: the time, the ranges and bands, the value and the nearest marker |
| `SeekTo(time)` | Seek as a click there does |
| `GetVisibleWindowText()` | The visible window as text, as screen readers get it |

## Events

| Event | Event args | Description |
|-------|------------|-------------|
| `TimeClicked` | `TimeLaneHitEventArgs` | A click to seek, before the playhead moves; handle it to stop that |
| `HoverToolTipOpening` | `TimeLaneHoverEventArgs` | The hover tool tip is about to show or change; set `Content`, or handle it to hide the tool tip |
| `TimeContextMenuOpening` | `TimeLaneContextMenuEventArgs` | A right-click; set `Menu` to open it at the mouse |

## Keyboard Navigation

| Key | Action |
|-----|--------|
| Left / Right | Pan by a tenth of the window (swapped right to left) |
| Ctrl+Left / Ctrl+Right | Seek to the previous / next band |
| + / - | Zoom in / out about the playhead |
| 0 | Show the whole extent |
| Home / End | Go to the start / end of the extent |
| Enter | Seek at the playhead |
| Shift+F10 / the menu key | Open the context menu at the playhead |

## Notes

- A drag that moves the mouse more than 4 pixels pans and does not seek.
- A one-second band is drawn `MinimumRangeWidth` wide around its middle, and found by a click within that width.
- A record whose end is before its start is a moment.
- Lists that raise `CollectionChanged` are followed (weakly): an added range redraws the lane.
- Right to left, time runs from the right; the labels of the tool tip read as usual.

## Related Controls

- `TimeLaneView`: many lanes with one ruler and one playhead (`TimeLaneView_Readme.md`)
- `TimeRuler`: the time labels of a viewport (`TimeRuler_Readme.md`)
- `TimeViewport`: the shared time scale (`TimeViewport_Readme.md`)
- `Sparkline`: a small bar chart without time

## Sample Application

Navigate to **Wpf.Controls > DataDisplay > TimeLane** in the sample application.