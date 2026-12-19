# ℹ️ AboutDialogBox

The About box: the application's logo or icon, name, version, description, copyright, links and any additional text. `AboutView` is the same content for a ribbon backstage or a tab.

## 🔍 Overview

`AboutDialogBox` is a `NiceDialogBox` that hosts an `AboutView`. Everything it shows comes from `AboutDialogBoxSettings`; what is not set comes from the entry assembly (product name, informational version, description and copyright) and the owner window (icon). The links are Website, Source code, License and any extra `AboutLink`.

## 📍 Namespace

```csharp
using Atc.Wpf.AppVersion.Dialogs;
```

## 🚀 Usage

### The dialog

```csharp
var settings = new AboutDialogBoxSettings
{
    ApplicationName = "Storage Organizer",
    Description = "Keeps your drives tidy.",
    RepositoryUrl = new Uri("https://github.com/atc-net-apps/atc-soft-storage-organizer"),
};

new AboutDialogBox(mainWindow, settings).ShowDialog();
```

With `AddAtcAppVersion`, call `IAppVersionDialogService.ShowAbout()`; it uses `AppVersionOptions.About` and the installed version.

### With a logo and additional text

```csharp
var settings = new AboutDialogBoxSettings
{
    ApplicationName = "Storage Organizer",
    Logo = new BitmapImage(new Uri("pack://application:,,,/MyApp;component/Assets/logo.png")),
    LogoHeight = 48,
    ShowIcon = false,   // the logo already shows the brand
    AdditionalText = "Licensed to the model railway club." + Environment.NewLine + "Support: support@example.com",
};
```

In appsettings.json the images are a pack URI or a file path (`"Logo": "pack://application:,,,/MyApp;component/Assets/logo.png"`).
For controls of your own (a table, buttons), use `AboutView.ExtraContent`, or `dialog.AboutView.ExtraContent` on the dialog.

### In a backstage tab

```xml
<fluent:BackstageTabItem Header="About">
    <atc:AboutView Settings="{Binding Path=AboutSettings}" Version="{Binding Path=Version}">
        <atc:AboutView.ExtraContent>
            <TextBlock Text="{Binding Path=ConnectedHub}" />
        </atc:AboutView.ExtraContent>
    </atc:AboutView>
</fluent:BackstageTabItem>
```

## ⚙️ Properties

`AboutDialogBoxSettings`:

| Property | Type | Default | Description |
|---|---|---|---|
| `ApplicationName` | `string?` | entry assembly product | The name in the title and the header |
| `ApplicationNameProvider` | `Func<string?>?` | `null` | Gives the name each time the box opens, such as in the user's language; wins over `ApplicationName` when it gives a text |
| `Icon` | `ImageSource?` | owner window icon | The icon, 64 x 64 next to the name |
| `ShowIcon` | `bool` | `true` | Show the icon; turn it off when the logo shows the brand |
| `Logo` | `ImageSource?` | `null` | A logo above the name, keeping its aspect ratio |
| `LogoHeight` | `double` | 56 | The height of the logo |
| `Description` | `string?` | entry assembly description | A line about the application |
| `DescriptionProvider` | `Func<string?>?` | `null` | Gives the description each time the box opens; wins over `Description` when it gives a text |
| `Copyright` | `string?` | entry assembly copyright | The copyright line |
| `WebsiteUrl` | `Uri?` | `null` | The Website link |
| `RepositoryUrl` | `Uri?` | set by `UseGitHub` | The Source code link |
| `LicenseUrl` | `Uri?` | `null` | The License link |
| `Links` | `IList<AboutLink>` | empty | More links |
| `AdditionalText` | `string?` | `null` | Text below the links, e.g. a licensee or a support line; line breaks are kept |
| `AdditionalTextProvider` | `Func<string?>?` | `null` | Gives the additional text each time the box opens; wins over `AdditionalText` when it gives a text |
| `Width` / `Height` | `double` | 460 / 340 | The dialog size |

`AboutView`:

| Property | Type | Default | Description |
|---|---|---|---|
| `Settings` | `AboutDialogBoxSettings?` | `null` | What to show |
| `Version` | `ApplicationVersion?` | entry assembly | The version shown |
| `ExtraContent` | `object?` | `null` | Shown below the links; keeps the view's DataContext |

## 📝 Notes

- Only http and https links are opened.
- With a logo or a longer additional text, raise `Height`; the content scrolls when it does not fit.
- An image loaded from a file path stays open while the application runs; keep it in the installation folder.
- The texts are translated (English, Danish, German) and follow runtime language changes.
- An app in more languages gives its name and description with the providers, read on the UI thread each time the box
  opens: `ApplicationNameProvider = () => Resources.Word.AppName` instead of setting the texts again after each language
  switch. They are set in code; appsettings.json keeps the fixed texts.

## 🔗 Related Controls

- `ApplicationUpdateDialogBox`
- `NiceDialogBox` (Atc.Wpf.Theming)

## 🎮 Sample Application

**Wpf.AppVersion > AboutView** (the "Texts from providers" option shows the `...Provider` functions read each time it opens)
