# Atc.Wpf.Components

Higher-level composite components built on `Atc.Wpf.Controls` and `Atc.Wpf.Forms`. Each component bundles multiple primitive controls into a feature-complete unit (dialogs, viewers, monitoring, notifications, settings panels, the zoom browser, …) so consumer applications can drop them in directly.

## What lives here

| Area | Path | Highlights |
|---|---|---|
| Dialogs | `Dialogs/` | `InfoDialogBox`, `QuestionDialogBox` (Yes/No/Cancel), `InputDialogBox` (with a `validate` callback), `InputFormDialogBox`, `BasicApplicationSettingsDialogBox`, `ExceptionDialog` (unhandled exceptions with a copyable report), `UnhandledExceptions.Install` (policies, a storm limit, a crash folder), `IDialogBoxService` with `ConfirmAction` (the action on a danger button, No the default), `InWindowDialogService` (the same dialogs as flyouts inside the window, `InWindowDialog.Service` from XAML), `KeyboardShortcutsSheet` (F1 lists the window's shortcuts) |
| Viewers | `Viewers/` | `JsonViewer`, `TerminalViewer` |
| Monitoring | `Monitoring/` | `ApplicationMonitorView` (memory, CPU, GC counters; copy-to-clipboard context menu) |
| Notifications | `Notifications/` | `ToastNotification` system + manager, its history (`ToastNotificationHistory`, `BurstLimit`, `ToastNotificationHistoryView` with kind chips and Clear), `TrayIcon` |
| Progressing | `Progressing/` | `BusyIndicatorService`, `BusyIndicatorManager`, `SplashWindow` (start-up splash in one of Atc's looks or the app's own, on the app's thread or on a thread of its own, with the progress from `SplashProgress`), `SplashView` (the splash control, for a preview) |
| Printing | `Printing/` | `PrintService` (print and preview a visual or a document), `VisualPaginator` |
| Settings | `Settings/` | reusable settings panels |
| Zoom browser | `Zoom/` | `ZoomBrowserView` (multi-zoom orchestration) |
| Flyouts | `Flyouts/` | `Flyout` controls |
| Layers | `Layers/` | `LayersPanel` (show/hide, lock, rename and elevation on the row, the owner's switches, drag or Alt+Up/Down to reorder; changes go to the owner) |
| Toolboxes | `Toolboxes/` | `Toolbox` (icon tabs, categories, one filter, grouped lists; drag items onto a `DesignerCanvas`), `ToolboxDragSession` |

## Install

```xml
<PackageReference Include="Atc.Wpf.Components" Version="5.*" />

<!-- For the MVVM base classes and the source generators -->
<PackageReference Include="Atc.XamlToolkit" Version="5.*" />
<PackageReference Include="Atc.XamlToolkit.Wpf" Version="5.*" />
```

## Notes

- `TerminalViewer` is `IDisposable` — call `Dispose()` when removing it from the tree (typically from your view's `Unloaded` handler) so its background pump can complete.
- Components that subscribe to `Atc.XamlToolkit.Messaging.Messenger` (`TerminalViewer`, `ApplicationMonitorView`, `ZoomBox`, …) register on `Loaded` and unregister on `Unloaded` / `Dispose`. Subscriptions are weak-rooted by `Messenger`, so missed unregister calls do not leak — but they may keep delivering messages until the next `Cleanup()` cycle.

## Dependencies

- [`Atc.Wpf.Forms`](../Atc.Wpf.Forms/Readme.md) — labelled form fields used inside dialogs
- [`Atc.Wpf.Controls`](../Atc.Wpf.Controls/Readme.md) — atomic controls
- [`Atc.Wpf.FontIcons`](../Atc.Wpf.FontIcons/Readme.md) — icons used in toolbars / menu items
