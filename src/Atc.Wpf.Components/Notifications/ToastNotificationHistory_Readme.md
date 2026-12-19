# 🗂️ ToastNotificationHistory

What the toasts said, for a user who comes back later, and a limit for a burst of toasts.

## 🔍 Overview

A toast is gone after a few seconds. In an app that watches something (cameras, a build server, devices), the user
wants to see later what happened. And when something fails, many toasts can come at once: 30 cameras that reconnect
after a server restart would fill the screen.

- **`ToastNotificationService.History`** (`IToastNotificationHistory`): every toast shown through the service,
  newest first, at most `Capacity` (100 by default). Bind a list to its `Items`.
- **`ToastNotificationService.BurstLimit`** (`ToastBurstLimit`): at most `MaxToasts` toasts in any `Window`; the rest
  of a burst go only into the history, marked as not shown.
- **`ToastNotificationHistoryView`**: the history with chips that filter by kind (with a count each), a text when there
  is nothing to show, and a Clear button that asks first.

## 📍 Namespace

```csharp
using Atc.Wpf.Components.Notifications;
```

In XAML: the `atc` namespace (`https://github.com/atc-net/atc-wpf/tree/main/schemas`).

## 🚀 Usage

### The service, with a burst limit

```csharp
var toasts = new ToastNotificationService
{
    History = { Capacity = 200 },
    BurstLimit = new ToastBurstLimit(maxToasts: 3, window: TimeSpan.FromSeconds(10)),
};

services.AddSingleton<IToastNotificationServiceWithHistory>(toasts);
services.AddSingleton<IToastNotificationService>(toasts);
services.AddSingleton(toasts.History);   // registered as IToastNotificationHistory
```

A view model shows toasts through `IToastNotificationService` as before; the one that shows the history takes
`IToastNotificationHistory`. One that shows toasts of the app's own kinds, or needs to know whether a toast was shown,
takes `IToastNotificationServiceWithHistory`: `Show` with a category and `History`, on top of
`IToastNotificationService`. Its tests can give it a fake instead of the WPF service.

### The view

```xml
<atc:ToastNotificationHistoryView History="{Binding Path=ToastHistory}" />
```

```text
( All ) ( Information 12 ) ( Success 3 ) ( Warning 4 ) ( Error 1 )      [ Clear ]
⚠  14:02:11  Porch
              Connection lost
⚠  14:02:10  Garden
              Connection lost
              Not shown as a toast
✓  13:58:40  Backup finished
```

Clear asks before it removes the toasts: through `DialogService` when it is set (such as the view model's
`InWindowDialogService`), else in the window's `FlyoutHost`, else in a dialog box. A question that fails keeps the
history and is traced as a warning.

### The app's own kinds of toast

`Show` takes a category, the app's own kind of toast, and tells whether the toast was shown or held back by the burst
limit, so a sound or a badge can follow it:

```csharp
var isShown = toastService.Show(
    ToastNotificationType.Information,
    camera.Name,
    Resources.MotionDetected,
    category: "MotionDetected");

if (isShown)
{
    soundPlayer.Play();
}
```

With `Categories` the view's chips are these categories, with a text each in the app's language and a count, instead
of the four kinds:

```xml
<atc:ToastNotificationHistoryView Categories="{Binding Path=EventKinds}" History="{Binding Path=ToastHistory}" />
```

```csharp
// Made again when the app's language changes.
EventKinds = new Dictionary<string, string>(StringComparer.Ordinal)
{
    ["CameraDisconnected"] = Resources.CameraDisconnected,
    ["MotionDetected"] = Resources.MotionDetected,
    ["RecordingStarted"] = Resources.RecordingStarted,
};
```

### Something that was not a toast

`Add` puts a record into the history without a toast, for an event the app only logs:

```csharp
history.Add(new ToastNotificationRecord(
    DateTimeOffset.Now,
    ToastNotificationType.Information,
    "Porch",
    "Motion detected",
    WasShown: false));
```

## ⚙️ Properties

### ToastNotificationService (new members)

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `History` | `IToastNotificationHistory` | a new `ToastNotificationHistory` | The toasts shown and held back, newest first |
| `BurstLimit` | `ToastBurstLimit?` | `null` | The most toasts in a stretch of time; `null` shows every toast |
| `TimeProvider` | `TimeProvider` | `TimeProvider.System` | The clock the toasts are stamped and counted with; set it in tests |

| Method | Returns | Description |
|--------|---------|-------------|
| `Show(type, title, message, category, areaName, expirationTime, useDesktop, onClick, onClose, actions)` | `bool` | Shows a toast with the app's own category and optional action buttons; `false` when the burst limit held it back (it went only into the history) |

`History` and `Show` are also on `IToastNotificationServiceWithHistory`, which `ToastNotificationService` implements
(it derives from `IToastNotificationService`). `BurstLimit` and `TimeProvider` are on the class only: set them where
the service is made.

### IToastNotificationHistory

| Member | Type | Description |
|--------|------|-------------|
| `Items` | `ReadOnlyObservableCollection<ToastNotificationRecord>` | The records, newest first; changed on the UI thread only |
| `Capacity` | `int` | How many records are kept (default 100); the oldest go first; 0 keeps none |
| `Add(record)` | method | Adds a record by its time, from any thread |
| `Clear()` | method | Removes every record |

### ToastNotificationRecord

| Property | Type | Description |
|----------|------|-------------|
| `Time` | `DateTimeOffset` | When the toast was asked for, in local time |
| `Type` | `ToastNotificationType` | Information, Success, Warning or Error |
| `Title` | `string` | The title |
| `Message` | `string` | The text |
| `WasShown` | `bool` | `false` when the burst limit held it back |
| `Category` | `string?` | The app's own kind of toast given to `Show`; `null` for the `Show*` methods |

### ToastNotificationHistoryView

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `History` | `IToastNotificationHistory?` | `null` | The history shown |
| `ConfirmClear` | `bool` | `true` | Whether Clear asks first |
| `ShowClearButton` | `bool` | `true` | Whether the Clear button is shown |
| `DialogService` | `IDialogService?` | `null` | Asks before Clear; else the window's flyout host, else a dialog box |
| `Categories` | `IDictionary<string, string>?` | `null` | The app's categories (key) with their texts (value), as chips instead of the four kinds; a record without a listed category shows only when no chip is chosen |

## 📝 Notes

- The burst limit counts the toasts shown, not those held back, over a sliding window: with 3 per 10 seconds, a fourth
  toast within 10 seconds of the first is held back, and one 10 seconds after the first shows again.
- A held-back toast is never made, so its `onClick` and `onClose` actions never run.
- The history and the limit apply to toasts shown through `ToastNotificationService`; a toast shown with
  `ToastNotificationManager` directly is neither kept nor counted.
- `ToastNotificationService` can be called from any thread: the toast is made on the UI thread, and the record is
  added there. A record added from another thread after the UI thread has shut down is dropped.
- The view follows the app's language (`CultureManager.UiCulture`): the kinds, the texts and each row's name for a
  screen reader ("Warning, 14:02:11: Porch. Connection lost").
- The view holds on to the history only while it is loaded, so a view that is closed is not kept alive by a history
  that lives as long as the app.

## 🔗 Related Controls

- **ToastNotification** - The toasts themselves and `IToastNotificationService` ([readme](ToastNotification_Readme.md))
- **ChipGroup** - The kind filter
- **EmptyState** - The text over the empty list

## 🎮 Sample Application

Navigate to **Wpf.Components > Notifications > ToastNotificationHistory** in the sample application.