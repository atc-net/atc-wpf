# 📏 TimeRuler

The time labels and tick lines of a `TimeViewport`'s visible window: hours and minutes when zoomed in, days, weeks or
months when zoomed out, or the time elapsed since a start.

## Overview

- **Ticks on whole local units** of the viewport's time zone: whole hours, local midnights, the 1st of a month, also
  across a daylight-saving change.
- **Labels that do not crowd**: the interval grows until the ticks are `MinimumLabelSpacing` apart; a date wins over
  the hour next to it; labels stay inside the ruler.
- **The app's language**: labels and the screen reader text use `CultureManager.FormatCulture` and follow a language
  switch without a reload.
- **Elapsed mode** counts from the viewport's minimum (or `Origin`): `0:00`, `0:15`, `0:30`, ...
- **Right to left**: time runs from the right, the labels still read left to right.

## Namespace

```csharp
using Atc.Wpf.Controls.DataDisplay;
```

In XAML: the `atc` namespace (`https://github.com/atc-net/atc-wpf/tree/main/schemas`).

## Usage

```xml
<atc:TimeRuler Viewport="{Binding Path=Viewport}" />
<atc:TimeLane Viewport="{Binding Path=Viewport}" Values="{Binding Path=Activity}" />
```

A `TimeLaneView` has a ruler of its own (`RulerPlacement`).

## Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Viewport` | `TimeViewport?` | `null` | The time scale whose visible window is shown |
| `LabelMode` | `TimeRulerLabelMode` | `Clock` | Clock times in the viewport's time zone, or the time `Elapsed` since `Origin` |
| `Origin` | `DateTimeOffset?` | `null` | Where elapsed labels count from; `null` takes the viewport's minimum |
| `MinimumLabelSpacing` | `double` | `70` | The least distance between two ticks, in pixels |
| `ShowTicks` | `bool` | `true` | Whether the tick lines are drawn |
| `TickBrush` | `Brush?` | `AtcApps.Brushes.Gray6` | The brush of the tick lines |
| `Foreground` | `Brush` | `AtcApps.Brushes.Text` | The brush of the labels |
| `FontSize`, `FontFamily` | | inherited | The font of the labels |

| Method | Description |
|--------|-------------|
| `GetVisibleWindowText()` | The visible window as text, such as "01-06-2026 06:00 – 18:00" |

## Notes

- Screen readers get the visible window as the ruler's name, updated when it changes.
- The labels are laid out once and kept; a redraw after a pan reuses them.

## Related Controls

- `TimeLane`, `TimeLaneView` (`TimeLane_Readme.md`, `TimeLaneView_Readme.md`)
- `TimeViewport` (`TimeViewport_Readme.md`)
- `ZoomRuler`: a ruler in real units for a zoomable canvas

## Sample Application

Navigate to **Wpf.Controls > DataDisplay > TimeLane** in the sample application.