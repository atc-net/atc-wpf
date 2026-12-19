# 🖼️ SplashView

The control that shows a splash: a lookless `Control` whose look comes from a style. `SplashWindow` shows one in its
window; a view can show one too, such as a settings page that previews the app's splash, or a gallery of the looks.

## Overview

`SplashView` shows what its properties hold and does nothing else: it does not listen to `SplashProgress`, does not
animate on its own (apart from what its look's template does) and knows nothing about windows.

- **Atc's looks** are styles keyed `AtcApps.Styles.SplashView.Card`, `.Hero`, `.Side` and `.Minimal`, in
  `pack://application:,,,/Atc.Wpf.Components;component/Progressing/SplashView.xaml` (merged into the Components
  styles). Card is the default style.
- **In the Fluent look** (see [AtcLooks](../../Atc.Wpf.Theming/Theming/AtcLooks_Readme.md)) the same keys come from
  `pack://application:,,,/Atc.Wpf.Components;component/Styles/Fluent/SplashView.xaml` (merged into the Components'
  `Styles/Fluent.xaml`): Card, Side and Minimal are Fluent cards with Fluent's thin bar, Card is the implicit style, and
  `.Hero` is the Classic Hero. A view in a Fluent app that refers to `AtcApps.Styles.SplashView.Card` gets the Fluent
  card; `SplashWindow` picks the looks of the app's look by itself.
- **A look of the app's own** is a style for `SplashView`, often based on one of Atc's; see
  [SplashWindow](SplashWindow_Readme.md) for a family look and a look made from scratch.
- A text or picture that is `null` or empty takes no room.
- `Percent` is kept from 0 to 100 (`NaN` is 0); `PercentText` shows it in the current culture ("42 %" in Danish).

## Namespace

```csharp
using Atc.Wpf.Components.Progressing;
```

In XAML it is in the `atc` namespace (`xmlns:atc="https://github.com/atc-net/atc-wpf/tree/main/schemas"`).

## Usage

### A preview of the app's splash

```xml
<Viewbox Width="320">
    <atc:SplashView
        Margin="16"
        IsMotionEnabled="True"
        Message="Loading the track library"
        Overline="MODEL TRAIN SYSTEM"
        Percent="60"
        Picture="{StaticResource TrackPlannerPicture}"
        Style="{StaticResource AtcApps.Styles.SplashView.Hero}"
        Title="Track Planner" />
</Viewbox>
```

`IsMotionEnabled="True"` lets the look's motion play on the page (the drift of the picture with `AnimatePicture`, the
moving bar while `IsIndeterminate`); in a splash the window sets it.

## Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Title` | `string?` | `null` | The app's name, shown large |
| `Overline` | `string?` | `null` | A short line above the title, such as the family's name |
| `Tagline` | `string?` | `null` | A line under the title |
| `VersionText` | `string?` | `null` | The version line, already formatted ("Version 1.8.0") |
| `Logo` | `ImageSource?` | `null` | A small logo |
| `Picture` | `ImageSource?` | `null` | A large picture: raster or `DrawingImage` |
| `Background` | `Brush` | the look's | Fills the splash: a colour, a gradient, an `ImageBrush`, a `DrawingBrush` |
| `Foreground` | `Brush` | the look's | The text colour |
| `Accent` | `Brush?` | the look's | The bar, and the title where a look uses it |
| `Scrim` | `Brush?` | the look's | Laid over the picture, under the texts |
| `TitleFontFamily` | `FontFamily?` | `null` | The title's font; the rest of the text uses `FontFamily` |
| `CornerRadius` | `CornerRadius` | the look's | The corners of the splash |
| `Message` | `string?` | `null` | The start-up step being done |
| `Percent` | `double` | `0` | 0 to 100: what the bar shows |
| `PercentText` | `string` | `""` | Read-only: `Percent` as text in the current culture; empty while `IsIndeterminate` |
| `IsIndeterminate` | `bool` | `false` | The percent is not known: the bar moves instead |
| `Badge` | `string?` | `null` | A short corner label such as "BETA" |
| `Footer` | `string?` | `null` | A small bottom line such as a copyright |
| `IsMotionEnabled` | `bool` | `false` | Motion may play now; `SplashWindow` sets it on a thread of its own while Windows shows animations |
| `AnimatePicture` | `bool` | `false` | The picture drifts slowly, while `IsMotionEnabled` |
| `IsHighContrast` | `bool` | `false` | Windows high contrast is on (`SplashWindow` sets it): Atc's looks leave the picture out and use the system colours |

## The template contract

- There are no required `PART_` names: every value reaches the template through `TemplateBinding`.
- The element that shows `Message` has the automation ID `SplashMessage` and the bar `SplashProgress`; every look
  sets them, so UI tests can wait for the splash.
- A look's own animations run only while `IsMotionEnabled` is `true`.
- The window's behaviour never depends on the template: never becoming the main window, the reports from any thread,
  the fades, `Hide`/`Show`, Alt+F4 and closing at shutdown work with any look.
- `SplashWindow` animates `Percent` itself when the bar glides, so every look glides.

## Notes

- Card is the theme style of `SplashView`: its values (a width of 450, the padding, the theme's colours) lie under
  any other style and are used where that style sets nothing. Without a height Card is 240 high and grows when its
  texts need more room.
- Atc's looks are opaque and readable without the Atc theme: a layer in the system colours or a fixed dark colour
  lies under each.

## Related Controls

- **SplashWindow** - the start-up splash window that shows a `SplashView`, on the app's thread or on its own
- **LoadingIndicator** - an animated indicator for any place in a view

## Sample Application

See the SplashWindow sample in the Atc.Wpf.Sample application under **Wpf.Components > Progressing > SplashWindow**:
its gallery shows every look as a `SplashView`, following the settings.
