# 🔭 TimeViewport

The time scale that time lanes and a time ruler share: the whole extent (`Minimum` to `Maximum`) and the visible window
(`VisibleStart` to `VisibleEnd`) inside it. Zoom, pan and follow a playhead by calling its methods; every lane and
ruler that shares it redraws once per call.

## Overview

- **Always valid**: the window never leaves the extent, and never gets shorter than `MinimumVisibleSpan` (10 seconds by
  default) or longer than `MaximumVisibleSpan`.
- **Zoom about a moment**: `ZoomAbout(time, 0.5)` halves the window and keeps `time` where it was on screen, as the
  mouse wheel does.
- **One change event per call**: `Changed` fires once after all the properties are set.
- **Settled**: `Settled` fires once the window has stopped changing for `SettleDelay` (300 ms by default), after a
  drag, a wheel turn or a slider move: the moment to read data for the new window.
- **Bindable**: it raises `PropertyChanged`; `VisibleStartSeconds` and `VisibleEndSeconds` (from `Minimum`) bind to a
  `RangeSlider` for an overview bar.
- **Time zone**: the ruler's ticks fall on whole local units of `TimeZone` (the local zone by default).

## Namespace

```csharp
using Atc.Wpf.Controls.DataDisplay;
```

## Usage

```csharp
var viewport = new TimeViewport(day, day.AddDays(1))
{
    MinimumVisibleSpan = TimeSpan.FromMinutes(1),
};

viewport.Show(day.AddHours(6), day.AddHours(18));
viewport.ZoomAbout(day.AddHours(12), 0.5);
viewport.Pan(TimeSpan.FromHours(1));
viewport.EnsureVisible(position, TimePlayheadFollow.Page);
viewport.Reset();
```

### Read the data for the window once it settles

Lanes whose data comes per window (buckets from a server, summaries) read it again when the user stops zooming or
panning, not on every step of a drag:

```csharp
viewport.Settled += async (_, _) =>
{
    Lanes = await timelineService.GetLanesAsync(viewport.VisibleStart, viewport.VisibleEnd);
};
```

So the lanes can keep their own Ctrl+wheel zoom and drag pan, and a `RangeSlider` can bind straight to
`VisibleStartSeconds` and `VisibleEndSeconds`.

## Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Minimum`, `Maximum` | `DateTimeOffset` | today, tomorrow | The extent; setting one keeps the window inside it |
| `VisibleStart`, `VisibleEnd` | `DateTimeOffset` | the extent | The visible window |
| `Extent`, `VisibleSpan` | `TimeSpan` | | The length of the extent and of the window |
| `IsZoomed` | `bool` | | Whether the window is shorter than the extent |
| `ExtentSeconds`, `VisibleStartSeconds`, `VisibleEndSeconds` | `double` | | The same in seconds from `Minimum`, for a `RangeSlider` |
| `MinimumVisibleSpan` | `TimeSpan` | `10 s` | The shortest window |
| `MaximumVisibleSpan` | `TimeSpan?` | `null` | The longest window; `null` is the extent |
| `TimeZone` | `TimeZoneInfo` | `TimeZoneInfo.Local` | The zone ticks and labels use |
| `SettleDelay` | `TimeSpan` | `300 ms` | How long the viewport stays unchanged before `Settled`; `TimeSpan.Zero` raises it with every change |

| Method | Description |
|--------|-------------|
| `SetExtent(minimum, maximum)` | A new extent; a zoomed window keeps its place where it can |
| `Show(start, end)` | Show a window; one that is too short grows about its middle |
| `ZoomAbout(focus, factor)` | Below 1 zooms in, above 1 zooms out; `focus` keeps its place |
| `Pan(delta)` | Move the window, never past the extent |
| `Reset()` | Show the whole extent |
| `EnsureVisible(time, follow)` | `Page` turns the page when `time` is outside the window, `Center` centres it |
| `ToX(time, width)`, `ToTime(x, width)` | Convert between a time and an x in a given width |

| Event | Description |
|-------|-------------|
| `Changed` | The window, the extent or the time zone changed; once per call |
| `Settled` | No change for `SettleDelay`; once after a run of changes |

## Notes

- `TimeRangeNavigator` finds where to go next on lanes: `NextStart` and `PreviousStart` over several lanes' ranges,
  and `RangesOnlyTarget` for a player that plays only the ranges.
- The viewport is not bound to a thread; lanes and rulers redraw on their own thread when it changes from another one.
- `Settled` comes on the thread of the changes, through its dispatcher. A change on a thread without a dispatcher
  raises it at once after `Changed`.

## Related Controls

- `TimeLane`, `TimeLaneView`, `TimeRuler` (`TimeLane_Readme.md`, `TimeLaneView_Readme.md`, `TimeRuler_Readme.md`)
- `RangeSlider`: an overview bar bound to the seconds properties

## Sample Application

Navigate to **Wpf.Controls > DataDisplay > TimeLaneView** in the sample application.