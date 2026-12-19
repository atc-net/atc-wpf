# 🔘 DialogBoxButtonBar

The row of dialog buttons used by the Atc dialog boxes, built from a `DialogBoxSettings`.

## 🔍 Overview

`DialogBoxButtonBar` creates its buttons from `DialogBoxSettings` whenever `Settings` changes:

- an optional copy button (`ShowCopyButton`), first in the row
- the affirmative button, always shown
- the negative button when `ShowNegativeButton` is set (the `OkCancel`, `YesNo` and `YesNoCancel` dialog types; in `OkCancel` it is the Cancel button)
- a separate Cancel button when `ShowCancelButton` is set (the `YesNoCancel` dialog type)

The button texts and colours come from the settings. The `DefaultButton` button (the first button when that one is not shown) is the default, so **Enter** clicks it. **Escape** clicks Cancel, or the negative button when there is no Cancel button.

`InfoDialogBox`, `QuestionDialogBox`, `InputDialogBox`, `InputFormDialogBox`, `ColorPickerDialogBox` and `FontPickerDialogBox` all use it. Use it directly when you build your own dialog window and want the same buttons and keyboard behaviour.

### In the Fluent look

When the bar finds the Fluent look (`AtcLooks.FindLook`, when it builds its buttons and again when it loads), its buttons are the Fluent button style's, as in a Windows 11 content dialog:

- the default button shows the accent, the others the standard button look; a button keeps colours only when the settings give it colours of the app's own (`AffirmativeButtonBackground` and so on), and the action of a destructive question (`IsDestructive`) keeps the danger colour
- in a destructive question the default button (No) keeps Enter but shows the standard button look, so only the danger button is filled
- the buttons share the bar's width evenly, 8 apart (`AtcApps.Fluent.Spacing.DialogButton`); a lone button takes the end half
- the copy button keeps its place before them, square at the height of a Fluent control
- the bar stretches across the dialog's footer, unless its owner gave it an alignment of its own

In the Classic look the buttons are centred, 20 apart, at least 100 wide and 30 high, in the colours of the settings.

### Button icons

The buttons can show an icon before their text. Turn it on for every dialog of the application, or for one dialog:

```csharp
DialogFooter.DefaultShowButtonIcons = true; // at start-up: all dialogs

var settings = DialogBoxSettings.Create(DialogBoxType.OkCancel);
settings.ShowButtonIcons = true; // just this dialog
settings.AffirmativeButtonText = "Save";
settings.AffirmativeButtonIcon = DialogButtonIcons.Save;
```

## 📍 Namespace

```csharp
using Atc.Wpf.Forms.Dialogs;
```

In XAML it is in the `https://github.com/atc-net/atc-wpf/tree/main/schemas` namespace (`atc` prefix).

## 🚀 Usage

```xml
<atc:DialogBoxButtonBar
    ButtonClicked="OnButtonClicked"
    CopyClicked="OnCopyClicked"
    Settings="{Binding Settings}" />
```

```csharp
Settings = DialogBoxSettings.Create(DialogBoxType.YesNoCancel);
Settings.DefaultButton = DialogBoxButton.Negative;

private void OnButtonClicked(object? sender, DialogBoxButtonClickedEventArgs e)
{
    DialogResult = e.Button switch
    {
        DialogBoxButton.Affirmative => true,
        DialogBoxButton.Negative => false,
        _ => null,
    };
}
```

## ⚙️ Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Settings` | `DialogBoxSettings?` | `null` | The buttons, their texts and colours and the default button; `null` shows no buttons |

The `DialogBoxSettings` members it reads:

| Member | Description |
|--------|-------------|
| `AffirmativeButtonText`, `AffirmativeButtonBackground`, `AffirmativeButtonForeground` | Text and colours of the affirmative button |
| `NegativeButtonText`, `NegativeButtonBackground`, `NegativeButtonForeground` | Text and colours of the negative button; the Cancel button uses the same colours |
| `CancelButtonText` | Text of the Cancel button |
| `ShowNegativeButton`, `ShowCancelButton` | Set by the dialog type |
| `ShowCopyButton` | Shows a copy button before the other buttons |
| `ShowButtonIcons` | `true` for Icon + Text, `false` for text only; `null` (default) follows the dialog's `DialogFooter`, which starts with `DialogFooter.DefaultShowButtonIcons` |
| `AffirmativeButtonIcon`, `NegativeButtonIcon`, `CancelButtonIcon` | The icons shown when icons are on. From the dialog type: OK/Yes ✓, Cancel ⊘ (OK/Cancel), No ✕ (Yes/No), Cancel ⊘. Set one with a custom text (e.g. `DialogButtonIcons.Save` for "Save"), or to `null` for no icon |
| `DefaultButton` | The button that Enter clicks (default `Affirmative`, or `Negative` with `IsDestructive`) |
| `IsDestructive` | The affirmative button starts an action that cannot be undone: it is shown in the theme's danger color (`AtcApps.Brushes.Danger` with `AtcApps.Brushes.DangerForeground` text) and No is the default unless `DefaultButton` is set. `DialogBoxSettings.CreateDestructive(actionText)` makes such Yes/No settings |

## 📡 Events

| Event | Type | Description |
|-------|------|-------------|
| `ButtonClicked` | `EventHandler<DialogBoxButtonClickedEventArgs>` | A dialog button was clicked; `e.Button` is `Affirmative`, `Negative` or `Cancel` |
| `CopyClicked` | `EventHandler` | The copy button was clicked; the host copies its text. The button shows a check mark for 1.5 seconds |

## 🛠️ Methods

| Method | Description |
|--------|-------------|
| `GetButton(DialogBoxButton button)` | The button shown for `button`, or `null` when it is not shown |
| `GetCopyButton()` | The copy button, or `null` when it is not shown |

## ♿ UI Automation

| Constant | Automation id |
|----------|---------------|
| `AffirmativeButtonAutomationId` | `DialogBoxAffirmativeButton` |
| `NegativeButtonAutomationId` | `DialogBoxNegativeButton` |
| `CancelButtonAutomationId` | `DialogBoxCancelButton` |
| `CopyButtonAutomationId` | `DialogBoxCopyButton` |

## 📝 Notes

- The buttons are rebuilt when `Settings` is replaced, not when a property of the same settings object changes.
- The bar itself is not focusable and is not a tab stop.

## 🔗 Related Controls

- **InfoDialogBox**, **QuestionDialogBox**, **InputDialogBox**, **InputFormDialogBox** - the dialog boxes in Atc.Wpf.Components that host it
- **ColorPickerDialogBox**, **FontPickerDialogBox** - the picker dialogs in Atc.Wpf.Forms

## 🎮 Sample Application

See the dialog samples in the Atc.Wpf.Sample application under **Wpf.Components > Dialogs**.
