# 🧯 ExceptionDialog

Shows an exception in the themed error dialog, with a report that can be copied for a bug report or an AI agent.

## 🔍 Overview

`ExceptionDialog.Show(exception, title)` shows the exception messages (the exception and its inner exceptions) in an error `InfoDialogBox`. The full report sits in the collapsed **Details** area: the title, time, app, OS and .NET versions and `exception.ToString()` with every stack trace. **Ctrl+C** or the **copy button** copies the dialog text and the report. The report is also saved to `%LOCALAPPDATA%\<app>\Crashes\crash-<time>.txt` first.

It can be called from any thread. When the themed dialog cannot be shown (no application, the dispatcher is shutting down, or the dialog itself fails), it falls back to `ExceptionReport.ShowMessageBox` in Atc.Wpf: the native Windows message box, with the report saved and copied to the clipboard.

What the app does next (close, go on, restart) and logging stay with the caller, or with `UnhandledExceptions.Install`, which wires all of it with one call.

## 📍 Namespace

```csharp
using Atc.Wpf.Components.Dialogs; // ExceptionDialog, UnhandledExceptions
using Atc.Wpf.Dialogs;            // ExceptionReport (no dependencies beyond .NET and WPF)
using Atc.Wpf.Helpers;            // ApplicationRestart
```

## 🚀 Usage

### One call for every unhandled exception

`UnhandledExceptions.Install` hooks the three handlers (the UI thread, other threads, tasks nobody awaited), logs first, leaves the known harmless binding error alone, and then does what the options say:

```csharp
protected override void OnStartup(StartupEventArgs e)
{
    // A tool: the dialog, then shut down; the message box when another thread crashes; the default folder.
    UnhandledExceptions.Install(this, new UnhandledExceptionOptions { Title = "Detection Review" });

    base.OnStartup(e);
}
```

An app that runs unattended logs, tells about it and goes on, restarts itself when errors keep coming, and lets Windows start it again after a crash:

```csharp
protected override void OnStartup(StartupEventArgs e)
{
    UnhandledExceptions.Install(this, new UnhandledExceptionOptions
    {
        Title = Translations.DispatcherUnhandledException,
        CrashTitle = Translations.CurrentDomainUnhandledException,
        CrashFolder = Path.Combine(dataFolder, "Crashes"),
        Log = static (exception, source) => Log.Error(exception, "Unhandled exception ({Source})", source),
        UiThreadPolicy = UiExceptionPolicy.NotifyAndContinue,
        Notify = exception => toasts.ShowError(Translations.ErrorHandledAppGoesOn, exception.Message),
        IsStarted = () => MainWindow is MainWindow,   // before this a UI error is fatal: dialog, then shut down
        StormLimit = new UiErrorStormLimit(5, TimeSpan.FromMinutes(1), ApplicationRestart.RestartAfterExit),
        ShowReportOnCrash = false,                    // Windows starts it again; nobody has to click OK
    });

    ApplicationRestart.Register();

    base.OnStartup(e);
}
```

| Option | Default | Description |
|--------|---------|-------------|
| `Title` | The entry assembly's name | Title of the dialog and the reports |
| `CrashTitle` | `Title` | Title of the message box and report when another thread crashes the process |
| `CrashFolder` | `ExceptionReport.GetDefaultFolder()` | Where the reports are written |
| `Log` | `null` | Called first, synchronously, for every exception that is not ignored, with where it came from (`UnhandledExceptionSource`: `UiThread`, `OtherThread` or `UnobservedTask`). For `OtherThread` it is the last code that runs before the process ends: flush the log in it (`Log.CloseAndFlush()`) |
| `Ignore` | `null` | Exceptions to leave alone, besides the harmless binding error (UI thread and tasks) |
| `UiThreadPolicy` | `ShowAndShutdown` | `ShowAndShutdown`, `ShowAndContinue` or `NotifyAndContinue` |
| `Notify` | `null` | Tells about a UI error with `NotifyAndContinue` (a toast, a status bar text) |
| `IsStarted` | `null` (started) | While it returns `false`, a UI error is shown and the app shuts down |
| `StormLimit` | `null` | `UiErrorStormLimit(maxErrors, window, onExceeded)`: one error too many within the time calls `onExceeded` instead of the policy, once per process (meant to restart or end the app; a later storm calls nothing) |
| `ShowReportOnCrash` | `true` | The native message box when another thread crashes; the report is written either way |
| `ObserveTaskExceptions` | `true` | Marks a logged unobserved task exception as observed |

- One `ExceptionDialog` at a time: an error while it is open (in its message loop) is logged and counted, not shown.
- An error a handler of `Application.DispatcherUnhandledException` already handled is left alone.
- The options are read at each exception, so a change after `Install` counts. `Dispose` on the returned object unhooks the handlers.
- `ApplicationRestart.Register(arguments, exclusions)` asks Windows to start the app again after a crash or a hang (once it has run 60 seconds); `Unregister()` takes it back. `exclusions` is an `ApplicationRestartExclusions` flags value (`None`, `Crash`, `Hang`, `Update`, `Reboot`) for the cases Windows should leave alone.
- `ApplicationRestart.RestartAfterExit` shuts the app down and starts it again after its `Exit` handlers have run, so a storm limit can pass it as it is (see `src/Atc.Wpf/Helpers/ApplicationLifetime_Readme.md`).

### By hand

```csharp
protected override void OnStartup(StartupEventArgs e)
{
    AppDomain.CurrentDomain.UnhandledException += CurrentDomainUnhandledException;
    Current.DispatcherUnhandledException += ApplicationOnDispatcherUnhandledException;
    base.OnStartup(e);
}

private static void CurrentDomainUnhandledException(
    object sender,
    UnhandledExceptionEventArgs e)
{
    if (e is not { ExceptionObject: Exception ex })
    {
        return;
    }

    // The process ends; the UI thread may be gone, so use the native message box.
    _ = ExceptionReport.ShowMessageBox(ex, "CurrentDomain Unhandled Exception");
}

private void ApplicationOnDispatcherUnhandledException(
    object sender,
    DispatcherUnhandledExceptionEventArgs e)
{
    if (ExceptionReport.IsKnownHarmlessWpfBindingError(e.Exception))
    {
        e.Handled = true;
        return;
    }

    logger.LogError(e.Exception, "Dispatcher Unhandled Exception");
    ExceptionDialog.Show(e.Exception, "Dispatcher Unhandled Exception");

    e.Handled = true;
    Shutdown(-1);
}
```

## ⚙️ ExceptionReport (Atc.Wpf)

| Member | Description |
|--------|-------------|
| `CreateText(exception, title)` | The report text: title, time, app, OS and .NET versions, `exception.ToString()` |
| `TryWriteToFile(text, folder?)` | Saves the report; returns the file path or `null` |
| `TryCopyToClipboard(text)` | Copies from any thread (own STA thread, 2 s limit); returns `true` when copied |
| `ShowMessageBox(exception, title)` | Saves, copies and shows the native message box; returns the file path |
| `ShowMessageBox(exception, title, folder)` | The same, with the report in a folder of your choice |
| `GetDefaultFolder()` | `%LOCALAPPDATA%\<app>\Crashes` |
| `IsKnownHarmlessWpfBindingError(exception)` | The `ComboBoxItem` `HorizontalContentAlignment` binding error that apps ignore |

None of these throw.

`ExceptionDialog.Show(exception, title, folder)` saves its report in a folder of your choice too.

## 📝 Notes

- `DialogBoxSettings.ShowCopyButton` adds the same copy button to any info or question dialog
- The message box texts of the last-resort fallback are in English, so they never depend on resources

## 🔗 Related Controls

- **InfoDialogBox** - The dialog it uses (details area, Ctrl+C, copy button)
- **DialogService** - Dialogs from view models

## 🎮 Sample Application

**Wpf.Components > Dialogs > Exception dialog** shows the themed dialog and the native last-resort message box, and throws exceptions nobody catches (on the UI thread and on a background thread) so the sample app's handlers (`UnhandledExceptions.Install` in `SampleApplication`) run. Those two buttons close the sample app, so they ask first.