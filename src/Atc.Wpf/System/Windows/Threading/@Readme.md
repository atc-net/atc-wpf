# ⏱️ Threading

Helpers for work on the UI thread's dispatcher: an action that runs only once a burst of events has stopped (or at most once per interval), and a way to post work to the app's UI thread.

## 📍 Namespace

```csharp
using System.Windows.Threading;
```

The types are in `System.Windows.Threading`, with WPF's own dispatcher types, in the `Atc.Wpf` assembly.

## ⏳ DebounceDispatcher

Runs an action after a burst of calls, such as a search that waits until the user stops typing, or a redraw at most every 100 ms while a slider moves. Keep one instance per action, in a field.

```csharp
private readonly DebounceDispatcher searchDebounce = new();
private readonly DebounceDispatcher redrawThrottle = new();

private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    => searchDebounce.Debounce(300, _ => ApplyFilter(SearchBox.Text));

private void OnSliderValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    => redrawThrottle.Throttle(100, value => Redraw((double)value!), e.NewValue);
```

| Method | Runs the action |
|---|---|
| `Debounce(interval, action, param, priority, dispatcher)` | Once, `interval` ms after the last call; each call starts the wait again |
| `Throttle(interval, action, param, priority, dispatcher)` | At most once every `interval` ms while the calls go on: `interval` ms after the first call, then again `interval` ms after the first call that follows |

### Notes

- Only the last call's action and parameter run; the calls before it in the burst are dropped.
- `interval` is in milliseconds. `priority` is `DispatcherPriority.ApplicationIdle` by default.
- The action runs on `dispatcher`, by default the calling thread's dispatcher. Call it on the UI thread, or pass the UI thread's dispatcher: a thread-pool thread's dispatcher never runs.
- An instance is not thread-safe; use it from one thread.

## 🧵 DispatcherHelper

| Method | Description |
|---|---|
| `RunOnMainThread(action)` | Posts the action to the UI thread of `Application.Current` and returns at once, without waiting for it. It always runs later, also when called on the UI thread. It needs an `Application` |
| `DoEvents()` | Runs the work that waits on the calling thread's dispatcher, down to `Background` priority (input, bindings, layout and rendering), then returns |

### Notes

- An exception from `RunOnMainThread`'s action is not raised on the UI thread; catch it in the action.
- `DoEvents()` runs other handlers inside the call, so the state of the caller can change under it. Atc uses it to show start-up progress while the UI thread is busy (`SplashProgress`). In an app, prefer `await` for work that takes time; in a test, `Atc.Wpf.Testing`'s `DispatcherPump.Until` waits for a condition and `DispatcherPump.Idle` until the dispatcher is idle.

## 🔗 Related

- **UiResponsivenessWatch** - Tells when the UI thread hangs: [UiResponsivenessWatch_Readme.md](../../../Diagnostics/UiResponsivenessWatch_Readme.md)
- **IUiDispatcher** (`Atc.XamlToolkit.Threading`) - UI-thread work for view models: [MVVM guide](../../../../../docs/Mvvm/@Readme.md)
- **Testing views** - `StaRunner`, `DispatcherPump` and the other test helpers: [Atc.Wpf.Testing](../../../../Atc.Wpf.Testing/Readme.md)
