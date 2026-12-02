# 🔠 FontSizeSelector

A drop-down of font sizes, with the common sizes or a list of your own.

## 🔍 Overview

`FontSizeSelector` lists font sizes in points. By default it lists the common sizes (`DefaultSizes`: 8, 9, 10, 11,
12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72); set `Sizes` to list your own, for example `Sizes="8,12,18,24,32"`.
The value is a number, `SelectedFontSize` (`double?`, two-way), so it binds straight to a font size. A selected size
that isn't in the list is added to it in its place, so it is always shown. Set `IsEditable` to let the user type a
size of their own as well (10.5, 13, 45), as in the font size box of most editors.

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

<!-- Pick a size or type your own -->
<atc:FontSizeSelector IsEditable="True" Sizes="5,8,10,12,15,20,25,30,40,50" SelectedFontSize="{Binding FontSize}" />

<!-- With a clear button (the size becomes null) -->
<atc:FontSizeSelector atc:TextBoxHelper.ClearTextButton="True" SelectedFontSize="{Binding FontSize}" />
```

## ⚙️ Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `SelectedFontSize` | `double?` | `null` | The selected size in points; two-way by default |
| `Sizes` | `DoubleCollection?` | `null` | Own sizes instead of `DefaultSizes`; shown ascending, without duplicates or sizes of zero or less |
| `IsEditable` | `bool` | `false` | Let the user type a size of their own as well as pick one from the list |
| `Items` | `ObservableCollection<double>` | | The sizes listed now (read-only) |
| `DefaultSizes` | `IReadOnlyList<double>` (static) | | The common sizes |
| `TextBoxHelper.ClearTextButton` | `bool` (attached) | `false` | Show an × that clears the size |

## 📡 Events

| Event | Description |
|-------|-------------|
| `SelectorChanged` | The size changed (`ValueChangedEventArgs<double?>`, `null` when cleared) |

## 📝 Notes

- Sizes are shown with up to two decimals in the UI culture (`10.5`, or `10,5` in Danish).
- With `IsEditable`, the typed text is read in the UI culture (`10,5` in Danish) when the field is left or Enter is
  pressed. A size above zero is selected and added to the list; an emptied field clears the size; anything else (`abc`,
  `0`, `-3`) puts the last size back. Esc puts the last size back too. The size is not changed while you type.
- `LabelFontSizeSelector` (Atc.Wpf.Forms) adds a label, validation and a mandatory marker.

## 🔗 Related Controls

- `FontFamilySelector` - a drop-down of font families
- `LabelFontSizeSelector` - the labeled form field
- `FontPicker` - a font family, size, weight, style and colors in a dialog

## 🎮 Sample Application

Wpf.Controls → Selectors → FontSizeSelector.
