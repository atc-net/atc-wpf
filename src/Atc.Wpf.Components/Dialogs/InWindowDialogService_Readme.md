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

### Questions inside a dialog: connect the host from XAML

A dialog window that asks something ("Remove the user Ann?") should not open a second window. Its view model owns an `InWindowDialogService` made without a host, and the dialog's view hands it its `FlyoutHost` with the `InWindowDialog.Service` attached property, so the view needs no code-behind:

```xml
<atc:NiceWindow ...>
    <Grid>
        <!-- The dialog's content -->

        <atc:FlyoutHost atc:InWindowDialog.Service="{Binding Questions}" />
    </Grid>
</atc:NiceWindow>
```

```csharp
public sealed partial class UsersDialogViewModel : ViewModelDialogBase
{
    public InWindowDialogService Questions { get; } = new();

    [RelayCommand]
    private async Task RemoveUserAsync(UserViewModel user)
    {
        if (!await Questions.ShowConfirmation("Users", $"Remove {user.Name}?", defaultToNo: true))
        {
            return;
        }

        // ...
    }
}
```

- The host is handed to the service when it loads, and taken back when it leaves its window for good: it is taken out, or its window closes. Until then, and after, the service shows its dialogs as windows.
- A question still open when the host is taken back is answered as if Escape was pressed (`false`, `null`, or no button), so the awaiting command always goes on.
- A host that only moves in its window, or is on a tab the user switches away from, stays the service's: its question waits for the user to come back, and a question asked meanwhile is shown there too. A tab made from a template makes a new host when it comes back, so its question is answered like Escape.
- A view model shown by a second window takes that window's host; a question still open in the first window stays there.
- `SetHost(host)` does the same from code, and `SetHost(null)` takes the host away.

### Input with validation

`ShowInput` with a `validate` callback refuses a text while the user types: the error it returns shows under the box and OK is off until it returns `null` (or an empty text):

```csharp
var name = await dialogs.ShowInput(
    "New layout",
    "Name",
    defaultValue: string.Empty,
    validate: text => existingNames.Contains(text.Trim(), StringComparer.OrdinalIgnoreCase)
        ? "A layout with that name already exists."
        : null);
```

`DialogService` does the same in its windowed input dialog. The overload is a default interface method on `IDialogService`: an implementation written before it existed (such as a test fake) asks with the plain `ShowInput`, shows a refused text's error with `ShowError` and asks again. A mock (NSubstitute, Moq) replaces this overload too, so set it up for the overload the view model calls.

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
| `ConfirmAction(title, message, actionText)` | `Task<bool>` | The action (danger color) / No, No the default | `true` for the action |
| `ShowQuestion(settings, message)` ¹ | `Task<DialogBoxResult>` | As the settings say | The button clicked and the "Don't ask again" tick |
| `ShowOkCancel(title, message)` | `Task<bool>` | OK / Cancel | `true` for OK |
| `ShowInput(title, label, defaultValue)` | `Task<string?>` | OK / Cancel | The text, or `null` |
| `ShowInput(title, label, defaultValue, validate)` | `Task<string?>` | OK / Cancel, OK off while `validate` refuses the text | The accepted text, or `null` |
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

### Before an action that cannot be undone

`ConfirmAction` asks before a remove, revoke or stop: the affirmative button reads the action and is shown in the theme's danger color (`AtcApps.Brushes.Danger`), and No is the default, so Enter and Escape answer No:

```csharp
if (!await dialogService.ConfirmAction("Users", $"Remove the user {user.Name}?", "Remove"))
{
    return;
}
```

```text
┌ Users ──────────────────────────────────┐
│  (!)  Remove the user Ann?              │
│                                         │
│                  [ Remove ]  [ No ]     │   No is the default (Enter, Escape)
└─────────────────────────────────────────┘   Remove in the theme's danger color
```

- The texts are read when the question is shown, so No is in the language in use then.
- It is a default interface method on `IDialogService`: an implementation written before it existed asks `ShowConfirmation(title, message, defaultToNo: true)`. A mock replaces it too, so set it up for `ConfirmAction`.
- For an icon on the action button or other texts, use `DialogBoxSettings.CreateDestructive(actionText)` with `ShowConfirmation(settings, message)`.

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
- The answer comes back on the UI thread, not through the thread pool: code on the UI thread that awaits a dialog continues before the next input, also while the thread pool is busy.
- The dialog follows the window's `FlowDirection` (right-to-left).
- **No host:** when the `FlyoutService` has no host (neither `SetFlyoutHost` nor `SetHostPanel` was called, and no `FlyoutHost` with `InWindowDialog.Service` is loaded), the dialogs are shown as windows by the fallback service (a `DialogService` unless another is passed to the constructor) and one warning is written to `System.Diagnostics.Trace`.
- **Host at its limit:** a dialog asked for while the `FlyoutHost` has as many flyouts open as its `MaxNestingDepth` allows (5 by default) would be refused by the host, so it is shown as a window by the fallback service instead, and the user still sees the question. One warning is written to `System.Diagnostics.Trace`; raise `MaxNestingDepth` to keep such dialogs in the window.
- **Owner of a dialog box you build yourself:** `DialogService.GetOwnerWindow()` returns the window `DialogService` would use: the active window (so a dialog raised from a second window belongs to that one), otherwise the main window when it is shown, otherwise the newest visible window, otherwise a hidden main window that was shown before (a tray app's), or `null` while there is none (during start-up, or a main window that was never shown, which WPF refuses as an owner). With `null`, open the dialog box without an owner, centred on the screen and shown in the taskbar (the library's dialog boxes do both when they get no owner that can own them): `DialogService`, `PrintService`'s preview and the export failure messages of `ApplicationMonitorView` and `TerminalViewer` all do that instead of failing.
- **The same rule in every package:** the rule is `DialogOwner` in Atc.Wpf (`Atc.Wpf.Helpers`), which `DialogService.GetOwnerWindow()` calls. `DialogOwner.Find()` gives the owner without a reference to Atc.Wpf.Components, `DialogOwner.Find(element)` prefers the window the element is in, and `DialogOwner.CanOwnDialogs="False"` on a window (an overlay that closes on its own) keeps it from ever owning a dialog box. Atc.Wpf.AppVersion's About and update dialogs and the colour and font pickers in Atc.Wpf.Forms use it.
- `FlyoutService.IsHostConfigured` tells whether a host has been set.
- **Styles:** the flyouts that show the dialogs have default styles in `Atc.Wpf.Components` itself, so no resource merge is needed for them. The theme brushes come from `Atc.Wpf.Theming`; merging `pack://application:,,,/Atc.Wpf.Components;component/Styles/Controls.xaml` keeps working.

## 🔗 Related Controls

- **DialogService** - the same dialogs as separate windows
- **FlyoutHost** / **FlyoutService** - the overlay the dialogs are shown in
- **InfoDialogBox**, **QuestionDialogBox**, **InputDialogBox**, **InputFormDialogBox** - the windowed dialogs

## 🎮 Sample Application

See the sample in the Atc.Wpf.Sample application under **Wpf.Components > Dialogs > In-window dialogs**.
