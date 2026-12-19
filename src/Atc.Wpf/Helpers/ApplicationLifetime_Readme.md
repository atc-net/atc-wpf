# 🔁 Application lifetime

Starts the app again, starts it when the user signs in, and waits for asynchronous work when it exits.

## 🔍 Overview

Three static helpers for an app's start and end, without a service of the app's own for each:

- **`ApplicationRestart`**
  - `Register` asks Windows to start the app again after a crash or a hang.
  - `RestartAfterExit` shuts the app down and starts it again itself, as the last step of its exit: after the app's
    `Exit` handlers have run and its dispatcher has shut down. What the old process let go of on its way out (a camera,
    a recording, a port) is free before the new one starts.
- **`ApplicationAutoStart`**: starts the app when the user signs in to Windows. It writes a value under the user's own
  `Run` key (`HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run`), so it needs no administrator.
- **`ApplicationExitWork`**: runs asynchronous work when the app exits, such as stopping a Generic Host, and waits for
  it within a time limit. WPF ends the process as soon as the `Exit` handlers return, so whatever follows the first
  `await` in an `async void` Exit handler may never run.

## 📍 Namespace

```csharp
using Atc.Wpf.Helpers;
```

## 🚀 Usage

### Start again when stuck

With Atc.Wpf.Components' unhandled-exception handling, too many UI errors in a minute start the app again:

```csharp
StormLimit = new UiErrorStormLimit(5, TimeSpan.FromMinutes(1), ApplicationRestart.RestartAfterExit),
```

`RestartAfterExit(exitCode, arguments)` chooses the exit code, and the arguments of the new process instead of the
ones this one was started with.

The new process starts when the dispatcher has shut down, after the Exit handlers. An Exit handler that ends the
process itself (`TerminateProcess` or `Environment.Exit`, for a native teardown that can hang) never gets there, so it
starts the restart itself, last:

```csharp
private void OnExit(object sender, ExitEventArgs e)
{
    StopRecordings();
    host.StopAsync().Wait(TimeSpan.FromSeconds(15));
    Log.CloseAndFlush();

    ApplicationRestart.StartRequestedRestart();   // only when RestartAfterExit asked for it; once
    NativeMethods.TerminateProcess(NativeMethods.GetCurrentProcess(), (uint)e.ApplicationExitCode);
}
```

### Start with Windows

```csharp
startWithWindows = ApplicationAutoStart.IsEnabled("MyApp");

// When the user changes the setting:
var written = startWithWindows
    ? ApplicationAutoStart.Enable("MyApp", "--minimized")
    : ApplicationAutoStart.Disable("MyApp");
```

### Stop a Generic Host on exit

```csharp
protected override async void OnStartup(StartupEventArgs e)
{
    base.OnStartup(e);
    await host.StartAsync();

    ApplicationExitWork.Register(this, async cancellationToken =>
    {
        await host.StopAsync(cancellationToken);
        host.Dispose();
        await Log.CloseAndFlushAsync();
    }, TimeSpan.FromSeconds(5));

    new MainWindow().Show();
}
```

## 📋 Members

| Member | Description |
|--------|-------------|
| `ApplicationRestart.Register(arguments, exclusions)` | Asks Windows to start the app again after a crash or a hang, once it has run 60 seconds; `Unregister()` takes it back |
| `ApplicationRestart.RestartAfterExit()` | Shuts the app down and starts it again with the arguments it was started with; fits an `Action` as it is |
| `ApplicationRestart.RestartAfterExit(exitCode, arguments)` | The same, with an exit code, and other arguments when not `null` |
| `ApplicationRestart.IsRestartRequested` | Whether `RestartAfterExit` has asked for the app to be started again as it exits |
| `ApplicationRestart.StartRequestedRestart()` | Starts the requested restart now, once; for an Exit handler that ends the process itself. `true` when this call started it; a start that fails is written to the trace and answered with `false`, so the exit goes on |
| `ApplicationAutoStart.IsEnabled(name)` | Whether the `Run` key has a value by this name |
| `ApplicationAutoStart.Enable(name, arguments)` | Writes this program (quoted) and the arguments under the name; replaces a value already there |
| `ApplicationAutoStart.Disable(name)` | Removes the value; `true` also when it wasn't there |
| `ApplicationAutoStart.GetCommand(name)` | The command written under the name, or `null` |
| `ApplicationExitWork.Register(application, work, timeLimit, onFailure)` | Runs the work when the application exits, on a thread-pool thread, and waits for it at most the time limit |

## 📝 Notes

- `RestartAfterExit` starts the same program, `Environment.ProcessPath`. An app started as `dotnet app.dll` is started
  again the same way, and `ApplicationAutoStart` writes it so too.
- A start that fails (the program moved or deleted by an update, access denied) never stops the exit: it is written
  to the trace, and not tried again.
- A second `RestartAfterExit` before the exit changes nothing. From another thread, the shutdown is handed to the
  application's thread.
- `ApplicationAutoStart` never throws for the registry. It writes the error to the trace and answers `false`
  (`IsEnabled` and `GetCommand`: not enabled), so a settings page shows the switch as it is. An old value from before
  the app was renamed stays the app's to remove with `Disable(oldName)`.
- Call `ApplicationAutoStart.Enable` when the user turns the setting on, not at every start: it removes the mark Task
  Manager sets when the user turns the app off there, so an app that calls it at start-up undoes the user's choice.
  To keep the path current after the app moves, call `Enable` at start-up only while `IsEnabled` is true.
- `ApplicationExitWork` cancels the work's token at the time limit, and the exit goes on. Work whose continuations need
  the UI thread can't finish while the `Exit` handler waits there, so it ends only at the limit: keep it off the UI
  thread.
- A failure of the exit work goes to `onFailure`, or to the trace. The exit goes on either way.
- `Exit` handlers run in the order they were added, so work registered at start-up runs before handlers added later.

## 🔗 Related

- **UnhandledExceptions** (Atc.Wpf.Components) - Its `UiErrorStormLimit` calls `RestartAfterExit`; see
  `src/Atc.Wpf.Components/Dialogs/ExceptionDialog_Readme.md`
- **UiResponsivenessWatch** - Another helper for apps that run unattended

## 🎮 Sample Application

See **Wpf > Helpers > Application lifetime** in the sample application: auto start, the restart registration and Restart now, and exit work that writes a file.