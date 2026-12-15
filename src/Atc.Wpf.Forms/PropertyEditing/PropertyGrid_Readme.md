# 🗂️ PropertyGrid

A control for displaying and editing the public properties of any object, grouped by category.

## 🔍 Overview

`PropertyGrid` reflects over the public instance properties of `SelectedObject` and builds an editor row for each one. Properties are grouped into collapsible categories, labeled with a friendly display name, and edited with a type-specific editor (text box, numeric box, check box, enum drop-down, date picker, color picker, and so on).

Standard attributes control what is shown and how: `[Display]` (name, description, group, order, hidden; in the app's language with a `ResourceType`), `[Category]`, `[DisplayName]`, `[Description]`, `[ReadOnly]` and `[Browsable(false)]`. Nested objects are expanded up to `MaxNestedDepth` levels. If the selected object implements `INotifyPropertyChanged`, rows refresh automatically when properties change (a change with an empty property name refreshes every row). The grid listens weakly, so a long-lived view model doesn't keep a closed grid alive.

## 📍 Namespace

```csharp
using Atc.Wpf.Forms.PropertyEditing;
```

```xml
xmlns:propertyEditing="clr-namespace:Atc.Wpf.Forms.PropertyEditing;assembly=Atc.Wpf.Forms"
```

## 🚀 Usage

### Basic Example

```xml
<propertyEditing:PropertyGrid SelectedObject="{Binding Settings}" />
```

### Decorate the Model

```csharp
public sealed class ServerSettings : ObservableObject
{
    [Category("Connection")]
    [DisplayName("Host name")]
    [Description("The server host name or IP address.")]
    public string Host { get; set; } = "localhost";

    [Category("Connection")]
    public int Port { get; set; } = 443;

    [Category("Info")]
    [ReadOnly(true)]
    public string Version { get; set; } = "1.0";

    [Browsable(false)]
    public string InternalKey { get; set; } = string.Empty;
}
```

### Read-Only, Flat and Unsorted

```xml
<propertyEditing:PropertyGrid
    IsReadOnly="True"
    ShowCategories="False"
    ShowDescriptions="False"
    SortMode="NoSort"
    SelectedObject="{Binding Settings}" />
```

### Custom Editors

```csharp
// Register an editor for all properties of a given type
propertyGrid.RegisterEditor(new MyPointPropertyEditor());

// Or pin an editor to a single property
[PropertyGridEditor(typeof(MyPointPropertyEditor))]
public Point Location { get; set; }
```

A registered editor whose `CanEdit` returns `true` is used before the built-in editors when its `Priority` is 0 (the default) or more. A negative `Priority` makes it a fallback: the built-in editors (`Priority` 100) win over it, and it wins over the built-in nested-object editor (-100). `CanEdit` also gets the property's attributes, so an editor can take only the properties with, say, `[DataType(DataType.MultilineText)]`.

### Refresh Without INotifyPropertyChanged

```csharp
propertyGrid.Refresh();
```

## ⚙️ Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `SelectedObject` | `object?` | `null` | The object whose properties are shown. Changing it rebuilds the grid |
| `ShowCategories` | `bool` | `true` | Group properties into collapsible category expanders |
| `ShowDescriptions` | `bool` | `true` | Show the description panel for the focused property |
| `IsReadOnly` | `bool` | `false` | Disables every editor. The editors follow it in place, and a property that is read-only on its own stays disabled when it is turned off |
| `SortMode` | `PropertySortMode` | `Categorized` | How properties and categories are ordered (see below) |
| `DefaultCategoryName` | `string` | `Misc` | Category name used for all properties when `ShowCategories` is `false`. Not set, it is shown in the app's language (Misc, Diverse, Sonstiges), as is the category of properties without `[Category]` |
| `MaxNestedDepth` | `int` | `3` | Maximum depth for expanding nested objects. Changed after the object is shown, the grid is made again, keeping what was opened and folded |
| `FilterText` | `string` | `""` | Shows only the rows whose display name or property name holds the text (any case), and hides categories left empty. Kept when `SelectedObject` changes |
| `ShowSearchBox` | `bool` | `false` | Shows a search box above the properties, bound to `FilterText` |
| `Categories` | `ObservableCollection<PropertyGridCategory>` | empty | Read-only (CLR). The categories built for the current object |

### PropertySortMode

| Value | Description |
|-------|-------------|
| `Categorized` | Categories sorted by the name shown, in the app's language; properties by `[Display(Order)]`, then by display name |
| `Alphabetical` | Properties sorted by display name, categories kept in first-seen order |
| `NoSort` | Properties by `[Display(Order)]`, the rest in declaration order; categories in first-seen order |

## 🛠️ Methods

| Method | Description |
|--------|-------------|
| `Refresh()` | Re-reads all property values from `SelectedObject`. Use it when the object does not implement `INotifyPropertyChanged` |
| `RegisterEditor(IPropertyGridEditor editor)` | Adds a custom editor. A registered editor whose `CanEdit` returns `true` wins over the built-in editors when its `Priority` is 0 or more, and is a fallback below them when it is negative; between registered editors the highest `Priority` wins, and the one registered last wins a tie |

## 🧩 Built-in Editors

| Editor | Property Types |
|--------|----------------|
| `BooleanPropertyEditor` | `bool` |
| `StringPropertyEditor` | `string` |
| `IntegerPropertyEditor` | `int`, `uint`, `long`, `ulong`, `short`, `ushort`, `byte`, `sbyte` |
| `DecimalPropertyEditor` | `decimal`, `double`, `float` |
| `EnumPropertyEditor` | Enums |
| `DateTimePropertyEditor` | `DateTime`, `DateOnly`, `DateTimeOffset`. The date picker changes the date only: the time of day, the `DateTime.Kind` and the offset are kept |
| `TimeOnlyPropertyEditor` | `TimeOnly` (`HH:mm:ss`) and `TimeSpan` (`[-][d.]hh:mm:ss`), with fractions of a second when there are any. Only a text the user changed is written back; clearing a nullable property sets it to `null` |
| `ColorPropertyEditor` | `Color` |
| `BrushPropertyEditor` | `SolidColorBrush` |
| `ThicknessPropertyEditor` | `Thickness` |
| `FileInfoPropertyEditor` | `FileInfo` |
| `DirectoryInfoPropertyEditor` | `DirectoryInfo` |
| `NestedObjectPropertyEditor` | Nested objects |

## 🏷️ Supported Attributes

| Attribute | Effect |
|-----------|--------|
| `[Display(Name = ...)]` | Label text, in the app's language with a `ResourceType` |
| `[Display(Description = ...)]` | Text shown in the description panel and as tooltip, before `[Description]` |
| `[Display(GroupName = ...)]` | Category the property is grouped under, shown in the app's language; before `[Category]` |
| `[Display(Order = ...)]` | Order within its category (`Categorized` and `NoSort`); properties without it come after |
| `[Display(AutoGenerateField = false)]` | Hide the property |
| `[Category("...")]` | Category the property is grouped under (default `Misc`) |
| `[DisplayName("...")]` | Label text when there is no `Display.Name` (default: the property name split from Pascal case) |
| `[Description("...")]` | Text shown in the description panel and as tooltip |
| `[ReadOnly(true)]` | Show the property as read-only |
| `[Browsable(false)]` | Hide the property |
| `[IgnoreDisplay]` (from Atc) | Hide the property |
| `[PropertyGridEditor(typeof(...))]` | Use a specific `IPropertyGridEditor` for the property |

## 📝 Notes

- Properties without a setter are treated as read-only
- Write-only properties and indexers are not shown
- Properties with no matching editor are shown as italic, grayed-out text (`ToString()` or `(null)`)
- Nested objects are not expanded for primitives, enums, strings, `decimal`, date/time types, `Guid`, `Color`, `Thickness`, brushes, file system types, arrays or collections
- `IsReadOnly` disables every editor, not only those that derive from `Control`. A nested object's own editor, which shows its type and opens it, stays on
- Changing `ShowCategories`, `SortMode` or `DefaultCategoryName` sorts and groups the rows again and moves them into place: their editors are kept, and so is what was folded. Only a new `SelectedObject`, another `MaxNestedDepth` or a language switch make the grid again
- The rows of a nested object are built when it is first opened. Its items are read up front, so `Children` and the search see them while it is folded
- `IsExpanded` on a `PropertyGridCategory` or a `PropertyGridItem` is bound to its expander both ways: folding or opening one in code shows in the grid
- A property whose getter throws (a model that is not ready, a computed value, a WPF element's properties) is left out with a trace warning instead of failing the grid; one that starts throwing later keeps its last value on `Refresh`
- The `[Display]` attributes are read as generated forms read them (see the Forms readme, "A generated form's texts, order and groups"): a `ResourceType` is a class with a static `ResourceManager`, public or not, or with a static string property per key. Two group names with the same text in a language stay two categories
- A switch of the app's language (`CultureManager.UiCulture`) makes the grid again in the new language once the switch is over, also when it is made on another thread; `FilterText` is kept

## 🔗 Related Controls

- **LabelInputFormPanel** - Builds a labeled input form from a set of fields
- **LabelTextBox**, **LabelIntegerBox**, **LabelComboBox** - Individual labeled form fields

## 🎮 Sample Application

See the PropertyGrid sample in the Atc.Wpf.Sample application under **Wpf.Forms > PropertyEditing > PropertyGrid** for interactive examples.
