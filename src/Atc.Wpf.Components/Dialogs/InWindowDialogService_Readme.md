# 🪟 InWindowDialogService

An `IDialogService` (and `IDialogBoxService`) that shows the standard dialogs inside the window, as centred modal flyouts, instead of as separate windows.

## 🔍 Overview

`InWindowDialogService` shows the same dialogs as `DialogService` (information, warning, error, confirmation, OK/Cancel, text input, colour picker), plus an input form and a font picker, but inside the window: each dialog is a centred, modal `Flyout` in the window's `FlyoutHost`. The dialogs keep the look and answers of the windowed ones (same `DialogBoxSettings`, buttons, icons and results), and view models await them through `IDialogService` exactly as before, so switching is a DI registration.

In-window dialogs stay with their window when it moves between monitors, work in kiosk and full-screen layouts where a second top-level window is unwanted, and dim only the window they belong to.

## 📍 Namespace

```csharp
using Atc.Wpf.Components.Dialogs;
using Atc.Wpf.Components.Flyouts;
```

## 🚀 Usage

### Put a FlyoutHost over the window content

```xml
<Grid>
    <!-- The window content -->
    <ContentControl Content="{Binding CurrentView}" />

    <!-- The dialogs are shown here, over the content -->
    <flyouts:FlyoutHost x:Name="DialogHost" />
</Grid>
```

### Register the services

```csharp
var flyoutService = new FlyoutService();
services.AddSingleton<IFlyoutService>(flyoutService);
services.AddSingleton<InWindowDialogService>(sp => new InWindowDialogService(sp.GetRequiredService<IFlyoutService>()));
services.AddSingleton<IDialogBoxService>(sp => sp.GetRequiredService<InWindowDialogService>());
services.AddSingleton<IDialogService>(sp => sp.GetRequiredService<InWindowDialogService>());

// When the main window has been created:
flyoutService.SetFlyoutHost(mainWindow.DialogHost);
```

### Await a dialog from a view model

```csharp
public sealed partial class DocumentViewModel(IDialogService dialogService) : ViewModelBase
{
    [RelayCommand]
    private async Task Delete()
    {
        if (await dialogService.ShowConfirmation("Delete file", "Do you want to delete 'report.pdf'?"))
        {
            // ...
        }
    }
}
```

### IDialogService and IDialogBoxService

`IDialogService` lives in `Atc.Wpf` and has the dialogs that need no other package. `IDialogBoxService` (in `Atc.Wpf.Components`) adds the dialogs that use the types of `Atc.Wpf.Forms`: questions with `DialogBoxSettings`, `ShowQuestion`, the input form and the font picker. `InWindowDialogService` and `DialogService` implement both, so a view model that needs those takes an `IDialogBoxService`, and a test fakes it like any interface.

### Input form and font picker

```csharp
var name = new LabelTextBox { LabelText = "Name", IsMandatory = true };
var form = new LabelControlsForm();
form.AddColumn(new List<ILabelControlBase> { name });

if (await inWindowDialogService.ShowInputForm("New contact", form))
{
    // name.Text holds the entered value
}

var font = await inWindowDialogService.ShowFontPicker("Pick a font");
```

`DialogService` has the same `ShowInputForm` and `ShowFontPicker` for windowed dialogs.

## 🛠️ Methods

| Method | Returns | Buttons | Answer |
|--------|---------|---------|--------|
| `ShowInformation(title, message)` | `Task<bool>` | OK | `true` for OK |
| `ShowWarning(title, message)` | `Task<bool>` | OK | `true` for OK |
| `ShowError(title, message)` | `Task<bool>` | OK | `true` for OK |
| `ShowConfirmation(title, message)` | `Task<bool>` | Yes / No | `true` for Yes |
| `ShowConfirmation(title, message, defaultToNo)` | `Task<bool>` | Yes / No, No the default when `defaultToNo` | `true` for Yes |
| `ShowConfirmation(settings, message)` ¹ | `Task<bool>` | As the settings say | `true` for the affirmative button |
| `ShowQuestion(settings, message)` ¹ | `Task<DialogBoxResult>` | As the settings say | The button clicked and the "Don't ask again" tick |
| `ShowOkCancel(title, message)` | `Task<bool>` | OK / Cancel | `true` for OK |
| `ShowInput(title, label, defaultValue)` | `Task<string?>` | OK / Cancel | The text, or `null` |
| `ShowColorPicker(title, initialColor)` | `Task<Color?>` | OK / Cancel | The colour, or `null` |
| `ShowFontPicker(title, initialFont)` ¹ | `Task<FontDescription?>` | OK / Cancel | The font, or `null` |
| `ShowInputForm(title, form)` ¹ | `Task<bool>` | OK / Cancel | `true` for OK; OK only closes a valid form |

¹ On `IDialogBoxService`, not on `IDialogService`.

### No as the default answer

A question that deletes something can make No the default, so that Enter does not delete. Through `IDialogService`:

```csharp
if (await dialogService.ShowConfirmation("Delete file", "Do you want to delete 'report.pdf'?", defaultToNo: true))
{
    // ...
}
```

`defaultToNo` is a default interface method: an `IDialogService` written before it existed (such as a test fake) keeps compiling and asks the plain question.

`ShowConfirmation(settings, message)` takes the title, the button texts and the default button from a `DialogBoxSettings`:

```csharp
var settings = DialogBoxSettings.Create(DialogBoxType.YesNo);
settings.TitleBarText = "Delete file";
settings.DefaultButton = DialogBoxButton.Negative;
if (await dialogService.ShowConfirmation(settings, "Do you want to delete 'report.pdf'?"))
{
    // ...
}
```

`DialogService` has the same method for a windowed dialog.

### Questions with "Don't ask again" or three buttons

`ShowQuestion(settings, message)` returns a `DialogBoxResult`: the `Button` the user clicked (`null` when the dialog was closed without an answer), `IsAffirmative`, and `IsDontAskAgainChecked`, which tells whether the "Don't ask again" check box (`DialogBoxSettings.ShowDontAskAgain`) was ticked:

```csharp
var settings = new DialogBoxSettings(DialogBoxType.OkCancel, LogCategoryType.Warning)
{
    TitleBarText = "Turn track",
    DefaultButton = DialogBoxButton.Negative,
    ShowDontAskAgain = true,
};

var answer = await dialogBoxService.ShowQuestion(settings, "Turning the track breaks two joins. Turn it?");
if (answer.IsDontAskAgainChecked)
{
    // Remember the answer and stop asking.
}

if (answer.IsAffirmative)
{
    // ...
}
```

With `DialogBoxType.YesNoCancel`, `Button` tells No (`Negative`) from `Cancel`. Escape answers like it does in the windowed dialog (`DialogService`): `Cancel`, or `Negative` when there is no Cancel button, with the tick. The flyout's close button answers the same. With only an OK button they give a `null` button and `IsDontAskAgainChecked` false.

Every method takes an optional `CancellationToken`: cancelling it closes the open dialog and cancels the task; an already cancelled token never shows the dialog.

## 📝 Notes

- The dialog is modal to the window: the overlay blocks the content behind it, a click outside does not close it, and the keyboard focus stays inside it (Tab cycles through the dialog). The default button, or the text box of a text input, gets the focus when the dialog has opened, and the focus returns to where it was when it closes.
- Escape and the flyout's close button cancel (the same answer as No or Cancel).
- The dialog sizes to its content and stays inside the host; long content scrolls.
- Several dialogs can be open at once; they stack, and each task gets its own answer.
- The dialog follows the window's `FlowDirection` (right-to-left).
- **No host:** when the `FlyoutService` has no host (neither `SetFlyoutHost` nor `SetHostPanel` was called), the dialogs are shown as windows by the fallback service (a `DialogService` unless another is passed to the constructor) and one warning is written to `System.Diagnostics.Trace`.
- `FlyoutService.IsHostConfigured` tells whether a host has been set.
- **Styles:** the flyouts that show the dialogs have default styles in `Atc.Wpf.Components` itself, so no resource merge is needed for them. The theme brushes come from `Atc.Wpf.Theming`; merging `pack://application:,,,/Atc.Wpf.Components;component/Styles/Controls.xaml` keeps working.

## 🔗 Related Controls

- **DialogService** - the same dialogs as separate windows
- **FlyoutHost** / **FlyoutService** - the overlay the dialogs are shown in
- **InfoDialogBox**, **QuestionDialogBox**, **InputDialogBox**, **InputFormDialogBox** - the windowed dialogs

## 🎮 Sample Application

See the sample in the Atc.Wpf.Sample application under **Wpf.Components > Dialogs > In-window dialogs**.
