# 🧩 Markup Extensions

Markup extensions for XAML: an enum as the items of a `ComboBox` in the app's language, several styles on one element, and a base class for your own extension whose value changes after the XAML has loaded.

## 📍 Namespace

```csharp
using Atc.Wpf.MarkupExtensions;
```

```xml
xmlns:atc="https://github.com/atc-net/atc-wpf/tree/main/schemas"
```

`Atc.Wpf.MarkupExtensions` is in the `atc` XAML namespace. `ManagedMarkupExtension` and `MarkupExtensionManager` are in `System.Windows.Markup`.

## 📋 Enum items

`EnumToArrayBindingSource` and `EnumToKeyValueBindingSource` turn an enum into the items of a selector. The texts come from each value's `[LocalizedDescription]` or `[Description]`, or its name, in the app's language (`CultureManager.UiCulture`), and the list is made again in the new language when it switches.

```xml
<!-- The texts as a list -->
<ComboBox ItemsSource="{Binding Source={atc:EnumToArrayBindingSource {x:Type local:Direction}}}" />

<!-- Keys and texts: the selector shows the text and selects the key -->
<ComboBox
    DisplayMemberPath="Value"
    ItemsSource="{Binding Source={atc:EnumToKeyValueBindingSource {x:Type local:Direction}, PleaseSelect}}"
    SelectedValue="{Binding Direction}"
    SelectedValuePath="Key" />

<!-- The same settings by name -->
<ComboBox
    DisplayMemberPath="Value"
    ItemsSource="{Binding Source={atc:EnumToKeyValueBindingSource EnumType={x:Type local:Direction}, KeyAsString=True, SortDirectionType=Ascending}}"
    SelectedValuePath="Key" />
```

| Setting | Type | Default | Description |
|---|---|---|---|
| `EnumType` | `Type` | | The enum, or a nullable enum; another type throws. The first value given by position |
| `FirstItemType` | `DropDownFirstItemType` | `None` | A first item before the values: `Blank`, `PleaseSelect` or `IncludeAll`, in the app's language |
| `IncludeDefault` | `bool` | `false` | Lists the enum's default (0) value too |
| `UseDescriptionAttribute` | `bool` | `true` | The texts from `[LocalizedDescription]` / `[Description]`; `false` for the names |
| `SortDirectionType` | `SortDirectionType` | `None` | `Ascending` or `Descending` sorts the values by their text (ordinal); the first item stays first |
| `KeyAsString` | `bool` | `false` | `EnumToKeyValueBindingSource` only: the keys as the names instead of the values. Set it by name |

### Notes

- By position the settings come in the order of the table: `{atc:EnumToKeyValueBindingSource {x:Type local:Direction}, IncludeAll, False, True, Descending}`.
- The list follows a switch of the language as the source of a binding (`{Binding Source={atc:...}}`), on a property and in a style setter. `ProvideValue` called in code gives the list once, in the current language.
- For a nullable enum, `EnumToArrayBindingSource`'s first item is `null`, for "no value".
- `EnumValues` makes a list of enum values for a converter's `ConverterParameter`; see [Value Converters](../ValueConverters/@Readme.md).

## 🎨 MultiStyle

`MultiStyle` merges several styles, given by their resource keys separated by spaces, into one style for the element. A `.` stands for the default style of the element's type.

```xml
<Button Content="Save" Style="{atc:MultiStyle . LargeButtonStyle AccentButtonStyle}" />
```

### Notes

- The styles are merged in the order given, with their `BasedOn` styles first, so a later style's setter wins. Setters, triggers and resources are merged.
- The keys are looked up once, as `StaticResource` does: the styles must be defined before the element, a missing key fails as `StaticResource` does, and a later change of the resources is not followed.
- A key whose resource is not a `Style` is skipped.

## 🔄 ManagedMarkupExtension

The base class of a markup extension whose value can change after the XAML has loaded, such as Atc's `{atcTranslation:Resx ...}`, which shows a text in the new language when the language switches. A `MarkupExtensionManager` keeps the extensions in use; `UpdateAllTargets()` writes the value again to every element that uses one.

```csharp
public sealed class LengthUnitExtension : ManagedMarkupExtension
{
    private static readonly MarkupExtensionManager Manager = new(cleanupInterval: 40);
    private static bool useInches;

    public LengthUnitExtension()
        : base(Manager)
    {
    }

    public static bool UseInches
    {
        get => useInches;
        set
        {
            useInches = value;
            Manager.UpdateAllTargets();
        }
    }

    protected override object GetValue()
        => UseInches ? "in" : "mm";
}
```

```xml
<TextBlock Text="{local:LengthUnit}" />
```

| Member | Description |
|---|---|
| `GetValue()` | Gives the value for the target property; called when the XAML loads and on every update |
| `UpdateTarget()` | Writes the value again to this extension's targets |
| `TargetPropertyType` | The type of the property the extension is set on, to give a value of the right type |
| `IsInDesignMode` | Whether a target is in the designer |
| `IsTargetAlive` | Whether a target is still alive; the manager drops the extension once none is |
| `MarkupExtensionManager(cleanupInterval)` | The manager; it drops the extensions whose targets are collected after every `cleanupInterval` new extensions |
| `MarkupExtensionManager.UpdateAllTargets()` | Writes the value again to the targets of every extension in use |
| `MarkupExtensionManager.CleanupInactiveExtensions()` | Drops the extensions whose targets are collected now, such as before `GC.Collect` in a leak test |

### Notes

- The targets are held by weak references, so an element that uses the extension can be collected.
- `UpdateAllTargets()` can be called from any thread: each target is written on its own UI thread (posted when it is another thread), and a target whose dispatcher is shutting down is skipped.
- An extension in a template gains a target each time the template is used.

## 🔗 Related

- **Translation** - `ResxExtension`, `UiCultureExtension` and the app's language: [Translation/@Readme.md](../Translation/@Readme.md)
- **Value converters** - `EnumValues` with the enum converters: [ValueConverters/@Readme.md](../ValueConverters/@Readme.md)
- **LabelComboBox** - `EnumToKeyValueBindingSource` as the items of a form field: [LabelComboBox_Readme.md](../../Atc.Wpf.Forms/LabelComboBox_Readme.md)

## 🎮 Sample Application

`Wpf` > `Markup` > `EnumBinding` in the sample app shows the enum binding sources.