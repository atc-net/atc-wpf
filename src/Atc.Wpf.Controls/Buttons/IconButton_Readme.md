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

### Look: appearance, shape, label placement, badge

```xml
<!-- The main action of a view: accent background, round -->
<atc:IconButton Kind="Add" Appearance="Filled" Shape="Circle" Padding="10,4" />

<!-- A ribbon button: a bigger icon with the label under it -->
<atc:IconButton Kind="Share" IconSize="24" LabelPlacement="Bottom" />

<!-- A count at the icon's corner; an empty text is a dot -->
<atc:IconButton Kind="Email" ShowLabel="False" Badge="{Binding UnreadCount}" />
```

### Behaviour: confirm, busy, repeat

```xml
<!-- The first click asks "Click again to confirm" in red; the second deletes -->
<atc:IconButton Kind="Delete" ConfirmClick="True" Command="{Binding DeleteCommand}" />

<!-- A spinner while busy; an async command makes the button busy while it runs by itself -->
<atc:IconButton Kind="Sync" Command="{Binding SyncCommand}" />
<atc:IconButton Kind="Save" IsBusy="{Binding IsSaving}" />

<!-- Clicks again and again while held, like a spin button -->
<atc:IconButton Kind="Add" IsRepeating="True" Command="{Binding IncreaseCommand}" />
```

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
| `IconStrokeThickness` | `double` | `2` | The width of the icon's lines in its 24 × 24 box; thinner suits a big icon |
| `LabelPlacement` | `IconLabelPlacement` | `Right` | `Right`, `Left`, `Bottom` (a ribbon button) or `Top` |
| `Shape` | `IconButtonShape` | `Rounded` | `Rounded`, `Square` or `Circle` (a pill with a label) |
| `Appearance` | `IconButtonAppearance` | `Ghost` | `Ghost` (no background until hovered), `Subtle` (grey), `Outlined` (a frame) or `Filled` (the accent colour, a light icon and label) |
| `Badge` | `object?` | `null` | A count or short text at the icon's top-right corner; an empty text is a dot |
| `BadgeBrush` | `Brush?` | red | The badge's colour |
| `IsBusy` | `bool` | `false` | Show a spinner instead of the icon and ignore clicks |
| `ConfirmClick` | `bool` | `false` | The first click asks to confirm (in red); only a second click within `ConfirmTimeout` clicks |
| `ConfirmTimeout` | `int` | `3000` | Milliseconds to wait for the confirming click |
| `ConfirmLabel` | `string?` | `null` | A label of your own while waiting; wins over the translated "Click again to confirm" |
| `IsRepeating` | `bool` | `false` | Click again and again while held (the button then clicks when pressed) |
| `RepeatDelay`, `RepeatInterval` | `int` | `500`, `100` | Milliseconds before repeating, and between repeats |
| `ActualIcon`, `ActualLabel`, `ActualIconBrush` | read-only | | What is shown |
| `IsActualIconDirectional` | `bool`, read-only | `false` | Whether the icon shown is mirrored right to left |
| `IsActualBusy` | `bool`, read-only | `false` | `IsBusy`, or the command is running |
| `IsConfirming` | `bool`, read-only | `false` | Waiting for the confirming click |

Everything a `Button` has (`Command`, `CommandParameter`, `Click`, `IsEnabled`, …) works as usual.

## 🧩 Built-in kinds

`Add`, `Remove`, `Delete`, `Edit`, `Save`, `Open`, `Close`, `Refresh`, `Copy`, `Cut`, `Paste`, `Undo`, `Redo`,
`Search`, `Filter`, `Clear`, `Apply`, `Settings`, `Info`, `Help`, `Print`, `Export`, `Import`, `Download`, `Upload`,
`Back`, `Forward`, `MoveUp`, `MoveDown`, `ZoomIn`, `ZoomOut`, `ZoomToFit`, `Home`, `Menu`, `More`, `Play`, `Pause`,
`Stop`, `Share`, `Attach`, `Send`, `Reply`, `Bookmark`, `Sort`, `Duplicate`, `New`, `Sync`, `SignIn`, `SignOut`,
`OpenLink`, `Fullscreen`, `ExitFullscreen`, `RotateLeft`, `RotateRight`, `Archive`, `History`, `Run`, `Debug`, `Call`,
`Email`, `Scan`, `Screenshot`, `Flag`, `Lock`, `Unlock`, `Select`, `Group`, `Ungroup`, `Clean`. Labels in English, Danish and German (`IconLabels`, keys such as `ActionDelete`). The drawings come from the
built-in icon set both buttons use (`Delete` is `ActionIcons.Trash`, `Settings` is `ActionIcons.Gear`, `Back` is
`NavigationIcons.ArrowLeft`, and so on), so a kind and a toggle icon of the same thing are the same frozen drawing.

## 📝 Notes

- In colour mode, add, save, apply and play are green, delete and stop red, the rest blue (`IconBrushes.Good`,
  `IconBrushes.Bad`, `IconBrushes.On`). An own `Icon` without an `IconBrush` takes the foreground.
- The button is busy while its command runs when the command tells it: the toolkit's async commands
  (`RelayCommandAsync`) do, through `IsExecuting`. A command that is disabled while it runs still shows an undimmed
  spinner.
- Right to left, only `Back`, `Forward`, `Undo`, `Redo`, `Send`, `Reply`, `SignIn`, `SignOut` and `OpenLink` are mirrored; an own icon says it has a direction with
  `IsIconDirectional="True"`.
- The labels are read when the button is set up, in the current UI culture.
- The pointer-over, pressed and focus backgrounds come from the theme, so they follow light, dark and high contrast.

## 🔗 Related Controls

- `IconToggleButton` - the on/off toggle with the same look
- `ImageButton` - a text button with a bitmap or SVG picture and a busy spinner

## 🎮 Sample Application

Wpf.Controls → Buttons → IconButton.