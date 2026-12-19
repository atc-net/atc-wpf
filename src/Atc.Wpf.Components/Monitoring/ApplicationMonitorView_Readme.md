# 📊 ApplicationMonitorView

A monitoring panel that displays application log entries with toolbar controls for search, auto-scroll, and clear.

## 🔍 Overview

`ApplicationMonitorView` provides a log viewer with a configurable toolbar showing clear, auto-scroll, and search functionality. It receives log entries via the MVVM Messenger pattern and displays them in a scrollable list.

## 📍 Namespace

```csharp
using Atc.Wpf.Components.Monitoring;
```

## 🚀 Usage

The view shows the entries of the `ApplicationMonitorViewModel` in its `DataContext`; it does not make one itself. The app creates the view model (it starts listening for `ApplicationEventEntry` messages on `Messenger.Default` at once) and disposes it when the monitor is no longer needed, which stops the listening and the background loop that hands entries to the UI:

```csharp
public sealed class MainWindowViewModel : ViewModelBase, IDisposable
{
    public ApplicationMonitorViewModel ApplicationMonitor { get; } = new();

    public void Dispose()
        => ApplicationMonitor.Dispose();
}
```

```xml
<monitoring:ApplicationMonitorView
    DataContext="{Binding ApplicationMonitor}"
    ShowToolbar="True"
    ShowClearInToolbar="True"
    ShowAutoScrollInToolbar="True"
    ShowSearchInToolbar="True"
    AreaColumnWidth="200"
    MessageColumnWidth="800" />
```

Send entries from anywhere with `Messenger.Default.Send(new ApplicationEventEntry(...))`, or call `AddEntry` on the view model.

### Logging with Microsoft.Extensions.Logging

`AddAtcWpfApplicationMonitor` (namespace `Atc.Wpf.Components.Monitoring.Logging`) adds a logger provider that sends every `ILogger` / `ILogger<T>` call to the monitor through `Messenger.Default` (the log level becomes the `LogCategoryType`, the category name the area). The overload with a filter leaves out levels for the monitor only:

```csharp
var builder = Host.CreateApplicationBuilder();
builder.Logging.AddAtcWpfApplicationMonitor();

// or without Trace and Debug in the monitor
builder.Logging.AddAtcWpfApplicationMonitor(level => level >= LogLevel.Information);
```

The provider's alias is `AtcWpfApplicationMonitor`, so `appsettings.json` logging filters can name it.

## ⚙️ Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `ShowToolbar` | `bool` | `true` | Show the toolbar |
| `ShowClearInToolbar` | `bool` | `true` | Show clear button |
| `ShowAutoScrollInToolbar` | `bool` | `true` | Show auto-scroll toggle |
| `AutoScroll` | `bool` | `true` | Whether new entries scroll into view automatically. Two-way bindable; bridges to the underlying `ApplicationMonitorViewModel.AutoScroll`, so the toolbar toggle and this DP stay in sync. |
| `MaxEntries` | `int` | `10000` | Ring-buffer cap on the in-memory entry buffer. When new entries push the count past this value, the oldest entries (by insertion order) are dropped. Set to `0` for no cap (only safe for short-running apps). Two-way bindable and bridged to the VM. |
| `IsPaused` | `bool` | `false` | When `true`, suspends dispatch of incoming entries to the visible buffer while the newest `MaxEntries` entries keep being captured (older ones are dropped). The toolbar Pause button shows a badge with the buffered count. Resuming flushes the held entries. Two-way bindable and bridged to the VM. |
| `ShowPauseInToolbar` | `bool` | `true` | Show the Pause/Resume toggle in the toolbar. |
| `ShowExportInToolbar` | `bool` | `false` | Show the Export button (CSV / JSON / TXT) in the toolbar. Off by default — opt in with `ShowExportInToolbar="True"`. |
| `IsDetachedFromTail` | `bool` | `false` | (Read-only intent.) `true` while the user has manually scrolled away from the tail of the list. Auto-scroll is suppressed while detached; the `Jump to live` overlay is bound to this. |
| `NewSinceDetached` | `int` | `0` | (Read-only intent.) Count of entries received since detachment. Reset to `0` on tail re-attach or when `JumpToLive()` is called. |
| `ShowSearchInToolbar` | `bool` | `true` | Show search box |
| `AreaColumnWidth` | `double` | `150` | Width of the **Area** column (in DIPs). Combined at runtime with the VM's `ShowColumnArea` flag — when that flag is `false` the column collapses to `0` regardless of this value. Set to `double.NaN` to auto-size to content. |
| `IconColorMode` | `IconColorMode` | `Colored` | How the toolbar icons and each entry's log-level icon are drawn: `Colored` (a colour per log level and button) or `Monochrome` (the theme's text colour). |
| `MessageColumnWidth` | `double` | `400` | Width of the **Message** column (in DIPs). Increase for wider log lines. Set to `double.NaN` to auto-size to content. |

## 📝 Notes

- The toolbar buttons are `IconToggleButton`s with line icons. The log-level filters show a crossed-out icon while that level is hidden.
- Every entry's log-level icon is a vector line icon (`LogCategoryIcons`: one shared, frozen icon and colour per `LogCategoryType`). The icons stay sharp at any DPI, and a list of any length allocates none per entry; the colour mode swaps the column's cell template once instead of binding every row to the view.

- When the `DataContext` is set to an `ApplicationMonitorViewModel`, the `AutoScroll`, `MaxEntries` and `IsPaused` values set on the view (directly or by a binding) are pushed to the view model; the others show the view model's own values
- Scrolls when its own view model adds entries; the view model still broadcasts `ApplicationMonitorScrollEvent` through `Messenger.Default` for other listeners
- Auto-scroll keeps the latest entries visible
- The search box filters the list once the typing pauses (300 ms), not on every key press; `MatchOnText` set from code filters at once
- Entries arrive in batches. A few at a time (a running app) are added one by one, so the list updates in place; a large batch, such as a resume after a pause or a lower `MaxEntries`, reaches the list as one change, so the sorted, filtered list is built once instead of once per entry. The selected entries that are still in the list stay selected
- Each monitor locks its own list, so monitors in windows on different UI threads don't hold each other up
- Each `ApplicationEventEntry` displays a distinct icon per `LogCategoryType` (`LogCategoryIcons`, through `LogCategoryTypeToIconValueConverter`)
- Supported log categories with unique icons: Critical, Error, Warning, Security, Audit, Service, UI, Information, Debug, Trace

## 🔗 Related Controls

- **TerminalViewer** - Terminal-style output with color coding

## 🎮 Sample Application

See the ApplicationMonitorView sample in the Atc.Wpf.Sample application under **Wpf.Components > Monitoring** for interactive examples.
