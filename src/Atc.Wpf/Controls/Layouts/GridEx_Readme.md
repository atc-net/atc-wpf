# 🔲 GridEx

An enhanced Grid control that supports string-based row and column definitions for cleaner, more concise XAML.

## 🔍 Overview

`GridEx` is an extension of the standard WPF `Grid` control that simplifies grid definitions by allowing you to specify rows and columns as comma-separated strings instead of verbose `RowDefinitions` and `ColumnDefinitions` collections. A size can carry a minimum, a maximum and a shared size group, and the grid has built-in spacing between cells.

Since .NET 10, WPF's own `Grid` also takes its sizes as a string (`ColumnDefinitions="*,Auto"`), but only the sizes: what `GridEx` adds is the options after a size and the spacing.

## 📍 Namespace

```csharp
using Atc.Wpf.Controls.Layouts;
```

## 🚀 Usage

### Basic Example

```xml
<atc:GridEx Rows="2*,1*,1*" Columns="2*,1*,1*">
    <Button Content="Button 1" />
    <Button Grid.Column="1" Content="Button 2" />
    <Button Grid.Column="2" Content="Button 3" />
    <Button Grid.Row="1" Content="Button 4" />
    <Button Grid.Row="1" Grid.Column="1" Content="Button 5" />
    <Button Grid.Row="1" Grid.Column="2" Content="Button 6" />
    <Button Grid.Row="2" Content="Button 7" />
    <Button Grid.Row="2" Grid.Column="1" Content="Button 8" />
    <Button Grid.Row="2" Grid.Column="2" Content="Button 9" />
</atc:GridEx>
```

### 🔄 Equivalent Standard Grid

The above is equivalent to this verbose standard Grid definition:

```xml
<Grid>
    <Grid.ColumnDefinitions>
        <ColumnDefinition Width="2*" />
        <ColumnDefinition Width="1*" />
        <ColumnDefinition Width="1*" />
    </Grid.ColumnDefinitions>
    <Grid.RowDefinitions>
        <RowDefinition Height="2*" />
        <RowDefinition Height="1*" />
        <RowDefinition Height="1*" />
    </Grid.RowDefinitions>

    <Button Content="Button 1" />
    <Button Grid.Column="1" Content="Button 2" />
    <!-- ... -->
</Grid>
```

> 💡 **Tip:** `ColumnDefinitions` and `RowDefinitions` are reduced to simple `Columns` and `Rows` string properties in GridEx!

### 📐 Sizing Options

```xml
<!-- Auto-sized rows with star columns -->
<atc:GridEx Rows="Auto,Auto,*" Columns="200,*">
    <!-- Form layout -->
</atc:GridEx>

<!-- Mixed sizing: pixels, auto, and proportional -->
<atc:GridEx Rows="50,Auto,2*,*" Columns="100,*,Auto">
    <!-- Complex layout -->
</atc:GridEx>
```

### 🧷 Minimum, Maximum and Shared Size Groups

Options go in square brackets after a size, separated by semicolons:

```xml
<!-- The middle column fills the rest, but never gets narrower than 240 -->
<atc:GridEx Columns="150,*[Min=240],260" />

<!-- A row between 100 and 400 high -->
<atc:GridEx Rows="Auto,*[Min=100; Max=400],Auto" />

<!-- Label columns that line up across grids (a list's item template, a form in parts) -->
<StackPanel Grid.IsSharedSizeScope="True">
    <atc:GridEx Columns="Auto[SharedSizeGroup=Label],*">
        <TextBlock Text="Name:" />
        <TextBox Grid.Column="1" />
    </atc:GridEx>
    <atc:GridEx Columns="Auto[SharedSizeGroup=Label],*">
        <TextBlock Text="A longer label:" />
        <TextBox Grid.Column="1" />
    </atc:GridEx>
</StackPanel>

<!-- Several options on one size -->
<atc:GridEx Columns="Auto[Min=22; SharedSizeGroup=IconColumn],13,*,30,Auto[SharedSizeGroup=GestureColumn],20" />
```

| Option | Sets on a column | Sets on a row | Value |
|--------|------------------|---------------|-------|
| `Min` | `MinWidth` | `MinHeight` | A length: `240`, `240.5`, `2.5cm`, `1in`, `12pt` |
| `Max` | `MaxWidth` | `MaxHeight` | A length, as `Min` |
| `SharedSizeGroup` | `SharedSizeGroup` | `SharedSizeGroup` | A name that starts with a letter or `_` |

- Option names are read in any case (`min`, `MIN`), and spaces around the parts are left out.
- Lengths are read in the invariant culture (`240.5`, also when the app runs in Danish), as the sizes are.
- A bad option (an unknown name, a value that isn't a length, a group name WPF refuses, no value) is left out with a trace warning, and the size still applies, so a typo never stops a window from loading.
- A shared size group needs `Grid.IsSharedSizeScope="True"` on an element around the grids, as with a plain `Grid`.

### 📏 Spacing Between Cells

```xml
<!-- Uniform spacing (10px between all cells) -->
<atc:GridEx Rows="Auto,Auto,Auto" Columns="*,*,*" Spacing="10">
    <Border Background="LightBlue" Padding="10"><TextBlock Text="[0,0]" /></Border>
    <Border Grid.Column="1" Background="LightGreen" Padding="10"><TextBlock Text="[0,1]" /></Border>
    <Border Grid.Column="2" Background="LightCoral" Padding="10"><TextBlock Text="[0,2]" /></Border>
    <Border Grid.Row="1" Background="LightYellow" Padding="10"><TextBlock Text="[1,0]" /></Border>
    <Border Grid.Row="1" Grid.Column="1" Background="LightPink" Padding="10"><TextBlock Text="[1,1]" /></Border>
    <Border Grid.Row="1" Grid.Column="2" Background="LightCyan" Padding="10"><TextBlock Text="[1,2]" /></Border>
</atc:GridEx>

<!-- Separate horizontal and vertical spacing -->
<atc:GridEx Rows="Auto,Auto" Columns="Auto,*" HorizontalSpacing="20" VerticalSpacing="8">
    <TextBlock Text="Label:" VerticalAlignment="Center" />
    <TextBox Grid.Column="1" />
    <TextBlock Grid.Row="1" Text="Value:" VerticalAlignment="Center" />
    <TextBox Grid.Row="1" Grid.Column="1" />
</atc:GridEx>
```

## ⚙️ Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Rows` | `string` | `null` | Comma-separated row heights. Supports: `Auto`, `*`, `2*`, `100` (pixels), each with options such as `*[Min=100; Max=400]` |
| `Columns` | `string` | `null` | Comma-separated column widths. Supports: `Auto`, `*`, `2*`, `100` (pixels), each with options such as `Auto[SharedSizeGroup=Label]` |
| `Spacing` | `double` | `NaN` | Uniform spacing between cells (sets both H & V) |
| `HorizontalSpacing` | `double` | `NaN` | Horizontal gap between columns |
| `VerticalSpacing` | `double` | `NaN` | Vertical gap between rows |

## 📋 Sizing Syntax

| Syntax | Description | Example |
|--------|-------------|---------|
| `Auto` | Size to content | `Rows="Auto,Auto"` |
| `*` | Fill remaining space | `Columns="*"` |
| `2*` | Proportional (2x of `*`) | `Rows="2*,1*"` |
| `100` | Fixed pixels | `Columns="200,*"` |
| `size[Min=..]` | A minimum width or height | `Columns="*[Min=240]"` |
| `size[Max=..]` | A maximum width or height | `Rows="*[Max=400]"` |
| `size[SharedSizeGroup=..]` | Same size as the definitions of that group in the scope | `Columns="Auto[SharedSizeGroup=Label],*"` |
| `size[a=..; b=..]` | Several options | `Rows="*[Min=100; Max=400]"` |

## 📝 Notes

- `Spacing` sets both `HorizontalSpacing` and `VerticalSpacing`
- Individual spacing values (`HorizontalSpacing`, `VerticalSpacing`) override unified `Spacing`
- Spacing is applied as margin to children, each gap split over the cells on both sides of it: a cell in column `i` of `n` gets a left margin of `spacing * i / n` and a right margin of `spacing * (n - i - span) / n` (rows likewise)
- So every gap between neighbouring cells is exactly the spacing, the outer edges get none, and equally sized tracks (`*,*`) give their content equal sizes; with weighted stars (`2*,*`) the content is only approximately proportional
- Spacing only applies if the child doesn't already have a margin set (locally, by a style or a binding)
- Without spacing, a measure leaves the children alone, so a `GridEx` measures like a plain `Grid`, also in control templates such as a scroll bar's
- The definitions are made again on every change of `Rows` or `Columns`, so options from an earlier value never linger
- Use a `Grid` with `RowDefinitions` / `ColumnDefinitions` when a definition needs a name or a binding (for example `MinHeight="{TemplateBinding MinHeight}"`)

## 🔗 Related Controls

- **AutoGrid** - Grid with automatic child positioning and spacing
- **UniformSpacingPanel** - Linear panel with uniform spacing
- **FlexPanel** - CSS Flexbox-style layouts

## 🎮 Sample Application

See the GridEx sample in the Atc.Wpf.Sample application under **Wpf > Controls > Layouts > GridEx** for interactive examples.
