# 🪟 WindowPlacementHelper

Saves where a window is and restores it at the next start: its position and size, whether it is maximized, and the size it goes back to from maximized. The placement is a short XML text that the app keeps where it likes.

## 📍 Namespace

```csharp
using Atc.Wpf.Helpers;
```

The `Window` extension methods `GetPlacement()` and `SetPlacement(xml)` are in `System.Windows`.

## 🚀 Usage

```csharp
public partial class MainWindow : Window
{
    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        this.SetPlacement(Settings.Default.MainWindowPlacement);
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        base.OnClosing(e);
        Settings.Default.MainWindowPlacement = this.GetPlacement();
        Settings.Default.Save();
    }
}
```

| Method | Description |
|---|---|
| `WindowPlacementHelper.GetPlacement(nint windowHandle)` | The window's placement as XML |
| `WindowPlacementHelper.SetPlacement(nint windowHandle, string placementXml)` | Puts the window where the XML says |
| `window.GetPlacement()` | The same for a WPF `Window` |
| `window.SetPlacement(placementXml)` | The same for a WPF `Window` |

## 📝 Notes

- Restore the placement in `OnSourceInitialized`, when the window has its handle and before it shows; there is no handle before that, and nothing happens.
- A window saved while minimized comes back as a normal window.
- An empty text, and XML that can't be read, leave the window where it is.
- The placement is Windows' own (`GetWindowPlacement` / `SetWindowPlacement`), so a maximized window keeps the size it goes back to.

## 🔗 Related

- **NiceWindow** (`Atc.Wpf.Theming`) - `SaveWindowPosition="True"` saves and restores the placement without code, in `user.config` or in a JSON file with `JsonFileWindowPlacementSettings`: [Theming](../../../docs/Theming/@Readme.md)
- **RecentItemsStore** - Recently used folders and files in a JSON file: [RecentItemsStore_Readme.md](../Collections/RecentItemsStore_Readme.md)
