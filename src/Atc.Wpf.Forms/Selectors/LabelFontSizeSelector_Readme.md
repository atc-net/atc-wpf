# 🔠 LabelFontSizeSelector

A labeled drop-down of font sizes, with the common sizes or a list of your own.

## 🔍 Overview

`LabelFontSizeSelector` wraps `FontSizeSelector` with a label, validation, a mandatory marker, an information icon and
an optional clear button, like the other label controls. It lists the common sizes (8, 9, 10, 11, 12, 14, 16, 18, 20,
22, 24, 26, 28, 36, 48, 72) unless `Sizes` gives a list of your own, such as `Sizes="8,12,18,24,32"`. The value is a
number, `SelectedFontSize` (`double?`, two-way).

## 📍 Namespace

```csharp
using Atc.Wpf.Forms;
```

## 🚀 Usage

```xml
<atc:LabelFontSizeSelector SelectedFontSize="{Binding FontSize}" />

<atc:LabelFontSizeSelector
    IsMandatory="True"
    LabelText="Title size"
    SelectedFontSize="{Binding TitleSize}"
    ShowClearTextButton="True"
    Sizes="8,12,18,24,32" />
```

## ⚙️ Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `SelectedFontSize` | `double?` | `null` | The selected size in points; two-way by default |
| `Sizes` | `DoubleCollection?` | `null` | Own sizes instead of the common sizes |
| `ShowClearTextButton` | `bool` | `false` | Show an × in the drop-down that clears the size (a mandatory field then shows its validation message) |
| `LabelText` | `string` | "Font Size" (translated) | The label |

The label properties (`Orientation`, `HideAreas`, `IsMandatory`, `ShowAsteriskOnMandatory`, `InformationText`, …) are
the same as on every label control.

## 📡 Events

| Event | Description |
|-------|-------------|
| `SelectorChanged` | The size changed and is valid |
| `SelectorLostFocusValid` | The size changed and is valid (the counterpart of `SelectorLostFocusInvalid`) |
| `SelectorLostFocusInvalid` | The size changed and is invalid (a mandatory field without a size) |

All three carry `ValueChangedEventArgs<double?>`.

## 📝 Notes

- A selected size that isn't in the list is added to it, so it is always shown.
- `IsValid()` reports a mandatory field without a size as invalid ("Field is required").

## 🔗 Related Controls

- `FontSizeSelector` - the drop-down without a label
- `LabelFontFamilySelector` - the labeled font family drop-down
- `LabelFontPicker` - a font family, size, weight, style and colors in a dialog

## 🎮 Sample Application

Wpf.Forms → LabelControls → LabelFontSizeSelector, and Label-AllInputs.
