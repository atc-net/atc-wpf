# ⌨️ KeyboardShortcutsSheet

A keyboard shortcuts sheet made from the window's own key bindings, with the key names in the user's language. F1 opens
it in a flyout inside the window; a window without a `FlyoutHost` gets it as a dialog box.

## Overview

A shortcuts sheet written by hand goes out of date as soon as a binding changes, and its key names are not translated
("Ctrl" for a German user, who reads "Strg" on the keyboard). The sheet here is made from the bindings themselves, each
time it is opened:

- **`KeyboardShortcuts`** (Atc.Wpf, `Atc.Wpf.Hotkeys`): attached `Description`, `Group`, `IsHidden` and
  `RangeEndKey` properties on a `KeyBinding`, `Entries` for keys that are not bindings, and `Collect(window)`, which
  lists the window's described key bindings and entries and the described hotkeys of an `IHotkeyService`.
- **`KeyboardShortcutsSheet`** (Atc.Wpf.Components, `Atc.Wpf.Components.Dialogs`): `ShowCommand`, which shows the list
  for the window it runs in, and closes it when it runs again.
- **`KeyboardShortcutsView`**: the list itself, grouped, with the keys as key caps, for a flyout or a page of your own.

## Namespace

```csharp
using Atc.Wpf.Hotkeys;             // KeyboardShortcuts, KeyboardShortcut, KeyboardShortcutEntry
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
    <!--  Listed as "Keyboard shortcuts" in the user's language: the command describes itself  -->
    <KeyBinding Command="{x:Static atc:KeyboardShortcutsSheet.ShowCommand}" Key="F1" />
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

### A range of keys as one row

Ctrl+1 to Ctrl+9 are nine bindings; describe the first and give the last key. The sheet shows "Ctrl+1 – Ctrl+9"
("Strg+1 – Strg+9" in German), and the other eight need no description:

```xml
<KeyBinding
    atc:KeyboardShortcuts.Description="{atcTranslation:Resx ResxName=MyApp.Resources.Translations, Key=SwitchLayout}"
    atc:KeyboardShortcuts.RangeEndKey="D9"
    Command="{Binding Path=SwitchLayoutCommand}"
    CommandParameter="1"
    Key="D1"
    Modifiers="Control" />
```

### Keys that are not bindings

A key a control handles itself (a grid's Enter), a key handled in code (Escape in a player) or a mouse gesture is
listed with `KeyboardShortcuts.Entries`, on the element it belongs to. The entries come after that element's key
bindings; `KeysText` shows keys as given, for what is not a key:

```xml
<DataGrid>
    <atc:KeyboardShortcuts.Entries>
        <atc:KeyboardShortcutEntry Key="Enter" Description="{atcTranslation:Resx ResxName=MyApp.Resources.Translations, Key=OpenRecording}" />
        <atc:KeyboardShortcutEntry Key="D1" Modifiers="Control+Alt" RangeEndKey="D4" Description="..." />
        <atc:KeyboardShortcutEntry KeysText="{atcTranslation:Resx ResxName=MyApp.Resources.Translations, Key=CtrlWheel}" Description="..." />
    </atc:KeyboardShortcuts.Entries>
</DataGrid>
```

The sheet lists the window it opens in. Keys of another window, such as a player or a dialog, are listed in one of
two ways:

- Give that window an F1 binding to `ShowCommand` too: its own sheet lists its own keys, as a flyout or a dialog box.
- Or list them in the main window's sheet: `Entries` on the main window, with `Group` set to that window's name.

### A library's own commands

A library can describe its commands once, so an app's binding to one needs no text:

```csharp
KeyboardShortcuts.DescribeCommand(MyCommands.Export, () => Translations.Export, () => Translations.File);
```

The texts are read each time the sheet is made, so they follow the language. A binding's own `Description` and
`Group` win. `KeyboardShortcutsSheet.ShowCommand` describes itself this way.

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
| `RangeEndKey` | `Key` | `None` | The last key of a range the binding starts: one row "Ctrl+1 – Ctrl+9" |
| `Entries` | `KeyboardShortcutEntryCollection` | empty | On any element: the shortcuts that are not key bindings (`KeyboardShortcutEntry`: `Key`, `Modifiers`, `RangeEndKey`, `KeysText`, `Description`, `Group`, `IsFallback`) |

`KeyboardShortcuts.DescribeCommand(command, description, group)` gives the bindings to a command a description and
a group when they have none of their own.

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
- Only key bindings are listed: a `MouseBinding` is left out; list a mouse gesture with an entry and `KeysText`.
- A binding with the same keys, description and group as one before it is listed once.
- An entry with `IsFallback` is listed only when no other key binding, entry or hotkey on the sheet has its keys: a
  library lists the keys its own code handles this way (`UndoRedoKeyBindingBehavior` lists Ctrl+Z, Ctrl+Y,
  Ctrl+Shift+Z and Ctrl+Shift+Y), and the app's own row for those keys, with its text and group, wins.
- The list is made again each time the sheet opens, so bindings added at run time, and a changed language, are on it.

## Related Controls

- `IHotkeyService` / `HotkeyService` (`docs/Hotkeys/@Readme.md`): global and local hotkeys, whose descriptions the sheet lists
- `FlyoutService` / `FlyoutHost`: the flyout the sheet opens in
- `InfoDialogBox`: the dialog box without a flyout host

## Sample Application

Navigate to **Wpf.Components > Dialogs > Keyboard shortcuts sheet** in the sample application.