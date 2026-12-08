# 📊 Sparkline

A small bar chart for a list cell or a card: one bar per value, scaled to the element's height. You see at a glance
which rows are busy, and when.

## Overview

`Sparkline` draws a list of numbers as bars from left to right:

- **Any numbers**: `int`, `long`, `double`, `float`, `decimal`, ... `null` and `NaN` are gaps, not zero bars.
- **Linear or square-root heights**: `Scale="SquareRoot"` lifts the small values, so a little activity still shows.
- **A highlight**: a value at or above `HighlightThreshold` is drawn with `HighlightBrush` (the theme's accent).
- **Theme brushes**: the bars use `AtcApps.Brushes.Gray2` and follow a Light/Dark switch.
- **Cheap in a grid**: the bars are two frozen geometries, made again only when the values, the size, the settings or
  the DPI change, and snapped to device pixels so they stay crisp at 125 % and 150 %.
- **Screen readers** get an image with a summary such as "24 values, highest 87, 5 at or above 20".

## Namespace

```csharp
using Atc.Wpf.Controls.DataDisplay;
```

In XAML: the `atc` namespace (`https://github.com/atc-net/atc-wpf/tree/main/schemas`).

## Usage

### A column in a DataGrid

```xml
<DataGridTemplateColumn Width="140" Header="Activity">
    <DataGridTemplateColumn.CellTemplate>
        <DataTemplate>
            <atc:Sparkline
                Height="18"
                Margin="4,2"
                AutomationProperties.Name="{Binding Path=Name}"
                HighlightThreshold="20"
                Maximum="100"
                Scale="SquareRoot"
                Values="{Binding Path=ActivityLevels}" />
        </DataTemplate>
    </DataGridTemplateColumn.CellTemplate>
</DataGridTemplateColumn>
```

`ActivityLevels` can be an `int[]`, a `List<double>` or an `ObservableCollection<int>`: a collection that raises
`CollectionChanged` is followed, so a new value redraws the row.

### On its own

```xml
<atc:Sparkline
    Width="240"
    Height="40"
    BarSpacing="2"
    Values="{Binding Path=SalesPerDay}" />
```

Without a size of its own the sparkline is 16 pixels high and 4 pixels per value wide; in a cell or a grid it fills the
space it is given.

### Own brushes

```xml
<atc:Sparkline
    Brush="{DynamicResource AtcApps.Brushes.Gray5}"
    HighlightBrush="{DynamicResource AtcApps.Brushes.Danger}"
    HighlightThreshold="90"
    Values="{Binding Path=CpuLoad}" />
```

## Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Values` | `IEnumerable?` | `null` | The values, one bar each: any numbers. `null` and `NaN` are gaps |
| `Maximum` | `double?` | `null` | The value of a full-height bar; `null` takes the largest value. A larger value is drawn at full height |
| `Minimum` | `double` | `0` | The value of an empty bar; a value at or below it has no bar |
| `Scale` | `ValueScale` | `Linear` | `Linear`, or `SquareRoot` so a small value still shows |
| `HighlightThreshold` | `double?` | `null` | A value at or above it is drawn with `HighlightBrush`; `null` highlights none |
| `BarSpacing` | `double` | `1` | The space between two bars, in pixels |
| `MinimumBarHeight` | `double` | `1` | The height of the smallest bar, so a value just above `Minimum` still shows |
| `Brush` | `Brush?` | `AtcApps.Brushes.Gray2` | The brush of the bars |
| `HighlightBrush` | `Brush?` | `AtcApps.Brushes.Accent` | The brush of the bars at or above `HighlightThreshold` |

| Method | Description |
|--------|-------------|
| `GetSummary()` | The summary screen readers get, in the app's language: "24 values, highest 87, 5 at or above 20" |

## Notes

- With more values than device pixels, one bar stands for the largest of the values under its pixel, so a peak never
  disappears.
- A bar is at least one pixel wide: with many values in a narrow cell, `BarSpacing` gives way.
- Right to left, the bars mirror with the element: the first value is at the right.
- Screen readers get the element as an image named by `AutomationProperties.Name`, with the summary as its help text;
  without a name, the summary is the name too.
- The brushes come from the style in `Controls.xaml`; without it the bars are grey and orange.
- A collection is followed with a weak event: a list that lives longer than its row does not keep the cell alive.

## Related Controls

- `EmptyState`: what a list or grid shows when it has no rows (`src/Atc.Wpf.Controls/DataDisplay/EmptyState_Readme.md`)
- `DataGridFilter`: column filters and a search for the `DataGrid` (`src/Atc.Wpf.Controls/DataGrids/DataGridFilter_Readme.md`)
- `Timeline`: events on a line, with text

## Sample Application

Navigate to **Wpf.Controls > DataDisplay > Sparkline** in the sample application.