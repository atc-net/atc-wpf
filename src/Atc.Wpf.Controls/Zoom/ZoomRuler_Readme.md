# 📏 ZoomRuler

A zoom-aware ruler control that displays tick marks and position labels synchronized with a `ZoomBox`.

## 🔍 Overview

`ZoomRuler` renders adaptive tick marks and numeric labels that scale with the current zoom level. Place it along the top or left edge of a `ZoomBox` to provide position reference. Tick spacing adjusts automatically — coarse ticks at low zoom, fine ticks at high zoom. Every 5th tick is drawn as a major tick with a position label.

- **Real units**: with `ContentUnitsPerMillimeter` the ruler counts in the drawing's own units — millimetres, metres and kilometres, or inches and feet — instead of content units. The labels land on round values of the unit at every zoom ("2.5 m", "8 ft"), in the UI culture ("2,5 m" in Danish).
- **Origin and direction**: `Origin` puts 0 anywhere on the content, and `IsReversed` makes the values grow leftwards or upwards, for drawings whose y axis points up (plans, maps, CAD).
- **Pointer marker**: `ShowPointerMarker` marks the pointer's position on the ruler while it is over the zoom box; `ShowPointerLine` draws a thin line across the content there too (two rulers draw a cross).

## 📍 Namespace

```csharp
using Atc.Wpf.Controls.Zoom;
```

## 🚀 Usage

```xml
<Grid>
    <Grid.RowDefinitions>
        <RowDefinition Height="20" />
        <RowDefinition Height="*" />
    </Grid.RowDefinitions>
    <Grid.ColumnDefinitions>
        <ColumnDefinition Width="20" />
        <ColumnDefinition Width="*" />
    </Grid.ColumnDefinitions>

    <zoom:ZoomRuler Grid.Row="0" Grid.Column="1"
                    ZoomBox="{Binding ZoomContent, ElementName=Viewer}"
                    Orientation="Horizontal" />

    <zoom:ZoomRuler Grid.Row="1" Grid.Column="0"
                    ZoomBox="{Binding ZoomContent, ElementName=Viewer}"
                    Orientation="Vertical" />

    <zoom:ZoomScrollViewer x:Name="Viewer" Grid.Row="1" Grid.Column="1">
        <!-- Content -->
    </zoom:ZoomScrollViewer>
</Grid>
```

A `ZoomScrollViewer` hosts its `ZoomBox` in its template: bind to its `ZoomContent`. A `ZoomBox` placed directly is bound with `ZoomBox="{Binding ElementName=MyZoomBox}"`.

### Real units, origin and a pointer marker

A floor plan 8 m wide and 6 m tall, drawn at one content unit per 10 mm on an 800 × 600 canvas, with 0 at its bottom-left corner (content y = 600) and the y axis pointing up:

```xml
<zoom:ZoomRuler Grid.Row="0" Grid.Column="1"
                ZoomBox="{Binding ZoomContent, ElementName=Viewer}"
                ContentUnitsPerMillimeter="0.1"
                ShowPointerMarker="True"
                ShowPointerLine="True" />

<zoom:ZoomRuler Grid.Row="1" Grid.Column="0"
                ZoomBox="{Binding ZoomContent, ElementName=Viewer}"
                Orientation="Vertical"
                ContentUnitsPerMillimeter="0.1"
                Origin="600"
                IsReversed="True"
                ShowPointerMarker="True"
                ShowPointerLine="True" />
```

- Without `Unit` the ruler picks the unit per zoom: millimetres while the labelled step is below a metre, then metres, then kilometres; with `MeasurementSystem="Imperial"`, inches (halves, quarters and eighths when zoomed in) and then feet.
- `Unit` fixes the unit (`Millimeter`, `Centimeter`, `Meter`, `Inch`, `Foot` ...) at every zoom.
- The ticks between the labels divide the labelled step: tenths, fifths or halves in metric, halves down to sixteenths of an inch in imperial.
- `LabelFormatter` makes your own label text, for example with `LengthFormatter.FormatFeetAndInches` from the `Atc` package. It gets the value in millimetres (content units without `ContentUnitsPerMillimeter`):

```csharp
HorizontalRuler.LabelFormatter = millimeters
    => LengthFormatter.FormatFeetAndInches(millimeters, inchDecimals: 0, provider: null);
```

## ⚙️ Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `ZoomBox` | `ZoomBox?` | `null` | The ZoomBox to synchronize with |
| `Orientation` | `ZoomRulerOrientation` | `Horizontal` | Horizontal (top) or Vertical (left) |
| `TickBrush` | `Brush` | `Gray` | Brush for tick marks |
| `LabelBrush` | `Brush` | `Gray` | Brush for position labels |
| `FontSize` | `double` | `10.0` | Font size for position labels |
| `ContentUnitsPerMillimeter` | `double` | `0` | Content units per millimetre of the drawing (0.25 when one content unit is 4 mm); 0 labels the ruler in content units |
| `Unit` | `LengthUnitType?` | `null` | The unit of the labels; `null` picks one per zoom from `MeasurementSystem` |
| `MeasurementSystem` | `MeasurementSystemType` | `Metric` | Metric (mm, m, km) or imperial (in, ft) when `Unit` is not set |
| `Origin` | `double` | `0` | The content position that is 0 on the ruler |
| `IsReversed` | `bool` | `false` | Values grow leftwards (horizontal) or upwards (vertical) |
| `ShowUnitOnMajorTicks` | `bool` | `true` | The labels show the unit symbol ("2.5 m") when the ruler counts in a unit |
| `LabelFormatter` | `Func<double, string>?` | `null` | Own label text; gets millimetres, or content units without a scale |
| `ShowPointerMarker` | `bool` | `false` | A marker on the ruler follows the pointer over the zoom box |
| `ShowPointerLine` | `bool` | `false` | A thin line across the content at the pointer |
| `PointerMarkerBrush` | `Brush` | `OrangeRed` | Brush of the pointer marker and line |

## 📝 Notes

- Without `ContentUnitsPerMillimeter`, `Origin` and `IsReversed` the ruler looks and counts as before: content units, a tick every 10 × 5ⁿ units, every 5th one labelled.
- The ruler counts from where the zoom box draws the content (`ZoomBox.ViewToContent`): content smaller than the view is drawn centred, and the ruler's 0 sits on the content's edge, not on the view's. It is drawn anew when the view or the content changes size. The ruler lines up with the zoom box: put it along the zoom box's edge, starting where the zoom box starts.
- The labels are numbers, so they are in the format culture (`CultureManager.FormatCulture`), as the app's own numbers and a binding's `StringFormat` are, and follow it when it changes. With `FormatCulturePolicy.Regional` an English UI on a Danish PC shows "2,5 m".
- The pointer marker and line follow the zoom box's own mouse moves and hide when the pointer leaves it. The marker is moved, not redrawn, so following the pointer does not draw the ticks again.
- The line over the content is an adorner on the `ZoomBox`, so it needs an `AdornerDecorator` above it (every `Window` has one). It is removed when the ruler is unloaded.

## 🔗 Related Controls

- **ZoomBox** — The zoom/pan control this ruler tracks
- **ZoomGridOverlay** — Zoom-adaptive grid overlay adorner

## 🎮 Sample Application

See the ZoomBox sample in the sample application under **Wpf.Controls > Zoom > ZoomBox**: rulers in metres or feet with 0 at the bottom-left corner of the drawing, and their settings under **Rulers**.