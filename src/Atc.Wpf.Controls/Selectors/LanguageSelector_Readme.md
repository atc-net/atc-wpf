# 🌐 LanguageSelector

A dropdown selector for choosing languages/locales with flag indicators and culture-aware display.

## 🔍 Overview

`LanguageSelector` provides a ComboBox-style dropdown populated with languages, showing flag icons and localized language names. It supports filtering to only show application-supported languages, automatic UI culture switching on selection, and configurable flag rendering styles.

## 📍 Namespace

```csharp
using Atc.Wpf.Controls.Selectors;
```

## 🚀 Usage

```xml
<selectors:LanguageSelector
    SelectedKey="{Binding SelectedLanguageCode, Mode=TwoWay}"
    UseOnlySupportedLanguages="True"
    SwitchesUiCulture="True" />
```

### The App's Own Languages, Each Named in Itself

List the languages the app is translated into, name each in its own language, and keep the choice as a culture
name:

```xml
<atc:LanguageSelector
    Cultures="en-US;da-DK"
    NameStyle="Native"
    SelectedCultureName="{Binding Path=Language}" />
```

The list shows "English" and "Dansk" whatever the UI language is, so someone who switched to a language they can't
read finds their own. `SelectedCultureName` binds two-way by default and reads "da-DK"; picking a language switches the
app to it (`SwitchesUiCulture`, on by default).

From code: `selector.Cultures = [CultureInfo.GetCultureInfo("en-US"), CultureInfo.GetCultureInfo("da-DK")];`

To give every selector in the app (also the one in the settings dialog) the same languages, set them once at
start-up instead:

```csharp
CultureManager.SupportedCultures = [CultureInfo.GetCultureInfo("en-US"), CultureInfo.GetCultureInfo("da-DK")];
```

## ⚙️ Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `SelectedKey` | `string` | `""` | The selected language's LCID ("1030") |
| `SelectedCultureName` | `string` | `""` | The selected language's culture name ("da-DK"), kept in step with `SelectedKey`. Binds two-way by default; empty for no selection or the first item |
| `Cultures` | `IList<CultureInfo>?` | `null` | The languages to list, in this order. In XAML: `Cultures="en-US;da-DK"` |
| `NameStyle` | `LanguageNameStyle` | `UiLanguage` | `UiLanguage` ("Danish" in an English UI), `Native` ("Dansk") or `NativeAndUiLanguage` ("Dansk (Danish)") |
| `UseOnlySupportedLanguages` | `bool` | `true` | Without `Cultures`: list the supported languages, the app's own (`CultureManager.SupportedCultures`) when it sets them, otherwise the ones Atc is translated into. `false` lists every language |
| `RenderFlagIndicatorType` | `RenderFlagIndicatorType` | `Flat16` | Flag icon style |
| `DropDownFirstItemType` | `DropDownFirstItemType` | `None` | First item type |
| `DefaultCultureIdentifier` | `string` | `""` | Default culture for selection |
| `SwitchesUiCulture` | `bool` | `true` | Auto-switch UI culture on selection. Called `UpdateUiCultureOnChangeEvent` up to 5.2.0; the old name still works but is obsolete |

## 📡 Events

| Event | Type | Description |
|-------|------|-------------|
| `SelectorChanged` | `EventHandler<ValueChangedEventArgs<string?>>` | Raised when selection changes |

## 📝 Notes

- The control keeps the inherited `DataContext`, so bindings on it resolve against your view model. `SelectedKey` binds one-way by default; use `Mode=TwoWay` to get the user's pick back
- When `SwitchesUiCulture` is true, selecting a language changes the application's UI culture. The
  switch comes first: the new `SelectedCultureName` and `SelectorChanged` arrive with the app already in the new
  language, so a view model can rebuild its code-made texts when the name changes. Every pick switches, also a
  quick second one
- `SelectedCultureName` is empty only for no language (the first item, or the clear button): showing the list in
  another language or making it again leaves the bound name alone
- Without a `SelectedKey` (or `DefaultCultureIdentifier`), the selector shows the app's language,
  `CultureManager.UiCulture`, not the calling thread's culture (which an async flow can keep old), and keeps
  following it when the app changes language. That choice of its own never changes the app's language, also when
  the app's language is not in the list (the first language is shown then). A `SelectedKey` the app gives, or one
  the user picks, stays as it is when the app's language changes
- Language names are localized based on the current UI culture (`NameStyle="UiLanguage"`). Atc has translations for
  Danish, German and English; a language Atc doesn't list (a neutral culture such as "da", or a custom one) keeps its
  English name in that style
- The app's own list (`Cultures` or `CultureManager.SupportedCultures`) keeps its order, and a language is named with
  its country only when it is listed more than once ("English - United States", "English - United Kingdom"). Atc's
  lists are sorted by name as before
- Languages are told apart by LCID (`SelectedKey`): a culture with the same LCID as one listed before it is left out
  with a trace warning. Custom cultures share LCID 4096, so list one custom culture at most, and select it by
  `SelectedCultureName`
- A flag shows a country, not a language (`en-US` and `en-GB` get different flags). Set `RenderFlagIndicatorType="None"`
  for no flags; a neutral culture ("da") has none
- Typing in the drop-down finds a language by the start of the name shown
- Changing `Cultures`, `NameStyle` or `UseOnlySupportedLanguages` after the list is shown makes the list again. A
  shown default is chosen again from the new list; a given key stays

## 🔗 Related Controls

- **CountrySelector** - Country selector with flags
- **LabelLanguageSelector** - Labeled form version

## 🎮 Sample Application

See the LanguageSelector sample in the Atc.Wpf.Sample application under **Wpf.Controls > Selectors > LanguageSelector** for interactive examples.
