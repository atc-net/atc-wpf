# 🔔 TrayIcon

An icon in the Windows notification area (system tray) with a tooltip, click commands, a context menu and desktop toast notifications.

## 🔍 Overview

`TrayIcon` adds an icon to the notification area while its `Visibility` is `Visible`. It suits monitoring and background applications that keep running when the main window is hidden.

- Click and double-click raise events and execute commands; with a double-click handler, a click waits for the system's double-click time so the two are told apart
- Right-click (or Shift+F10 / the menu key) opens the element's `ContextMenu` at the mouse position, or at the icon when the keyboard was used
- `TrayToolTip` shows WPF content as the tooltip and `TrayPopup` opens a WPF panel at the icon on a click
- `ShowNotification` shows a desktop toast through the toast notification system, with an optional click action such as restoring the main window
- `ShowBalloonTip` shows a Windows notification banner from the icon, which follows the user's notification settings
- The icon comes back on its own after Explorer restarts

## 📍 Namespace

```csharp
using Atc.Wpf.Components.Notifications;
```

## 🚀 Usage

### In a window

```xml
<Window.Resources>
    <BooleanToVisibilityConverter x:Key="BooleanToVisibilityConverter" />
</Window.Resources>

<Grid>
    <atc:TrayIcon
        x:Name="AppTrayIcon"
        DoubleClickCommand="{Binding RestoreWindowCommand}"
        IconSource="/Assets/app.ico"
        ToolTipText="{Binding Status}"
        Visibility="{Binding IsTrayIconVisible, Converter={StaticResource BooleanToVisibilityConverter}}">
        <atc:TrayIcon.ContextMenu>
            <ContextMenu>
                <MenuItem Command="{Binding RestoreWindowCommand}" Header="Open" />
                <Separator />
                <MenuItem Command="{Binding ExitCommand}" Header="Exit" />
            </ContextMenu>
        </atc:TrayIcon.ContextMenu>
    </atc:TrayIcon>

    <!-- Window content -->
</Grid>
```

### Desktop notification

```csharp
AppTrayIcon.ShowNotification(
    "Backup finished",
    "All files were copied.",
    ToastNotificationType.Success,
    onClick: () => Activate());
```

### A rich tooltip and a popup panel

```xml
<atc:TrayIcon IconSource="/Assets/app.ico" ToolTipText="{Binding Status}">
    <atc:TrayIcon.TrayToolTip>
        <StackPanel>
            <TextBlock FontWeight="SemiBold" Text="{Binding Status}" />
            <TextBlock Text="{Binding LastRun, StringFormat='Last run {0:t}'}" />
        </StackPanel>
    </atc:TrayIcon.TrayToolTip>
    <atc:TrayIcon.TrayPopup>
        <Border
            Padding="12"
            Background="{DynamicResource AtcApps.Brushes.ThemeBackground}"
            BorderBrush="{DynamicResource AtcApps.Brushes.Accent}"
            BorderThickness="1">
            <StackPanel>
                <TextBlock Text="{Binding Status}" />
                <Button Command="{Binding PauseCommand}" Content="Pause" />
            </StackPanel>
        </Border>
    </atc:TrayIcon.TrayPopup>
</atc:TrayIcon>
```

Both inherit the `DataContext` of the `TrayIcon`. The popup has no background of its own; give its content one.

### Windows notification banner

```csharp
AppTrayIcon.BalloonTipClicked += (_, _) => Activate();

AppTrayIcon.ShowBalloonTip(
    "Backup finished",
    "All files were copied.",
    TrayIconBalloonIcon.Information);
```

### In code, for an application without a main window

```csharp
var trayIcon = new TrayIcon
{
    IconSource = new BitmapImage(new Uri("pack://application:,,,/Assets/app.ico")),
    ToolTipText = "My service monitor",
};

trayIcon.DoubleClick += (_, _) => ShowMainWindow();

// On exit:
trayIcon.Dispose();
```

## ⚙️ Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `IconSource` | `ImageSource?` | `null` | The image shown in the notification area, drawn at the small-icon size for the DPI of the taskbar's notification area (not the system DPI, so it stays sharp on a monitor with another scale or after the scale changed since sign-in); when `null`, the small icon of the application's executable (Windows' generic application icon when the executable has none) |
| `ToolTipText` | `string` | `""` | The tooltip; the shell shows at most 127 characters (a longer text is cut there, one character earlier rather than through an emoji). With `TrayToolTip` set, the shell no longer shows it but still gives it to screen readers and the overflow, so set it as well |
| `TrayToolTip` | `object?` | `null` | A WPF tooltip shown while the mouse is over the icon instead of the shell's text: any content, or a `ToolTip` of its own. The content binds to the icon's data context and to named elements of the view the icon is in (`ElementName`), as content in the view does |
| `TrayPopup` | `UIElement?` | `null` | A WPF popup opened at the icon when it is clicked or selected with Enter or Space; it closes when the user clicks elsewhere, presses Escape or clicks the icon again, and takes the keyboard focus when it opens. Like `TrayToolTip`, its content binds to the data context and named elements of the view the icon is in |
| `ClickCommand` | `ICommand?` | `null` | Executed when the icon is clicked or selected with the keyboard |
| `DoubleClickCommand` | `ICommand?` | `null` | Executed when the icon is double-clicked |
| `CommandParameter` | `object?` | `null` | Passed to both commands |
| `ContextMenu` | `ContextMenu?` | `null` | Opened on right-click; it inherits the `DataContext` of the `TrayIcon` |
| `Visibility` | `Visibility` | `Visible` | The icon is shown only while `Visible` |
| `IsCreated` | `bool` | `false` | Read-only; whether the icon is currently in the notification area |
| `NotificationService` | `IToastNotificationService?` | `null` | Used by `ShowNotification`; a `ToastNotificationService` when not set |

## 🔔 Events and methods

| Member | Description |
|--------|-------------|
| `Click` | The icon was clicked or selected with Enter or Space. With a `DoubleClick` handler or a `DoubleClickCommand`, a mouse click is raised once the system's double-click time has passed without a second click, and not at all for a double-click; without one it is raised at once. A key press is always raised at once |
| `DoubleClick` | The icon was double-clicked |
| `ShowNotification(title, message, type, expirationTime, onClick)` | Shows a desktop toast (`useDesktop: true`) of the given `ToastNotificationType` |
| `ShowBalloonTip(title, message, icon, playSound)` | Shows a Windows notification banner from the icon (`TrayIconBalloonIcon`: `None`, `Information`, `Warning`, `Error`); Windows shows at most 63 characters of the title and 255 of the message. Returns `false` when the icon isn't shown or Windows refused it |
| `HideBalloonTip()` | Removes the banner shown with `ShowBalloonTip` |
| `BalloonTipClicked` | The user clicked the banner |
| `BalloonTipClosed` | The banner closed without a click: it timed out, the user closed it, or Windows didn't show it |
| `Dispose()` | Removes the icon; the `TrayIcon` can't be shown again |

## 📝 Notes

- Windows 11 puts a new icon in the hidden overflow (the ^ arrow next to the clock) until the user turns it on under **Settings > Personalization > Taskbar > Other system tray icons**. Applications can't do that themselves, so `IsCreated` can be `true` while the icon isn't visible on the taskbar
- In the visual tree, the icon follows the element: unloading removes it and loading adds it again. Declared in resources or created in code, it stays until `Dispose()`
- The icon is also removed when the dispatcher shuts down, so it doesn't linger after the application exits
- The context menu, the tooltip and the popup open at the point Windows gives: the mouse, or the icon itself when the user reached it with Win+B and the arrow keys. On a monitor with another scale than the main one, that point is converted with the monitor's own DPI
- `ShowNotification` shows Atc's own toast in the app's theme; `ShowBalloonTip` shows Windows' banner, which also appears over a full-screen application and keeps to do not disturb and the user's notification settings (on Windows 10 and 11 it stays in the notification center)
- In the designer no icon is created
- Each `TrayIcon` is identified by its own hidden window and id, not by a GUID, so Debug and Release builds of the same application don't clash

## 🔗 Related Controls

- **ToastNotification / ToastNotificationService** - The toast system behind `ShowNotification`
- **ToastNotificationArea** - In-window toasts

## 🎮 Sample Application

See **Wpf.Components > Notifications > TrayIcon** in the sample application.