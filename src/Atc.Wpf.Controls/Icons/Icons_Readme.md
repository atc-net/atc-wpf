# 🎨 Icons

## 🔍 Overview

The built-in icon set: line drawings in a 24 × 24 box, drawn with a round 2-unit stroke, one static class per
category. `IconButton` and `IconToggleButton` draw them (their built-in kinds use these icons), and any of them can be
a button's own icon. Every icon is parsed once and frozen, so any number of controls share it.

## 📍 Namespace

```csharp
using Atc.Wpf.Controls.Icons;
```

The namespace is mapped into the `atc` XAML namespace.

## 🚀 Usage

```xml
<atc:IconButton Icon="{x:Static atc:WeatherIcons.Sun}" Label="Light theme" />

<atc:IconToggleButton
    CheckedIcon="{x:Static atc:TextIcons.Bold}"
    UncheckedIcon="{x:Static atc:TextIcons.Bold}"
    HighlightWhenOn="True"
    Label="Bold" />
```

```csharp
var icon = ActionIcons.Trash;

// An own icon in the same style: path data in a 24 x 24 box, optionally turned.
public static Geometry Turnout { get; } = IconGeometries.Create("M3,18 H8 C12,18 15,11 21,9 M14,18 H21");
```

## 🗂️ Categories

| Class | Icons |
|-------|-------|
| `ActionIcons` | `Plus`, `Minus`, `Trash`, `Edit`, `EditOff`, `Save`, `Cross`, `Refresh`, `Copy`, `Scissors`, `Clipboard`, `ClipboardCheck`, `Undo`, `Redo`, `UndoAll`, `RedoAll`, `Search`, `Eraser`, `Check`, `Download`, `Upload`, `Export`, `Import`, `Printer`, `ZoomIn`, `ZoomOut`, `ZoomToFit`, `Gear`, `Filter`, `FilterOff`, `Share`, `Sort`, `List`, `Adjust`, `Attachment`, `Bookmark`, `Reply`, `ReplyAll`, `Crop`, `Shuffle`, `Repeat`, `History` |
| `NavigationIcons` | `ArrowLeft`, `ArrowRight`, `ArrowUp`, `ArrowDown`, `ChevronDown`, `ChevronRight`, `ChevronsLeft`, `ChevronsRight`, `ArrowsOut`, `ArrowsIn`, `ArrowsOpposite`, `ArrowSingle`, `Home`, `Menu`, `More`, `Route`, `Compass`, `Map`, `Road`, `Flag`, `ArrowUpRight`, `ArrowDownRight`, `ArrowDownLeft`, `ArrowUpLeft`, `ArrowsMove`, `ChevronUp`, `ChevronLeft`, `ChevronsUp`, `ChevronsDown`, `ChevronsUpRight`, `ChevronsDownRight`, `ChevronsDownLeft`, `ChevronsUpLeft`, `Globe`, `MapMarker` |
| `MediaIcons` | `Play`, `Pause`, `Stop`, `Record`, `RecordOff`, `SoundOn`, `SoundOff`, `Camera`, `Image`, `Film`, `Music`, `Headphones`, `Eject`, `Microphone`, `FastForward`, `Rewind`, `SkipNext`, `SkipPrevious`, `Video`, `Radio` |
| `StatusIcons` | `Information`, `InformationOff`, `Warning`, `WarningOff`, `Error`, `ErrorOff`, `Critical`, `Help`, `Bug`, `Shield`, `ThumbsUp`, `ThumbsDown`, `Heart`, `Hourglass`, `Signal`, `Blocked`, `Lightning`, `Target` |
| `ObjectIcons` | `LockClosed`, `LockOpen`, `Pin`, `PinOff`, `StarFilled`, `StarOutline`, `Bell`, `BellOff`, `Lamp`, `LampOff`, `Flask`, `Chip`, `Cube`, `Square`, `ClockAnalog`, `ClockDigital`, `Window`, `Calendar`, `Book`, `Briefcase`, `Gift`, `Wrench`, `Key`, `Keyboard`, `Phone`, `CreditCard`, `Barcode`, `QrCode`, `Certificate`, `Laptop`, `Mouse`, `HardDrive`, `Calculator`, `Wallet`, `ShoppingCart`, `Ticket`, `Trophy`, `Medal`, `Crown`, `Robot`, `Hammer`, `Umbrella`, `Building`, `Archive`, `Diamond`, `Anchor`, `Terminal` |
| `ViewIcons` | `EyeOpen`, `EyeClosed`, `Grid`, `GridOff`, `Rulers`, `RulersOff`, `Measure`, `MeasureOff`, `Crosshair`, `CrosshairOff`, `Number`, `NumberOff`, `Tag`, `TagOff`, `AutoScroll`, `AutoScrollOff`, `Magnet`, `MagnetOff` |
| `TextIcons` | `Bold`, `Italic`, `Underline`, `Strikethrough`, `Regex`, `RegexOff`, `Wrap`, `WrapOff`, `AlignLeft`, `AlignCenter`, `AlignRight`, `Font` |
| `FileIcons` | `Folder`, `File`, `FileText`, `FileImage`, `FileCode`, `FolderOpen` |
| `CommunicationIcons` | `Mail`, `Comment`, `Inbox`, `Megaphone`, `Newspaper`, `Send`, `MailOpen` |
| `PeopleIcons` | `User`, `Users`, `UserAdd`, `Hand`, `IdCard` |
| `DataIcons` | `ChartBar`, `ChartLine`, `ChartPie`, `Table`, `Database`, `Gauge`, `Hierarchy` |
| `TransportIcons` | `Truck`, `Car`, `Bus`, `Plane`, `Train`, `Bicycle` |
| `ConnectivityIcons` | `PlugIn`, `PlugOut`, `Link`, `LinkOff`, `Broadcast`, `BroadcastOff`, `Server`, `Power`, `PowerOff`, `Cloud`, `CloudDownload`, `CloudUpload`, `Wifi`, `Rss` |
| `WeatherIcons` | `Sun`, `Moon`, `Rain`, `Snowflake`, `Wind`, `Thermometer`, `Fire`, `Leaf` |

`IconBrushes` holds the fixed colours of colour mode: `Locked`, `Unlocked`, `Amber`, `Good`, `Bad`, `On`, `Off`.
`IconGeometries` creates icons (`Create`) and brushes (`CreateBrush`) in the same style.

## 🌐 Labels

The translated labels of the built-in kinds are in `Atc.Wpf.Controls.Resources.IconLabels` (English, Danish and
German). A key is the category followed by the name, in PascalCase: `ActionDelete`, `NavigationForward`,
`MediaPlaying`, `ObjectLocked`.

```xml
<atc:IconButton Icon="{x:Static atc:ActionIcons.Trash}" Label="{x:Static controlsRes:IconLabels.ActionDelete}" />
```

## 📝 Notes

- A name without `Off` is the plain or "on" drawing; `…Off` is the struck-through or "off" drawing of the same thing.
- A new icon goes in the class of its category; a new category is a new `…Icons` class in this namespace.

## 🔗 Related Controls

- **IconButton** - a button with one icon
- **IconToggleButton** - a toggle with an on and an off icon

## 🎮 Sample Application

See the sample in **Wpf.Controls > Icons > Icons**.
