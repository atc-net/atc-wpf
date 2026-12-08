# 🚀 SplashWindow

A splash window for an app's start-up: logo, title, version, a message and a progress bar, in the app's theme.
`SplashProgress.Report` fills in the message and the bar.

## Overview

Atc.Wpf has had the plumbing for start-up progress for a long time (`MessageListener` and `PercentListener`), but no
window that shows it. `SplashWindow` is that window, and `SplashProgress` reports to it in one call:

- It follows the theme the app applied before showing it (`AtcApps.Brushes.ThemeBackground`, `Accent`, `Gray6`,
  `Text`). In an app without the Atc theme it is still opaque, in the system's window colour.
- It never becomes `Application.MainWindow`. WPF makes the first window an app creates its main window, so without
  this the dialogs opened during start-up would get the splash as their owner, and close with it.
- It fades out when it is closed, by `Close()` or by Alt+F4. It closes at once when the app shuts down, when it is
  hidden, and when Windows is set to show no animations.
- `SplashProgress.Report` can be called from any thread. On the UI thread, while it is busy loading, it lets the
  window draw before it returns; from another thread it hands the change to the UI thread.

## Namespace

```csharp
using Atc.Wpf.Components.Progressing; // SplashWindow, SplashOptions
using Atc.Wpf.DependencyObjects;      // SplashProgress, MessageListener, PercentListener
```

## Usage

### Show it at start-up

```csharp
protected override void OnStartup(StartupEventArgs e)
{
    base.OnStartup(e);

    var splash = SplashWindow.Show(new SplashOptions
    {
        Title = Translations.ApplicationName,
        Version = Assembly.GetEntryAssembly()!.GetName().Version,
        Logo = new BitmapImage(new Uri("pack://application:,,,/MyApp;component/Resources/logo.png")),
    });

    SplashProgress.Report(Translations.LoadingSettings, 10);
    LoadSettings();

    SplashProgress.Report(Translations.ConnectingToCameras, 40);
    ConnectToCameras();

    SplashProgress.Report(Translations.LoadingMainWindow, 80);
    var mainWindow = new MainWindow();      // the app's MainWindow: the splash never was
    mainWindow.Show();

    splash.Close();                         // fades out
}
```

### Log each step

`Reported` is raised on the thread that reports, before the splash changes, so a handler logs the steps in order:

```csharp
SplashProgress.Reported += (_, e) => logger.LogInformation("Start-up: {Message} ({Percent} %)", e.Message, e.Percent);
```

### Report only messages

`SplashProgress.Report(message)` keeps the last percent. An app that never knows how far it is shows a moving bar:

```csharp
var splash = SplashWindow.Show(new SplashOptions { Title = "Detection Review", ShowPercent = false });
SplashProgress.Report("Opening the recordings");
```

### Hide it for a set-up dialog

Hide the splash while a dialog is open during start-up, and show it again; it shows the last report, also one made
while it was hidden:

```csharp
splash.Hide();
dialogService.ShowInformation("FFmpeg", "FFmpeg is set up the first time the app starts.");
splash.Show();
```

## SplashOptions

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Title` | `string?` | the entry assembly's name | The app's name, shown large; also the window's title and its name for UI Automation |
| `Version` | `Version?` | `null` | Shown as "Version 1.8.0" (the revision only when it is not 0); no line when `null` |
| `VersionText` | `string?` | `null` | A version line shown as given, such as "1.8.0-beta.2"; wins over `Version` |
| `Logo` | `ImageSource?` | `null` | Shown 64 × 64 above the title |
| `Width` | `double` | `450` | The width of the splash (its shadow comes on top) |
| `Height` | `double` | `240` | The height of the splash |
| `ShowPercent` | `bool` | `true` | The bar shows the reported percent; `false` shows a moving bar |
| `Topmost` | `bool` | `false` | Stays on top of other windows |
| `FadeOutDuration` | `TimeSpan` | 200 ms | How long it fades out when it closes; `TimeSpan.Zero` closes it at once |

## SplashProgress

| Member | Description |
|--------|-------------|
| `Report(string message, double? percent = null)` | Shows the message and, when given, the percent (0 to 100, else `ArgumentOutOfRangeException` and nothing is reported) |
| `Reported` | Raised for each report, on the reporting thread, before the splash changes; a `SplashProgressEventArgs` with `Message` and `Percent` (`null` when only the message changed) |

## Notes

- **Close the splash after the main window is created.** With the default `ShutdownMode.OnLastWindowClose`, closing
  the only window of an app ends it. An app that closes the splash before it creates its main window (to show a
  set-up dialog, say) sets `ShutdownMode = ShutdownMode.OnExplicitShutdown` until its main window is up.
- The splash runs on the app's UI thread. A splash on a thread of its own (so it animates while the UI thread loads)
  is not offered: the theme belongs to one thread. Report from the UI thread while it loads, so the window draws at
  each step.
- `MessageListener.Instance` and `PercentListener.Instance` belong to the thread that first uses them. The splash and
  `SplashProgress` make them on the UI thread; a binding of your own to them keeps working.
- The window is not in the taskbar and has no title bar. Its automation name is the title; the message and the bar
  have the automation IDs `SplashMessage` and `SplashProgress`, so a UI test can wait for it to go.

## Related Controls

- **BusyIndicatorService** - busy overlays over a region of a window, from a view model
- **BusyOverlay** - the overlay a busy indicator shows
- **LoadingIndicator** - an animated indicator for any place in a view

## Sample Application

See the SplashWindow sample in the Atc.Wpf.Sample application under **Wpf.Components > Progressing > SplashWindow**:
it shows a splash and runs a pretend start-up, with the options above and reports from a background thread.
