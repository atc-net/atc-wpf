# 🔠 FontSizeSelector

A drop-down of font sizes, with the common sizes or a list of your own.

## 🔍 Overview

`FontSizeSelector` lists font sizes in points. By default it lists the common sizes (`DefaultSizes`: 8, 9, 10, 11,
12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72); set `Sizes` to list your own, for example `Sizes="8,12,18,24,32"`.
The value is a number, `SelectedFontSize` (`double?`, two-way), so it binds straight to a font size. A selected size
that isn't in the list is added to it in its place, so it is always shown.

## 📍 Namespace

```csharp
using Atc.Wpf.Controls.Selectors;
```

## 🚀 Usage

```xml
<!-- The common sizes -->
<atc:FontSizeSelector SelectedFontSize="{Binding FontSize}" />

<!-- An own list -->
<atc:FontSizeSelector Sizes="8,12,18,24,32" SelectedFontSize="{Binding FontSize}" />

<!-- With a clear button (the size becomes null) -->
<atc:FontSizeSelector atc:TextBoxHelper.ClearTextButton="True" SelectedFontSize="{Binding FontSize}" />
```

## ⚙️ Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `SelectedFontSize` | `double?` | `null` | The selected size in points; two-way by default |
| `Sizes` | `DoubleCollection?` | `null` | Own sizes instead of `DefaultSizes`; shown ascending, without duplicates or sizes of zero or less |
| `Items` | `ObservableCollection<double>` | | The sizes listed now (read-only) |
| `DefaultSizes` | `IReadOnlyList<double>` (static) | | The common sizes |
| `TextBoxHelper.ClearTextButton` | `bool` (attached) | `false` | Show an × that clears the size |

## 📡 Events

| Event | Description |
|-------|-------------|
| `SelectorChanged` | The size changed (`ValueChangedEventArgs<double?>`, `null` when cleared) |

## 📝 Notes

- Sizes are shown with up to two decimals in the UI culture (`10.5`, or `10,5` in Danish).
- `LabelFontSizeSelector` (Atc.Wpf.Forms) adds a label, validation and a mandatory marker.

## 🔗 Related Controls

- `FontFamilySelector` - a drop-down of font families
- `LabelFontSizeSelector` - the labeled form field
- `FontPicker` - a font family, size, weight, style and colors in a dialog

## 🎮 Sample Application

Wpf.Controls → Selectors → FontSizeSelector.
