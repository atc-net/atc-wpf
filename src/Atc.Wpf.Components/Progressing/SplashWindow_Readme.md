# 🚀 SplashWindow

A splash window for an app's start-up, in one of Atc's looks or a look of the app's own: a card in the theme, a
large picture with the title over it, a picture beside the texts, or one quiet line. `SplashProgress.Report` fills in
the message and the bar. On a thread of its own the splash keeps moving while the app builds its main window.

## Overview

`SplashWindow` shows a [`SplashView`](SplashView_Readme.md), a lookless control, in a borderless window:

- **Looks.** `SplashOptions.Look` picks one of Atc's looks (Card, Hero, Side, Minimal); `SplashOptions.LookSource`
  takes a look of the app's own from a resource dictionary, such as one a family of apps shares.
- **The app's own touch.** A title, an overline above it (the family's name), a tagline, a large picture (a photo or a
  drawing in XAML), a background (a gradient, an `ImageBrush`, a `DrawingBrush`), an accent colour, a title font, a
  badge such as "BETA" and a footer line.
- **On a thread of its own.** `SplashWindow.ShowOnOwnThread` runs the splash on a thread of its own, so its bar
  glides, its picture drifts and its moving bar moves while the app's UI thread is busy. `SplashProgress.Report`
  reaches it at once from any thread.
- **The theme.** Atc's looks follow the theme the app applied (on its own thread: a copy of it, which follows the
  app's theme changes). Without the Atc theme they are still opaque and readable.
- **Never the main window.** WPF makes the first window an app creates its main window; the splash gives that back,
  so dialogs opened during start-up don't get the splash as their owner and close with it.
- **Closing.** It fades out when it is closed, by `Close()` or by Alt+F4. It closes at once when the app shuts down,
  when it is hidden, and when Windows is set to show no animations. With a `MinimumDisplayTime` a quick start-up
  never just flashes it.

## Namespace

```csharp
using Atc.Wpf.Components.Progressing; // SplashWindow, SplashOptions, SplashLook, SplashHandle, SplashView
using Atc.Wpf.DependencyObjects;      // SplashProgress, MessageListener, PercentListener
```

## The looks

```
Card (default, 450 × 240)                  Hero (640 × 360)
┌────────────────────────────┐             ┌────────────────────────────────────────┐
│          [logo]     [BETA] │             │  (Picture, filling it, over Background) │
│     FAMILY OVERLINE        │             │                                  [BETA] │
│        Track Planner       │             │  FAMILY OVERLINE           (dark scrim │
│      Plan your layout      │             │  Track Planner              from here  │
│       Version 1.4.0        │             │  Plan your layout           down)      │
│   Loading track library…   │             │  Version 1.4.0                         │
│ ▬▬▬▬▬▬▬▬▬▬▬▬────────────── │             │  Loading track library…          42 %  │
│        © 2026 Me           │             │▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬▬────────────────────────│
└────────────────────────────┘             └────────────────────────────────────────┘

Side (640 × 320)                                       Minimal (360 × 140)
┌───────────────┬──────────────────────────┐           ┌──────────────────────────────┐
│               │ [logo]            [BETA] │           │ [logo] Track Planner  1.4.0  │
│  (Picture,    │ FAMILY OVERLINE          │           │ ▬▬▬▬▬▬▬▬▬▬▬▬───────────────  │
│   on the      │ Track Planner            │           │ Loading track library…       │
│   accent)     │ Version 1.4.0            │           └──────────────────────────────┘
│               │ Loading track library 42%│
│               │ ▬▬▬▬▬▬▬▬▬▬▬▬──────────── │
└───────────────┴──────────────────────────┘
```

What each look shows (a text or picture that is not set takes no room):

| | Card | Hero | Side | Minimal |
|---|---|---|---|---|
| `Logo` | ✓ above the title | – | ✓ | ✓ before the title |
| `Overline`, `Tagline` | ✓ | ✓ | ✓ | – |
| `Title`, version, message, bar | ✓ | ✓ | ✓ | ✓ |
| The percent as text | – | ✓ | ✓ | – |
| `Picture` | – | ✓ filling the splash | ✓ the left 40 % | – |
| `Background` | the card | under the picture | the panel | the panel |
| `Scrim` | – | over the picture, under the texts | over the picture | – |
| `Badge`, `Footer` | ✓ | ✓ | ✓ | – |
| Colours without `Background`/`Foreground`/`Accent` | the theme | dark, light text, the theme's accent | the theme | the theme |

Card grows when an overline, a tagline and a footer need more room than 240. Hero keeps its texts readable on any
picture with its dark scrim and light text; Side shows its picture on the accent, so a drawing with transparent parts
sits on the app's colour.

### In the Fluent look

In an app with the Fluent look (see [AtcLooks](../../Atc.Wpf.Theming/Theming/AtcLooks_Readme.md)), Card, Side and
Minimal are Fluent cards: corners of 8, a 1 px flyout frame on `AtcApps.Brushes.Fluent.SolidBackgroundBase`, and
Fluent's thin bar (a 3 px indicator over a 1 px track). The title keeps the accent; the overline, version and footer
(and Side's percent) are the text color at a lower opacity, so `SplashOptions.Foreground` still sets them. Side has
no scrim of its own there (set `Scrim` for one). **Hero keeps its Classic look** in a Fluent app.

The splash finds the app's look when it is made, on the app's thread, from `Application.Resources`
(`AtcLooks.GetLook`): Fluent when the app merges the Fluent dictionary of Atc.Wpf.Theming there. An app that merges the
Fluent dictionaries only into a window, or a splash made without an `Application` on its thread, gets the Classic
looks. A `LookSource` wins over both looks.

On its own thread (`ShowOnOwnThread`) the look is found on the app's thread before the splash's thread starts, as the
splash's thread can't read the app's resources. For the same reason a Fluent splash there loads Atc's Fluent sizes,
fonts and bar itself, so font keys the app sets in its own resources don't reach it.

## Usage

### Show it at start-up

```csharp
protected override void OnStartup(StartupEventArgs e)
{
    base.OnStartup(e);

    // The language and the theme first: the splash shows the theme applied before it (else Light.Blue).
    CultureManager.UiCulture = settings.Culture;
    ThemeManagerHelper.SetThemeAndAccent(Current, settings.Theme);   // such as "Dark.Blue"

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

### A look with a picture

```csharp
var splash = SplashWindow.Show(new SplashOptions
{
    Look = SplashLook.Hero,
    Title = "Track Planner",
    Overline = "MODEL TRAIN SYSTEM",
    Tagline = "Plan your layout",
    Version = Assembly.GetEntryAssembly()!.GetName().Version,
    Picture = new BitmapImage(new Uri("pack://application:,,,/TrackPlanner;component/Resources/splash.jpg")),
    Badge = "BETA",
});
```

A picture can also be drawn in XAML (a `DrawingImage` from the app's resources) and stays sharp at every size and DPI.

### On a thread of its own

On the app's UI thread the splash can only draw between two reports: while the main window is built, it stands
still. `ShowOnOwnThread` runs it on a thread of its own, and it returns once the splash has drawn its first frame:

```csharp
using var splash = SplashWindow.ShowOnOwnThread(new SplashOptions
{
    Look = SplashLook.Hero,
    Title = "Track Planner",
    Picture = splashPicture,
    FadeInDuration = TimeSpan.FromMilliseconds(300),
    AnimatePicture = true,
    MinimumDisplayTime = TimeSpan.FromSeconds(1.5),
});

SplashProgress.Report("Loading the track library", 20);
await LoadTrackLibraryAsync();

SplashProgress.Report("Building the main window", 60);   // the splash keeps moving through this
var mainWindow = new MainWindow();
mainWindow.Show();

splash.Close();   // fades out in front of the main window
```

`SplashHandle` can be used from any thread:

| Member | Description |
|--------|-------------|
| `Close()` | Fades the splash out (after `MinimumDisplayTime`, if it is not up yet) and closes it; its thread ends afterwards |
| `Hide()` / `Show()` | Hides it for a set-up dialog and shows it again with the last report |
| `Dispose()` | Closes it at once, without a fade, unless `Close()` was called: that close goes on as asked. So a `using` declaration keeps the fade at the end of the start-up, and closes the splash at once when the start-up fails before it |
| `IsClosed` | The splash is gone (closed, or never started) |
| `Closed` | A task that completes when the window is closed and its thread has ended |

What to know about the own thread:

- **Pictures and brushes are copied frozen.** The app's own objects are not changed. One that can't be frozen (a
  picture still downloading, a `VisualBrush`) is left out with a trace warning; the splash shows without it.
- **The theme is a copy.** The splash takes the brushes and colours of the app's current theme (also one generated
  from the Windows accent or for high contrast) and follows the app's theme changes. The app's `App.xaml` styles
  don't reach it: Atc's looks bring everything they need, and a look of the app's own brings its own styles.
- **Reports arrive at once.** `SplashProgress.Report` reaches the splash from any thread, also while the app's UI
  thread is busy, and each change arrives once and in order. Values written to `MessageListener` and
  `PercentListener` directly reach it too.
- **It never takes the app down.** If the splash can't start, `ShowOnOwnThread` returns a handle that does nothing and
  writes a trace warning: the app starts without a splash. A failure on the splash's thread closes the splash.
- It closes at once when the app's thread shuts down.

### Motion

Motion plays only on a thread of its own, and only while Windows shows animations (`SystemParameters
.ClientAreaAnimation`). On the app's UI thread it would stall half way while the app is busy, so there the bar jumps to
each report and the fade-in and the drift are left out.

| Option | What moves |
|--------|------------|
| `FadeInDuration` | The splash fades in when it shows |
| `SmoothProgress` (default on) | The bar glides to each new percent (a report that goes back jumps) |
| `AnimatePicture` | The picture zooms in very slowly and back (Hero, Side) |
| `ShowPercent = false` | A light sweeps along the bar (Hero, Side, Minimal) |

The fade-out on close works in both modes.

### A family of apps: a shared look

Apps that belong together share one look and each give it their own picture, tagline and badge. The look is a
resource dictionary with a style for `SplashView` and no key, in an assembly the apps share:

```xml
<!-- MyFamily.Wpf/Splash/FamilySplashLook.xaml -->
<ResourceDictionary
    xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:progressing="clr-namespace:Atc.Wpf.Components.Progressing;assembly=Atc.Wpf.Components">

    <ResourceDictionary.MergedDictionaries>
        <ResourceDictionary Source="pack://application:,,,/Atc.Wpf.Components;component/Progressing/SplashView.xaml" />
    </ResourceDictionary.MergedDictionaries>

    <Style BasedOn="{StaticResource AtcApps.Styles.SplashView.Hero}" TargetType="{x:Type progressing:SplashView}">
        <Setter Property="Overline" Value="MODEL TRAIN SYSTEM" />
        <Setter Property="Accent" Value="White" />
        <Setter Property="Background">
            <Setter.Value>
                <LinearGradientBrush StartPoint="0,0" EndPoint="1,1">
                    <GradientStop Offset="0" Color="#FF776BE7" />
                    <GradientStop Offset="1" Color="#FF1EC8A5" />
                </LinearGradientBrush>
            </Setter.Value>
        </Setter>
    </Style>

</ResourceDictionary>
```

```csharp
using var splash = SplashWindow.ShowOnOwnThread(new SplashOptions
{
    LookSource = new Uri("pack://application:,,,/MyFamily.Wpf;component/Splash/FamilySplashLook.xaml"),
    Title = "Train Cab",
    Tagline = "Drive your trains",
    Picture = trainCabPicture,
});
```

An option that is set wins over the look; an option that is not set leaves the look's own (here the overline and the
gradient).

### A look made from scratch

A look of the app's own can also have a template of its own. Two rules keep it working with the window and with UI
tests:

- Set the automation IDs `SplashMessage` on the element that shows the message and `SplashProgress` on the bar.
- Run its own animations only while `IsMotionEnabled` is `true` (on the splash's own thread, while Windows shows
  animations).

```xml
<Style TargetType="{x:Type progressing:SplashView}">
    <Setter Property="Width" Value="520" />
    <Setter Property="Height" Value="300" />
    <Setter Property="Template">
        <Setter.Value>
            <ControlTemplate TargetType="{x:Type progressing:SplashView}">
                <Grid Background="#FF101820">
                    <Ellipse x:Name="Glow" Width="240" Height="240" Fill="#33FFFFFF" Opacity="0.4" />
                    <StackPanel Margin="32" VerticalAlignment="Bottom">
                        <TextBlock FontSize="30" Foreground="White" Text="{TemplateBinding Title}" />
                        <TextBlock
                            AutomationProperties.AutomationId="SplashMessage"
                            Foreground="#CCFFFFFF"
                            Text="{TemplateBinding Message}"
                            TextTrimming="CharacterEllipsis" />
                        <ProgressBar
                            Height="4"
                            Margin="0,12,0,0"
                            AutomationProperties.AutomationId="SplashProgress"
                            IsIndeterminate="{TemplateBinding IsIndeterminate}"
                            Maximum="100"
                            Value="{TemplateBinding Percent}" />
                    </StackPanel>
                </Grid>
                <ControlTemplate.Triggers>
                    <Trigger Property="IsMotionEnabled" Value="True">
                        <Trigger.EnterActions>
                            <BeginStoryboard x:Name="Pulse">
                                <Storyboard AutoReverse="True" RepeatBehavior="Forever">
                                    <DoubleAnimation
                                        Storyboard.TargetName="Glow"
                                        Storyboard.TargetProperty="Opacity"
                                        To="0.8"
                                        Duration="0:0:2" />
                                </Storyboard>
                            </BeginStoryboard>
                        </Trigger.EnterActions>
                        <Trigger.ExitActions>
                            <StopStoryboard BeginStoryboardName="Pulse" />
                        </Trigger.ExitActions>
                    </Trigger>
                </ControlTemplate.Triggers>
            </ControlTemplate>
        </Setter.Value>
    </Setter>
</Style>
```

A `LookSource` that can't be used (not an absolute address, missing, not XAML, or without a style for `SplashView`)
writes a trace warning that starts with "SplashWindow: the look", and the splash shows the look named by `Look`.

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
while it was hidden (the same with a `SplashHandle`):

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
| `Logo` | `ImageSource?` | `null` | A small logo (Card: 64 × 64 above the title) |
| `Look` | `SplashLook` | `Card` | Atc's look: `Card`, `Hero`, `Side` or `Minimal` |
| `LookSource` | `Uri?` | `null` | A resource dictionary with a look of the app's own (a style for `SplashView` without a key); wins over `Look` |
| `Overline` | `string?` | `null` | A short line above the title, such as the family's name |
| `Tagline` | `string?` | `null` | A line under the title |
| `Picture` | `ImageSource?` | `null` | A large picture, raster or `DrawingImage` (Hero, Side) |
| `Background` | `Brush?` | the look's | What fills the splash: a colour, a gradient, an `ImageBrush`, a `DrawingBrush` |
| `Foreground` | `Brush?` | the look's | The text colour |
| `Accent` | `Brush?` | the look's (the theme's accent) | The bar, and the title where the look uses it |
| `Scrim` | `Brush?` | the look's | Laid over the picture, under the texts (Hero, Side) |
| `TitleFontFamily` | `FontFamily?` | the look's | The title's font |
| `Badge` | `string?` | `null` | A short corner label such as "BETA" (Card, Hero, Side) |
| `Footer` | `string?` | `null` | A small bottom line such as a copyright (Card, Hero, Side) |
| `Width` | `double` | `NaN` | The width of the splash; `NaN` is the look's own (its shadow comes on top) |
| `Height` | `double` | `NaN` | The height of the splash; `NaN` is the look's own |
| `ShowPercent` | `bool` | `true` | The bar shows the reported percent; `false` shows a moving bar |
| `Topmost` | `bool` | `false` | Stays on top of other windows |
| `FadeInDuration` | `TimeSpan` | `Zero` | How long it fades in (on its own thread) |
| `SmoothProgress` | `bool` | `true` | The bar glides to each percent (on its own thread) |
| `AnimatePicture` | `bool` | `false` | The picture drifts slowly (on its own thread) |
| `MinimumDisplayTime` | `TimeSpan` | `Zero` | The shortest time it shows; closed earlier, it stays in front of the app's windows until the time is up, then fades out |
| `FadeOutDuration` | `TimeSpan` | 200 ms | How long it fades out when it closes; `TimeSpan.Zero` closes it at once |

A size that is set and not positive, and a negative time, throw `ArgumentOutOfRangeException`.

## SplashProgress

| Member | Description |
|--------|-------------|
| `Report(string message, double? percent = null)` | Shows the message and, when given, the percent (0 to 100, else `ArgumentOutOfRangeException` and nothing is reported) |
| `Reported` | Raised for each report, on the reporting thread, before the splash changes; a `SplashProgressEventArgs` with `Message` and `Percent` (`null` when only the message changed) |

## Notes

- **Close the splash after the main window is created.** With the default `ShutdownMode.OnLastWindowClose`, closing
  the only window of an app ends it. An app that closes the splash before it creates its main window (to show a
  set-up dialog, say) sets `ShutdownMode = ShutdownMode.OnExplicitShutdown` until its main window is up. A splash on
  its own thread is not one of the app's windows, so closing it never ends the app.
- **Card is the default style** of `SplashView` (the theme style): its size, padding and colours lie under any other
  look and are used where that look sets nothing.
- `MessageListener.Instance` and `PercentListener.Instance` belong to the thread that first uses them. The splash and
  `SplashProgress` make them on the UI thread; a binding of your own to them keeps working.
- **Accessibility.** The window is not in the taskbar and has no title bar. Its automation name is the title; the
  message and the bar have the automation IDs `SplashMessage` and `SplashProgress`, so a UI test can wait for it to
  go. With Windows high contrast on, Atc's looks leave the picture out and use the system colours.
- **UI tests.** The splash is a top-level window titled with the app's name, and it is still on screen while it
  fades out after the main window shows. A test that finds the main window by the app's name can find the splash:
  skip the window with the automation ID `SplashWindow`, or match the main window's whole title.

## Related Controls

- **SplashView** - the control that shows a splash; usable on its own, such as for a preview of the looks
- **BusyIndicatorService** - busy overlays over a region of a window, from a view model
- **BusyOverlay** - the overlay a busy indicator shows
- **LoadingIndicator** - an animated indicator for any place in a view

## Sample Application

See the SplashWindow sample in the Atc.Wpf.Sample application under **Wpf.Components > Progressing > SplashWindow**:
a splash designer with the four looks and a sample family look side by side, every option, and a pretend start-up
that blocks the UI thread for three seconds, to compare a splash on the app's thread with one on its own.
