# 🌍 Translation Component / Extension

Localizing your application in .NET involves adapting it to different languages and regions. This process is streamlined by leveraging the CurrentUICulture property of the Thread class, which determines the UI culture for any thread. The .NET framework uses this setting to select the appropriate resources for that culture. Resources are typically stored in .resx files, which contain translations for various strings used within your application. When you build your application, these .resx files are compiled into satellite assemblies - separate assemblies that are specific to each culture.

## 📦 Satellite Assemblies and .resx Files

Satellite assemblies are essential for managing localized resources. They allow you to deploy applications with support for multiple languages by simply including the appropriate satellite assemblies, without modifying the main application assembly. Each satellite assembly contains resources for a specific culture, identified by its locale (e.g., "en-US", "fr-FR"). This approach keeps your application modular and simplifies the addition of new languages.

## 🧭 CurrentUICulture in Localization

The CurrentUICulture property plays a pivotal role in resource selection. By setting this property, you direct the .NET runtime to retrieve the correct localized resources. This property should match the user's preferred language, which can be determined automatically or allowed to be selected manually in the application's settings.

```csharp
Thread.CurrentThread.CurrentUICulture = new CultureInfo("es-ES");
```

This code snippet sets the current UI culture to Spanish (Spain), instructing the .NET runtime to use resources from the satellite assembly associated with this culture.

## 🧙‍♂️ XAML and C# Localization Usage

Effortlessly localize your application by binding text to a resource assembly containing the necessary translations, adhering to the standard .NET Globalization and Localization approach. This process is enhanced by a XAML markup extension for efficient key-based resource retrieval.

## 💠 XAML Usage

To be able to use resource translation lookups in XAML,
Atc has a `ResxExtension`, which is a markup extension.

### Setup

First, declare the namespace in your root element:

```xml
<UserControl
    xmlns:atcTranslation="https://github.com/atc-net/atc-wpf/tree/main/schemas/translations">
```

### 🔤 Basic Binding

Bind directly to a resource key in a .resx file, specifying its full namespace:

```xml
<TextBlock
    Text="{atcTranslation:Resx ResxName=Atc.Wpf.Sample.Resource.Word, Key=About}" />
```

### 📚 Where the resx is found

`ResxName` is the resx's full name: the root namespace of its assembly, its folders and its file name. It is looked
for in the assemblies of the classes given to `CultureManager.FollowResources`, in the entry assembly and in the
other assemblies already loaded. .NET loads an assembly only when code first touches one of its types, and XAML that
names a resx only as text does not. So when no loaded assembly has it, an assembly of the app whose name starts the
resx name is loaded and searched: `MyApp.Resources`, then `MyApp`, for `MyApp.Resources.Translations`. The texts of
an app in their own assembly need no `_ = Translations.ResourceManager;` at start-up.

When the assembly's name is not the start of the resx name, give its resource class to
`CultureManager.FollowResources` at start-up (see below). A resx found nowhere shows `#Key`, and the lookup is not
repeated until another assembly is loaded.

### ✨ Advanced Binding

Enhance the basic binding by adding prefixes and suffixes to the translated text:

```xml
<TextBlock
    Text="{atcTranslation:Resx ResxName=Atc.Wpf.Sample.Resource.Word, Key=About, Prefix='foo', Suffix='bar'}" />
```

## 🧾 C# Usage

### 🔍 Retrieve Translated Value

Access a translated value by key from a `.resx` file, using its full namespace:

```csharp
var value = Wpf.Sample.Resource.Word.About
```

### 🧩 Apply Prefix and Suffix

Concatenate a prefix and suffix to the translated value for dynamic text manipulation:

```csharp
var value = $"foo {Wpf.Sample.Resource.Word.About} bar";
```

### 🔁 Texts Read in Code Follow the Language

`CultureManager.UiCulture` switches the language of every `{atcTranslation:Resx}` in XAML. A text read in code
(`Translations.Save`) reads the culture of the code that reads it instead, and .NET keeps a culture set in an async
method in that method's flow: a click handler can still read the previous language. Give the app's resource classes
to `CultureManager.FollowResources` once, and they get `CultureManager.UiCulture` as their `Culture`, now and on
every change:

```csharp
// App start-up
CultureManager.FollowResources(typeof(Translations), typeof(Errors));

// Anywhere, any thread, any async flow
CultureManager.UiCulture = CultureInfo.GetCultureInfo("da-DK");
var text = Translations.Save;   // "Gem"
```

- Atc's own resource classes (`Word`, `Miscellaneous`, `Validations`, ... in every Atc package) follow without a
  call: a dialog's Yes / No / Cancel made in a click handler is in the language the app shows.
- A class gets the culture once `UiCulture` has been set; before that its `Culture` is left alone.
- The classes' assemblies are searched first for a `ResxName`, so a library of controls can call it from its
  controls' static constructor to make its own texts found and followed.
- A library can say it once, without a call of its own (no module initializer, no static constructor):

  ```csharp
  [assembly: FollowResources(typeof(Translations), typeof(Errors))]
  ```

  `CultureManager` reads the attribute of the loaded assemblies when `UiCulture` is first set, and of each assembly
  that loads after that. A type that is not a resource class is left out with a trace warning.
- A type without a static `Culture` property (as a class made from a resx file has) throws `ArgumentException`.
- `CultureManager.ResourcesFollowUiCulture = false` gives the texts back to the code that reads them (`Culture` is
  set to `null`).

### 🔄 Converted Texts Follow a Switch

`{atcTranslation:Resx}` follows a language switch, but a text a converter makes from a value (a status code the server
sends, shown through a resx) does not: WPF runs a binding's converter only when the value changes. Bind it with
`UiCultureBinding` instead, and the converter runs again on every switch, with `CultureManager.UiCulture` as its
culture:

```xml
<TextBlock Text="{atcTranslation:UiCultureBinding Status, Converter={x:Static local:StatusTextConverter.Instance}}" />
```

- It is a one-way binding with `Path`, `Source`, `ElementName`, `RelativeSource`, `Converter`, `ConverterParameter`,
  `StringFormat` (applied after the converter, in the element's culture), `FallbackValue` and `TargetNullValue`.
- In code, `ProvideValue(null)` gives the binding for `SetBinding`.
- No binding keeps its element alive, and a switch from another thread is shown on each element's own thread.

A view model whose properties make texts in code (`Translations.Open` in a getter) tells its bindings to read them
again when the language switches. The event never keeps the view model alive, so no `-=` is needed:

```csharp
public OrderViewModel()
{
    // Ends when this view model is collected. An empty name tells WPF that every property changed.
    CultureManager.UiCultureChanged += (_, _) => RaisePropertyChanged(string.Empty);
}
```

### 🔢 Numbers and Dates

The language of the words and the format of numbers and dates are two settings in Windows. `CultureManager.FormatCulturePolicy`
says which format `UiCulture` sets for numbers and dates (`CultureInfo.CurrentCulture`, on every thread):

| Policy | Numbers and dates | A Danish user in an English UI |
|--------|-------------------|--------------------------------|
| `FollowLanguage` (default) | The language of the words | 1,234.50 and 12/8/2026 |
| `Regional` | Windows' regional format (`CultureManager.RegionalCulture`), with the user's own changes to it (not in a XAML `StringFormat`; see below) | 1.234,50 and 08-12-2026 |
| `Fixed` | As they are; set them with `CultureManager.SetBackendCulture` (until then, the language's) | Whatever was set |

```csharp
// App start-up
CultureManager.FormatCulturePolicy = FormatCulturePolicy.Regional;
CultureManager.UiCulture = CultureInfo.GetCultureInfo("en-US");   // words in English, numbers as the user's Windows
```

- `CultureManager.FormatCulture` is the culture numbers and dates are formatted in now (before anything sets it, the
  language of the thread that shows them); `CultureManager.FormatCultureChanged` tells when it changes (with the
  language, when a policy is chosen, or by `SetBackendCulture`). Atc's controls that show or read numbers and dates
  follow it: the number boxes (`IntegerBox`, `DecimalBox`, `CurrencyBox`, `DecimalSizeBox` and a `NumericBox` without
  a `Culture` of its own), the `ZoomRuler`'s labels and the `LabelDatePicker`, `LabelTimePicker` and
  `LabelDateTimePicker`.
- `SynchronizeThreadCulture = true` is `FollowLanguage`. `false` turns `FollowLanguage` into `Fixed` and leaves
  `Regional` alone, so `SetCultures("da-DK")` (which sets it to `false` and the backend to en-US) does not undo a
  regional format chosen before it.

WPF formats a binding's `StringFormat` (and reads a number typed into a bound box) in the element's `Language`, which
is en-US unless it is set: it does not follow `CurrentCulture`. Once `UiCulture` has been set, every window gets
`FormatCulture` as its `Language`, the open ones at once (from any thread) and each new one when it is loaded, and
their bindings format again. A window whose `Language` the app set itself keeps it.
`CultureManager.UpdateWindowLanguage = false` turns this off.

WPF makes a binding's culture from the `Language`'s name alone, so a `StringFormat` formats in the culture's standard
format, without the user's own changes to it in Windows (such as another decimal symbol or date pattern). That matters
most under `Regional`, which is chosen for those changes: Atc's controls above show them, a XAML `StringFormat` does
not. For a binding that must show them, give it the format culture in code:

```csharp
PriceText.SetBinding(TextBlock.TextProperty, new Binding(nameof(Price))
{
    StringFormat = "N2",
    ConverterCulture = CultureManager.FormatCulture,
});
```

A binding keeps the `ConverterCulture` it was made with, so make it again when the format culture changes
(`CultureManager.FormatCultureChanged`).

### 🗂️ The App's Languages

`CultureManager.SupportedCultures` tells which languages the app is translated into. Every `LanguageSelector` without
languages of its own (also the one in the settings dialog) then lists these, in this order, instead of the languages
Atc itself is translated into. Set it at start-up:

```csharp
CultureManager.SupportedCultures = [CultureInfo.GetCultureInfo("en-US"), CultureInfo.GetCultureInfo("da-DK")];
```

### 💾 Keep the User's Pick

`UiCulturePreference.Start` chooses the language the app starts in and keeps the user's pick in a small JSON file:

```csharp
// App start-up, after SupportedCultures
UiCulturePreference.Start(
    Path.Combine(appDataFolder, "language.json"),
    configured: options.Language is { Length: > 0 } language ? new CultureInfo(language) : null,
    fallback: CultureInfo.GetCultureInfo("en-US"));
```

- The language to start in is the one picked last when it is offered, else the configured one, else Windows' display
  language for the user (`UiCulturePreference.WindowsLanguage`, not the language Windows was installed in) when it is
  offered, else the fallback (`UiCulturePreference.Choose`, also for a rule of the app's own). A language
  counts as offered when one of `SupportedCultures` has its name or its language (`da` for `da-DK`); without
  `SupportedCultures`, every language counts.
- After the start, each change of `CultureManager.UiCulture` is saved: a pick in a `LanguageSelector` with
  `SwitchesUiCulture`, or the language a settings dialog sets on Save. The language the app starts in is not saved, so
  until the user picks, a change of the configured language still counts. A language set back is a change too: Cancel
  after a preview (`AppearanceSnapshot.Apply` in Atc.Wpf.Theming) saves the language the app showed before.
- A missing or damaged file counts as no pick; a file that can't be read or written is traced, never thrown.
  `UiCulturePreference.Stop()` stops the saving; `ReadSaved` and `Save` read and write the file directly.

### 🔔 Subscribing to Culture Changes

`CultureManager.UiCultureChanged` never keeps a subscriber alive, so a control does not need `-=` in its `Unloaded` handler:

- An instance-method handler, or a lambda that uses `this`, lives as long as that object and ends when it is collected.
- A lambda that captures only locals has no owner to follow, so it lives until you remove it with `-=`. Keep the delegate in a field if you need to remove it.
- A subscriber that belongs to another UI thread is called on that thread.

```csharp
public MyView()
{
    InitializeComponent();

    // Ends when this view is collected; no -= needed.
    CultureManager.UiCultureChanged += (_, e) => Title = Resources.Word.About;
}
```

By understanding and utilizing CurrentUICulture, satellite assemblies, and .resx files, 
developers can create highly adaptable .NET applications that cater to a global audience. 🌐🌍🌎
