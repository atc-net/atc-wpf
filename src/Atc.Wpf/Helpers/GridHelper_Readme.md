# 🔢 GridHelper

Works out how many rows a grid of equal tiles needs, such as camera views or thumbnails, so that the tiles fill a 4:3 or a 16:9 screen without leaving most of it empty.

## 📍 Namespace

```csharp
using Atc.Wpf.Helpers;
```

## 🚀 Usage

```csharp
var rows = GridHelper.CalculatorRowCountByScreenFormat169(cameras.Count);
var columns = (cameras.Count + rows - 1) / rows;

// TilesGrid is a UniformGrid
TilesGrid.Rows = rows;
TilesGrid.Columns = columns;
```

| Method | Description |
|---|---|
| `CalculatorRowCountByScreenFormat43(int itemCount)` | The number of rows for `itemCount` tiles on a 4:3 screen |
| `CalculatorRowCountByScreenFormat169(int itemCount)` | The number of rows for `itemCount` tiles on a 16:9 screen, which takes more columns |

| Tiles | Rows on 4:3 | Rows on 16:9 |
|---:|---:|---:|
| 1 | 1 | 1 |
| 4 | 2 | 2 |
| 6 | 2 | 2 |
| 8 | 3 | 2 |
| 9 | 3 | 3 |

## 📝 Notes

- The columns are the tiles divided by the rows, rounded up; the last row can have fewer tiles.
- 0 or 1 tile gives 1 row.

## 🔗 Related

- **UniformSpacingPanel**, **AutoGrid** and the other panels (`Atc.Wpf.Controls`): [Layouts](../../../docs/Layouts/@Readme.md)
