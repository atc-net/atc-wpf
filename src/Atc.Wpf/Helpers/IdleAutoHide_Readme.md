# 💤 IdleAutoHide

Fades an overlay out when the user rests the mouse, and back in on the next move, key press or touch.

## 🔍 Overview

A full-screen player, a slide show or a kiosk shows its controls when the mouse moves and hides them a few seconds
after it stops. `IdleAutoHide` does that with attached properties, without a timer or a mouse handler in the view
model:

- **Activity** is a mouse move, a mouse button, the wheel or a touch over the watched element (`WatchElement`, by
  default the window), or a key press in the window. It is read before any element handles it, so a video surface that
  swallows the mouse does not keep the controls hidden. A "move" to the same position (WPF raises one when the layout
  under a resting mouse changes) does not count.
- **Kept shown** while the mouse is over the overlay, while a menu or drop-down from it is open, while the mouse is
  captured in it (a slider being dragged), and while it has the focus from the keyboard (a user who tabbed into it).
  A click on a button in it does not keep it: the focus stays on the button, but the controls still hide.
- **Hiding** fades `Opacity` to 0 and sets `IsHitTestVisible` to `false`. `Visibility` is left alone, so the layout
  does not jump and UI Automation still finds the controls (a UI test can still read them; it must move the mouse or
  call `IdleAutoHide.Show` before it clicks: a click at a hidden control's place goes to what lies under it).

## 📍 Namespace

```csharp
using Atc.Wpf.Helpers;
```

## 🚀 Usage

```xml
<Grid x:Name="Stage">
    <Image Source="{Binding Frame}" />

    <Border
        x:Name="PlayerControls"
        VerticalAlignment="Bottom"
        atc:IdleAutoHide.After="0:0:3"
        atc:IdleAutoHide.HideCursor="True"
        atc:IdleAutoHide.WatchElement="{Binding ElementName=Stage}">
        <!--  play, pause, a slider ...  -->
    </Border>

    <!--  Something else can follow it  -->
    <TextBlock Visibility="{Binding Path=(atc:IdleAutoHide.IsShown), ElementName=PlayerControls, Converter={StaticResource BoolToVisibility}}" />
</Grid>
```

Show the controls from code, for example when something the user should see happens:

```csharp
IdleAutoHide.Show(PlayerControls);
```

Feed it activity WPF does not see, such as the mouse over a video surface that is a window of its own (a native child
window, or a separate overlay window), from the app's own hook. One call tells every overlay of the window:

```csharp
// The mouse moved: the overlays whose watched element is under it show.
IdleAutoHide.ReportActivity(this, new Point(screenX, screenY));

// Activity without a place, such as a game pad button: every overlay of the window shows.
IdleAutoHide.ReportActivity(this);
```

## ⚙️ Attached Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `After` | `TimeSpan?` | `null` | How long the user must be idle before the overlay hides; `null` or zero switches it off (and shows it) |
| `WatchElement` | `UIElement?` | `null` | The element whose mouse moves and touches count; `null` is the overlay's window |
| `HideCursor` | `bool` | `false` | Hides the mouse cursor over the watched element while the overlay is hidden |
| `FadeDuration` | `TimeSpan` | 0.2 s | How long the fade takes; `0` shows and hides at once |
| `IsShown` | `bool` (read-only) | `true` | Whether the overlay is shown; for triggers and bindings |

| Method | Description |
|--------|-------------|
| `IdleAutoHide.Show(element)` | Shows the overlay and starts its idle time over |
| `IdleAutoHide.ReportActivity(element, screenPosition?)` | The user is active in the element's window: every overlay of it shows, or with a screen point the overlays whose watched element is under it; each starts its idle time over |

## 📝 Notes

- All the overlays in a window share one timer and one input hook; they are removed when the last overlay is unloaded
- Overlays in the same window can have different `After` times and watched elements
- With Windows' setting to show no animations, the overlay shows and hides without a fade
- `HideCursor` sets `Cursor="None"` and `ForceCursor="True"` on the watched element and gives the old values back when
  the overlay shows; a cursor the app set while it was hidden (a busy cursor) stays. A native child window (an
  `HwndHost`) sets its own cursor
- An overlay taken out of the window, or with `After` cleared, is shown again with its own opacity and hit testing

## 🔗 Related

- **NiceWindow** `IsFullScreen` - The full-screen window such controls usually sit in
- **UiResponsivenessWatch** - Another helper for apps that run unattended

## 🎮 Sample Application

See the IdleAutoHide sample in the Atc.Wpf.Sample application under **Wpf > Helpers > IdleAutoHide**.
