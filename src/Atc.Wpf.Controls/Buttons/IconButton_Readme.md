# 🔲 IconButton

A button with one icon for an action, in the same line style as `IconToggleButton` (which shows a pair, one icon per
state).

## 🔍 Overview

`IconButton` is a `Button` that shows one icon: add, delete, save, refresh, undo, zoom in, and so on (`Kind`), or an
icon of your own (`Icon`), such as any icon of the built-in set (`ActionIcons`, `ObjectIcons`, …; see
`Icons_Readme.md`). It draws the icon exactly like `IconToggleButton`
(24 × 24 line drawings with a round 2-unit stroke, scaled to `IconSize`), with the same pointer-over, pressed, focus
and disabled looks. So a toolbar can mix action buttons and toggles, and they look like one set.

The label (translated for the built-in kinds; your own `Label` wins) is shown beside the icon, as on the toggle. It is
also the tooltip and the name screen readers say, so with `ShowLabel="False"` an icon-only button still tells what it
does.

Use `ImageButton` instead for a text button with a picture from a bitmap or SVG file, or with a busy spinner.

## 📍 Namespace

```csharp
using Atc.Wpf.Controls.Buttons;
```

## 🚀 Usage

### With a label

```xml
<atc:IconButton Kind="Save" Command="{Binding SaveCommand}" />
<atc:IconButton Kind="Settings" Label="Layer settings" />
```

### Icons only (a toolbar; the labels are the tooltips)

```xml
<StackPanel Orientation="Horizontal">
    <atc:IconButton Kind="Add" ShowLabel="False" Command="{Binding AddCommand}" />
    <atc:IconButton Kind="Delete" ShowLabel="False" Command="{Binding DeleteCommand}" />
    <atc:IconButton Kind="Undo" ShowLabel="False" Command="{Binding UndoCommand}" />
    <atc:IconButton Kind="Redo" ShowLabel="False" Command="{Binding RedoCommand}" />
    <atc:IconToggleButton Kind="Grid" ShowLabel="False" IsOn="{Binding ShowGrid}" />
</StackPanel>
```

### An icon of your own

```xml
<!-- One of the icon toggle's drawings -->
<atc:IconButton Icon="{x:Static atc:ObjectIcons.Pin}" Label="Pin the panel" />

<!-- Path data in a 24 x 24 box -->
<atc:IconButton Icon="{x:Static my:MyIcons.Turnout}" Label="Add a turnout" />
```

```csharp
public static class MyIcons
{
    public static Geometry Turnout { get; } = IconGeometries.Create("M3,18 H8 C12,18 15,11 21,9 M14,18 H21");
}
```

### Colour mode

```xml
<atc:IconButton Kind="Delete" ColorMode="Colored" />
<atc:IconButton Kind="Export" ColorMode="Colored" IconBrush="{DynamicResource AtcApps.Brushes.Accent}" />
```

`BoolToIconColorModeValueConverter` maps a `bool` setting to the colour mode, as for `IconToggleButton`.

## ⚙️ Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Kind` | `IconButtonKind` | `Custom` | A built-in action icon with a translated label; `Custom` for none |
| `Icon` | `Geometry?` | `null` | An icon of your own; wins over the kind's |
| `Label` | `string?` | `null` | A label of your own; wins over the kind's translated label |
| `ShowLabel` | `bool` | `true` | Show the label beside the icon |
| `ShowToolTip` | `bool` | `true` | Use the label as the tooltip (an own tooltip is left alone) |
| `ColorMode` | `IconColorMode` | `Monochrome` | `Monochrome`: the foreground; `Colored`: the kind's colour or `IconBrush` |
| `IconBrush` | `Brush?` | `null` | The icon's colour in colour mode; wins over the kind's |
| `IconSize` | `double` | `16` | The icon's width and height |
| `IsIconDirectional` | `bool` | `false` | Whether your own `Icon` points in a direction, so it is mirrored right to left |
| `ActualIcon`, `ActualLabel`, `ActualIconBrush` | read-only | | What is shown |
| `IsActualIconDirectional` | `bool`, read-only | `false` | Whether the icon shown is mirrored right to left |

Everything a `Button` has (`Command`, `CommandParameter`, `Click`, `IsEnabled`, …) works as usual.

## 🧩 Built-in kinds

`Add`, `Remove`, `Delete`, `Edit`, `Save`, `Open`, `Close`, `Refresh`, `Copy`, `Cut`, `Paste`, `Undo`, `Redo`,
`Search`, `Filter`, `Clear`, `Apply`, `Settings`, `Info`, `Help`, `Print`, `Export`, `Import`, `Download`, `Upload`,
`Back`, `Forward`, `MoveUp`, `MoveDown`, `ZoomIn`, `ZoomOut`, `ZoomToFit`, `Home`, `Menu`, `More`, `Play`, `Pause`,
`Stop`. Labels in English, Danish and German (`IconLabels`, keys such as `ActionDelete`). The drawings come from the
built-in icon set both buttons use (`Delete` is `ActionIcons.Trash`, `Settings` is `ActionIcons.Gear`, `Back` is
`NavigationIcons.ArrowLeft`, and so on), so a kind and a toggle icon of the same thing are the same frozen drawing.

## 📝 Notes

- In colour mode, add, save, apply and play are green, delete and stop red, the rest blue (`IconBrushes.Good`,
  `IconBrushes.Bad`, `IconBrushes.On`). An own `Icon` without an `IconBrush` takes the foreground.
- Right to left, only `Back`, `Forward`, `Undo` and `Redo` are mirrored; an own icon says it has a direction with
  `IsIconDirectional="True"`.
- The labels are read when the button is set up, in the current UI culture.
- The pointer-over, pressed and focus backgrounds come from the theme, so they follow light, dark and high contrast.

## 🔗 Related Controls

- `IconToggleButton` - the on/off toggle with the same look
- `ImageButton` - a text button with a bitmap or SVG picture and a busy spinner

## 🎮 Sample Application

Wpf.Controls → Buttons → IconButton.