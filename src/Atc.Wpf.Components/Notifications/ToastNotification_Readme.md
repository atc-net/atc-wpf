# 🔔 ToastNotification

A notification system for displaying temporary, non-blocking toast messages with multiple severity levels.

## 🔍 Overview

The toast notification system consists of several components that work together:

- **`ToastNotification`** — Individual notification control with close animation
- **`ToastNotificationArea`** — Container that positions and manages notifications
- **`ToastNotificationManager`** — Manages notification routing to areas
- **`IToastNotificationService`** — MVVM-friendly service interface for showing notifications
- **`ToastNotificationService`** — Default implementation of the service

The notification pipeline flows: `IToastNotificationService` → `ToastNotificationManager` → `ToastNotificationArea` → `ToastNotification`.

## 📍 Namespace

```csharp
using Atc.Wpf.Components.Notifications;
```

## 🚀 Usage

### XAML: Place a Notification Area

```xml
<Window>
    <Grid>
        <!-- Main content -->
        <ContentControl Content="{Binding CurrentView}" />

        <!-- Notification area (typically at root of window) -->
        <notifications:ToastNotificationArea
            x:Name="NotificationArea"
            Position="BottomRight"
            MaxItems="5" />
    </Grid>
</Window>
```

### Service Registration (DI)

```csharp
// In your DI container setup
services.AddSingleton<IToastNotificationService, ToastNotificationService>();
```

### Showing Notifications via Service

```csharp
public class MyViewModel
{
    private readonly IToastNotificationService notificationService;

    public MyViewModel(IToastNotificationService notificationService)
    {
        this.notificationService = notificationService;
    }

    public void OnSaveCompleted()
    {
        notificationService.ShowSuccess("Saved", "Document saved successfully.");
    }

    public void OnError(Exception ex)
    {
        notificationService.ShowError("Error", ex.Message);
    }

    public void OnWarning(string message)
    {
        notificationService.ShowWarning("Warning", message, expirationTime: TimeSpan.FromSeconds(10));
    }

    public void OnInfo()
    {
        notificationService.ShowInformation("Info", "New updates available.",
            onClick: () => OpenUpdates(),
            onClose: () => LogDismissed());
    }
}
```

### Desktop Overlay Notifications

```csharp
// Show notification as a desktop overlay (above all windows)
notificationService.ShowInformation("Alert", "Background task completed.", useDesktop: true);
```

Desktop notifications are shown in a `ToastNotificationsOverlayWindow`: a transparent, topmost window without a taskbar entry that covers the work area and holds one `ToastNotificationArea` (bottom right). The notification manager creates it on the first desktop notification and reuses it; you do not create it yourself. It covers the work area of the main window's monitor while that window is shown (the primary monitor otherwise) and follows the main window's `FlowDirection`. It is not owned by the main window, so its toasts stay on screen while the main window is minimized; it closes with the main window and when the app exits. It never becomes `Application.MainWindow` (in a tray app whose first window it is) and never owns a dialog.

## ⚙️ Properties

### ToastNotificationArea Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Position` | `ToastNotificationPosition` | `BottomRight` | Corner where notifications appear |
| `MaxItems` | `int` | `int.MaxValue` | Maximum simultaneous notifications (oldest auto-closed) |
| `PauseOnHover` | `bool` | `true` | The expiration time stops running while the mouse is over a notification and resumes (with the time that was left) when it leaves |

### ToastNotification Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `CloseOnClick` | `bool` | `false` | Whether clicking the notification closes it (a click a button inside the notification handles does not) |

The area creates the `ToastNotification` controls, so set `CloseOnClick` with a style:

```xml
<Style TargetType="notifications:ToastNotification" BasedOn="{StaticResource {x:Type notifications:ToastNotification}}">
    <Setter Property="CloseOnClick" Value="True" />
</Style>
```

## 📊 Enumerations

### ToastNotificationType

| Value | Description |
|-------|-------------|
| `Information` | Informational notification |
| `Success` | Success notification |
| `Warning` | Warning notification |
| `Error` | Error notification |

### ToastNotificationPosition

| Value | Description |
|-------|-------------|
| `TopLeft` | Top-left corner |
| `TopRight` | Top-right corner |
| `BottomLeft` | Bottom-left corner |
| `BottomRight` | Bottom-right corner (default) |

## 🔧 IToastNotificationService Methods

| Method | Description |
|--------|-------------|
| `ShowInformation(title, message, ...)` | Show an informational toast |
| `ShowSuccess(title, message, ...)` | Show a success toast |
| `ShowWarning(title, message, ...)` | Show a warning toast |
| `ShowError(title, message, ...)` | Show an error toast |

All methods accept optional parameters: `areaName`, `expirationTime` (default 5s), `useDesktop`, `onClick`, `onClose`.

## 📝 Notes

- Notifications auto-dismiss after `expirationTime` (default 5 seconds); with `PauseOnHover` (the default) the time does not run while the mouse is over the notification, so it does not close while it is being read
- A notification with an `onClick` action closes when clicked, after the action runs
- A notification with an `onClick` action is a tab stop: Enter or Space run the action and close it, and UI Automation shows it as a button with the Invoke pattern (its `ClickAction` property). A notification without one is not focusable and has no automation element of its own
- When `MaxItems` is exceeded, the oldest notification is auto-closed
- The `ToastNotificationArea` registers itself with the manager while it is loaded
- All components handle dispatcher marshalling for cross-thread safety
- `ToastNotification.CloseAsync()` plays a closing animation before removal
- Desktop notifications use a `ToastNotificationsOverlayWindow` that floats above all windows (see [Desktop Overlay Notifications](#desktop-overlay-notifications))
- `ToastNotificationService` keeps a `History` of its toasts and can hold back the rest of a burst with a `BurstLimit`; `ToastNotificationHistoryView` shows the history (see [ToastNotificationHistory](ToastNotificationHistory_Readme.md))
- Screen readers: when a toast appears it raises a UI Automation notification with its kind, title and message ("Warning: Porch. Connection lost"; a text toast with its text), without taking the focus
- The close button is named "Close" in the UI culture and has that tooltip; its automation ID is `PART_CloseButton`. The toast itself has no automation peer, so its title and close button are children of the area to UI Automation

## 🔗 Related Controls

- **InfoDialogBox** - Modal information dialog for important messages
- **BusyOverlay** - Loading overlay for async operations
- **TrayIcon** - Notification area icon; its `ShowNotification` shows desktop toasts
- **ToastNotificationHistoryView** - What the toasts said, filterable by kind ([readme](ToastNotificationHistory_Readme.md))

## 🎮 Sample Application

See the Toast Notification sample in the Atc.Wpf.Sample application under **Wpf.Components > Notifications** for interactive examples.
