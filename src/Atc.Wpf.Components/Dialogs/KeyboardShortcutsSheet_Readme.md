# ⌨️ KeyboardShortcutsSheet

A keyboard shortcuts sheet made from the window's own key bindings, with the key names in the user's language. F1 opens
it in a flyout inside the window; a window without a `FlyoutHost` gets it as a dialog box.

## Overview

A shortcuts sheet written by hand goes out of date as soon as a binding changes, and its key names are not translated
("Ctrl" for a German user, who reads "Strg" on the keyboard). The sheet here is made from the bindings themselves, each
time it is opened:

- **`KeyboardShortcuts`** (Atc.Wpf, `Atc.Wpf.Hotkeys`): attached `Description`, `Group` and `IsHidden` properties on a
  `KeyBinding`, and `Collect(window)`, which lists the window's described key bindings and the described hotkeys of an
  `IHotkeyService`.
- **`KeyboardShortcutsSheet`** (Atc.Wpf.Components, `Atc.Wpf.Components.Dialogs`): `ShowCommand`, which shows the list
  for the window it runs in, and closes it when it runs again.
- **`KeyboardShortcutsView`**: the list itself, grouped, with the keys as key caps, for a flyout or a page of your own.

## Namespace

```csharp
using Atc.Wpf.Hotkeys;             // KeyboardShortcuts, KeyboardShortcut
using Atc.Wpf.Components.Dialogs;  // KeyboardShortcutsSheet, KeyboardShortcutsView
```

In XAML both are in the `atc` namespace (`https://github.com/atc-net/atc-wpf/tree/main/schemas`).

## Usage

### Describe the key bindings and bind F1

```xml
<atc:NiceWindow.InputBindings>
    <KeyBinding
        atc:KeyboardShortcuts.Description="{atcTranslation:Resx ResxName=MyApp.Resources.Translations, Key=LiveView}"
        atc:KeyboardShortcuts.Group="{atcTranslation:Resx ResxName=MyApp.Resources.Translations, Key=Views}"
        Command="{Binding Path=ShowLiveViewCommand}"
        Key="D1"
        Modifiers="Control" />
    <KeyBinding
        atc:KeyboardShortcuts.Description="{atcTranslation:Resx ResxName=MyApp.Resources.Translations, Key=Reload}"
        Command="{Binding Path=ReloadCommand}"
        Key="F5" />
    <KeyBinding
        atc:KeyboardShortcuts.Description="{atcTranslation:Resx ResxName=MyApp.Resources.Translations, Key=KeyboardShortcuts}"
        Command="{x:Static atc:KeyboardShortcutsSheet.ShowCommand}"
        Key="F1" />
</atc:NiceWindow.InputBindings>
```

The sheet, in German:

```text
┌ Tastenkombinationen ──────────────────────┐
│ F5        Aktuelle Ansicht neu laden      │
│ F1        Tastenkombinationen             │
│ Views                                     │
│ Strg+1    Live-Ansicht                    │
└───────────────────────────────────────────┘
```

Key bindings of every element in the window are listed, not only the window's own, so a view can describe its
bindings where it declares them. A binding without a description is left out, and so is one with
`atc:KeyboardShortcuts.IsHidden="True"`.

### Where the sheet opens

`ShowCommand` looks for a `FlyoutHost` from where the command came from (the focused element) up: a host laid over
the content in the same panel wins, else the first host in the window. With a host, the sheet slides in from the right;
Escape, a click outside it or the command again closes it. Without one, it is a dialog box owned by the window.

```xml
<Grid>
    <ContentControl Content="{Binding Path=CurrentView}" />
    <atc:FlyoutHost />  <!-- the sheet opens here -->
</Grid>
```

### List the hotkeys too

The described hotkeys of an `IHotkeyService` are listed after the key bindings (a chord as "Ctrl+K, Ctrl+C"). Give the
service once for the app, or as the command parameter:

```csharp
KeyboardShortcutsSheet.HotkeyService = hotkeyService;
```

```xml
<KeyBinding
    Key="F1"
    Command="{x:Static atc:KeyboardShortcutsSheet.ShowCommand}"
    CommandParameter="{Binding Path=HotkeyService}" />
```

### From code

```csharp
KeyboardShortcutsSheet.Show(window);        // a flyout, or a dialog box without a FlyoutHost
KeyboardShortcutsSheet.ShowDialog(window);  // always a dialog box

// Only the list, for a page of your own
IReadOnlyList<KeyboardShortcut> shortcuts = KeyboardShortcuts.Collect(window, hotkeyService);
var view = new KeyboardShortcutsView { Shortcuts = shortcuts };

// Key names alone
string keys = KeyboardShortcuts.FormatKeys(ModifierKeys.Control | ModifierKeys.Shift, Key.S); // "Strg+Umschalt+S"
string chord = KeyboardShortcuts.FormatChord(hotkeyChord);                                    // "Strg+K, Strg+C"
```

## KeyboardShortcuts (attached properties)

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Description` | `string?` | `null` | What the binding does. Only bindings with one are listed |
| `Group` | `string?` | `null` | The group it is listed under. Bindings without one come first, then each group in the order it first appears |
| `IsHidden` | `bool` | `false` | Leaves the binding off the sheet |

## KeyboardShortcutsSheet

| Member | Description |
|--------|-------------|
| `ShowCommand` | Shows the sheet for the window the command runs in, or closes it when it is open in a flyout. The parameter can be an `IHotkeyService` |
| `HotkeyService` | The app's hotkey service, listed on every sheet |
| `Show(window, hotkeys)` | As the command |
| `ShowDialog(owner, hotkeys)` | The sheet as a dialog box, waiting until it is closed |

## Notes

- The keys are named in the language of `CultureManager.UiCulture` (the language Atc's own texts are shown in), in a
  fixed order: Ctrl, Alt, Shift, Win. Named keys come from Atc's translations ("Entf", "Pos1", "Bild auf" in German);
  arrows are shown as arrows, `D1` as "1", `NumPad1` as "Num 1", and punctuation keys as the character on the user's
  keyboard layout (`OemComma` as ",").
- A `KeyGesture` with its own `DisplayString` is shown with that text.
- Only key bindings are listed: a `MouseBinding` is left out.
- A binding with the same keys, description and group as one before it is listed once.
- The list is made again each time the sheet opens, so bindings added at run time, and a changed language, are on it.

## Related Controls

- `IHotkeyService` / `HotkeyService` (`docs/Hotkeys/@Readme.md`): global and local hotkeys, whose descriptions the sheet lists
- `FlyoutService` / `FlyoutHost`: the flyout the sheet opens in
- `InfoDialogBox`: the dialog box without a flyout host

## Sample Application

Navigate to **Wpf.Components > Dialogs > Keyboard shortcuts sheet** in the sample application.