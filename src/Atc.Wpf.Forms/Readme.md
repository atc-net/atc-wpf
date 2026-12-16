# Label Controls

Label controls provide a consistent way to display labeled input fields with validation, mandatory indicators, and other UI features.

## Table of Contents

- [Label Controls](#label-controls)
  - [Table of Contents](#table-of-contents)
  - [Overview](#overview)
  - [Common Features](#common-features)
    - [Clear button](#clear-button)
    - [A view model's validation](#a-view-models-validation)
    - [A generated form's texts, order and groups](#a-generated-forms-texts-order-and-groups)
  - [Quick Reference](#quick-reference)
  - [Text Input Controls](#text-input-controls)
    - [LabelTextBox](#labeltextbox)
      - [Features](#features)
      - [Properties](#properties)
      - [Usage Example](#usage-example)
    - [LabelPasswordBox](#labelpasswordbox)
      - [Features](#features-1)
      - [Properties](#properties-1)
      - [Usage Example](#usage-example-1)
  - [Number Input Controls](#number-input-controls)
    - [LabelIntegerBox](#labelintegerbox)
      - [Features](#features-2)
      - [Properties](#properties-2)
      - [Usage Example](#usage-example-2)
    - [LabelDecimalBox](#labeldecimalbox)
      - [Features](#features-3)
      - [Properties](#properties-3)
      - [Usage Example](#usage-example-3)
    - [LabelIntegerXyBox](#labelintegerxybox)
      - [Features](#features-4)
      - [Usage Example](#usage-example-4)
    - [LabelDecimalXyBox](#labeldecimalxybox)
      - [Features](#features-5)
      - [Usage Example](#usage-example-5)
    - [LabelPixelSizeBox](#labelpixelsizebox)
      - [Features](#features-6)
      - [Usage Example](#usage-example-6)
  - [Date and Time Controls](#date-and-time-controls)
    - [LabelDatePicker](#labeldatepicker)
      - [Features](#features-7)
      - [Usage Example](#usage-example-7)
    - [LabelTimePicker](#labeltimepicker)
      - [Features](#features-8)
      - [Usage Example](#usage-example-8)
    - [LabelDateTimePicker](#labeldatetimepicker)
      - [Features](#features-9)
      - [Usage Example](#usage-example-9)
  - [Selection Controls](#selection-controls)
    - [LabelCascaderComboBox](#labelcascadercombobox)
    - [LabelCheckBox](#labelcheckbox)
      - [Features](#features-10)
      - [Properties](#properties-4)
      - [Usage Example](#usage-example-10)
    - [LabelCheckListBox](#labelchecklistbox)
    - [LabelChipGroup](#labelchipgroup)
    - [LabelComboBox](#labelcombobox)
      - [Features](#features-11)
      - [Properties](#properties-5)
      - [Usage Example](#usage-example-11)
    - [LabelMultiColumnComboBox](#labelmulticolumncombobox)
    - [LabelMultiSelectComboBox](#labelmultiselectcombobox)
    - [LabelTokenBox](#labeltokenbox)
    - [LabelTreeSelectComboBox](#labeltreeselectcombobox)
    - [LabelToggleSwitch](#labeltoggleswitch)
      - [Features](#features-12)
      - [Usage Example](#usage-example-12)
  - [Selector Controls](#selector-controls)
    - [LabelAccentColorSelector](#labelaccentcolorselector)
      - [Features](#features-13)
      - [Usage Example](#usage-example-13)
    - [LabelCountrySelector](#labelcountryselector)
      - [Features](#features-14)
      - [Usage Example](#usage-example-14)
    - [LabelFontFamilySelector](#labelfontfamilyselector)
      - [Features](#features-15)
      - [Usage Example](#usage-example-15)
    - [LabelLanguageSelector](#labellanguageselector)
      - [Features](#features-16)
      - [Usage Example](#usage-example-16)
    - [LabelThemeSelector](#labelthemeselector)
      - [Features](#features-17)
      - [Usage Example](#usage-example-17)
    - [LabelThemeAndAccentColorSelectors](#labelthemeandaccentcolorselectors)
      - [Features](#features-18)
      - [Usage Example](#usage-example-18)
    - [LabelWellKnownColorSelector](#labelwellknowncolorselector)
      - [Features](#features-19)
      - [Usage Example](#usage-example-19)
  - [Picker Controls](#picker-controls)
    - [LabelColorPicker](#labelcolorpicker)
      - [Features](#features-20)
      - [Usage Example](#usage-example-20)
    - [LabelDirectoryPicker](#labeldirectorypicker)
      - [Features](#features-21)
      - [Usage Example](#usage-example-21)
    - [LabelFilePicker](#labelfilepicker)
      - [Features](#features-22)
      - [Usage Example](#usage-example-22)
  - [Slider Controls](#slider-controls)
    - [LabelSlider](#labelslider)
      - [Features](#features-23)
      - [Usage Example](#usage-example-23)
  - [Network and Endpoint Controls](#network-and-endpoint-controls)
    - [LabelEndpointBox](#labelendpointbox)
      - [Features](#features-24)
      - [Properties](#properties-6)
      - [Usage Example](#usage-example-24)
      - [Validation](#validation)
      - [Events](#events)
  - [Information Display Controls](#information-display-controls)
    - [LabelContent](#labelcontent)
      - [Features](#features-25)
      - [Usage Example](#usage-example-25)
    - [LabelTextInfo](#labeltextinfo)
      - [Features](#features-26)
      - [Usage Example](#usage-example-26)
  - [Base Controls](#base-controls)
  - [Forms Generated from a Model](#forms-generated-from-a-model)
    - [Type Mapping](#type-mapping)
    - [Multi-Select Properties](#multi-select-properties)
  - [Validation Behavior](#validation-behavior)
    - [Validation Implementation](#validation-implementation)
  - [Theming](#theming)
    - [Theme Support](#theme-support)
    - [Example Theme Configuration](#example-theme-configuration)
  - [Summary](#summary)

## Overview

All label controls inherit from `LabelControl` base class and follow a consistent pattern:

- Label text on the left (or top)
- Input control on the right (or bottom)
- Optional mandatory indicator (asterisk)
- Validation message display
- Information tooltip support

## Common Features

All label controls share these properties from `ILabelControl`:

| Property | Type | Description |
|----------|------|-------------|
| `LabelText` | `string` | The text to display in the label |
| `IsMandatory` | `bool` | Whether the field is required |
| `ShowAsteriskOnMandatory` | `bool` | Show asterisk (*) for mandatory fields |
| `MandatoryColor` | `Brush` | Color for the mandatory indicator |
| `ValidationText` | `string` | Validation error message to display |
| `ValidationColor` | `Brush` | Color for validation messages |
| `Identifier` | `string` | Unique identifier for the control |
| `GroupIdentifier` | `string` | Group identifier for related controls |
| `Orientation` | `Orientation` | Layout orientation (Horizontal/Vertical) |
| `HideAreas` | `LabelControlHideAreas` | Areas to hide (Label, Information, Validation) |

### Clear button

`ShowClearTextButton` puts an × in the input, as in `LabelTextBox`. It clears the text of the text boxes, the
selection of `LabelComboBox`, the selectors (country, language, font family, font size, well-known color) and
`LabelTimeZonePicker`, the date or time of the date and time pickers, the color of `LabelColorPicker` (to `null`), and
the number of the number boxes (an empty box is 0; the boxes with two numbers get an × each, and a click passes the cleared value on at once, while typed text waits for the focus to leave). `LabelFontPicker`'s ×
puts the font back to the default. A mandatory field shows its validation message after a clear. It is off by default,
except on the text boxes and the date and time pickers. The multi-select controls (`LabelCheckListBox`,
`LabelMultiSelectComboBox`, `LabelTokenBox`) have `ShowClearButton` instead.

The × is only offered when it would do something. It is hidden, with its place kept so nothing moves, while there is
nothing to clear: an empty text box, no selection or the "please select" / blank first item, no date, no color, a
number box at 0 (clearing gives 0), the default font, or a read-only or disabled field. The same goes for the
multi-select controls' "Clear" (shown only when an item is checked) and for the + and - of the number boxes, which are
disabled and dimmed at `Maximum` and `Minimum`.

### A view model's validation

A field bound to a view model that reports errors through `INotifyDataErrorInfo` shows them where it shows its own
rules' messages: in the message row, and as the red border of a text input. Every Atc.XamlToolkit `ViewModelBase`
is an `ObservableValidator`, so data annotations on its properties are enough. The same goes for a binding's validation
rules and for a value WPF can't convert (text in a box bound to a number). There is no red frame around the whole field
while its message row is shown. With the row hidden (`HideAreas` with `Validation`) the field draws WPF's red frame, the
only sign then, and a text input also gives the message as its tooltip. An app's own `Validation.ErrorTemplate` always
wins.

```csharp
public sealed class PersonViewModel : ViewModelBase
{
    private string name = string.Empty;

    public PersonViewModel()
        => InitializeValidation(validateOnPropertyChanged: true, validateAllPropertiesOnInit: false);

    [Required(ErrorMessage = "Enter a name.")]
    [MinLength(3, ErrorMessage = "At least 3 letters.")]
    public string Name
    {
        get => name;
        set
        {
            name = value;
            RaisePropertyChanged();
        }
    }
}
```

```xml
<atc:LabelTextBox
    LabelText="Name"
    Text="{Binding Path=Name, UpdateSourceTrigger=PropertyChanged}" />
```

| Property | Type | Description |
|----------|------|-------------|
| `DataErrorText` | `string` | Read-only. The first error message the field's bindings report; empty when there is none |
| `ActualValidationText` | `string` | Read-only. The message the field shows: its own rules' `ValidationText` when there is one, otherwise `DataErrorText` |

- The field's own message wins: a mandatory field left empty shows "Field is required", and the view model's message
  shows once the field's own rules pass. `ValidationText` stays the field's own rules' message.
- `IsValid()` is false while a binding reports an error, so `LabelControlsForm.IsValid()` and the input form dialog's
  OK refuse it. The lost-focus Valid/Invalid events still follow only the field's own rules.
- A view model's error never holds back the user's input: a date typed into `LabelDatePicker` still reaches the view
  model while the view model says it is wrong.
- Errors a view model clears all at once with one `ErrorsChanged` that names no property (as `ClearAllErrors` in
  Atc.XamlToolkit 4.3 does) leave the fields too. WPF's binding reads a property's errors again only for an event that
  names it, so the field reads them again itself; an edit not written back yet, a value WPF can't convert and a
  binding validation rule's message stay.
- `LabelCheckBox`, `LabelToggleSwitch`, `LabelTextInfo`, `LabelThemeSelector` and `LabelAccentColorSelector` show
  `DataErrorText` in their message row too.
- A field of your own, derived from `LabelControl` with a `LabelContent` as its content, shows the errors in that row
  as it is: the row shows the field's `DataErrorText` while the field's own message is empty. End its `IsValid()` with
  `&& !HasDataErrors` to count them too.

### A generated form's texts, order and groups

A form made with `ModelToLabelControlExtractor.Extract(model)` takes its texts, order and groups from the model's
attributes. Texts with a `ResourceType` are read in the app's language (`CultureManager.UiCulture`) and read again when
it changes, also when it changes on another thread. What the user typed stays.

| Attribute | What the form does with it |
|-----------|----------------------------|
| `[Display(Name = ...)]` | The field's label |
| `[Display(Prompt = ...)]` | The field's watermark |
| `[Display(Description = ...)]` | The watermark when there is no prompt, description or display name |
| `[Display(GroupName = ...)]` | A group of its own, headed by that name, under its type's group |
| `[Display(Order = ...)]` | The order of a type's properties; the rest keep their place, after them |
| `[Display(AutoGenerateField = false)]` | No field for the property |
| `[DisplayName]` on a property | The label (and the watermark, as before) when there is no `Display.Name` |
| `[DisplayName]` on a class | The heading of its group box: the root model's, or a nested model's when the property that holds it has no display name |

A nested model's group box is headed by the display name of the property that holds it. A property without attributes
looks as it did: its name made readable (`FirstName` becomes "First name").

```csharp
public sealed class Customer
{
    [Display(AutoGenerateField = false)]
    public Guid Id { get; set; }

    [Display(Name = "FirstName", ResourceType = typeof(CustomerTexts), Order = 1)]
    public string FirstName { get; set; } = string.Empty;

    [Display(Name = "Email", Prompt = "EmailPrompt", GroupName = "Contact", ResourceType = typeof(CustomerTexts))]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "HomeAddress", ResourceType = typeof(CustomerTexts))]
    public Address Home { get; set; } = new();
}
```

- **`ResourceType`** is a class with a static `ResourceManager` property, public or not, so the class the resx
  designer makes (`internal` by default) works as it is. A class with a static string property per key works too. A
  key found in neither is shown as written, with one trace warning.
- **An app's own text wins.** A label or watermark the app sets on a generated field after the form was made is kept
  through a switch of the language.
- **Writing back follows the property, not the label.** Each generated field carries its property's path from the
  model's root in `ModelPropertyPath` (`Home.Street`), and `GetKeyValues()` keys it by that path, so
  `LabelControlsFormToModelWriter.Update` writes to the same property whatever the label says in the language shown.
- **Named groups stack.** The `GroupName` groups of a type are shown under that type's group, in the same column. Nested
  models still sit side by side, each in a column of its own.
- **A hand-built form** can head a group box with any text: set `GroupHeader` on the group's first field, and the box
  follows it. Without it the box is headed by the `GroupIdentifier`, as before.

Changes for an existing generated form:

- A model with `[DisplayName]` or `[Display(Name)]` now shows that text as the label; before, it was only the watermark.
- A watermark from an attribute is shown as written, no longer made readable as a property name.
- A generated field's `Identifier` and its `GetKeyValues()` key are made from the property name, not from the label.
  They differ only for a name with a run of capitals: `IPAddressText` was `IpaddressText`. Both write to the same
  property.
- A model that already uses `[Display(Order)]`, `GroupName` or `AutoGenerateField = false` is laid out as they say.

The `PropertyGrid` reads the same attributes; see its readme.

## Quick Reference

Here's a complete list of all available Label Controls organized by category:

| Category | Controls |
|----------|----------|
| **Text Input** | LabelTextBox, LabelPasswordBox |
| **Number Input** | LabelIntegerBox, LabelDecimalBox, LabelIntegerXyBox, LabelDecimalXyBox, LabelPixelSizeBox, LabelDecimalSizeBox |
| **Date/Time** | LabelDatePicker, LabelTimePicker, LabelDateTimePicker |
| **Selection** | LabelCascaderComboBox, LabelCheckBox, LabelCheckListBox, LabelChipGroup, LabelComboBox, LabelMultiColumnComboBox, LabelMultiSelectComboBox, LabelTokenBox, LabelToggleSwitch, LabelTreeSelectComboBox |
| **Selectors** | LabelAccentColorSelector, LabelCountrySelector, LabelFontFamilySelector, LabelLanguageSelector, LabelThemeSelector, LabelThemeAndAccentColorSelectors, LabelWellKnownColorSelector |
| **Pickers** | LabelColorPicker, LabelDirectoryPicker, LabelFilePicker |
| **Slider** | LabelSlider |
| **Network** | LabelEndpointBox |
| **Information Display** | LabelContent, LabelTextInfo |

## Text Input Controls

### LabelTextBox

A labeled text box with validation support for text input.

#### Features

- Single-line text input
- Watermark (placeholder) text
- Text alignment and trimming options
- Maximum and minimum length validation
- Clear button support
- Regular expression validation
- Multiple validation rules (Email, Uri, Numeric, etc.)

#### Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Text` | `string` | `""` | The text content |
| `WatermarkText` | `string` | `""` | Placeholder text when empty |
| `WatermarkAlignment` | `TextAlignment` | `Left` | Alignment of the watermark (Left, Center, Right) |
| `WatermarkTrimming` | `TextTrimming` | `None` | Trimming of the watermark |
| `MaxLength` | `uint` | `100` | Maximum allowed characters |
| `MinLength` | `uint` | `0` | Minimum required characters |
| `ShowClearTextButton` | `bool` | `true` | Show/hide the clear button |
| `RegexPattern` | `string?` | `null` | Regular expression the text must match (case-insensitive by default) |
| `RegexPatternOptions` | `RegexOptions` | `Multiline, IgnoreCase` | Options `RegexPattern` is matched with; `None` makes it check the case |
| `ValidationFormat` | `TextBoxValidationRuleType` | `None` | Predefined validation rule (Email, Uri, etc.) |

#### Usage Example

```xml
<!-- Basic text box -->
<atc:LabelTextBox
    LabelText="Name"
    Text="{Binding UserName, Mode=TwoWay}"
    WatermarkText="Enter your name"
    IsMandatory="True" />

<!-- Email validation -->
<atc:LabelTextBox
    LabelText="Email"
    Text="{Binding Email, Mode=TwoWay}"
    ValidationFormat="Email"
    WatermarkText="user@example.com" />

<!-- With regex pattern -->
<atc:LabelTextBox
    LabelText="Product Code"
    Text="{Binding ProductCode, Mode=TwoWay}"
    RegexPattern="^[A-Z]{3}-\d{4}$"
    RegexPatternOptions="None"
    MinLength="8"
    MaxLength="8" />
```

### LabelPasswordBox

A labeled password box with secure text entry and validation.

#### Features

- Secure password entry (masked characters)
- Watermark text
- Maximum and minimum length validation
- Clear button support
- Validation rules for password strength (`ValidationFormat`)
- Validated when the field is left, not on every key

#### Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Text` | `string` | `""` | The password value |
| `WatermarkText` | `string` | `""` | Placeholder text when empty |
| `WatermarkAlignment` | `TextAlignment` | `Left` | Alignment of the watermark |
| `WatermarkTrimming` | `TextTrimming` | `None` | Trimming of the watermark |
| `MaxLength` | `uint` | `100` | Maximum allowed characters |
| `MinLength` | `uint` | `0` | Minimum required characters |
| `ShowClearTextButton` | `bool` | `true` | Show/hide the clear button |
| `ValidationFormat` | `TextBoxValidationRuleType` | `None` | Password strength rule: `PasswordWeak`, `PasswordMedium` or `PasswordStrong` |

#### Usage Example

```xml
<!-- Basic password box -->
<atc:LabelPasswordBox
    LabelText="Password"
    Text="{Binding UserPassword, Mode=TwoWay}"
    WatermarkText="Enter password"
    IsMandatory="True"
    MinLength="8" />

<!-- With complexity validation -->
<atc:LabelPasswordBox
    LabelText="New Password"
    Text="{Binding NewPassword, Mode=TwoWay}"
    MinLength="12"
    ValidationFormat="PasswordStrong" />
```

## Number Input Controls

### LabelIntegerBox

A labeled integer input box with range validation.

#### Features

- Integer-only input
- Minimum and maximum value validation
- Text alignment
- Value change events

#### Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Value` | `int` | `0` | The integer value |
| `WatermarkText` | `string` | `""` | Placeholder text |
| `WatermarkAlignment` | `TextAlignment` | `Left` | Alignment of the watermark |
| `WatermarkTrimming` | `TextTrimming` | `None` | Trimming of the watermark |
| `Minimum` | `int` | `int.MinValue` | Minimum allowed value |
| `Maximum` | `int` | `int.MaxValue` | Maximum allowed value |

#### Usage Example

```xml
<!-- Basic integer input -->
<atc:LabelIntegerBox
    LabelText="Age"
    Value="{Binding Age, Mode=TwoWay}"
    Minimum="0"
    Maximum="150" />

<!-- Port number with validation -->
<atc:LabelIntegerBox
    LabelText="Port"
    Value="{Binding ServerPort, Mode=TwoWay}"
    Minimum="1"
    Maximum="65535"
    IsMandatory="True" />
```

### LabelDecimalBox

A labeled decimal input box with precision and range validation.

#### Features

- Decimal number input
- Configurable decimal places
- Minimum and maximum value validation
- Text alignment

#### Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Value` | `decimal` | `0` | The decimal value |
| `WatermarkText` | `string` | `""` | Placeholder text |
| `WatermarkAlignment` | `TextAlignment` | `Left` | Alignment of the watermark |
| `DecimalPlaces` | `int` | `2` | Number of decimal places shown |
| `Minimum` | `decimal` | `decimal.MinValue` | Minimum allowed value |
| `Maximum` | `decimal` | `decimal.MaxValue` | Maximum allowed value |

#### Usage Example

```xml
<!-- Price input -->
<atc:LabelDecimalBox
    LabelText="Price"
    Value="{Binding Price, Mode=TwoWay}"
    Minimum="0"
    Maximum="99999.99"
    IsMandatory="True" />

<!-- Percentage input -->
<atc:LabelDecimalBox
    LabelText="Tax Rate %"
    Value="{Binding TaxRate, Mode=TwoWay}"
    Minimum="0"
    Maximum="100" />
```

### LabelIntegerXyBox

A labeled control for entering X and Y integer coordinates.

#### Features

- Two integer input fields (X and Y)
- Independent range validation for each axis
- Coordinate pair value output

#### Usage Example

```xml
<!-- Screen position -->
<atc:LabelIntegerXyBox
    LabelText="Position"
    ValueX="{Binding PositionX, Mode=TwoWay}"
    ValueY="{Binding PositionY, Mode=TwoWay}"
    Minimum="0"
    Maximum="1920" />
```

### LabelDecimalXyBox

A labeled control for entering X and Y decimal coordinates.

#### Features

- Two decimal input fields (X and Y)
- Independent range validation for each axis
- Coordinate pair value output
- Precision control

#### Usage Example

```xml
<!-- Map coordinates -->
<atc:LabelDecimalXyBox
    LabelText="Coordinates"
    ValueX="{Binding Longitude, Mode=TwoWay}"
    ValueY="{Binding Latitude, Mode=TwoWay}"
    Minimum="-180"
    Maximum="180" />
```

### LabelPixelSizeBox

A labeled control for entering pixel dimensions (width and height).

#### Features

- Width and height input fields
- Pixel unit display
- Range validation for dimensions

#### Usage Example

```xml
<!-- Image size -->
<atc:LabelPixelSizeBox
    LabelText="Image Size"
    ValueWidth="{Binding ImageWidth, Mode=TwoWay}"
    ValueHeight="{Binding ImageHeight, Mode=TwoWay}"
    Minimum="1"
    Maximum="4096" />
```

## Date and Time Controls

### LabelDatePicker

A labeled date picker control for selecting dates.

#### Features

- Calendar popup for date selection
- Date format display
- Minimum and maximum date validation
- Watermark text

#### Usage Example

```xml
<!-- Birth date -->
<atc:LabelDatePicker
    LabelText="Birth Date"
    SelectedDate="{Binding BirthDate, Mode=TwoWay}"
    IsMandatory="True" />

<!-- Date range validation -->
<atc:LabelDatePicker
    LabelText="Start Date"
    SelectedDate="{Binding StartDate, Mode=TwoWay}"
    DisplayDateStart="{x:Static sys:DateTime.Today}" />
```

### LabelTimePicker

A labeled time picker control for selecting time values.

#### Features

- Time selection interface
- Hours, minutes, seconds input
- 12/24 hour format support

#### Usage Example

```xml
<!-- Appointment time -->
<atc:LabelTimePicker
    LabelText="Time"
    SelectedTime="{Binding AppointmentTime, Mode=TwoWay}"
    IsMandatory="True" />
```

### LabelDateTimePicker

A labeled control combining date and time selection.

#### Features

- Combined date and time picker
- Calendar and time selection
- DateTime value output

#### Usage Example

```xml
<!-- Event timestamp -->
<atc:LabelDateTimePicker
    LabelText="Event DateTime"
    SelectedDateTime="{Binding EventDateTime, Mode=TwoWay}"
    IsMandatory="True" />
```

## Selection Controls

### LabelCascaderComboBox

A labeled multi-select cascader (`CascaderComboBox`): a drop-down with one column per hierarchy level and tri-state check boxes, for deep, uniform hierarchies (country › region › city). `CheckedKeysStrategy` defaults to `Parents`; `ShowFullPath` puts the full path ("Denmark / Jutland / Aarhus") in the summary and the chips; the filter searches every loaded level; `LoadChildrenAsync` loads children when a row becomes active. `IsMandatory` means at least one key is ticked; keys beyond `MaxSelectionCount` make `IsValid()` false. See [LabelCascaderComboBox_Readme.md](LabelCascaderComboBox_Readme.md).

```xml
<atc:LabelCascaderComboBox
    DisplayMode="Chips"
    IsMandatory="True"
    LabelText="Sales regions"
    Nodes="{Binding Path=Regions}"
    SelectedKeys="{Binding Path=RegionKeys}"
    ShowFullPath="True"
    WatermarkText="Pick regions" />
```

### LabelCheckBox

A labeled checkbox for boolean selection.

#### Features

- Three-state support (checked, unchecked, indeterminate)
- Click event handling
- IsChecked binding

#### Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `IsChecked` | `bool?` | `null` | The checked state |

#### Usage Example

```xml
<!-- Simple checkbox -->
<atc:LabelCheckBox
    LabelText="Accept Terms"
    IsChecked="{Binding AcceptTerms, Mode=TwoWay}"
    IsMandatory="True" />

<!-- Three-state checkbox -->
<atc:LabelCheckBox
    LabelText="Select All"
    IsChecked="{Binding SelectAllState, Mode=TwoWay}" />
```

### LabelCheckListBox

A labeled, always-visible check list (`CheckListBox`) for ticking several keys: tri-state Select all with a count, filter, groups, a selection limit, disabled keys and `CheckBox` / `Highlight` / `Switch` row styles. `IsMandatory` means at least one key is ticked. See [LabelCheckListBox_Readme.md](LabelCheckListBox_Readme.md).

```xml
<atc:LabelCheckListBox
    IsMandatory="True"
    Items="{Binding Path=ExportColumns}"
    LabelText="Columns to export"
    SelectedKeys="{Binding Path=SelectedExportColumns}" />
```

### LabelChipGroup

A labeled group of toggle chips (`ChipGroup`) for 2–15 short options, all visible: `Multiple`, `Single` or `SingleOrNone` selection, `Filled` / `Outlined` chips, an optional **All** chip, icons and counts per key, a selection limit and disabled keys. `IsMandatory` means at least one key is selected; keys beyond `MaxSelectionCount` make `IsValid()` false. See [LabelChipGroup_Readme.md](LabelChipGroup_Readme.md).

```xml
<atc:LabelChipGroup
    IsMandatory="True"
    Items="{Binding Path=WorkDays}"
    LabelText="Work days"
    SelectedKeys="{Binding Path=SelectedWorkDays}" />
```

### LabelComboBox

A labeled dropdown/combo box for item selection.

#### Features

- Single item selection from a list
- Data binding support
- Display member path for complex objects
- Selected value/item tracking

#### Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `ItemsSource` | `IEnumerable` | `null` | Collection of items to display |
| `SelectedItem` | `object?` | `null` | The currently selected item |

#### Usage Example

```xml
<!-- Simple dropdown -->
<atc:LabelComboBox
    LabelText="Country"
    ItemsSource="{Binding Countries}"
    SelectedItem="{Binding SelectedCountry, Mode=TwoWay}"
    DisplayMemberPath="Name"
    IsMandatory="True" />

<!-- Enum binding -->
<atc:LabelComboBox
    LabelText="Status"
    ItemsSource="{Binding StatusOptions}"
    SelectedItem="{Binding CurrentStatus, Mode=TwoWay}" />
```

### LabelMultiColumnComboBox

A labeled multi-column multi-select drop-down (`MultiColumnComboBox`): closed it shows a summary like `LabelMultiSelectComboBox`; open it shows a sortable grid of objects with a check-box column (header = "select all shown"), a filter across the visible columns and a "{0} of {1} selected" footer, for choosing by comparing several attributes (number, name, city). `KeyMemberPath` / `DisplayMemberPath` read the key and name; `Columns` (or `AutoGenerateColumns`) define the grid. `IsMandatory` means at least one key is ticked; keys beyond `MaxSelectionCount` make `IsValid()` false. See [LabelMultiColumnComboBox_Readme.md](LabelMultiColumnComboBox_Readme.md).

```xml
<atc:LabelMultiColumnComboBox
    DisplayMemberPath="Name"
    IsMandatory="True"
    ItemsSource="{Binding Path=Customers}"
    KeyMemberPath="Number"
    LabelText="Customers"
    SelectedKeys="{Binding Path=CustomerNumbers}">
    <atc:LabelMultiColumnComboBox.Columns>
        <DataGridTextColumn Binding="{Binding Path=Number}" Header="No." />
        <DataGridTextColumn Binding="{Binding Path=Name}" Header="Name" />
        <DataGridTextColumn Binding="{Binding Path=City}" Header="City" />
    </atc:LabelMultiColumnComboBox.Columns>
</atc:LabelMultiColumnComboBox>
```

### LabelMultiSelectComboBox

A labeled multi-select drop-down (`MultiSelectComboBox`): closed it looks like `LabelComboBox` and shows a summary ("Orders, Payments", "3 of 5 selected", "All"); open it shows a check list with Select all, Clear and a filter. `DisplayMode` switches the closed box to removable chips or a count; `MaxSelectionCount`, `CommitMode="Deferred"` (OK / Cancel) and `ItemGroups` are passed through. `IsMandatory` means at least one key is ticked; keys beyond `MaxSelectionCount` make `IsValid()` false. See [LabelMultiSelectComboBox_Readme.md](LabelMultiSelectComboBox_Readme.md).

```xml
<atc:LabelMultiSelectComboBox
    IsMandatory="True"
    Items="{Binding Path=SourceSystems}"
    LabelText="Source systems"
    SelectedKeys="{Binding Path=SelectedSourceSystems}"
    WatermarkText="Pick source systems" />
```

### LabelTokenBox

A labeled token field (`TokenBox`): the user types to pick several values, each shown as a removable chip, with a suggestion pop-up (the match in bold). `AllowCreate` turns unknown text into new tokens (checked by `CreateValidator`, keyed through `TokenCreating`); pasted text is split on the separators and new lines; `SuggestionsProvider` adds a debounced asynchronous lookup for huge or remote lists. `IsMandatory` means at least one token; tokens beyond `MaxSelectionCount` make `IsValid()` false. See [LabelTokenBox_Readme.md](LabelTokenBox_Readme.md).

```xml
<atc:LabelTokenBox
    AllowCreate="True"
    Items="{Binding Path=KnownTags}"
    LabelText="Tags"
    MaxSelectionCount="10"
    SelectedKeys="{Binding Path=Tags}"
    WatermarkText="Add tags" />
```

### LabelTreeSelectComboBox

A labeled drop-down with a tri-state check tree (`TreeSelectComboBox`): ticking a parent ticks everything under it and a parent shows a partial mark when only some children are ticked. `CheckedKeysStrategy` decides whether `SelectedKeys` holds the ticked leaves, the top-most fully ticked parents or all ticked nodes; the summary shows names, chips or a count; `LoadChildrenAsync` loads children lazily. `IsMandatory` means at least one key is ticked; keys beyond `MaxSelectionCount` make `IsValid()` false. See [LabelTreeSelectComboBox_Readme.md](LabelTreeSelectComboBox_Readme.md).

```xml
<atc:LabelTreeSelectComboBox
    CheckedKeysStrategy="Parents"
    IsMandatory="True"
    LabelText="Sales regions"
    Nodes="{Binding Path=Regions}"
    SelectedKeys="{Binding Path=RegionKeys}"
    WatermarkText="Pick regions" />
```

### LabelToggleSwitch

A labeled toggle switch for binary on/off states.

#### Features

- Visual on/off toggle
- IsOn binding
- Switch state change events

#### Usage Example

```xml
<!-- Feature toggle -->
<atc:LabelToggleSwitch
    LabelText="Enable Notifications"
    IsOn="{Binding NotificationsEnabled, Mode=TwoWay}" />

<!-- Dark mode toggle -->
<atc:LabelToggleSwitch
    LabelText="Dark Mode"
    IsOn="{Binding IsDarkMode, Mode=TwoWay}" />
```

## Selector Controls

### LabelAccentColorSelector

A labeled control for selecting accent colors for themes.

#### Features

- Predefined accent color palette
- Visual color preview
- Theme integration

#### Usage Example

```xml
<atc:LabelAccentColorSelector LabelText="Accent Color" />
```

The selector changes the application's accent at once; it has no bindable value. In a form, `GetKeyValues()` gives the chosen accent name.

### LabelCountrySelector

A labeled control for selecting countries from a list.

#### Features

- Comprehensive country list
- Country code support (ISO codes)
- Flag display (if available)
- `SwitchesUiCulture` (default `false`): when true, selecting a country changes the application UI culture

#### Usage Example

```xml
<atc:LabelCountrySelector
    LabelText="Country"
    SelectedKey="{Binding UserCountryLcid, Mode=TwoWay}"
    IsMandatory="True" />
```

### LabelFontFamilySelector

A labeled control for selecting font families.

#### Features

- System font family list
- Font preview
- Search/filter capability

#### Usage Example

```xml
<atc:LabelFontFamilySelector
    LabelText="Font"
    SelectedKey="{Binding EditorFontName, Mode=TwoWay}" />
```

### LabelFontSizeSelector

A labeled drop-down of font sizes: the common sizes (8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72) or
your own list. The value is a number (`SelectedFontSize`, `double?`). With `IsEditable` a size of one's own can be
typed as well.

#### Usage Example

```xml
<atc:LabelFontSizeSelector SelectedFontSize="{Binding FontSize}" />
<atc:LabelFontSizeSelector Sizes="8,12,18,24,32" SelectedFontSize="{Binding TitleSize}" ShowClearTextButton="True" />
<atc:LabelFontSizeSelector IsEditable="True" SelectedFontSize="{Binding NameSize}" />
```

### LabelLanguageSelector

A labeled control for selecting languages.

#### Features

- Supported language list
- Culture code support
- Localization integration
- `SwitchesUiCulture` (default `true`): when true, selecting a language changes the application UI culture

#### Usage Example

```xml
<atc:LabelLanguageSelector
    LabelText="Language"
    SelectedKey="{Binding ApplicationLanguageLcid, Mode=TwoWay}"
    IsMandatory="True" />
```

### LabelThemeSelector

A labeled control for selecting application themes.

#### Features

- Light/Dark theme selection
- Custom theme support
- Theme preview

#### Usage Example

```xml
<atc:LabelThemeSelector LabelText="Theme" />
```

The selector changes the application's theme at once; it has no bindable value. In a form, `GetKeyValues()` gives the chosen theme name.

### LabelThemeAndAccentColorSelectors

A labeled control combining theme and accent color selection.

#### Features

- Unified theme and accent color picker
- Real-time preview
- Coordinated color scheme

#### Usage Example

```xml
<atc:LabelThemeAndAccentColorSelectors LabelControlOrientation="Vertical" />
```

Both selectors change the application's theme and accent at once; they have no bindable value.

### LabelWellKnownColorSelector

A labeled control for selecting from predefined well-known colors.

#### Features

- Standard color palette (Web colors, named colors)
- Color preview
- Hex/RGB display

#### Usage Example

```xml
<atc:LabelWellKnownColorSelector
    LabelText="Highlight Color"
    SelectedKey="{Binding HighlightColorName, Mode=TwoWay}" />
```

## Picker Controls

### LabelColorPicker

A labeled color picker control for selecting custom colors.

#### Features

- RGB/HSV color selection
- Alpha channel support
- Hex color code input
- Color preview

#### Usage Example

```xml
<!-- Custom color selection -->
<atc:LabelColorPicker
    LabelText="Background Color"
    ColorValue="{Binding BackgroundColor, Mode=TwoWay}" />

<!-- As a brush -->
<atc:LabelColorPicker
    LabelText="Overlay Color"
    BrushValue="{Binding OverlayBrush, Mode=TwoWay}" />
```

### LabelDirectoryPicker

A labeled control for selecting directories/folders.

#### Features

- Browse folder dialog
- Path display and validation
- Recent folders support

#### Usage Example

```xml
<!-- Output directory -->
<atc:LabelDirectoryPicker
    LabelText="Output Directory"
    Value="{Binding OutputDirectory, Mode=TwoWay}"
    IsMandatory="True" />

<!-- With initial directory -->
<atc:LabelDirectoryPicker
    LabelText="Project Folder"
    Value="{Binding ProjectPath, Mode=TwoWay}"
    InitialDirectory="C:\Projects" />
```

### LabelFilePicker

A labeled control for selecting files.

#### Features

- Browse file dialog
- File filter support
- File path validation

#### Usage Example

```xml
<!-- Single file selection -->
<atc:LabelFilePicker
    LabelText="Configuration File"
    Value="{Binding ConfigFile, Mode=TwoWay}"
    Filter="JSON Files (*.json)|*.json|All Files (*.*)|*.*"
    IsMandatory="True" />
```

## Slider Controls

### LabelSlider

A labeled slider control for selecting numeric values within a range.

#### Features

- Visual range selection
- Minimum and maximum bounds
- Tick marks and labels
- Value tooltip

#### Usage Example

```xml
<!-- Volume control -->
<atc:LabelSlider
    LabelText="Volume"
    Value="{Binding Volume, Mode=TwoWay}"
    Minimum="0"
    Maximum="100"
    TickFrequency="10" />

<!-- Opacity control -->
<atc:LabelSlider
    LabelText="Opacity"
    Value="{Binding Opacity, Mode=TwoWay}"
    Minimum="0"
    Maximum="1"
    TickFrequency="0.1" />
```

## Network and Endpoint Controls

### LabelEndpointBox

A labeled control for entering network endpoints (protocol + host + port) with validation.

#### Features

- Protocol selection (HTTP, HTTPS, FTP, FTPS, TCP, UDP, OPC TCP)
- Host input with validation
- Port input with range validation
- Combined URI output
- Network validation rules (IPv4, IPv6, etc.)
- Clear button support
- Deferred validation (only shows errors after user interaction)

#### Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `NetworkProtocol` | `NetworkProtocolType` | `Https` | The network protocol (Http, Https, Ftp, Ftps, Tcp, Udp, OpcTcp) |
| `Host` | `string` | `""` | The host address (domain, IP address, or hostname) |
| `Port` | `int` | `80` | The port number |
| `Value` | `Uri?` | `null` | The complete endpoint as a URI (read/write) |
| `WatermarkText` | `string` | `"localhost"` | Placeholder text for the host field |
| `ShowClearTextButton` | `bool` | `true` | Show/hide the clear button in host field |
| `HideUpDownButtons` | `bool` | `true` | Show/hide increment/decrement buttons for port |
| `NetworkValidation` | `NetworkValidationRule` | `None` | Additional validation rule for host. One of: `None`, `IPAddress`, `IPv4Address`, `IPv6Address`, `Hostname`, `IPv4AddressOrHostname`, `IPv6AddressOrHostname`, `IPAddressOrHostname` |
| `MinimumPort` | `int` | `1` | Minimum allowed port number |
| `MaximumPort` | `int` | `65535` | Maximum allowed port number |

#### Usage Example

```xml
<!-- Basic usage with protocol and default port -->
<atc:LabelEndpointBox
    LabelText="API Endpoint"
    NetworkProtocol="Https"
    Host="api.example.com"
    Port="443" />

<!-- OPC TCP endpoint with IPv4 validation -->
<atc:LabelEndpointBox
    LabelText="OPC Server"
    NetworkProtocol="OpcTcp"
    NetworkValidation="IPv4Address"
    Host="192.168.1.10"
    Port="4840"
    IsMandatory="True"
    WatermarkText="192.168.1.1" />

<!-- OPC TCP endpoint accepting an IPv4 address OR a DNS host name
     (e.g. opc.tcp://opcua.demo-this.com:51210/UA/SampleServer) -->
<atc:LabelEndpointBox
    LabelText="OPC Server"
    NetworkProtocol="OpcTcp"
    NetworkValidation="IPv4AddressOrHostname"
    Host="opcua.demo-this.com"
    Port="51210"
    IsMandatory="True"
    WatermarkText="192.168.0.27" />

<!-- Binding to a Uri property in ViewModel -->
<atc:LabelEndpointBox
    LabelText="Service Endpoint"
    Value="{Binding ServiceEndpointUri, Mode=TwoWay}"
    NetworkProtocol="Http" />

<!-- With port range restrictions -->
<atc:LabelEndpointBox
    LabelText="Custom Port"
    NetworkProtocol="Tcp"
    Host="localhost"
    Port="8080"
    MinimumPort="8000"
    MaximumPort="9000"
    HideUpDownButtons="False" />
```

#### Validation

The control provides multiple levels of validation:

1. **Required Field Validation** - Shows "Field is required" if `IsMandatory="True"` and host is empty (only after user interaction)
2. **Port Range Validation** - Validates port is within `MinimumPort` and `MaximumPort`
3. **Protocol-Based Host Validation** - Validates host format based on the selected `NetworkProtocol`
4. **Network Validation** - Additional validation based on `NetworkValidation` property (e.g., IPv4Address format)

#### Events

| Event | Type | Description |
|-------|------|-------------|
| `NetworkProtocolLostFocus` | `EventHandler<ValueChangedEventArgs<NetworkProtocolType?>>` | Fired when an editor loses focus and the network protocol changed while it had focus |
| `HostLostFocus` | `EventHandler<ValueChangedEventArgs<string?>>` | Fired when the host editor loses focus after the host was changed |
| `PortLostFocus` | `EventHandler<ValueChangedEventArgs<int?>>` | Fired when the port editor loses focus after the port was changed |
| `ValueLostFocus` | `EventHandler<ValueChangedEventArgs<Uri?>>` | Fired when an editor loses focus and the complete URI changed while it had focus |

## Information Display Controls

### LabelContent

A labeled control for displaying any WPF content.

#### Features

- Generic content display with label
- Supports any WPF UIElement as content
- Flexible layout options

#### Usage Example

```xml
<!-- Display status icon -->
<atc:LabelContent LabelText="Status">
    <atc:LabelContent.Content>
        <Image Source="{Binding StatusIcon}" Width="32" Height="32" />
    </atc:LabelContent.Content>
</atc:LabelContent>

<!-- Display custom control -->
<atc:LabelContent LabelText="Progress">
    <atc:LabelContent.Content>
        <ProgressBar Value="{Binding ProgressValue}" Width="200" />
    </atc:LabelContent.Content>
</atc:LabelContent>
```

### LabelTextInfo

A labeled control for displaying read-only text information.

#### Features

- Read-only text display
- Text selection support
- Text wrapping and trimming options
- Copy-to-clipboard support

#### Usage Example

```xml
<!-- Display calculated value -->
<atc:LabelTextInfo
    LabelText="Total"
    Text="{Binding TotalAmount, StringFormat=C}" />

<!-- Display system information -->
<atc:LabelTextInfo
    LabelText="Version"
    Text="{Binding ApplicationVersion}" />

<!-- Multi-line information -->
<atc:LabelTextInfo
    LabelText="Description"
    Text="{Binding Description}"
    MaxWidth="400" />
```

## Base Controls

The following base controls (without labels) are also available in `Atc.Wpf.Controls.BaseControls`:

- `EndpointBox` - Network endpoint input (used by `LabelEndpointBox`)
- `IntegerBox` - Integer input with validation
- `DecimalBox` - Decimal input with validation
- `DateTimePicker` - Date and time selection
- `TimePicker` - Time selection
- `ColorPicker` - Color selection
- `ToggleSwitch` - On/off toggle

These base controls provide the core functionality and can be used independently without the label wrapper.

## Forms Generated from a Model

`ModelToLabelControlExtractor.Extract(model)` creates a label control for each public property of a model, and
`LabelControlsForm` lays them out (for example in an `InputFormDialogBox`). `LabelControlsFormToModelWriter.Update(model, form)`
writes the edited values back into a copy of the model.

```csharp
var labelControlsForm = new LabelControlsForm();
labelControlsForm.AddColumn(ModelToLabelControlExtractor.Extract(person));

// ... the user edits the form ...

var updatedPerson = LabelControlsFormToModelWriter.Update(person, labelControlsForm);
```

### Type Mapping

| Property type | Control |
|---------------|---------|
| `string`, `Guid` | `LabelTextBox` |
| `int`, `uint`, `long`, `ulong`, `short`, `ushort` | `LabelIntegerBox` |
| `decimal`, `double`, `float` | `LabelDecimalBox` |
| `bool` | `LabelCheckBox` |
| enum | `LabelComboBox` |
| `[Flags]` enum | `LabelMultiSelectComboBox` |
| `T[]`, `List<T>`, `IList<T>`, `ICollection<T>`, `IEnumerable<T>`, `IReadOnlyList<T>`, `IReadOnlyCollection<T>`, `HashSet<T>`, `ISet<T>` of an enum | `LabelMultiSelectComboBox` |
| the same collections of `string` | `LabelTokenBox` (free values, `AllowCreate="True"`) |
| `DateTime`, `DateTimeOffset` | `LabelDateTimePicker` |
| `DateOnly` | `LabelDatePicker` |
| `TimeOnly` | `LabelTimePicker` |
| `Point2D` | `LabelDecimalXyBox` |
| `Size` | `LabelPixelSizeBox` |
| `Color` | `LabelWellKnownColorSelector` |
| `CultureInfo` (name contains "Country" / "Language") | `LabelCountrySelector` / `LabelLanguageSelector` |
| `DirectoryInfo` / `FileInfo` | `LabelDirectoryPicker` / `LabelFilePicker` |
| other class | its properties, nested up to `ModelToLabelControlExtractor.MaxNestingDepth` levels |

Nullable value types map like the type they wrap. Other collections (dictionaries, collections of other element
types) and indexed properties are skipped. A property without a public setter becomes a disabled control, or is
skipped with `includeReadOnly: false`. Each getter is called once; a property whose getter throws is left out, with
a trace warning that names it, and the other properties are extracted. A property hidden by a derived property of the
same name (`new`) is shown once, as the derived property. `LabelControlsFormToModelWriter.Update` leaves such a property out of its
copy too, with the same kind of warning: the copy gets the form's value for it, or else the value its type starts with.

### Multi-Select Properties

```csharp
[Flags]
public enum ContactChannels { None = 0, Email = 1, Phone = 2, Sms = 4, Post = 8 }

public record Person
{
    public ContactChannels PreferredContactChannels { get; init; }  // LabelMultiSelectComboBox

    [Required]
    public List<DayOfWeek> WorkDays { get; init; } = [];          // LabelMultiSelectComboBox

    [MaxLength(5)]
    public IList<string> Tags { get; init; } = [];                // LabelTokenBox
}
```

- **`[Flags]` enum:** the items are the single flags. Zero (`None`) and combined values (such as `ReadWrite = Read | Write`) are not
  items; a combined value in the model ticks the flags it is made of. The ticked flags are written back as one combined value, and
  an empty selection writes the zero value (also for a nullable `[Flags]` enum).
- **Collection of an enum:** the items are the enum values except `None`, `Unknown` and `Default`, as for a single enum.
- **Collection of `string`:** a `LabelTokenBox` without items that turns any typed value into a token.
- **Attributes:** `[Required]` sets `IsMandatory` (at least one value). `[MaxLength(n)]` or `[Length(min, n)]` sets
  `MaxSelectionCount` to `n`.
- **Write-back:** the selected keys are written as a new collection of the property's type. A `null` collection in the model
  comes back as an empty collection, and an empty selection writes an empty collection.
- To use another multi-select control (for example a `LabelCheckListBox` or `LabelChipGroup`) for a property, build that control
  with `LabelControlFactory` and add it to the form yourself; there is no attribute that picks the control. Its `LabelText` must
  give the property name as `Identifier`, and for a `[Flags]` enum set `InputDataType` to the enum type so the ticked keys are
  written back as one combined value.

## Validation Behavior

All label controls support **deferred validation** pattern:

- Validation errors are not shown on initial load for empty required fields
- Errors only appear after the user has interacted with the field (after losing focus)
- This provides a better user experience by not showing errors for untouched fields
- The validation state is tracked using an internal `isDirty` flag

### Validation Implementation

```csharp
// Example from LabelEndpointBox
private bool isDirty;

private void OnHostTextBoxLostFocus(object sender, RoutedEventArgs e)
{
    isDirty = true;
    ValidateEndpoint();
}

private void ValidateEndpoint()
{
    // Only show "Field is required" after user interaction
    if (IsMandatory && string.IsNullOrWhiteSpace(Host) && isDirty)
    {
        ValidationText = "Field is required.";
        return;
    }
    // ... other validation logic
}
```

## Theming

All label controls support both Light and Dark themes through the Atc.Wpf.Theming package.

### Theme Support

- Automatic theme switching based on application theme
- Consistent styling across all label controls
- Custom theme colors for validation, mandatory indicators, and labels
- High contrast mode support

### Example Theme Configuration

```xml
<Application.Resources>
    <ResourceDictionary>
        <ResourceDictionary.MergedDictionaries>
            <ResourceDictionary Source="pack://application:,,,/Atc.Wpf.Theming;component/Themes/Generic.xaml" />
        </ResourceDictionary.MergedDictionaries>
    </ResourceDictionary>
</Application.Resources>
```

## Summary

The Label Controls library provides a comprehensive set of labeled input and display controls for WPF applications:

- **25+ specialized controls** covering text, numbers, dates, selections, pickers, and more
- **Consistent API** - all controls inherit from `LabelControl` with common properties
- **Built-in validation** - with deferred validation pattern for better UX
- **Theme support** - Light and Dark themes out of the box
- **Flexible layout** - Horizontal and Vertical orientations
- **Rich features** - Watermarks, clear buttons, range validation, regex patterns, and more

All controls follow WPF best practices and support data binding, commanding, and MVVM patterns.
