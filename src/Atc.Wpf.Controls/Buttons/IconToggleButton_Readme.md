# 🔘 IconToggleButton

A toggle button that shows its state as an icon, with or without a label beside it.

## 🔍 Overview

`IconToggleButton` is a `ToggleButton` whose on and off states are two icons: a closed and an open lock, an open and a
closed eye, a pin upright or tilted, and so on. Use it with a label in settings, or icon-only in compact panels such as
a layers panel (show/hide, lock/unlock per row). Its value is a plain `bool` (`IsOn`, two-way by default); there is no
third state. The label is translated, and it is also the tooltip and the name screen readers say, so an icon-only
toggle still tells what it does.

Icons come from three places, in this order:

1. `CheckedIcon` / `UncheckedIcon` (and `CheckedLabel` / `UncheckedLabel`, `CheckedBrush` / `UncheckedBrush`) set on
   the button,
2. `Preset`: an `IconTogglePreset` of the application's own,
3. `Kind`: one of the built-in pairs in `IconTogglePresets`.

## 📍 Namespace

```csharp
using Atc.Wpf.Controls.Buttons;
```

## 🚀 Usage

### With a label (settings)

```xml
<atc:IconToggleButton Kind="Lock" IsOn="{Binding IsLocked}" />
<atc:IconToggleButton Kind="Visibility" IsOn="{Binding IsVisible}" ColorMode="Colored" />
```

### Icon only (a compact panel)

```xml
<atc:IconToggleButton Kind="Visibility" ShowLabel="False" IsOn="{Binding IsVisible}" />
<atc:IconToggleButton Kind="Lock" ShowLabel="False" IsOn="{Binding IsLocked}" />
```

### Own labels for a built-in pair

```xml
<atc:IconToggleButton
    Kind="Number"
    CheckedLabel="Product numbers shown"
    UncheckedLabel="Product numbers hidden" />
```

### An application's own pair

```csharp
public static class MyPresets
{
    public static IconTogglePreset Turnout { get; } = new(
        IconToggleIcons.Create("M3,18 H8 C12,18 15,11 21,9 M14,18 H21"),
        IconToggleIcons.Create("M3,18 H21 M12,16.7 C15,14.5 17.5,10.5 21,9"),
        () => Texts.Diverging,
        () => Texts.Straight,
        IconToggleIcons.AmberBrush,
        IconToggleIcons.OnBrush);
}
```

```xml
<atc:IconToggleButton Preset="{x:Static my:MyPresets.Turnout}" IsOn="{Binding IsDiverging}" />
```

Icons are path data in a 24 × 24 box, drawn with a 2-unit round stroke. `IconToggleIcons.Create` parses and freezes
them (and can turn them).

### Colour mode from a bool setting

`BoolToIconToggleColorModeValueConverter` (in `Atc.Wpf.Controls.ValueConverters`) maps `true` to `Colored` and
`false` to `Monochrome`, and back:

```xml
<atc:IconToggleButton
    Kind="Lock"
    ColorMode="{Binding UseColoredIcons, Converter={x:Static controlsValueConverters:BoolToIconToggleColorModeValueConverter.Instance}}" />
```

## ⚙️ Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `IsOn` | `bool` | `false` | The value; two-way by default. `IsChecked` follows it and is never `null` |
| `Kind` | `IconToggleKind` | `Visibility` | A built-in icon pair; `Custom` for none |
| `Preset` | `IconTogglePreset?` | `null` | An application's own pair; wins over `Kind` |
| `ColorMode` | `IconToggleColorMode` | `Monochrome` | `Monochrome`: the foreground; `Colored`: a colour per state |
| `ShowLabel` | `bool` | `true` | Show the label beside the icon |
| `ShowToolTip` | `bool` | `true` | Use the label as the tooltip (an own tooltip is left alone) |
| `IconSize` | `double` | `16` | The icon's width and height |
| `HighlightWhenOn` | `bool` | `false` | An accent background and frame while on, for toggles whose icon is the same on and off (bold, italic) |
| `CheckedIcon` / `UncheckedIcon` | `Geometry?` | `null` | Own icons; win over the pair's |
| `CheckedLabel` / `UncheckedLabel` | `string?` | `null` | Own labels; win over the pair's translated labels |
| `CheckedBrush` / `UncheckedBrush` | `Brush?` | `null` | Own colours in colour mode; win over the pair's |
| `ActualIcon`, `ActualLabel`, `ActualIconBrush`, `ActualIconFill` | read-only | | What is shown now |
| `IsActualIconDirectional` | `bool`, read-only | `false` | Whether the icon shown points in a direction, so it is mirrored right to left |

## 🧩 Built-in pairs

`Lock`, `Visibility`, `Number`, `Text`, `Pin`, `Favorite`, `Sound`, `Power`, `Link`, `Snap`, `Grid`, `Expand`,
`Notification`, `Connection`, `Play`, `Filter`, `Edit`, `AutoScroll`, `Theme`, `DayNight`, `Measure`, `Ruler`,
`ViewMode`, `Direction`, `Light`, `Invert`, `Simulator`, `Live`, `Follow`, `Record`, `Clock`, `SidePanel` (a side
panel expanded or folded to the side), `ExpandAll` (every node of a tree expanded or collapsed). Labels in English,
Danish and German.

## 🎨 Icons

`IconToggleIcons` also has icons for command buttons and toolbars (use the same icon for `CheckedIcon` and
`UncheckedIcon`): `Undo`, `Redo`, `UndoAll`, `RedoAll`, `Save`, `Trash`, `Eraser`, `Download`, `Clipboard`, `Regex` /
`RegexOff`, `WrapOn` / `WrapOff`, `Bold`, `Italic`, `Underline`, `Strikethrough`, and for log levels: `Critical`,
`Error` / `ErrorOff`, `Warning` / `WarningOff`, `Information` / `InformationOff`, `Shield`, `ClipboardCheck`, `Server`,
`Window`, `Bug`, `Route`. Every icon is parsed once and frozen, so any number of buttons share it.

## 📝 Notes

- The colours of colour mode are fixed per pair (for example a locked lock amber, a lost connection red); set
  `CheckedBrush` / `UncheckedBrush` to use theme brushes instead.
- The labels are read when they are shown, so they follow the UI culture.
- Right to left, only icons with a direction (`Expand`, `Direction`, `SidePanel`) are mirrored; a lock, a bell or a play triangle
  keeps its shape. An application's own pair says it has a direction with `isDirectional: true` on `IconTogglePreset`.
- The pointer-over, pressed and focus backgrounds come from the theme, so they follow light, dark and high contrast.