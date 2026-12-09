# 🎞️ TimeLaneView

Many time lanes over one time scale: a lane per camera, machine or sensor, with a header column, a time ruler, one
playhead and one now line across them all, zoom and pan with the mouse and the keys, and virtualization for long lists.

## Overview

`TimeLaneView` is an `ItemsControl` that makes a `TimeLane` for each item:

- **One time scale**: every lane and the ruler share the view's `TimeViewport`, so a zoom or a pan on one lane moves
  them all. Bind the viewport to a `RangeSlider` (through `VisibleStartSeconds` and `VisibleEndSeconds`) for an
  overview bar.
- **Your data, your way**: bind each lane's ranges, bands, values and markers with `ItemContainerStyle` setters, the
  standard WPF way. The header is the item, or the member `HeaderMemberPath` names.
- **One playhead and one now line** are drawn over the lanes' time column. Moving the playhead redraws two lines, not
  the lanes, so a player can move it every frame.
- **The view hands its settings to every lane** (viewport, playhead, seek command, header column, lane height and
  spacing, brushes, label mode, wheel zoom keys); a value a lane has of its own, set on it or by a setter of the item
  container style, wins.
- **A long list** of lanes virtualizes: only the lanes on screen (and just around it) exist.
- **The plain wheel scrolls the list**; Ctrl and the wheel zoom about the mouse, Shift and the wheel pan.
- **Screen readers** get a group with the zoom buttons, the ruler and each lane as a slider named after its header.

## Namespace

```csharp
using Atc.Wpf.Controls.DataDisplay;
```

In XAML: the `atc` namespace (`https://github.com/atc-net/atc-wpf/tree/main/schemas`).

## Usage

### Cameras over a day

```xml
<atc:TimeLaneView
    CategoryBrushes="{Binding Path=GapBrushes}"
    HeaderMemberPath="Name"
    ItemsSource="{Binding Path=Cameras}"
    NowRefreshInterval="0:0:1"
    PlayheadFollow="Page"
    Position="{Binding Path=Position}"
    SeekCommand="{Binding Path=SeekCommand}"
    ShowZoomButtons="True"
    Viewport="{Binding Path=Viewport}">
    <atc:TimeLaneView.ItemContainerStyle>
        <Style BasedOn="{StaticResource {x:Type atc:TimeLane}}" TargetType="{x:Type atc:TimeLane}">
            <Setter Property="Ranges" Value="{Binding Path=Gaps}" />
            <Setter Property="Values" Value="{Binding Path=Activity}" />
            <Setter Property="Bands" Value="{Binding Path=Events}" />
            <Setter Property="ValueMaximum" Value="100" />
            <Setter Property="ValueScale" Value="SquareRoot" />
        </Style>
    </atc:TimeLaneView.ItemContainerStyle>
</atc:TimeLaneView>

<atc:RangeSlider
    Maximum="{Binding Path=Viewport.ExtentSeconds, Mode=OneWay}"
    RangeEnd="{Binding Path=Viewport.VisibleEndSeconds}"
    RangeStart="{Binding Path=Viewport.VisibleStartSeconds}" />
```

```csharp
public TimeViewport Viewport { get; } = new(day, day.AddDays(1));

[RelayCommand]
private void Seek(DateTimeOffset time)
{
    player.Seek(time);
    Position = time;
}
```

Base the item container style on the lane style (`{StaticResource {x:Type atc:TimeLane}}`), so the lanes keep the
theme's look.

### Find what lies under a click

```xml
<atc:TimeLaneView TimeClicked="OnTimeClicked" ... />
```

```csharp
private void OnTimeClicked(object sender, TimeLaneHitEventArgs e)
{
    // e.Hit.Time, e.Hit.Ranges, e.Hit.Bands, e.Hit.Value, e.Hit.Marker; the lane is e.OriginalSource.
    if (e.Hit.Bands.Count == 0)
    {
        e.Handled = true; // no seek outside an event
    }
}
```

## Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Viewport` | `TimeViewport?` | a new one (today) | The time scale the lanes and the ruler share; each view has its own until one is set |
| `HeaderWidth` | `double` | `160` | The width of the header column; `0` shows no headers |
| `HeaderTemplate` | `DataTemplate?` | `null` | The template of each lane's header |
| `HeaderMemberPath` | `string?` | `null` | The item member shown as the header; without it the item itself is the header |
| `RulerPlacement` | `TimeRulerPlacement` | `Top` | `Top`, `Bottom` (the view's bottom edge) or `None` |
| `LaneHeight` | `double` | `36` | The height of each lane |
| `LaneSpacing` | `double` | `4` | The space below each lane |
| `Position` | `DateTimeOffset?` | `null` | The playhead (two-way); `null` draws none |
| `Now` | `DateTimeOffset?` | `null` | The now line; `null` draws none |
| `NowRefreshInterval` | `TimeSpan?` | `null` | When set, `Now` is the current time, refreshed on this interval while the view is loaded |
| `PlayheadFollow` | `TimePlayheadFollow` | `None` | `Page` turns the page when the playhead leaves the window, `Center` keeps it in the middle |
| `SeekCommand` | `ICommand?` | `null` | Run with the `DateTimeOffset` of a click or Enter; without one a seek sets `Position` |
| `NavigationLeadIn` | `TimeSpan` | `1 s` | How far before a band the next and previous band commands put the playhead |
| `LabelMode` | `TimeRulerLabelMode` | `Clock` | Clock times, or the time elapsed since the viewport's minimum, on the ruler and in the hover tool tips |
| `WheelZoomModifiers` | `ModifierKeys` | `Control` | The keys the wheel zooms with over a lane; the plain wheel scrolls the list |
| `RangeBrush`, `BandBrush`, `ValueBrush`, `MissingValueBrush`, `MarkerBrush` | `Brush?` | theme brushes | The brushes of the lanes' layers |
| `PlayheadBrush` | `Brush?` | `AtcApps.Brushes.ThemeForeground` | The brush of the playhead |
| `NowBrush` | `Brush?` | `AtcApps.Brushes.Danger` | The brush of the now line |
| `CategoryBrushes` | `IReadOnlyDictionary<string, Brush>?` | `null` | A brush per category for ranges, bands and markers |
| `ShowZoomButtons` | `bool` | `false` | Zoom in, zoom out and zoom to fit in the ruler's header corner |

| Command | Description |
|---------|-------------|
| `ZoomInCommand`, `ZoomOutCommand` | Zoom about the playhead (or the middle of the window) |
| `ResetZoomCommand` | Show the whole extent |
| `NextRangeCommand`, `PreviousRangeCommand` | Seek to the next or previous band of the lanes there are, `NavigationLeadIn` before it |

| Method | Description |
|--------|-------------|
| `SeekTo(time)` | Seek as Enter does: run `SeekCommand`, or set `Position` |

## Events

The lanes' routed events bubble to the view, which has them as events of its own:

| Event | Event args | Description |
|-------|------------|-------------|
| `TimeClicked` | `TimeLaneHitEventArgs` | A lane was clicked to seek; `Hit` says what lies there. Handle it to stop the seek |
| `HoverToolTipOpening` | `TimeLaneHoverEventArgs` | A lane's hover tool tip is about to show or change; set `Content`, or handle it to hide the tool tip |
| `TimeContextMenuOpening` | `TimeLaneContextMenuEventArgs` | A right-click on a lane; set `Menu` to open it at the mouse |

## Keyboard Navigation

With the focus on the view (a click on a lane gives it the focus):

| Key | Action |
|-----|--------|
| Left / Right | Pan by a tenth of the window (swapped right to left) |
| Ctrl+Left / Ctrl+Right | Seek to the previous / next band |
| + / - | Zoom in / out about the playhead |
| 0 | Show the whole extent |
| Home / End | Go to the start / end of the extent |
| Enter | Seek at the playhead (runs `SeekCommand`) |
| Up / Down, Page Up / Page Down | Scroll the lanes |

## Notes

- Sort nothing yourself: each lane sorts its lists once per change (an already sorted list costs one pass) and draws
  only what lies in the visible window, so 12 lanes of a day's values every 10 seconds draw quickly.
- With virtualization, the next and previous band commands search the lanes there are: those on screen and just around
  it. To search every lane's data, call `TimeRangeNavigator.NextStart` with your lists and seek with the result.
- The ruler and the playhead line up with the lanes' time column: after the header column and before the vertical
  scroll bar. Give the lanes no horizontal margin of their own, or the time columns no longer line up.
- Inside a view the lanes draw no playhead of their own, run no now timer, follow nothing and take no focus.
- The view's `Viewport` default is a new `TimeViewport` per view (today, in local time), set as a current value, so a
  binding replaces it.
- Right to left, everything mirrors: time runs from the right, the header column is at the right.
- `RulerPlacement="Bottom"` puts the ruler at the view's bottom edge, and the lanes take the room above it. In a tall
  view with few lanes, set `VerticalAlignment="Top"` on the view: the ruler then sits under the last lane, and many
  lanes still scroll.

## Related Controls

- `TimeLane`: one lane, on its own as a recording's activity strip (`TimeLane_Readme.md`)
- `TimeRuler`: the time labels of a viewport (`TimeRuler_Readme.md`)
- `TimeViewport`: the shared time scale (`TimeViewport_Readme.md`)
- `RangeSlider`: an overview bar for the viewport
- `Timeline`: events on a line, with text
- `ZoomRuler`: a ruler in real units for a zoomable canvas

## Sample Application

Navigate to **Wpf.Controls > DataDisplay > TimeLaneView** in the sample application.