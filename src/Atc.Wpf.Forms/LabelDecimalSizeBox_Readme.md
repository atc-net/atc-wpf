# 📏 LabelDecimalSizeBox

A labeled width × height form field with decimal values and a unit, for example `3,00 m × 5,00 m`.

## 🔍 Overview

`LabelDecimalSizeBox` combines a label area (label text, mandatory asterisk, information popup and validation message) with a `DecimalSizeBox` from `Atc.Wpf.Controls`. The two values are exposed as `ValueWidth` and `ValueHeight`. Both boxes share `Minimum`, `Maximum`, `DecimalPlaces`, `HideUpDownButtons` and `SuffixText`, with a `Separator` (`×` by default) between them. Use it in dialogs and forms for sizes in real-world units; use `LabelPixelSizeBox` for whole pixels. It derives from `LabelDecimalNumberControl`, implements `ILabelDecimalSizeBox` and can be created with `LabelControlFactory.CreateLabelDecimalSizeBox(...)`.

## 📍 Namespace

```csharp
using Atc.Wpf.Forms;
```

## 🚀 Usage

### Basic Example

```xml
<atc:LabelDecimalSizeBox
    LabelText="World size"
    SuffixText="m"
    ValueHeight="{Binding WorldHeight}"
    ValueWidth="{Binding WorldWidth}" />
```

### Precision, Range and Mandatory

```xml
<atc:LabelDecimalSizeBox
    DecimalPlaces="1"
    IsMandatory="True"
    LabelText="Paper"
    Minimum="10"
    Maximum="1000"
    SuffixText="mm" />
```

### Factory

```csharp
var control = LabelControlFactory.CreateLabelDecimalSizeBox(
    groupIdentifier: "Layout",
    labelText: "WorldSize",
    isReadOnly: false,
    isMandatory: true,
    inputDataType: typeof(Size),
    valueWidth: 3m,
    valueHeight: 5m,
    minimum: 0.1m,
    maximum: 100m);
control.SuffixText = "m";
```

## ⚙️ Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `ValueWidth` | `decimal` | `0` | The width. Binds two-way by default and updates the source when focus is lost |
| `ValueHeight` | `decimal` | `0` | The height. Binds two-way by default and updates the source when focus is lost |
| `Minimum` | `decimal` | `0` | Lowest value for both boxes. A size can't be negative, so it starts at 0 |
| `Maximum` | `decimal` | `decimal.MaxValue` | Highest value for both boxes |
| `DecimalPlaces` | `int` | `2` | Number of decimals shown in both boxes |
| `SuffixText` | `string` | `""` | Text shown after both values, for example a unit such as `m`, `mm` or `in` |
| `Separator` | `string` | `×` | Text shown between the two boxes; set it to `""` to show none |
| `PrefixTextWidth` | `string` | `""` | Text shown before the width |
| `PrefixTextHeight` | `string` | `""` | Text shown before the height |
| `HideUpDownButtons` | `bool` | `false` | Hides the up/down buttons in both boxes |
| `ShowClearTextButton` | `bool` | `false` | Show an × in each box that clears that number (an empty box is 0) |

### 🏷️ Inherited Label Properties

Inherits the common label properties from `LabelControlBase` (`LabelText`, `LabelPosition`, `Orientation`, `LabelWidthNumber`, `LabelWidthSizeDefinition`, `HideAreas`, `InformationText`, `InformationContent`, `InformationColor`, `ContentMinHeight`, `GroupIdentifier`, `InputDataType`) and `LabelControl` (`IsMandatory`, `ShowAsteriskOnMandatory`, `MandatoryColor`, `ValidationText`, `ValidationColor`).

## ⚡ Events

| Event | Type | Description |
|-------|------|-------------|
| `ValueWidthChanged` | `RoutedPropertyChangedEventHandler<decimal>` | Bubbling routed event, raised when the value in the inner width box changes |
| `ValueHeightChanged` | `RoutedPropertyChangedEventHandler<decimal>` | Bubbling routed event, raised when the value in the inner height box changes |
| `ValueWidthLostFocus` | `EventHandler<ValueChangedEventArgs<decimal?>>` | Raised once per edit of `ValueWidth`: when focus leaves the box and the value differs from when it got focus |
| `ValueHeightLostFocus` | `EventHandler<ValueChangedEventArgs<decimal?>>` | Raised once per edit of `ValueHeight`: when focus leaves the box and the value differs from when it got focus |

## 📝 Notes

- Moving focus from the width box to the height box ends the edit of the width, so `ValueWidthLostFocus` is raised then
- The `*LostFocus` events are not raised for values set from code while no box has focus
- `ButtonsAlignment` is inherited but not passed on to the inner boxes
- A value outside `Minimum`..`Maximum` is clamped, both what the boxes show and `ValueWidth` / `ValueHeight` themselves; changing `Minimum` or `Maximum` clamps the values again
- `IsValid()` returns `true` when `ValidationText` is empty. Numbers always have a value, so `IsMandatory` only shows the asterisk
- In an input form (`LabelControlsForm`) the value is read back as a `System.Windows.Size`
- The factory reads `[Range]` for `Minimum` / `Maximum` and `[Required]` for `IsMandatory` when you pass a `PropertyInfo`. The model-to-form extractor keeps using `LabelPixelSizeBox` for `Size` properties

## 🔗 Related Controls

- **DecimalSizeBox** - The width / height boxes without the label
- **LabelPixelSizeBox** - Labeled whole-pixel width and height
- **LabelDecimalXyBox** - Labeled decimal X / Y pair

## 🎮 Sample Application

See the LabelDecimalSizeBox sample in the Atc.Wpf.Sample application under **Wpf.Forms > Label Controls > LabelDecimalSizeBox** for interactive examples.