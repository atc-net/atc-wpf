# 🔗 BindingErrorTrace

Writes WPF's binding errors to a file, as well as to an attached debugger, where WPF otherwise reports them only. A UI
test can then read them after a run, as can anyone running the app without a debugger.

## Overview

- **Off by default.** The app switches it on at start-up from an environment variable that holds the file path. A UI
  test starts the app with the variable set to a file of its own.
- **Read while the app runs.** The file is opened for appending and shared, and each line is written at once.
- **Safe to call.** Calling it twice for the same file changes nothing; another file moves the trace to it. A file
  that cannot be opened leaves the app as it was.

## Namespace

```csharp
using Atc.Wpf.Diagnostics;
```

## Usage

### In the app

```csharp
protected override void OnStartup(StartupEventArgs e)
{
    BindingErrorTrace.EnableFromEnvironment("MYAPP_BINDING_TRACE_FILE");
    base.OnStartup(e);
}
```

### In a UI test

```csharp
var traceFile = Path.Combine(Path.GetTempPath(), "myapp-binding-" + Guid.NewGuid().ToString("N") + ".log");
var start = new ProcessStartInfo(appPath) { Environment = { ["MYAPP_BINDING_TRACE_FILE"] = traceFile } };
using var app = Application.Launch(start);

// ... drive the app ...

app.Close();
var errors = File.Exists(traceFile) ? File.ReadAllLines(traceFile) : [];
Assert.DoesNotContain(errors, x => x.Contains("System.Windows.Data Error", StringComparison.Ordinal));
```

Each line reads as in Visual Studio's output window, such as
`System.Windows.Data Error: 40 : BindingExpression path error: 'Titel' property not found on 'object' ...`.

## Members

| Member | Description |
|--------|-------------|
| `EnableFromEnvironment(variableName)` | Writes to the file the variable names, when it is set; `true` when writing now |
| `Enable(path)` | Writes to a file, made with its folder when missing; `false` when it cannot be opened |
| `Disable()` | Stops writing and puts the trace level back |
| `FilePath` | The full path written to, or `null` |

## Notes

- The data binding trace is the same for the whole process; one file is written at a time.
- For tests that show views in the test process, `BindingTraceCapture` in Atc.Wpf.Testing records the errors in
  memory instead, per thread.
- To write the errors to the app's own log instead of a file, use `BindingErrorTraceListener` in Atc.XamlToolkit.Wpf.
  Its `BindingErrorOccurred` event is raised once per error. Start it with
  `StartTrace(level, options, showMessageBoxOnError: false)`, so it shows no message box for each error whatever the
  toolkit version's default.

## Related

- `BindingErrorTraceListener` (Atc.XamlToolkit.Wpf): binding errors as an event, for the app's own log
- `UiResponsivenessWatch`: tells when the UI thread hangs (`src/Atc.Wpf/Diagnostics/UiResponsivenessWatch_Readme.md`)
- Atc.Wpf.Testing: test views without a screen (`src/Atc.Wpf.Testing/Readme.md`)