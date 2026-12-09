# 🏳️ CountryFlags and FlagImage

The country flags embedded in Atc.Wpf.Controls, for an app's own controls.

## 🔍 Overview

`CountrySelector` and `LanguageSelector` show a 16 px flag next to each country. The same flags (flat and shiny,
one per ISO 3166 two-letter country code) are available to apps:

- `CountryFlags.Get(countryCode, flagType)` returns the flag as a frozen `ImageSource`, or `null` when there is no
  flag for the code.
- `CountryFlags.CountryCodes(flagType)` lists the codes there is a flag for.
- `FlagImage` is an `Image` that shows the flag of its `CountryCode`, for XAML.

## 📍 Namespace

```csharp
using Atc.Wpf.Controls.Icons;      // CountryFlags, FlagImage
using Atc.Wpf.Controls.Selectors;  // RenderFlagIndicatorType
```

In XAML `FlagImage` is in the `atc` namespace (`xmlns:atc="https://github.com/atc-net/atc-wpf/tree/main/schemas"`).

## 🚀 Usage

In XAML:

```xml
<atc:FlagImage CountryCode="DE" />
<atc:FlagImage CountryCode="{Binding CountryCode}" FlagType="Shiny16" />
```

In code, for example as the icon of a segment or a menu item:

```csharp
ImageSource? flag = CountryFlags.Get("DK");

if (flag is not null)
{
    segment.Icon = new Image { Source = flag, Width = 16, Height = 16 };
}
```

## ⚙️ API

| Member | Type | Default | Description |
|--------|------|---------|-------------|
| `CountryFlags.Get(countryCode, flagType)` | `ImageSource?` | `Flat16` | The flag of a country code ("DE", "dk", case is ignored); `null` for an unknown code, an empty code or `RenderFlagIndicatorType.None` |
| `CountryFlags.CountryCodes(flagType)` | `IReadOnlyCollection<string>` | `Flat16` | The upper-case codes there is a flag for, sorted; empty for `None` |
| `FlagImage.CountryCode` | `string?` | `null` | The country code to show the flag of |
| `FlagImage.FlagType` | `RenderFlagIndicatorType` | `Flat16` | `Flat16` or `Shiny16`; `None` shows nothing |

## 📝 Notes

- The flags are loaded once and shared with `CountrySelector` and `LanguageSelector`. They are frozen, so they can be
  used from any thread
- Every flag is 16 × 16 pixels. `FlagImage` uses `Stretch="None"`, so it shows the flag at its own size; set
  `Stretch`, `Width` and `Height` to draw it larger
- `FlagImage` shows nothing for a code without a flag; it does not throw

## 🔗 Related Controls

- **CountrySelector** - Country drop-down with flags
- **LanguageSelector** - Language drop-down with flags
- **Icons** - The built-in icon set (`ActionIcons`, `NavigationIcons`, …), drawn as geometries

## 🎮 Sample Application

See the CountryFlags sample in the Atc.Wpf.Sample application under **Wpf.Controls > Icons > CountryFlags**.
