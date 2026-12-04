# 🔘 DialogFooter

The button footer of a dialog box: a bar in the theme's second background with an accent line on top and the buttons in a centered row.

## 🔍 Overview

`DialogFooter` replaces the `Border` + `StackPanel` that every dialog repeats for its buttons. Put the buttons inside it as children; it spaces them evenly, skips collapsed ones (so hiding a button never leaves a gap), and gives buttons that do not size themselves a common minimum width and padding. The buttons keep their own (implicit theme) style.

The attached property `DialogFooter.DialogResult` closes the dialog when a button is clicked, so a plain OK button needs no code-behind.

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

### Aligned right with more space

```xml
<atc:DialogFooter HorizontalContentAlignment="Right" Spacing="20">
    <Button Content="Apply" />
    <Button Content="Close" IsCancel="True" />
</atc:DialogFooter>
```

## ⚙️ Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Spacing` | `double` | `10` | Space between the visible children |
| `ButtonMinWidth` | `double` | `90` | `MinWidth` for buttons that set neither their own `MinWidth` nor `Width` |
| `ButtonPadding` | `Thickness` | `12,0` | `Padding` for buttons that do not set their own |
| `HorizontalContentAlignment` | `HorizontalAlignment` | `Center` | Where the row of buttons sits |
| `MinHeight` | `double` | `50` | Height of the bar |
| `Padding` | `Thickness` | `15,8` | Space around the row |
| `Background` / `BorderBrush` / `BorderThickness` | | `ThemeBackground1` / `Accent` / `0,1,0,0` | The bar and its accent line |
| `DialogFooter.DialogResult` (attached) | `bool?` | `null` | On a button: the result the dialog window closes with when it is clicked |

## 📝 Notes

- `DialogFooter.DialogResult` closes the dialog after every `Click` handler has run, so a handler (in any order) can mark the click handled to keep it open, e.g. when validation fails
- It does nothing when the button has a `Command` (the command decides whether the dialog closes), or when the window was not shown with `ShowDialog()`
- The footer is not a tab stop; Tab moves straight between its buttons
- `ButtonMinWidth` and `ButtonPadding` are applied only to `Button` children whose values come from a style or the default, never over a value set on the button

## 🔗 Related Controls

- **DialogHeader** - The matching header with icon, title and subtitle
- **NiceDialogBox** - The themed dialog window
- **DialogBoxButtonBar** - The settings-driven Yes/No/Cancel button row of the `Atc.Wpf.Components` dialogs

## 🎮 Sample Application

See the sample under **Wpf.Theming > Window > DialogFooter**.
