# 🕘 RecentItemsStore

A short list of recently used items (folders, files), newest first, kept in a JSON file the app names.

## 🔍 Overview

"Open a folder you opened before" is common: recordings, projects, exports. `RecentItemsStore` keeps that list:

- `Add` puts an item at the top; an item already in the list moves there (compared without case, and `C:\Foo\`
  is `C:\Foo`), and the oldest goes when the list is full
- the file is a plain JSON array of strings, newest first, so it can be read and written by hand or by other code
- a missing or damaged file is an empty list, and a failed write is ignored: the choice still works, it just isn't
  remembered
- an item that no longer exists is kept (a network folder can be offline for now); only `Remove` and `Clear` drop
  items

`DirectoryPicker`, `FilePicker` and their `Label*` forms take a store in `RecentStore` and show it as a drop-down.

## 📍 Namespace

```csharp
using Atc.Wpf.Collections;
```

## 🚀 Usage

```csharp
var recentFolders = new RecentItemsStore(
    Path.Combine(appDataFolder, "recent-folders.json"),
    capacity: 5);

recentFolders.Add(@"\\nas\recordings\2026");   // to the top, saved
IReadOnlyList<string> folders = recentFolders.Items;
```

```xml
<atc:DirectoryPicker Value="{Binding Folder}" RecentStore="{Binding RecentFolders}" />
```

## ⚙️ Members

| Member | Description |
|--------|-------------|
| `RecentItemsStore(filePath, capacity = 10, comparer = null)` | The JSON file, the most items kept, and how items are compared (default: without case) |
| `Items` | The items, newest first; read from the file the first time |
| `Add(item)` | Puts the item at the top, removes its duplicate, keeps the capacity, saves |
| `Remove(item)` | Removes the item and saves; `true` when it was there |
| `Clear()` | Removes every item and saves |
| `Reload()` | Reads the file again, for changes made elsewhere |
| `PropertyChanged` | Raised for `Items` when the list changes, on the thread that changed it |
| `FilePath`, `Capacity`, `Comparer` | The settings it was made with |

## 📝 Notes

- Every change reads the file again before it writes, under a lock per file, so two stores on one file (two windows)
  don't undo each other's changes. A write goes to a temporary file that then replaces the old one
- Surrounding white space and a trailing directory separator are dropped, but not the separator of a root (`C:\`)
- Blank entries, duplicates and entries beyond the capacity in a file written by hand are left out when it is read
- `RecentOpenFileHelper` (Atc.Wpf.Controls) keeps its own file format with time stamps and is not built on this store

## 🔗 Related

- **DirectoryPicker** / **FilePicker** - Show a store as a recent drop-down
- **JsonFileWindowPlacementSettings** - Keeps window placement in a JSON file the same way