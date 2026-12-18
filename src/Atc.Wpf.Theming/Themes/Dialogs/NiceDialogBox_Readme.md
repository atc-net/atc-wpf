# 💬 NiceDialogBox

A preconfigured themed dialog window based on `NiceWindow`.

## 🔍 Overview

`NiceDialogBox` is a `NiceWindow` with dialog-friendly defaults: it opens centered on the screen, does not appear in the taskbar, hides the minimize, maximize/restore and close title-bar buttons, and starts at 350 x 200. Because it is a full `NiceWindow`, all title bar, window command, overlay and flyout features are available. It is the base class for the library dialogs such as `InfoDialogBox`, `QuestionDialogBox`, `InputDialogBox`, `InputFormDialogBox`, `BasicApplicationSettingsDialogBox`, `ColorPickerDialogBox` and `FontPickerDialogBox`. Those dialogs appear in the taskbar when they open without an owner, so the user can find them again behind other windows.

### In the Fluent look

In the Fluent look (see [AtcLooks](../../Theming/AtcLooks_Readme.md)) the style `AtcApps.Styles.NiceDialogBox` puts the
dialog's content on the background of a Windows 11 content dialog (`AtcApps.Brushes.Fluent.SolidBackgroundQuarternary`,
with `AtcApps.Brushes.Fluent.TextPrimary` text) and asks Windows 11 to round the window's corners. With a system
backdrop such as Mica the background is clear, except in high contrast. The dialog box keeps `NiceWindow`'s template,
title bar and behavior.

- A plain `NiceDialogBox` takes the style as its implicit style.
- A dialog box derived from it (Atc's dialog boxes, or your own with `NiceDialogBox` as the XAML root) takes the style
  by itself once it is initialized, after its `InitializeComponent`: when the look found from it (its own resources,
  then the application's) is Fluent, it refers to the style as a dynamic resource. A class that overrides
  `OnInitialized` calls the base method, or it doesn't get the style.
- A `Style` the app gives the dialog box, or an implicit style for its type, wins.
- Both looks have a style keyed `AtcApps.Styles.NiceDialogBox`: the Fluent one comes with `Styles/Fluent.xaml`, the
  Classic one is in the assembly's theme dictionary. In the Classic look no dialog box gets a style, so it keeps the
  look of a `NiceWindow`.
- When the app switches the look while it runs (`AtcLooks.Apply`), an open plain dialog box follows. A derived dialog
  box made in the Fluent look follows a switch to Classic and back; one made in the Classic look takes the Fluent style
  only when it is made again.

## 📍 Namespace

```csharp
using Atc.Wpf.Theming.Themes.Dialogs;
```

```xml
xmlns:dialogs="clr-namespace:Atc.Wpf.Theming.Themes.Dialogs;assembly=Atc.Wpf.Theming"
```

## 🚀 Usage

### Basic Example (C#)

```csharp
var dialog = new NiceDialogBox
{
    Title = "Basic Dialog",
    Content = new TextBlock
    {
        Text = "This is a basic NiceDialogBox with default settings.",
        HorizontalAlignment = HorizontalAlignment.Center,
        VerticalAlignment = VerticalAlignment.Center,
        TextWrapping = TextWrapping.Wrap,
        Margin = new Thickness(20),
    },
};

dialog.Show();
```

### Modal Dialog with Result

```csharp
var dialog = new NiceDialogBox
{
    Title = "Confirmation",
    Width = 400,
    Height = 180,
    ShowCloseButton = true,
};

var yesButton = new Button { Content = "Yes", Width = 80 };
yesButton.Click += (_, _) =>
{
    dialog.DialogResult = true;
    dialog.Close();
};

dialog.Content = yesButton;

var result = dialog.ShowDialog();
```

### Custom Dialog in XAML

Derive your own dialog by using `NiceDialogBox` as the XAML root element:

```xml
<dialogs:NiceDialogBox
    x:Class="MyApp.Dialogs.MyDialogBox"
    xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:dialogs="clr-namespace:Atc.Wpf.Theming.Themes.Dialogs;assembly=Atc.Wpf.Theming"
    Title="My Dialog"
    Width="500"
    Height="300">

    <DockPanel>
        <!-- Dialog content and buttons -->
    </DockPanel>

</dialogs:NiceDialogBox>
```

```csharp
public partial class MyDialogBox
{
    public MyDialogBox()
    {
        InitializeComponent();
    }
}
```

## ⚙️ Properties

`NiceDialogBox` declares no new properties. Its constructor sets these defaults on inherited properties:

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `WindowStartupLocation` | `WindowStartupLocation` | `CenterScreen` | Dialog opens centered on the screen |
| `ShowInTaskbar` | `bool` | `false` | Dialog is not shown in the taskbar |
| `ShowMinButton` | `bool` | `false` | Minimize button hidden |
| `ShowMaxRestoreButton` | `bool` | `false` | Maximize/restore button hidden |
| `ShowCloseButton` | `bool` | `false` | Close button hidden (set to `true` to allow closing from the title bar) |
| `Width` | `double` | `350` | Initial width |
| `Height` | `double` | `200` | Initial height |

All other properties (title bar, window commands, overlay, flyouts, etc.) are inherited from `NiceWindow`.

## 📝 Notes

- Because the close button is hidden by default, make sure the dialog content provides a way to close it (or set `ShowCloseButton = true`)
- Use `ShowDialog()` for modal dialogs and set `DialogResult` before closing to return a result
- `NiceDialogBox` does not override `DefaultStyleKey`, so in the Classic look it uses the `NiceWindow` default style. The Classic style keyed `AtcApps.Styles.NiceDialogBox` (in `Themes/Dialogs/NiceDialogBox.xaml`, part of the assembly's theme dictionary) is taken by no dialog box; it sets `Opacity` to 0 and `NiceWindow` has no fade-in that raises it, so don't give it to a dialog box as it is

## 🔗 Related Controls

- **NiceWindow** - The themed window `NiceDialogBox` derives from
- **InfoDialogBox / QuestionDialogBox / InputDialogBox / InputFormDialogBox** - Ready-made dialogs built on `NiceDialogBox` (in `Atc.Wpf.Components`)
- **IDialogService** - MVVM-friendly way to show dialogs
- **Flyout** - Slide-in panels, also usable inside dialogs

## 🎮 Sample Application

See the NiceDialogBox samples in the Atc.Wpf.Sample application under **Wpf.Theming > Window > NiceDialogBox** and **Wpf.Theming > Window > NiceDialogBox with Flyout** for interactive examples.
