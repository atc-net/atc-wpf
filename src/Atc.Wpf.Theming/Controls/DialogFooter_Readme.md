# 🔘 DialogFooter

The button footer of a dialog box: a bar in the theme's second background with an accent line on top and the buttons in a centered row.

## 🔍 Overview

`DialogFooter` replaces the `Border` + `StackPanel` that every dialog repeats for its buttons. Put the buttons inside it as children; it spaces them evenly, skips collapsed ones (so hiding a button never leaves a gap), and gives buttons that do not size themselves a common minimum width and padding. The buttons keep their own (implicit theme) style.

The attached property `DialogFooter.DialogResult` closes the dialog when a button is clicked, so a plain OK button needs no code-behind.

Buttons can show an icon before their text (`DialogFooter.ButtonIcon`). Whether they do is the consumer's choice: text only (the default) or Icon + Text, per footer, per window or for the whole application.

## 📍 Namespace

```csharp
using Atc.Wpf.Theming.Controls;
```

In XAML it is in the `atc` namespace (`xmlns:atc="https://github.com/atc-net/atc-wpf/tree/main/schemas"`).

## 🚀 Usage

### OK and Cancel

```xml
<DockPanel>
    <atc:DialogHeader DockPanel.Dock="Top" Title="Hub connection" />

    <atc:DialogFooter DockPanel.Dock="Bottom">
        <Button
            atc:DialogFooter.DialogResult="True"
            Content="OK"
            IsDefault="True" />
        <Button Content="Cancel" IsCancel="True" />
    </atc:DialogFooter>

    <local:HubConnectionView Margin="20" />
</DockPanel>
```

OK closes the dialog with `true`; Cancel (and Esc) with `false` through WPF's own `IsCancel`.

### Commands and hidden buttons

```xml
<atc:DialogFooter DockPanel.Dock="Bottom">
    <Button
        Command="{Binding CheckCommand}"
        Content="Check again"
        Visibility="{Binding CanCheckAgain, Converter={x:Static atcValueConverters:BoolToVisibilityVisibleValueConverter.Instance}}" />
    <Button
        Command="{Binding ApplyUpdateCommand}"
        Content="Download installer"
        IsDefault="True" />
    <Button Content="Close" IsCancel="True" />
</atc:DialogFooter>
```

### A button bar or other content

Any element can be a child; `DialogBoxButtonBar` from `Atc.Wpf.Forms` sits in it as it is:

```xml
<atc:DialogFooter DockPanel.Dock="Bottom">
    <formsDialogs:DialogBoxButtonBar ButtonClicked="OnButtonClicked" Settings="{Binding Settings}" />
</atc:DialogFooter>
```

### Button icons: text only or Icon + Text

Give each button an icon with `DialogFooter.ButtonIcon`; `DialogButtonIcons` has one for the common buttons, in the style of the built-in icons (any 24 × 24 outline geometry works, e.g. `atc:ActionIcons.Edit`). The icon is drawn in the button's text colour, so it follows hover, disabled and dark mode, and keeps its direction right to left. The button's `Content` stays its text, so automation names and tests that read it are unchanged.

```xml
<atc:DialogFooter DockPanel.Dock="Bottom" ShowButtonIcons="True">
    <Button
        atc:DialogFooter.ButtonIcon="{x:Static atc:DialogButtonIcons.Ok}"
        atc:DialogFooter.DialogResult="True"
        Content="OK"
        IsDefault="True" />
    <Button
        atc:DialogFooter.ButtonIcon="{x:Static atc:DialogButtonIcons.Cancel}"
        Content="Cancel"
        IsCancel="True" />
</atc:DialogFooter>
```

Where the choice is made:

| Scope | How |
|-------|-----|
| The whole application | `DialogFooter.DefaultShowButtonIcons = true;` at start-up: every footer (and every in-window dialog) starts with icons, including all the dialogs of the Atc libraries |
| One footer | `ShowButtonIcons="True"` or `"False"` on the footer; wins over the default |
| A window or any part of it | `atc:DialogFooter.ShowButtonIcons="True"` on the element: the value is inherited by the buttons in it |
| One `DialogBoxSettings` dialog | `settings.ShowButtonIcons = true` (or `false`); `null` follows the footer |

The dialogs of the libraries already have their icons: OK/Yes ✓, No ✕, Cancel ⊘, Close ✕ (Info, Question, Input, InputForm, color/font picker and settings dialogs, About, Check for updates with Check again ↻ and Download ⤓).

| `DialogButtonIcons` | Icon |
|---------------------|------|
| `Ok`, `Yes` | Check mark |
| `No`, `Close` | Cross |
| `Cancel` | Crossed-out circle |
| `Apply` | Check mark in a circle |
| `Save` | Floppy disk |
| `Delete` | Trash can |
| `Retry` | Circular arrow (Retry, Refresh, Check again) |
| `Download` | Arrow down to a line |
| `Copy` | Two sheets |
| `Help` | Question mark in a circle |

### Aligned right with more space

```xml
<atc:DialogFooter HorizontalContentAlignment="Right" Spacing="20">
    <Button Content="Apply" />
    <Button Content="Close" IsCancel="True" />
</atc:DialogFooter>
```

### Buttons that share the width

In the Fluent look, with `HorizontalContentAlignment="Stretch"`, the visible children share the footer's width evenly,
`Spacing` apart, as the buttons of a Windows 11 content dialog do. A lone button takes the end half (the left half right
to left), and a lone child that is no button, such as a button bar, gets the whole width and keeps its own alignment in
it. Collapsed children take no share.

```xml
<atc:DialogFooter DockPanel.Dock="Bottom" HorizontalContentAlignment="Stretch">
    <Button atc:DialogFooter.DialogResult="True" Content="Save" IsDefault="True" />
    <Button Content="Cancel" IsCancel="True" />
</atc:DialogFooter>
```

The Fluent look sets `Stretch`. In the Classic look the default is `Center`, and the buttons keep their own widths: a
footer stretched there places them as `Left` does. The footer finds the look as `AtcLooks.FindLook` does, and measures
its buttons anew when `AtcLooks.Apply` switches the look.

### In the Fluent look

In the Fluent look (see [AtcLooks](../Theming/AtcLooks_Readme.md)) the footer is the command space of a Windows 11
content dialog: no accent line, the buttons sharing the width, and a default button with the accent of the Fluent
button style. Its style sets:

| Property | Fluent | Classic |
|----------|--------|---------|
| `Background` | `AtcApps.Brushes.Fluent.SolidBackgroundBase` | `ThemeBackground1` |
| `BorderBrush` / `BorderThickness` | `AtcApps.Brushes.Fluent.CardStrokeDefault` / `0,1,0,0` | `Accent` / `0,1,0,0` |
| `HorizontalContentAlignment` | `Stretch` | `Center` |
| `Spacing` | `8` | `10` |
| `ButtonPadding` | `11,5,11,6` | `12,0` |
| `Padding` | `24` | `15,8` |
| `MinHeight` | `0` | `50` |

A value the app sets on the footer wins in both looks.

## ⚙️ Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Spacing` | `double` | `10` | Space between the visible children |
| `ButtonMinWidth` | `double` | `90` | `MinWidth` for buttons that set neither their own `MinWidth` nor `Width` |
| `ButtonPadding` | `Thickness` | `12,0` | `Padding` for buttons that do not set their own |
| `HorizontalContentAlignment` | `HorizontalAlignment` | `Center` | Where the row of buttons sits; in the Fluent look `Stretch` (its default) shares the width evenly, in the Classic look it places the buttons as `Left` does |
| `MinHeight` | `double` | `50` | Height of the bar |
| `Padding` | `Thickness` | `15,8` | Space around the row |
| `Background` / `BorderBrush` / `BorderThickness` | | `ThemeBackground1` / `Accent` / `0,1,0,0` | The bar and its accent line |
| `ShowButtonIcons` | `bool` | `DialogFooter.DefaultShowButtonIcons` | Whether buttons with a `ButtonIcon` show it before their text; inherited by the elements in the footer |
| `DialogFooter.DefaultShowButtonIcons` (static) | `bool` | `false` | The value every new footer (and in-window dialog) starts with; set it once for the whole application |
| `DialogFooter.DialogResult` (attached) | `bool?` | `null` | On a button: the result the dialog window closes with when it is clicked |
| `DialogFooter.ButtonIcon` (attached) | `Geometry?` | `null` | On a button: the icon before its text when icons are shown |
| `DialogFooter.ShowButtonIcons` (attached) | `bool` | `false` | On any element: Icon + Text or text only for the buttons in it (inherited) |

## 📝 Notes

- `DialogFooter.DialogResult` closes the dialog after every `Click` handler has run, so a handler (in any order) can mark the click handled to keep it open, e.g. when validation fails
- It does nothing when the button has a `Command` (the command decides whether the dialog closes), or when the window was not shown with `ShowDialog()`
- A button with its own `ContentTemplate` keeps it and shows no icon; `ButtonIcon` puts a template on buttons that have none
- The footer is not a tab stop; Tab moves straight between its buttons
- To UI Automation (screen readers, UI tests) the footer is a group, and each button in it is a button with its own name and invoke pattern, not an item of a list
- `ButtonMinWidth` and `ButtonPadding` are applied only to `Button` children whose values come from a style or the default, never over a value set on the button

## 🔗 Related Controls

- **DialogHeader** - The matching header with icon, title and subtitle
- **NiceDialogBox** - The themed dialog window
- **DialogBoxButtonBar** - The settings-driven Yes/No/Cancel button row of the `Atc.Wpf.Components` dialogs; its buttons get their icons from `DialogBoxSettings`

## 🎮 Sample Application

See the sample under **Wpf.Theming > Window > DialogFooter**.
