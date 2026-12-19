# ✨ AtcLooks

The two looks of Atc's controls, Classic and Fluent, and the members that tell an app's look, let a view follow it
and switch it while the app runs.

## 🔍 Overview

Atc's controls come in two looks (`AtcLook`):

- **Classic** is Atc's own look and the default.
- **Fluent** is the look of Windows 11: rounded corners, Segoe UI Variable, 32 px high controls with 14 px text,
  quiet frames and an accent line under the input that has the focus. It is opt-in.

The look is the shapes, sizes and fonts. The colors come from the theme in both looks: Light or Dark with an accent,
the theme and accent selectors, `WindowsThemeSync` and high contrast work as before. The Fluent look reads its colors
from the `AtcApps.Brushes.Fluent.*` keys, which every Atc theme has (see [The color keys](#-the-color-keys)).

An app chooses its look by the Atc style dictionaries it merges. `AtcLooks` gives those dictionaries per look, tells
which look is in force, lets a view that merges a dictionary of its own follow the look, and switches an app from one
look to the other while it runs.

## 📍 Namespace

```csharp
using Atc.Wpf.Theming;          // AtcLook, PopupCornerPreference
using Atc.Wpf.Theming.Theming;  // AtcLooks
using Atc.Wpf.Theming.Helpers;  // PopupCornerHelper
```

In XAML, `AtcLooks` and `PopupCornerHelper` are in the `atc` namespace
(`xmlns:atc="https://github.com/atc-net/atc-wpf/tree/main/schemas"`).

## 🚀 Usage

### Opt in with XAML

Merge the Fluent dictionaries in `App.xaml` instead of the Classic ones, in this order (the order of
`AtcLooks.GetStyleDictionaries(AtcLook.Fluent)`):

```xml
<Application.Resources>
    <ResourceDictionary>
        <ResourceDictionary.MergedDictionaries>
            <!-- Instead of Atc.Wpf.Theming's Styles/Default.xaml: the theme, the fonts and the standard WPF controls -->
            <ResourceDictionary Source="pack://application:,,,/Atc.Wpf.Theming;component/Styles/Fluent.xaml" />
            <!-- Instead of Atc.Wpf.Controls' Styles/Controls.xaml -->
            <ResourceDictionary Source="pack://application:,,,/Atc.Wpf.Controls;component/Styles/Fluent.xaml" />
            <!-- Instead of Atc.Wpf.Components' Styles/Controls.xaml -->
            <ResourceDictionary Source="pack://application:,,,/Atc.Wpf.Components;component/Styles/Fluent.xaml" />
        </ResourceDictionary.MergedDictionaries>
    </ResourceDictionary>
</Application.Resources>
```

Leave out the dictionary of a package the app does not reference. The theme works as before: the Atc.Wpf.Theming
dictionary brings the default theme (Light, Blue), as `Styles/Default.xaml` does, and the app sets its own theme
with `ThemeManager`, `ThemeManagerHelper.SetThemeAndAccent`, the selectors or `WindowsThemeSync`.

### Opt in with code

```csharp
using Atc.Wpf.Theming;
using Atc.Wpf.Theming.Theming;

public partial class App
{
    protected override void OnStartup(StartupEventArgs e)
    {
        foreach (var source in AtcLooks.GetStyleDictionaries(AtcLook.Fluent))
        {
            Resources.MergedDictionaries.Add(new ResourceDictionary { Source = source });
        }

        base.OnStartup(e);
    }
}
```

`GetStyleDictionaries` always gives all three dictionaries. An app without Atc.Wpf.Controls or Atc.Wpf.Components
leaves theirs out; a dictionary of a package that isn't there can't be loaded.

### A sample app: `SampleApplication.Look`

An app built on `SampleApplication` (Atc.Wpf.Controls.Sample) sets the look it starts in:

```xml
<atcSample:SampleApplication
    x:Class="MyGallery.App"
    xmlns:atcSample="clr-namespace:Atc.Wpf.Controls.Sample;assembly=Atc.Wpf.Controls.Sample"
    Look="Fluent">
```

At start-up it merges the dictionaries of the look that `App.xaml` does not merge itself. When `App.xaml` already merges
an Atc style dictionary of either look, that look is kept and `Look` is left out without a warning; only the missing
dictionaries of the kept look are added. The sample shell's "Fluent look" check box switches the look while the app
runs (`AtcLooks.Apply`).

### In tests: `OffScreenHostOptions.Look`

`OffScreenHost` (Atc.Wpf.Testing) shows a view in either look:

```csharp
using Atc.Wpf.Testing;
using Atc.Wpf.Theming;

using var host = OffScreenHost.Show(view, new OffScreenHostOptions
{
    Look = AtcLook.Fluent,
    ThemeBaseColor = "Dark",
});
```

With `IncludeAtcStyles` (the default) the window gets Atc.Wpf.Theming's Fluent controls, sizes and fonts and the
`Styles/Fluent.xaml` of Atc.Wpf.Controls and Atc.Wpf.Components when the test can load them. `OffScreenHost.ShowWindow` puts the same dictionaries
in `Application.Resources`. The default is `AtcLook.Classic`.

### Which look is in force

```csharp
// The look of the application's resources: Fluent when a Fluent dictionary of Atc.Wpf.Theming is merged
var appLook = AtcLooks.GetLook(Application.Current.Resources);

// The look where an element is: its own resources, its ancestors', its window's and the application's
var look = AtcLooks.FindLook(myView);
```

The two ask in different ways:

- `GetLook` searches the merged dictionaries at any depth for a source in `Atc.Wpf.Theming;component/Styles/Fluent`.
  The `Styles/Fluent.xaml` of Atc.Wpf.Controls or Atc.Wpf.Components merged without the Atc.Wpf.Theming one reads as
  Classic: the Atc.Wpf.Theming dictionary holds the base styles, the sizes and the fonts.
- `FindLook` looks up the marker resource `AtcApps.Look` from the element. The marker is in the Fluent sizes
  (`Styles/Fluent/Sizes.xaml`), which every Fluent entry point merges; the Classic look has none. A Fluent setup that
  leaves the sizes out reads as Classic.

### A view of your own that merges an Atc dictionary: `FollowLook`

A view that merges a dictionary of a library into its own resources (so it is styled even when the app merges no Atc
styles) keeps that dictionary's look, because its own resources win over the app's. With `AtcLooks.FollowLook` it
follows the app's look instead:

```xml
<UserControl
    x:Class="MyApp.Views.LogView"
    xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:atc="https://github.com/atc-net/atc-wpf/tree/main/schemas"
    atc:AtcLooks.FollowLook="True">

    <UserControl.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <ResourceDictionary Source="pack://application:,,,/Atc.Wpf.Controls;component/Buttons/IconToggleButton.xaml" />
            </ResourceDictionary.MergedDictionaries>
            <Style BasedOn="{StaticResource AtcApps.Styles.IconToggleButton}" TargetType="{x:Type atc:IconToggleButton}" />
        </ResourceDictionary>
    </UserControl.Resources>

    <!-- ... -->
</UserControl>
```

When the view loads (and when the property turns on while it is loaded) and the look found from it (`FindLook`) is
Fluent, each dictionary merged directly into the view's own `Resources` is replaced in its place by the Fluent file of
the same name, when all of these hold:

- its source is an absolute `pack://application:,,,/<Assembly>;component/<path>/<Name>.xaml`; a relative source is
  left as it is
- the same assembly has `Styles/Fluent/<Name>.xaml` (Atc.Wpf.Controls has `Styles/Fluent/IconToggleButton.xaml`, so
  the merge above follows); an app's own assembly can have such files too
- the source is not under `Styles/Fluent/` already

A style of the view's own resources based on a style of the replaced dictionary is based on the Fluent file's style
of the same key instead. A keyed style an element takes with `StaticResource` keeps the look it was given. In the
Classic look, or when the property turns off, the dictionaries and styles the view was written with come back. The
view is held weakly. Atc's `TerminalViewer`, `JsonViewer`, `ApplicationMonitorView`, `AdvancedFontPicker` and
`UndoRedoHistoryView` follow the look this way.

### Switch the look while the app runs: `Apply`

```csharp
AtcLooks.Apply(Application.Current, AtcLook.Fluent);
```

`Apply` replaces each Atc style dictionary of the other look that the application merges with the dictionary of the
asked look, in the same place. It searches `Application.Resources` and the app's own dictionaries merged into them, at
any depth, and compares sources without `pack://application:,,,`, the leading slash and case.

- **The theme and accent stay.** A theme set with the theme manager stays where it is; a theme that was merged inside
  a replaced dictionary is applied again.
- **Every control is drawn anew.** The switch rebuilds the template of every control these dictionaries style, so a
  list that was scrolled starts at the top again.
- **Views that follow the look** (`FollowLook`) and are loaded swap their own dictionaries; one that is not loaded
  swaps when it loads.
- **Dialog boxes.** An open plain `NiceDialogBox` follows through its implicit style. A dialog box derived from it
  that took the Fluent dialog style when it was made follows a switch to Classic and back; one made in the Classic look
  takes the Fluent style only when it is made again. The button bar of Atc's dialog boxes (`DialogBoxButtonBar`) lays
  its buttons out in the new look the next time it loads. A `DialogFooter` measures its buttons anew at once: stretched,
  it shares its width among them only in the Fluent look. `BasicApplicationSettingsDialogBox` gives its OK and Cancel
  buttons the look found when it is made.
- **What it leaves alone.** An app that merges none of the other look's dictionaries is left as it is: one in the asked
  look already, and one with no Atc style dictionaries. An Atc style dictionary is replaced as a whole; the parts of a
  dictionary merged one by one (`Styles/Fluent/Sizes.xaml`, say) are not, and such an app ends in a mixed look, so
  merge the whole dictionaries to switch. A style an app took from them in code keeps the old look until it is made
  again.
- **The thread.** Call it on the application's thread; from another thread it throws `InvalidOperationException`.

`AppearanceSnapshot` does not hold the look: an app that lets the user choose saves the choice itself and merges, or
applies, that look at start-up.

### A popup of your own

The Fluent look's popups draw their round corners and their shadow themselves. A popup that can be see-through
(`AllowsTransparency="True"`, which every context menu and tooltip is) is a layered window, and Windows neither rounds
nor shades such a window. An app's own popup can do as Atc's do: leave room around the surface with
`AtcApps.Fluent.Margin.FlyoutShadow` and put a shadow layer behind it. WPF lines up the surface, not the room around it,
with the popup's target, so the popup opens where it did without the room.

```xml
<Popup AllowsTransparency="True" Placement="Bottom">
    <Grid Margin="{DynamicResource AtcApps.Fluent.Margin.FlyoutShadow}">
        <Border
            Margin="1"
            Background="{DynamicResource AtcApps.Brushes.Fluent.FlyoutShadow}"
            CornerRadius="{DynamicResource AtcApps.Fluent.CornerRadius.Overlay}"
            IsHitTestVisible="False">
            <Border.Effect>
                <DropShadowEffect
                    BlurRadius="16"
                    Direction="270"
                    Opacity="1"
                    ShadowDepth="4"
                    Color="{DynamicResource AtcApps.Colors.Fluent.FlyoutShadow}" />
            </Border.Effect>
        </Border>
        <Border
            Background="{DynamicResource AtcApps.Brushes.Fluent.FlyoutBackground}"
            BorderBrush="{DynamicResource AtcApps.Brushes.Fluent.SurfaceStrokeFlyout}"
            BorderThickness="1"
            CornerRadius="{DynamicResource AtcApps.Fluent.CornerRadius.Overlay}">
            <!-- ... -->
        </Border>
    </Grid>
</Popup>
```

The shadow layer is a sibling under the surface, not an effect on it, so the surface's text keeps ClearType. It lies
inside the surface's frame (`Margin="1"` for a frame of 1), because Fluent's frame is see-through and the layer's own
fill would darken it. A `DropShadowEffect` leaves out the transparency of its color, so the strength is the layer's
fill, `AtcApps.Brushes.Fluent.FlyoutShadow`. A popup with `Placement="Custom"` is put where its callback says, margin and
all, so its callback moves back by the margin (Atc's `Popover` does this for a part named `PART_PopupShadow`).

#### `PopupCornerHelper`, for an opaque popup

A popup that can't be see-through (`AllowsTransparency="False"`) is a window Windows 11 can round, as Microsoft's
[Apply rounded corners in desktop apps for Windows 11](https://learn.microsoft.com/en-us/windows/apps/desktop/modernize/ui/apply-rounded-corners)
shows for an app's own menu. `PopupCornerHelper` asks for that on every opening:

```xml
<Popup atc:PopupCornerHelper.Preference="Round" AllowsTransparency="False">
    <Border Background="{DynamicResource AtcApps.Brushes.Fluent.FlyoutBackground}">
        <!-- ... -->
    </Border>
</Popup>
```

`PopupCornerPreference` is `Default` (ask nothing), `DoNotRound`, `Round` (as Windows' menus) or `RoundSmall` (as
Windows' tooltips). WPF makes a new window each time a popup opens, so the corners are asked for at every opening. The
helper asks nothing for a popup that allows transparency, which Windows can't round. Windows 10 ignores the request,
and the page promises rounding only, not a shadow.

## ⚙️ Members

| Member | Type | Description |
|--------|------|-------------|
| `AtcLook` | `enum` | `Classic` (the default) or `Fluent` |
| `AtcLooks.GetThemingDictionary(look)` | `Uri` | The Atc.Wpf.Theming dictionary of a look: `Styles/Default.xaml` (Classic) or `Styles/Fluent.xaml` (Fluent) |
| `AtcLooks.GetStyleDictionaries(look)` | `IReadOnlyList<Uri>` | The Atc style dictionaries of a look in merge order: Atc.Wpf.Theming's, then Atc.Wpf.Controls' and Atc.Wpf.Components' (`Styles/Controls.xaml` in Classic, `Styles/Fluent.xaml` in Fluent) |
| `AtcLooks.GetLook(resources)` | `AtcLook` | `Fluent` when a Fluent dictionary of Atc.Wpf.Theming is merged into the resources at any depth, else `Classic` |
| `AtcLooks.FindLook(element)` | `AtcLook` | `Fluent` when the marker `AtcApps.Look` is found from the element as a resource, else `Classic` |
| `AtcLooks.FollowLook` (attached) | `bool` | On a view that merges a library's dictionary into its own resources: swap it for the Fluent file of the same name in the Fluent look; `false` by default |
| `AtcLooks.Apply(application, look)` | `void` | Switches a running application to the look; on the application's thread |
| `PopupCornerHelper.Preference` (attached) | `PopupCornerPreference` | On an opaque `Popup` (`AllowsTransparency` off): the corners Windows 11 gives its window; a popup that allows transparency gets nothing; `Default` by default |
| `SampleApplication.Look` | `AtcLook` | Atc.Wpf.Controls.Sample: the look a sample app starts in, when `App.xaml` merges no Atc style dictionary |
| `OffScreenHostOptions.Look` | `AtcLook` | Atc.Wpf.Testing: the look of a view shown off the screen |

## 🎨 The color keys

The Fluent look uses its own color keys, `AtcApps.Brushes.Fluent.*`, with a frozen brush for each `AtcApps.Colors.Fluent.*`
color. Their Light and Dark values follow the WinUI palette as WPF's Fluent theme has it (MIT license), apart from the
three keys made from the theme's accent (marked below). Every Atc theme has them: the Light and Dark theme of every
accent, a theme made from the Windows accent at run time, and the high-contrast theme made from the Windows contrast
colors. An app can use them in its own views to match the look.

| Group | Key (`AtcApps.Brushes.Fluent.`) | Used by Atc's Fluent styles for |
|-------|---------------------------------|---------------------------------|
| Text | `TextPrimary` | The text of controls, menus, lists, dialogs and surfaces |
| Text | `TextSecondary` | Text that says less: a subtitle, a placeholder, a caption, chevrons and other small glyphs |
| Text | `TextTertiary` | A pressed glyph (an input's clear button, a calendar's arrows); an empty state's glyph |
| Text | `TextDisabled` | The text and glyphs of a disabled control |
| Text on the accent | `TextOnAccentPrimary` | Text and glyphs on an accent fill (a default button, a check mark); it is the theme's ideal foreground on the accent, not a palette value |
| Text on the accent | `TextOnAccentSecondary` | A pressed check mark, a checked tool bar button that is pressed |
| Text on the accent | `TextOnAccentDisabled` | Text and glyphs on a disabled accent fill |
| Accent | `AccentSecondary` | An accent fill under the mouse: the theme's `AccentBase` at 90 % opacity, not a palette value |
| Accent | `AccentTertiary` | An accent fill while pressed: `AccentBase` at 80 % opacity, not a palette value |
| Accent | `AccentDisabled` | A disabled accent fill (a disabled default button, a checked box) |
| Control fills | `ControlFillDefault` | Buttons and inputs at rest |
| Control fills | `ControlFillSecondary` | Buttons and inputs under the mouse |
| Control fills | `ControlFillTertiary` | Buttons while pressed |
| Control fills | `ControlFillDisabled` | Disabled buttons and inputs |
| Control fills | `ControlFillInputActive` | An input that has the focus; a calendar |
| Control fills | `ControlSolidFillDefault` | The disc of a slider's thumb |
| Control strokes | `ControlStrokeDefault` | The frame of a button or an input; the faint outline of a selected list item |
| Control strokes | `ControlStrokeSecondary` | The bottom edge of a button, the bottom line of a non-editable combo box, the lines of a data grid's and a grid view's header row |
| Control strokes | `ControlStrokeOnAccentDefault` | The frame of an accent fill |
| Control strokes | `ControlStrokeOnAccentSecondary` | The bottom edge of an accent button |
| Strong strokes and fills | `ControlStrongStrokeDefault` | The bottom line of an input, the box of a check box, the ring of a radio button, a toggle switch's frame, a progress bar's track |
| Strong strokes and fills | `ControlStrongStrokeDisabled` | The same while disabled; disabled selection marks |
| Strong strokes and fills | `ControlStrongFillDefault` | A slider's track, a scroll bar's thumb, a grid splitter's thumb |
| Strong strokes and fills | `ControlStrongFillDisabled` | The same while disabled |
| Alt fills | `ControlAltFillSecondary` | An unchecked check box, radio button and toggle switch; the track of a segmented row |
| Alt fills | `ControlAltFillTertiary` | The same under the mouse; a skeleton placeholder; a grid splitter under the mouse |
| Alt fills | `ControlAltFillQuarternary` | The same while pressed or dragged |
| Subtle fills | `SubtleFillSecondary` | A list, menu or navigation item under the mouse or selected; a subtle button under the mouse |
| Subtle fills | `SubtleFillTertiary` | The same while pressed; the stripes of a data grid that turns them on |
| Surfaces | `CardBackgroundDefault` | Cards: a card, a group box, a list, a tree, a data grid, a tab's content, a tool bar |
| Surfaces | `CardBackgroundSecondary` | The content of an open expander |
| Surfaces | `CardStrokeDefault` | The frame of a card; the line over a dialog's footer |
| Surfaces | `LayerFillDefault` | The status bar and the tool bar tray |
| Surfaces | `SolidBackgroundBase` | An opaque base under a card, the background of a splash, the footer of a flyout and of a dialog; the mark on a status glyph (an alert's, a step in error) |
| Surfaces | `SolidBackgroundSecondary` | Not used by Atc's styles |
| Surfaces | `SolidBackgroundTertiary` | Not used by Atc's styles |
| Surfaces | `SolidBackgroundQuarternary` | The content area of a dialog box |
| Flyouts | `FlyoutBackground` | Drop-downs, menus, context menus, tooltips, popovers, flyouts, toasts, the busy card |
| Flyouts | `SurfaceStrokeFlyout` | The frame of those surfaces |
| Flyouts | `SmokeFill` | The dimming under a modal flyout, an overlay and a busy overlay |
| Flyouts | `FlyoutShadow` | The shadow a popup draws around itself (drop-downs, menus, context menus, tooltips, a split button's drop-down, a popover): its color and strength; not a palette value |
| Lines and focus | `DividerStrokeDefault` | Dividers and separators, the line over a card's footer and under a group box expander's header, the status bar's top line |
| Lines and focus | `FocusStrokeOuter` | The outer ring of the keyboard focus (`AtcApps.Styles.Fluent.FocusVisual`) |
| Lines and focus | `FocusStrokeInner` | The inner ring of the keyboard focus |
| Status | `SystemFillSuccess`, `SystemFillCaution`, `SystemFillCritical` | The glyph of an alert or a toast of that kind; a step in error |
| Status | `SystemFillAttentionBackground` | The background of an informational alert |
| Status | `SystemFillSuccessBackground`, `SystemFillCautionBackground`, `SystemFillCriticalBackground` | The background of an alert of that kind |

The accent itself is the theme's `AtcApps.Brushes.AccentBase`, as in the Classic look.

## 📏 The size and font keys

`Styles/Fluent/Sizes.xaml` and `Styles/Fluent/Fonts.xaml` hold the Fluent look's sizes and fonts. An app changes one for
the whole app by setting the key in `App.xaml`, after Atc's dictionaries. The Classic look has none of the
`AtcApps.Fluent.*` keys.

| Key | Value | Used for |
|-----|-------|----------|
| `AtcApps.Look` | `AtcLook.Fluent` | The look's marker, read by `AtcLooks.FindLook` |
| `AtcApps.Fluent.CornerRadius.Control` | `4` | The corners of a control |
| `AtcApps.Fluent.CornerRadius.Overlay` | `8` | The corners of a popup, flyout, card or dialog surface |
| `AtcApps.Fluent.Height.Control` | `32` | The height of a button or an input |
| `AtcApps.Fluent.Padding.Button` | `11,5,11,6` | The room around a button's content |
| `AtcApps.Fluent.Padding.TextControl` | `10,5,6,6` | The room around an input's text |
| `AtcApps.Fluent.Thickness.Border` | `1` | The frame of a control or surface |
| `AtcApps.Fluent.Thickness.FocusUnderline` | `0,0,0,2` | The accent line under an input that has the focus |
| `AtcApps.Fluent.Thickness.FocusStroke` | `2` | The outer ring of the keyboard focus |
| `AtcApps.Fluent.Size.CheckBox`, `.Size.RadioButton` | `20` | The box and the circle |
| `AtcApps.Fluent.Size.RadioButtonGlyph` | `12` | The dot of a checked radio button |
| `AtcApps.Fluent.Padding.Choice` | `8,0,0,0` | The room between a check box or radio button and its text (`.Choice.ContentRightToLeft`: `0,0,8,0`) |
| `AtcApps.Fluent.Size.SliderThumbGlyph` | `12` | The dot in a slider's thumb |
| `AtcApps.Fluent.Thickness.SliderTrack` | `4` | A slider's track |
| `AtcApps.Fluent.Height.ProgressBar` | `3` | A progress bar |
| `AtcApps.Fluent.Thickness.ProgressBarTrack` | `1` | A progress bar's track |
| `AtcApps.Fluent.Padding.ScrollBarThumb.Horizontal`, `.Vertical` | `0,4`, `4,0` | The room around a thin scroll bar thumb (`.MouseOver`: `0,2`, `2,0`) |
| `AtcApps.Fluent.Height.ListItem` | `32` | A list item |
| `AtcApps.Fluent.Margin.ListItem` | `4,1` | A list item's inset in its list |
| `AtcApps.Fluent.Padding.ListItem` | `12,0` | The room for the selection pill before an item's text |
| `AtcApps.Fluent.Padding.TreeViewItem` | `4,0,12,0` | The room around a tree item |
| `AtcApps.Fluent.Padding.TabItem` | `12,4` | The room around a tab's header |
| `AtcApps.Fluent.CornerRadius.TabItem` | `8` | The corners of a selected tab |
| `AtcApps.Fluent.Height.MenuItem` | `32` | A menu item |
| `AtcApps.Fluent.Margin.MenuItem` | `4,1` | A menu item's inset in its flyout |
| `AtcApps.Fluent.Padding.MenuItem` | `11,0` | The room around a menu item |
| `AtcApps.Fluent.Margin.MenuBarItem`, `.Padding.MenuBarItem` | `4`, `10,0` | A menu bar item's inset and the room around its text |
| `AtcApps.Fluent.Padding.Flyout` | `0,3` | The room around a flyout's items |
| `AtcApps.Fluent.MinWidth.Flyout` | `140` | A menu flyout's least width |
| `AtcApps.Fluent.Margin.FlyoutShadow` | `12,8,12,16` | The room around a popup's surface for the shadow it draws |
| `AtcApps.Fluent.Margin.MenuSeparator` | `0,3` | A separator in a menu |
| `AtcApps.Fluent.Width.MenuItemIconGap` | `12` | The room a check mark or an icon takes before a menu item's text |
| `AtcApps.Fluent.Padding.ToolTip` | `9,6,9,8` | The room in a tooltip |
| `AtcApps.Fluent.Padding.ToolBarButton`, `.Padding.ToolBar` | `8,4`, `2` | A tool bar's button and the tool bar's inset |
| `AtcApps.Fluent.Margin.ToolBarSeparator` | `4,6` | A separator in a tool bar |
| `AtcApps.Fluent.Padding.StatusBar`, `.Padding.StatusBarItem` | `8,2`, `4` | The status bar and its items |
| `AtcApps.Fluent.Margin.StatusBarSeparator` | `6,4` | A separator in the status bar |
| `AtcApps.Fluent.Thickness.DividerTop` | `0,1,0,0` | A line on top (the status bar, a dialog's footer) |
| `AtcApps.Fluent.Padding.Expander` | `11` | The room in an expander's header and content |
| `AtcApps.Fluent.Size.ExpanderChevron` | `12` | An expander's chevron |
| `AtcApps.Fluent.Margin.ExpanderChevron`, `.Vertical` | `12,0,0,0`, `0,12,0,0` | The chevron's room from the header |
| `AtcApps.Fluent.Padding.GroupBox` | `12,4,12,12` | The room for a group box's content |
| `AtcApps.Fluent.Length.GridSplitterThumb`, `.Thickness.GridSplitterThumb`, `.Radius.GridSplitterThumb` | `24`, `4`, `2` | A grid splitter's thumb |
| `AtcApps.Fluent.Padding.DialogHeader` | `24,24,24,0` | The room around a dialog's header |
| `AtcApps.Fluent.Padding.DialogContent` | `24,12,24,24` | The room around a dialog's content |
| `AtcApps.Fluent.Padding.DialogFooter` | `24` | The room around a dialog's buttons |
| `AtcApps.Fluent.Spacing.DialogButton` | `8` | The space between a dialog's buttons |
| `AtcApps.Fluent.Padding.IconButton` | `7,5,7,6` | The room around an icon button's icon and label |

The Fluent sizes also set Atc's own corner keys, which the Classic look has with its own values:
`AtcApps.CornerRadius.Button`, `.CheckBox`, `.ComboBox`, `.GroupBox`, `.NumericBox`, `.TabControl`, `.TextBox` and
`.TreeView` are `4`, and `AtcApps.CornerRadius.ToastNotification` is `8`.

The Fluent fonts set Atc's font keys with Segoe UI Variable, falling back to Segoe UI where Windows doesn't have it:

| Key | Fluent | Classic |
|-----|--------|---------|
| `AtcApps.Fonts.Family.Window.Title` | Segoe UI Variable Display | Segoe UI |
| `AtcApps.Fonts.Family.Display` | Segoe UI Variable Display | None: the key is Fluent only |
| `AtcApps.Fonts.Family.Control`, `.Header`, `.Button`, `.ContentControlTheme`, `.ToggleSwitch`, `.ToggleSwitch.Header` | Segoe UI Variable Text | Segoe UI |
| `AtcApps.Font.Size.Default` | `14` | `14` |
| `AtcApps.Font.Size.Content`, `.Button`, `.Button.Text`, `.ToggleSwitch`, `.ToggleSwitch.Header` | `14` | `12` |
| `AtcApps.Font.Size.TabItem` | `14` | `16` |
| `AtcApps.Font.Size.ToolTip`, `.StatusBar` | `12` | `12` |
| `AtcApps.Font.Size.Caption` | `12` | `11` |

`AtcApps.Fonts.Family.Display` is the family of text of 20 and above (a heading, a dialog's title). The other font keys
keep their Classic values.

Lists, list views, trees, data grids, group boxes, expanders, tab controls and labels, and Atc's group box expander,
divider, dock regions, cards (also a card selector's), timeline, carousel, flyouts, flyout presenters and the busy
overlay's card, show their text at `AtcApps.Font.Size.Content` where nobody set a size: in a plain `Window`, whose size
is the system's (`SystemFonts.MessageFontSize`), they take 14 instead. A `FontSize` set on the control, on the window or
on a panel above it wins, as in the Classic look. A size of exactly `SystemFonts.MessageFontSize` set on the window
counts as none. A `NiceWindow` gives its content `AtcApps.Font.Size.Content` already.

## 🌗 High contrast

While a Windows contrast theme is on, `WindowsThemeSync` switches to a high-contrast theme made from the Windows system
colors. Fluent's text and strokes are see-through shades, which would be almost invisible there, so the Fluent colors
map onto opaque system colors by their name:

| Fluent colors | High-contrast color |
|---------------|---------------------|
| Text, strokes and strong fills (`Text*`, `*Stroke*`, `*StrongFill*`), and the status glyphs `SystemFillSuccess`, `SystemFillCaution`, `SystemFillCritical` | The window text color |
| Those with `Disabled` in their name (`TextDisabled`, `ControlStrongStrokeDisabled`, `ControlStrongFillDisabled`, `TextOnAccentDisabled`) | The gray text color |
| Text on the accent (`TextOnAccentPrimary`, `TextOnAccentSecondary`) | The highlight text color |
| `FocusStrokeInner` | The window color, then the window text color as every stroke brush that ended in the window color: a solid focus ring |
| Every other fill and surface, the status backgrounds and `AccentDisabled` and `ControlFillDisabled` among them | The window color, opaque |
| `SmokeFill` | The window color with its own transparency |
| `FlyoutShadow` | Transparent: a popup has no shadow, its frame sets it apart |

So in high contrast a selection shows by its frame or pill and its text, not by a tint; a disabled accent fill is the
window color with gray text on it.

## 🪟 Popups and surfaces

- **Drop-downs and menus.** The drop-downs of a combo box and a date picker, menus, submenus, context menus, the tool
  bar's overflow, a split button's drop-down and a popover are flyouts: `FlyoutBackground`, a 1 px
  `SurfaceStrokeFlyout` frame and corners of 8 (`AtcApps.Fluent.CornerRadius.Overlay`), with the content clipped to
  them.
- **Tooltips.** Corners of 4, `FlyoutBackground`, `SurfaceStrokeFlyout` and `TextPrimary`, padding `9,6,9,8`.
- **Shadow.** These popups draw a soft shadow themselves, below and around the surface (a blur of 16, moved down by
  4), in `AtcApps.Colors.Fluent.FlyoutShadow`; in high contrast it is transparent and the frame alone sets the popup
  apart. They have no WPF drop shadow (`HasDropShadow` is off on context menus and tooltips), and Windows draws neither
  a shadow nor round corners around them: each can be see-through, which makes it a layered window that Windows does
  not round or shade.
- **Placement.** The room for the shadow (`AtcApps.Fluent.Margin.FlyoutShadow`) is a margin on the popup's child, and
  on a context menu and a tooltip their own `Margin`. WPF lines up the surface, not the margin, with the target: a
  drop-down starts at its combo box's edge (right to left too) and flips above it near the bottom of the screen, a
  context menu and a tooltip open where they did, and an app's `HorizontalOffset` and `VerticalOffset` work as before.
  A context menu or tooltip given a `Margin` of the app's own has no room for its shadow.
- **Atc's flyout panel** (`Flyout` in Atc.Wpf.Components) is square on the side it is docked to and has corners of 8 on
  its open side (8 all round when centred), while its `CornerRadius` is the default `0`; corners an app gives it win. A
  modal flyout lays `SmokeFill` over its host at `OverlayOpacity`.
- **Toasts** are flyout surfaces with corners of 8 and a shadow; a card has one shadow under an opaque base.

## 📝 Notes

### What stays Classic

- **The Hero splash look.** Card, Side and Minimal have a Fluent version; Hero, a picture that fills the splash, keeps
  its Classic look and bar.
- **DockPanelPro's dock guides** are made in code with Classic brushes (`AtcApps.Brushes.Accent`, `ThemeBackground`,
  `Gray8`). Its splitters are also made in code: a focused splitter shows the `SplitterBackground` the Fluent style
  sets (`ControlStrongFillDefault`), but the hover and drag brushes the style sets on `DockPanelProHelper` are not read
  by the code, so they have no effect.
- **Controls without a Fluent file:** `Rating`, `Avatar` and `LoadingIndicator` (which draws in the accent) keep their
  Classic look.
- **Chromeless buttons** (`AtcApps.Styles.Button.Chromeless`, and the Chromeless `ImageButton` styles) keep the Classic
  behavior: no frame, the content dims until the mouse is over it.
- **The default styles in the libraries' theme dictionaries** (`Flyout`, `FlyoutHost`, `SplashView` in Atc.Wpf.Components'
  `Themes/Generic.xaml`) are Classic: an app that merges no Atc styles gets the Classic look.

### What differs

Where the Fluent look differs from the Classic look, or from the controls of Windows 11 itself:

- **`Popover.ShowArrow`** has no effect in the Fluent look: a Fluent flyout has no arrow.
- **High contrast:** skeleton placeholders fade into the window (as the Classic ones do), and an overlay, a busy overlay
  and a modal flyout show no dimming there (the smoke is the window color); the busy card's frame shows.
- **The accent on a default button** (`IsDefault`) and **on a checked toggle button** is in the implicit `Button` and
  `ToggleButton` styles. A button with a keyed style (`AtcApps.Styles.Button`, a Bootstrap style) keeps that style's
  colors and gets no accent.
- **Data grids** have no alternating rows by default; with `atc:ItemHelper.DisableAlternatingRowColoring="False"` the
  stripes are `SubtleFillTertiary`. A selected row is an accent fill with text on the accent, not the pill of a list.
- **Lists, trees and menus** are dense: an item is 32 high. A tree item has no focus ring: a WPF tree selects the item
  that has the focus, so its selection pill shows the focus.
- **Check boxes and radio buttons** have no height of 32, so they fit data grid cells, tool bars and check lists; they
  are shorter than Windows 11's.
- **A text box with `BorderThickness="0"`** has no focus underline and no least height, so a text box inside another
  control (a number box, a date picker, an editable combo box) stays plain and its host draws the frame.
- **A toggle switch** keeps the half-second slide of its Classic knob.
- **The geometry keys `DownArrow`, `UpArrow`, `RightArrow` and `Checkmark`** are open lines the Fluent menu templates
  stroke; an app that fills them in its own template gets a wedge.
- **Scroll bars** keep their place beside the content (not over it), and their thin thumb always shows.
- **Tooltips** have no largest width and no text style of their own, as in the Classic look: a validation tooltip
  shows its message as it is.
- **Menus, context menus and tool bars** use Segoe UI Variable at 14, not the menu font family and size set in Windows;
  the font style and weight still come from Windows.
- **The status bar** is a neutral layer with a divider on top, not the accent.
- **The placeholder of an input** is always `TextSecondary`; the input's own `Foreground` does not tint it.
- **A tool bar** gets a "More" button for the items that don't fit, with a flyout of them.
- **A breadcrumb** draws its default `/` separator as a chevron; other separators stay text.
- **The splash** finds the app's look once, on the app's thread, from `Application.Resources` (`GetLook`): an app that
  merges the Fluent dictionaries only into a window gets the Classic splash, and `SplashOptions.LookSource` wins over
  both looks. See [SplashWindow](../../Atc.Wpf.Components/Progressing/SplashWindow_Readme.md).
- **A dialog box derived from `NiceDialogBox`** takes the Fluent dialog style in `OnInitialized`; a class that
  overrides `OnInitialized` without calling the base method doesn't get it. See
  [NiceDialogBox](../Themes/Dialogs/NiceDialogBox_Readme.md).

### No copied templates

No template XAML was copied from WPF's Fluent theme or WinUI: the Fluent styles are Atc's own templates with Fluent's
shapes, sizes and colors. Only the color values follow the WinUI palette (MIT license).

## 🔗 Related

- **[Theming](../../../docs/Theming/@Readme.md)** - themes, accents, high contrast and the text styles
- **[NiceDialogBox](../Themes/Dialogs/NiceDialogBox_Readme.md)**, **[DialogHeader](../Controls/DialogHeader_Readme.md)** and **[DialogFooter](../Controls/DialogFooter_Readme.md)** - the dialog parts in each look
- **[DialogBoxButtonBar](../../Atc.Wpf.Forms/Dialogs/DialogBoxButtonBar_Readme.md)** - the button bar of Atc's dialog boxes in each look
- **[SplashWindow](../../Atc.Wpf.Components/Progressing/SplashWindow_Readme.md)** - the splash's looks in each look
- **[Atc.Wpf.Testing](../../Atc.Wpf.Testing/Readme.md)** - `OffScreenHostOptions.Look`
- **[SampleExplorer](../../Atc.Wpf.Controls.Sample/SampleExplorer_Readme.md)** - the sample shell and its "Fluent look" check box

## 🎮 Sample Application

Run the Atc.Wpf.Sample application and tick **Fluent look** beside the theme selectors of the sample explorer: the
whole app, every sample included, switches to the Fluent look; clear it for the Classic look.
