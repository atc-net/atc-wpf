# 🔲 TransparencySlider

A vertical slider for selecting an alpha (transparency) value for a given color.

## 🔍 Overview

`TransparencySlider` displays a transparency gradient from fully opaque to fully transparent for the specified color, allowing the user to select an alpha byte value (0-255). A checkerboard pattern shows through the transparent areas.

## 📍 Namespace

```csharp
using Atc.Wpf.Controls.ColorEditing;
```

## 🚀 Usage

```xml
<colorEditing:TransparencySlider
    Color="{Binding CurrentColor}"
    Alpha="{Binding SelectedAlpha}" />
```

## ⚙️ Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Color` | `Color` | Red | Base color for the transparency gradient |
| `Alpha` | `byte` | `0` | Selected alpha value (0 = transparent, 255 = opaque) |

## 📝 Notes

- The gradient runs from transparent to the slider's own `Color` (made opaque) and updates when it changes, whatever the slider's `DataContext`
- Adorner position updates when `Alpha` changes programmatically
- Keyboard: the slider takes the focus (Tab or a click). Up and Down change the alpha by 1, Page Up and Page Down by 10, Home and End set 0 and 255. For UI Automation it is a vertical slider named "Transparency" with a range of 0 to 255 that can be set.

## 🔗 Related Controls

- **HueSlider** - Hue selection slider
- **SaturationBrightnessPicker** - 2D saturation/brightness picker
- **WellKnownColorPicker** - Named color list picker

## 🎮 Sample Application

See the TransparencySlider sample in the Atc.Wpf.Sample application under **Wpf.Controls > Colors** for interactive examples.
