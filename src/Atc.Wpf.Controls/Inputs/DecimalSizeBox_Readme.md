# 📏 DecimalSizeBox

A width × height input with decimal values and a unit, for example `3,00 m × 5,00 m`.

## 🔍 Overview

`DecimalSizeBox` is a `UserControl` that places two `DecimalBox` controls side by side, one for the width and one for the height, with a separator (`×` by default) between them. Both boxes share `Minimum`, `Maximum`, `DecimalPlaces`, `HideUpDownButtons` and `SuffixText`. Use it for sizes in real-world units (metres, millimetres, inches), where `PixelSizeBox` with its whole pixels doesn't fit.

## 📍 Namespace

```csharp
using Atc.Wpf.Controls.Inputs;
```

## 🚀 Usage

### Basic Example

```xml
<atc:DecimalSizeBox
    SuffixText="m"
    ValueHeight="{Binding WorldHeight}"
    ValueWidth="{Binding WorldWidth}" />
```

### Precision and Range

```xml
<atc:DecimalSizeBox
    DecimalPlaces="1"
    Minimum="10"
    Maximum="1000"
    SuffixText="mm"
    ValueHeight="{Binding PaperHeight}"
    ValueWidth="{Binding PaperWidth}" />
```

### Separator and Prefixes

```xml
<atc:DecimalSizeBox
    PrefixTextWidth="W: "
    PrefixTextHeight="H: "
    Separator=""
    SuffixText="in"
    ValueHeight="{Binding CanvasHeight}"
    ValueWidth="{Binding CanvasWidth}" />
```

## ⚙️ Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `ValueWidth` | `decimal` | `0` | The width. Two-way by default, `UpdateSourceTrigger=LostFocus` |
| `ValueHeight` | `decimal` | `0` | The height. Two-way by default, `UpdateSourceTrigger=LostFocus` |
| `Minimum` | `decimal` | `0` | Lower bound applied to both boxes. A size can't be negative, so it starts at 0 |
| `Maximum` | `decimal` | `decimal.MaxValue` | Upper bound applied to both boxes |
| `DecimalPlaces` | `int` | `2` | Number of decimal places shown in both boxes |
| `SuffixText` | `string` | `""` | Text shown after both values, for example a unit such as `m`, `mm` or `in` |
| `Separator` | `string` | `×` | Text shown between the two boxes; set it to `""` to show none |
| `PrefixTextWidth` | `string` | `""` | Text shown before the width |
| `PrefixTextHeight` | `string` | `""` | Text shown before the height |
| `HideUpDownButtons` | `bool` | `false` | Hides the spin buttons of both boxes |

## 📡 Events

| Event | Type | Description |
|-------|------|-------------|
| `ValueWidthChanged` | Routed (bubble), `RoutedPropertyChangedEventHandler<decimal>` | Raised when the width box value changes |
| `ValueHeightChanged` | Routed (bubble), `RoutedPropertyChangedEventHandler<decimal>` | Raised when the height box value changes |
| `ValueWidthLostFocus` | `EventHandler<ValueChangedEventArgs<decimal?>>` | Raised once per edit, when focus leaves the input box after `ValueWidth` changed |
| `ValueHeightLostFocus` | `EventHandler<ValueChangedEventArgs<decimal?>>` | Raised once per edit, when focus leaves the input box after `ValueHeight` changed |

## 📝 Notes

- Like `DecimalBox`, the numbers follow the format culture (`CultureManager.FormatCulture`): `3,00` in `da-DK`, `3.00` in `en-US`. That is the language's format unless `CultureManager.FormatCulturePolicy` keeps Windows' regional format or a fixed one
- A value outside `Minimum`..`Maximum` is clamped, both what the boxes show and `ValueWidth` / `ValueHeight` themselves; changing `Minimum` or `Maximum` clamps the values again
- `ValueWidthChanged` / `ValueHeightChanged` are not raised when the inner box value changes from or to `null`
- `ValueWidthLostFocus` / `ValueHeightLostFocus` carry the control identifier (via `ControlHelper.GetIdentifier`) plus the value from before and after the edit; setting the value from code raises nothing

## 🔗 Related Controls

- **PixelSizeBox** - Whole-pixel width / height variant with a fixed `px` suffix
- **DecimalXyBox** - Decimal X / Y pair
- **DecimalBox** - The single-value decimal input used for each side
- **LabelDecimalSizeBox** - Labeled form-control wrapper (`Atc.Wpf.Forms`)

## 🎮 Sample Application

See the DecimalSizeBox sample in the Atc.Wpf.Sample application under **Wpf.Controls > Inputs > DecimalSizeBox** for interactive examples.