# ✏️ InputDialogBox

A modal dialog with a single labeled input control for collecting a value from the user.

## 🔍 Overview

`InputDialogBox` displays a modal dialog containing a single `ILabelControlBase` input (e.g., `LabelTextBox`, `LabelComboBox`) and OK/Cancel buttons. The input data is accessible via the `Data` property after the dialog closes.

## 📍 Namespace

```csharp
using Atc.Wpf.Components.Dialogs;
```

## 🚀 Usage

```csharp
var input = new LabelTextBox { LabelText = "Enter your name", IsMandatory = true };
var dialog = new InputDialogBox(ownerWindow, "Name Required", input);

if (dialog.ShowDialog() == true)
{
    var data = dialog.Data;
    // Extract the value from data
}
```

### A text checked while the user types

Give a `validate` function with a `LabelTextBox`: its error shows under the box, and OK is off (and refused) until it
returns `null` or an empty text. The dialog can be made without showing it, in a test:

```csharp
var nameBox = new LabelTextBox { LabelText = "Name", Text = "Layout 1" };
var dialog = new InputDialogBox(
    ownerWindow,
    "New layout",
    nameBox,
    text => layouts.Exists(text) ? "A layout with that name exists." : null);

if (dialog.ShowDialog() == true)
{
    CreateLayout(nameBox.Text);
}
```

`DialogService` does the same in one call, async with `ShowInput(title, label, defaultValue, validate)` or waiting for
the answer with `ShowInputDialog`:

```csharp
var name = dialogService.ShowInputDialog("New layout", "Name", "Layout 1", ValidateLayoutName);
```

Without a dialog service, `InputDialogBoxHelper.RequestText` makes and shows the box in one call, with or without a
check. Its owner is chosen as `DialogService.GetOwnerWindow()` chooses: the active window, otherwise the main window when it is shown, otherwise the newest visible window.

```csharp
var angle = InputDialogBoxHelper.RequestText(
    "Rotate",
    "Angle",
    "90",
    text => double.TryParse(text, out _) ? null : Atc.Wpf.Components.Resources.Miscellaneous.EnterANumber);
```

## ⚙️ Properties

| Property | Type | Description |
|----------|------|-------------|
| `Data` | `ILabelControlBase` | The input control's data after dialog closes |

## 📝 Notes

- Accepts any `ILabelControlBase` implementation (LabelTextBox, LabelComboBox, etc.)
- OK validates the input before closing
- `ShowInputDialog` waits on the UI thread with the dialog's own message loop, as `ShowDialog` does; call it on the
  UI thread

## 🔗 Related Controls

- **InfoDialogBox** - Information-only dialog
- **QuestionDialogBox** - Yes/No question dialog
- **InputFormDialogBox** - Multi-field form dialog

## 🎮 Sample Application

See the dialog samples in the Atc.Wpf.Sample application under **Wpf.Components > Dialogs** for interactive examples.
