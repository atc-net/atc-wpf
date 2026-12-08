# 🩺 UiResponsivenessWatch

Tells, from outside the UI thread, when the UI thread hangs.

## 🔍 Overview

An app that runs unattended (a dashboard on a wall screen, a kiosk, a camera wall) can hang on its UI thread without
throwing: a deadlock, a long synchronous call, a flood of dispatcher work. Nothing logs it, because the code that would
log runs on the hung thread. `UiResponsivenessWatch` watches from a thread of its own:

- every second it posts an empty item to the dispatcher and waits for it to run;
- when the UI thread has not answered within 2 seconds, it calls `OnFrozen` once;
- while the hang goes on, it calls `OnStillFrozen` at 10 seconds, 1 minute and 5 minutes;
- when the UI thread answers again, it calls `OnRecovered` with how long the hang lasted;
- `TakeMaxDelay()` returns the longest wait since the last call, for a status page or a periodic health log line.

## 📍 Namespace

```csharp
using Atc.Wpf.Diagnostics;
```

## 🚀 Usage

```csharp
var watch = new UiResponsivenessWatch(
    Application.Current.Dispatcher,
    new UiResponsivenessOptions
    {
        FrozenAfter = TimeSpan.FromSeconds(2),
        OnFrozen = elapsed => logger.LogWarning("UI thread not answering for {Elapsed}", elapsed),
        OnStillFrozen = elapsed => logger.LogError("UI thread still not answering after {Elapsed}", elapsed),
        OnRecovered = elapsed => logger.LogInformation("UI thread answered after {Elapsed}", elapsed),
    });
watch.Start();

// Once an hour, from a timer:
logger.LogInformation("Longest UI delay in the last hour: {Delay}", watch.TakeMaxDelay());

// When the app closes:
watch.Dispose();
```

## ⚙️ Options

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `PingInterval` | `TimeSpan` | 1 s | The time between two answered pings |
| `FrozenAfter` | `TimeSpan` | 2 s | How long the UI thread may take before it counts as hung |
| `StillFrozenAfter` | `IReadOnlyList<TimeSpan>` | 10 s, 1 min, 5 min | When to report a hang again while it goes on (times not longer than `FrozenAfter` are ignored) |
| `OnFrozen` | `Action<TimeSpan>?` | `null` | Called once per hang, with the time so far |
| `OnStillFrozen` | `Action<TimeSpan>?` | `null` | Called at each `StillFrozenAfter` time, with the time so far |
| `OnRecovered` | `Action<TimeSpan>?` | `null` | Called when the UI thread answers after a hang, with how long it lasted |

## ⚙️ Members

| Member | Description |
|--------|-------------|
| `Start()` | Starts the watch; a second call does nothing. Throws `ObjectDisposedException` after `Dispose` |
| `IsRunning` | Whether the watch's thread runs |
| `TakeMaxDelay()` | The longest wait since the last call (a hang still going on counts with its time so far), then starts over |
| `Dispose()` | Stops the watch and waits at most 2 seconds for its thread, also while the UI thread hangs |

## 📝 Notes

- The callbacks run on the watch's thread, never on the UI thread (that is the thread that may hang). Make them
  thread-safe and don't wait in them for the UI thread; log, count or write a file
- A callback that throws is traced (`Trace.TraceError`) and the watch goes on
- The ping runs at `DispatcherPriority.Normal`: input and rendering come before it and count as busy, background work
  does not
- The watch stops by itself when the dispatcher shuts down
- It costs one background thread and one dispatcher item a second

## 🔗 Related

- **ExceptionReport** / **ExceptionDialog** - Unhandled exceptions, the other thing an unattended app must not miss
- **DebounceDispatcher** - Coalesces bursts of dispatcher work, a common cause of a busy UI thread
