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

1429 icons in 35 categories.

| Class | Icons |
|-------|-------|
| `ActionIcons` | `Plus`, `Minus`, `Trash`, `Edit`, `EditOff`, `Save`, `Cross`, `Refresh`, `Copy`, `Scissors`, `Clipboard`, `ClipboardCheck`, `Undo`, `Redo`, `UndoAll`, `RedoAll`, `Search`, `Eraser`, `Check`, `Download`, `Upload`, `Export`, `Import`, `Printer`, `ZoomIn`, `ZoomOut`, `ZoomToFit`, `Gear`, `Filter`, `FilterOff`, `Share`, `Sort`, `List`, `Adjust`, `Attachment`, `Bookmark`, `BookmarkFilled`, `Reply`, `ReplyAll`, `Crop`, `Shuffle`, `Repeat`, `History`, `PlusCircle`, `MinusCircle`, `ExternalLink`, `FullscreenExit`, `Login`, `Logout`, `Sync`, `Duplicate`, `Merge`, `Split`, `Lasso`, `Cursor`, `RotateLeft`, `RotateRight`, `FlipHorizontal`, `FlipVertical`, `Select`, `Group`, `Ungroup`, `Clean`, `SortAscending`, `SortDescending`, `SortAlphabetical`, `CopyPath`, `Rotate180`, `Override`, `DragHandle` |
| `NavigationIcons` | `ArrowLeft`, `ArrowRight`, `ArrowUp`, `ArrowDown`, `ChevronDown`, `ChevronRight`, `ChevronsLeft`, `ChevronsRight`, `ArrowsOut`, `ArrowsIn`, `ArrowsOpposite`, `ArrowSingle`, `Home`, `Menu`, `More`, `Route`, `Compass`, `Map`, `Road`, `Flag`, `ArrowUpRight`, `ArrowDownRight`, `ArrowDownLeft`, `ArrowUpLeft`, `ArrowsMove`, `ChevronUp`, `ChevronLeft`, `ChevronsUp`, `ChevronsDown`, `ChevronsUpRight`, `ChevronsDownRight`, `ChevronsDownLeft`, `ChevronsUpLeft`, `Globe`, `MapMarker`, `ArrowToTop`, `ArrowToRight`, `ArrowToBottom`, `ArrowToLeft`, `ArrowCircleUp`, `ArrowCircleRight`, `ArrowCircleDown`, `ArrowCircleLeft`, `ArrowCornerUpRight`, `ArrowCornerUpLeft`, `ArrowCornerDownRight`, `ArrowCornerDownLeft`, `ArrowUTurnLeft`, `ArrowUTurnRight`, `ArrowsUpDown`, `ArrowsLeftRight`, `ArrowsDiagonal`, `ArrowsDiagonalBack`, `CaretUp`, `CaretRight`, `CaretDown`, `CaretLeft`, `MenuVertical`, `MenuGrid`, `Breadcrumb`, `FirstPage`, `LastPage`, `Pagination`, `Signpost`, `Waypoints`, `Directions`, `NavigationArrow`, `MapMarkerAdd`, `MapMarkerRemove`, `MapMarkerOff`, `Pinpoint`, `Distance`, `Elevation` |
| `MediaIcons` | `Play`, `Pause`, `Stop`, `Record`, `RecordOff`, `SoundOn`, `SoundOff`, `Camera`, `Image`, `Film`, `Music`, `Headphones`, `Eject`, `Microphone`, `FastForward`, `Rewind`, `SkipNext`, `SkipPrevious`, `Video`, `Radio`, `Playlist`, `Album`, `Equalizer`, `VolumeLow`, `VolumeUp`, `VolumeDown`, `MicrophoneOff`, `CameraOff`, `VideoOff`, `Subtitles`, `Cast`, `PictureInPicture`, `Gallery`, `PlayCircle`, `PauseCircle`, `Podcast`, `Clapperboard`, `MotionRecording`, `PlaybackSpeed`, `EventsOnly`, `FrameForward`, `FrameBack`, `VideoStream`, `MainStream`, `SubStream`, `Codec`, `EndOfStream` |
| `StatusIcons` | `Information`, `InformationOff`, `Warning`, `WarningOff`, `Error`, `ErrorOff`, `Critical`, `Help`, `Bug`, `Shield`, `ThumbsUp`, `ThumbsDown`, `Heart`, `HeartFilled`, `Hourglass`, `Signal`, `Blocked`, `Lightning`, `Target`, `CheckCircle`, `CheckDouble`, `WarningCircle`, `Pending`, `InProgress`, `Loading`, `Online`, `Offline`, `Busy`, `Away`, `New`, `Partial`, `Scheduled`, `ConfidenceLevel`, `Stalled`, `Starting`, `Stopping` |
| `ObjectIcons` | `LockClosed`, `LockOpen`, `Pin`, `PinOff`, `StarFilled`, `StarOutline`, `Bell`, `BellOff`, `Lamp`, `LampOff`, `Flask`, `Chip`, `Cube`, `Square`, `ClockAnalog`, `ClockDigital`, `Window`, `Calendar`, `Book`, `Briefcase`, `Gift`, `Wrench`, `Key`, `Keyboard`, `Phone`, `CreditCard`, `Barcode`, `QrCode`, `Certificate`, `Laptop`, `Mouse`, `HardDrive`, `Calculator`, `Wallet`, `ShoppingCart`, `Ticket`, `Trophy`, `Medal`, `Crown`, `Robot`, `Hammer`, `Umbrella`, `Building`, `Archive`, `Diamond`, `Anchor`, `Terminal`, `FileCabinet`, `Construction`, `DateFrom`, `DateTo`, `TimeSpan` |
| `ViewIcons` | `EyeOpen`, `EyeClosed`, `Grid`, `GridOff`, `Rulers`, `RulersOff`, `Measure`, `MeasureOff`, `Crosshair`, `CrosshairOff`, `Number`, `NumberOff`, `Tag`, `TagOff`, `AutoScroll`, `AutoScrollOff`, `Magnet`, `MagnetOff`, `LayoutColumns`, `LayoutRows`, `SidebarLeft`, `SidebarRight`, `PanelTop`, `PanelBottom`, `SplitHorizontal`, `SplitVertical`, `Layers`, `Focus`, `Contrast`, `Dashboard`, `Tree`, `ListView`, `Thumbnails`, `Preview`, `ExpandAll`, `CollapseAll`, `Tabs`, `ThemeSystem`, `BoundingBox`, `BoundingBoxOff`, `Grid1x1`, `Grid2x2`, `Grid3x3`, `Grid4x4`, `GridAuto`, `ActualSize`, `CornerTopLeft`, `CornerTopRight`, `CornerBottomRight`, `CornerBottomLeft`, `LayerAdd`, `LayerRemove`, `LayerSolo`, `LayersAllOn`, `MoveToLayer`, `LayoutReset`, `LayoutRestore`, `WindowsCloseAll` |
| `TextIcons` | `Bold`, `Italic`, `Underline`, `Strikethrough`, `Regex`, `RegexOff`, `Wrap`, `WrapOff`, `AlignLeft`, `AlignCenter`, `AlignRight`, `Font`, `Heading`, `ListNumbers`, `ListChecks`, `Quote`, `Code`, `CodeBlock`, `IndentIncrease`, `IndentDecrease`, `Superscript`, `Subscript`, `Highlight`, `TextColor`, `ClearFormatting`, `LineSpacing`, `Columns`, `SpellCheck`, `Justify`, `ChangeCase`, `TextSize`, `ReadingWidth`, `WordCount`, `Encoding`, `Footnote`, `HorizontalRule` |
| `FileIcons` | `Folder`, `File`, `FileText`, `FileImage`, `FileCode`, `FolderOpen`, `FileAdd`, `FileRemove`, `FileCheck`, `FileWarning`, `FileSearch`, `FileLock`, `FileZip`, `FileAudio`, `FileVideo`, `FileSpreadsheet`, `FileChart`, `FileCopy`, `FileExport`, `FileImport`, `FileDownload`, `FileUpload`, `FolderAdd`, `FolderRemove`, `FolderCheck`, `FolderLock`, `FolderSearch`, `FolderTree`, `Notebook`, `FileEdit`, `FileBroken`, `FileMissing`, `FileMove`, `FolderMove`, `FolderError`, `FolderNested`, `FileXml`, `FileSize`, `FileSidecar`, `FileTemplate` |
| `CommunicationIcons` | `Mail`, `Comment`, `Inbox`, `Megaphone`, `Newspaper`, `Send`, `MailOpen`, `Chat`, `CommentAdd`, `CommentCheck`, `CommentOff`, `MailAdd`, `MailCheck`, `Outbox`, `PhoneCall`, `PhoneMissed`, `PhoneOff`, `Voicemail`, `VideoCall`, `Translate`, `Mention`, `Postcard`, `Letterbox`, `CommentImportant`, `MessageEvent` |
| `PeopleIcons` | `User`, `Users`, `UserAdd`, `Hand`, `IdCard`, `UserRemove`, `UserCheck`, `UserEdit`, `UserSearch`, `UserCircle`, `Group`, `Family`, `Baby`, `FaceSmile`, `FaceSad`, `FaceNeutral`, `FaceLaugh`, `FaceWink`, `FaceSurprised`, `FaceAngry`, `FaceCool`, `FaceKiss`, `FaceSleep`, `FaceThinking`, `FaceHeartEyes`, `HandPoint`, `HandWave`, `Contact`, `Admin`, `UserSettings`, `Operator` |
| `DataIcons` | `ChartBar`, `ChartLine`, `ChartPie`, `Table`, `Database`, `Gauge`, `Hierarchy`, `ChartArea`, `ChartScatter`, `ChartDonut`, `ChartCandlestick`, `ChartRadar`, `Timeline`, `Kanban`, `Pivot`, `Sum`, `Json`, `DatabaseAdd`, `DatabaseSearch`, `DataFlow`, `Matrix`, `Histogram`, `TrendingUp`, `TrendingDown`, `CountError`, `ColumnInsertLeft`, `ColumnInsertRight`, `RowInsertAbove`, `RowInsertBelow`, `ColumnRemove`, `RowRemove`, `CellsClear` |
| `TransportIcons` | `Truck`, `Car`, `Bus`, `Plane`, `Train`, `Bicycle`, `Ship`, `Sailboat`, `Helicopter`, `Motorcycle`, `Kickscooter`, `Tractor`, `Ambulance`, `FireTruck`, `Taxi`, `Tram`, `SteeringWheel`, `ElectricCar`, `ChargingStation`, `Caravan`, `Forklift` |
| `ConnectivityIcons` | `PlugIn`, `PlugOut`, `Link`, `LinkOff`, `Broadcast`, `BroadcastOff`, `Server`, `Power`, `PowerOff`, `Cloud`, `CloudDownload`, `CloudUpload`, `Wifi`, `Rss`, `Bluetooth`, `BluetoothOff`, `Usb`, `Ethernet`, `Router`, `Modem`, `WifiOff`, `CloudOff`, `Nfc`, `SimCard`, `Network`, `Transfer`, `Hotspot`, `Nas`, `Inbound`, `Outbound`, `ServerOff`, `Discover`, `Ping`, `SignalStrengthNone`, `SignalStrengthLow`, `SignalStrengthMedium`, `SignalStrengthHigh`, `SignalStrengthFull` |
| `WeatherIcons` | `Sun`, `Moon`, `Rain`, `Snowflake`, `Wind`, `Thermometer`, `Fire`, `Leaf`, `Cloudy`, `CloudSun`, `CloudMoon`, `CloudSnow`, `Thunderstorm`, `Drizzle`, `Hail`, `Sleet`, `Fog`, `Tornado`, `Hurricane`, `Sunrise`, `Sunset`, `Rainbow`, `Snowman`, `MoonFull`, `MoonHalf`, `MoonStars`, `Humidity`, `Windsock` |
| `HardwareIcons` | `Monitor`, `DesktopTower`, `ServerRack`, `Ram`, `Gpu`, `Fan`, `Ssd`, `UsbStick`, `SdCard`, `Speaker`, `Webcam`, `Gamepad`, `Joystick`, `Battery`, `BatteryHalf`, `BatteryLow`, `BatteryCharging`, `Resistor`, `Capacitor`, `Diode`, `Led`, `Transistor`, `Inductor`, `Fuse`, `Ground`, `Switch`, `PushButton`, `Potentiometer`, `Relay`, `Motor`, `Servo`, `Sensor`, `Breadboard`, `CircuitBoard`, `Oscilloscope`, `Multimeter`, `SolderingIron`, `Cable`, `UsbPlug`, `HdmiPort`, `EthernetPort`, `Antenna`, `Transformer`, `Crystal`, `Display`, `SevenSegmentDigit`, `Tablet`, `Smartwatch`, `Printer3d`, `SolarPanel`, `Buzzer`, `RotaryKnob`, `AndGate`, `OrGate`, `NotGate`, `NandGate`, `NorGate`, `XorGate`, `BufferGate`, `OpAmp`, `BatteryCell`, `VoltageSource`, `AcSource`, `CurrentSource`, `Ammeter`, `Voltmeter`, `LampSymbol`, `Photodiode`, `Zener`, `Mosfet`, `Thermistor`, `CapacitorPolarized`, `SwitchOpen`, `SwitchClosed`, `WireJunction`, `WifiModule`, `PinHeader`, `I2cBus`, `EncoderWheel`, `Keypad`, `StepperMotor`, `Solenoid`, `Heatsink`, `PowerSupply`, `UsbCPort`, `Probe`, `DiskFull`, `DiskError`, `DiskGuard` |
| `ModelTrainIcons` | `TrackStraight`, `TrackCurve`, `TrackDiagonal`, `TurnoutLeft`, `TurnoutRight`, `ThreeWayTurnout`, `Crossing`, `DoubleSlip`, `BufferStop`, `TrackEnd`, `Turntable`, `TransferTable`, `Isolator`, `Feeder`, `Sleepers`, `SteamLocomotive`, `DieselLocomotive`, `ElectricLocomotive`, `Railcar`, `PassengerCar`, `FreightWagon`, `TankWagon`, `FlatWagon`, `Hopper`, `Caboose`, `ContainerWagon`, `SignalMain`, `SignalDistant`, `SignalShunting`, `Semaphore`, `SemaphoreClear`, `LevelCrossing`, `Barrier`, `TrafficLight`, `Station`, `Platform`, `EngineShed`, `WaterTower`, `SignalBox`, `Factory`, `Houses`, `Barn`, `Windmill`, `Bridge`, `Viaduct`, `Tunnel`, `Mountain`, `Hill`, `DeciduousTree`, `PineTree`, `Bush`, `Pond`, `River`, `RoadPiece`, `Fence`, `LampPost`, `Catenary`, `Crane`, `Bench`, `Throttle`, `Decoder`, `Coupling`, `Uncoupling`, `Headlights`, `Horn`, `Smoke`, `Direction`, `EmergencyStop`, `CommandStation`, `Booster`, `TrackPower`, `TrackPowerOff`, `ShortCircuit`, `Overload`, `OverTemperature`, `ProgrammingTrack`, `CvRead`, `CvWrite`, `OccupancySensor`, `Block`, `BlockFree`, `BlockOccupied`, `BlockReserved`, `Route`, `RouteLocked`, `Interlocking`, `Switchboard`, `FeedbackModule`, `SwitchDecoder`, `RailCom`, `Transponder`, `FastClock`, `Timetable`, `Shuttle`, `AutoTrain`, `GhostTrain`, `TrainNumber`, `Takeover`, `LocoInUse`, `HandheldThrottle`, `Simulator`, `Commissioning`, `Wiring`, `BillOfMaterials`, `Pantograph`, `PantographDown`, `Bell`, `Whistle`, `Sander`, `AirPump`, `WaterPump`, `DrainValve`, `SteamBlowOff`, `NotchUp`, `NotchDown`, `Shunter`, `ShuntingMode`, `Momentum`, `MomentumOff`, `BrakeSound`, `Handbrake`, `CouplerSound`, `BufferSound`, `CabLight`, `InteriorLight`, `MarkerLights`, `LowBeam`, `NumberPlateLight`, `StationAnnouncement`, `CabRadio`, `DoorSound`, `CurveSqueal`, `RailJoint`, `ShovelCoal`, `CraneLift`, `Function`, `FunctionOff`, `DoubleTraction`, `EngineSound`, `SoundOff`, `HighSpeedTrain`, `TrainSet`, `CarCarrier`, `Tender`, `SignalStop`, `SignalGo`, `SignalSlow`, `SignalDark`, `SignalDistantStop`, `SignalDistantGo`, `SignalDistantSlow`, `SignalShuntStop`, `SignalShuntGo`, `SignalKs`, `SpeedIndicator`, `TrackFlex`, `TurnoutCurvedLeft`, `TurnoutCurvedRight`, `TurnoutWye`, `SingleSlip`, `CrossingSquare`, `Rerailer`, `ContactTrack`, `UncouplerTrack`, `TrackAdapter`, `Incline`, `Helix`, `FiddleYard`, `TrainLift`, `Siding`, `PassingLoop`, `PowerSection`, `PowerSectionOff`, `Baseboard`, `Embankment`, `Cutting`, `StationClock`, `StationSign`, `Ballast`, `PlatformRoof`, `Footbridge`, `Overpass`, `BufferStopLit`, `DirectionForward`, `DirectionReverse`, `DirectionToggle`, `SemaphoreSlow`, `SemaphoreDistant`, `SignalStopShuntGo`, `SignalDoubleStop`, `ShuntStopBoard`, `FoulingPoint`, `SignalOff`, `CatenaryOff`, `SceneryOff`, `CommissioningOff`, `TurnoutStraight`, `TurnoutDiverging`, `TrackCurveSharp`, `TrackAdd`, `TrackRemove`, `TracksAutoConnect`, `TrackDesign` |
| `ScienceIcons` | `Atom`, `Molecule`, `Dna`, `Microscope`, `Telescope`, `TestTube`, `Beaker`, `Rocket`, `Satellite`, `Planet`, `Comet`, `Galaxy`, `Pendulum`, `Prism`, `Formula`, `Sigma`, `Pi`, `Radiation`, `PetriDish`, `BunsenBurner`, `RoundFlask`, `Constellation`, `Integral`, `SquareRoot` |
| `DevelopmentIcons` | `GitBranch`, `GitCommit`, `GitMerge`, `GitPullRequest`, `GitPullRequestClosed`, `GitFork`, `GitCompare`, `Container`, `Lambda`, `Variable`, `Function`, `Array`, `Class`, `Interface`, `Breakpoint`, `BreakpointOff`, `StepOver`, `StepInto`, `StepOut`, `Continue`, `Deploy`, `TestPass`, `TestFail`, `Coverage`, `Pipeline`, `Workflow`, `Issue`, `Milestone`, `Webhook`, `Versions`, `StringValue`, `NullValue`, `Api`, `Assembly`, `DryRun`, `Trigger`, `Condition`, `Rule`, `Counter`, `Watchdog`, `Sequence`, `Binary` |
| `DesignIcons` | `PenTool`, `Bezier`, `VectorNode`, `AlignObjectsLeft`, `AlignObjectsRight`, `AlignObjectsTop`, `AlignObjectsBottom`, `AlignObjectsCenterHorizontal`, `AlignObjectsCenterVertical`, `DistributeHorizontal`, `DistributeVertical`, `BringToFront`, `SendToBack`, `BringForward`, `SendBackward`, `Artboard`, `Frame`, `Slice`, `Gradient`, `Opacity`, `Blur`, `Shadow`, `Typography`, `Swatches`, `Component`, `Mask`, `BooleanUnion`, `BooleanSubtract`, `BooleanIntersect`, `BooleanExclude`, `CornerRadius`, `Scale`, `Prototype`, `VertexAdd`, `VertexRemove`, `KeepOutArea` |
| `PhotographyIcons` | `Aperture`, `FlashOff`, `Exposure`, `Lens`, `Tripod`, `FilmRoll`, `SelfTimer`, `Panorama`, `Portrait`, `Landscape`, `Macro`, `NightMode`, `Burst`, `CameraSwitch`, `Drone`, `Polaroid`, `CameraRetro`, `StudioLight`, `PhotoFrame`, `Vignette`, `MeteringSpot`, `MeteringCenter`, `Slideshow`, `PhotoStack`, `LivePhoto`, `Timelapse`, `Brightness` |
| `SystemIcons` | `Restart`, `Update`, `Install`, `Uninstall`, `Toggle`, `ToggleOff`, `Slider`, `Process`, `WindowMaximize`, `WindowMinimize`, `WindowRestore`, `WindowClose`, `Taskbar`, `CommandPalette`, `Shortcut`, `Log`, `Language`, `Keycap`, `ResizeGrip`, `Service`, `NotInstalled`, `LogSource`, `Autostart`, `RestoreBackup` |
| `GestureIcons` | `Tap`, `DoubleTap`, `Touch`, `LongPress`, `SwipeLeft`, `SwipeRight`, `SwipeUp`, `SwipeDown`, `Pinch`, `Spread`, `Rotate`, `Scroll`, `Drag`, `PointerClick`, `HandGrab` |
| `SecurityIcons` | `ShieldAlert`, `ShieldOff`, `ShieldLock`, `ShieldX`, `Fingerprint`, `Password`, `Keyhole`, `Safe`, `Cctv`, `Siren`, `UserLock`, `LockCheck`, `Firewall`, `Scan`, `FaceId`, `Incognito`, `Verified`, `Token`, `Quarantine`, `Audit`, `KeyAdd`, `Motion`, `MotionZone`, `ZoneAdd`, `ZoneRemove`, `ZoneIgnore`, `ZoneWatch`, `CameraAdd`, `CameraHub`, `VideoAnalytics`, `SirenOff`, `Ptz` |
| `FinanceIcons` | `Coin`, `Coins`, `Banknote`, `Dollar`, `Euro`, `Pound`, `Yen`, `Krone`, `Crypto`, `Bank`, `PiggyBank`, `Receipt`, `Invoice`, `Percent`, `MoneyBag`, `Balance`, `Exchange`, `CashRegister`, `Discount`, `PriceTag`, `Cheque`, `Atm`, `Candlestick` |
| `ShoppingIcons` | `ShoppingBag`, `Basket`, `CartAdd`, `CartRemove`, `CartCheck`, `Package`, `PackageOpen`, `Delivery`, `ReturnPackage`, `Coupon`, `GiftCard`, `Checkout`, `Wishlist`, `Sale`, `Order`, `Stock`, `Rating`, `Review`, `BagCheck`, `LoyaltyCard`, `Tracking` |
| `ToolIcons` | `Screwdriver`, `Saw`, `Axe`, `Pickaxe`, `Shovel`, `Rake`, `Toolbox`, `Bolt`, `Nut`, `Trowel`, `Ladder`, `Bucket`, `Pen`, `Marker`, `Highlighter`, `Paintbrush`, `PaintRoller`, `PaintBucket`, `Pipette`, `Ruler`, `SetSquare`, `Protractor`, `DrawingCompass`, `Level`, `TapeMeasure`, `Drill`, `Stapler`, `Needle`, `BrickWall` |
| `ShapeIcons` | `Circle`, `Ellipse`, `Triangle`, `RightTriangle`, `Pentagon`, `Hexagon`, `Octagon`, `Rhombus`, `Rectangle`, `RoundedRectangle`, `Parallelogram`, `Trapezoid`, `StarFourPoint`, `Line`, `Polyline`, `Arc`, `Spiral`, `Cylinder`, `Cone`, `Pyramid`, `Sphere` |
| `SymbolIcons` | `At`, `Ampersand`, `Infinity`, `Asterisk`, `Copyright`, `Registered`, `Trademark`, `Recycle`, `PlusMinus`, `EqualsSign`, `NotEqual`, `Approximately`, `Division`, `Celsius`, `Fahrenheit`, `Ohm`, `Pilcrow`, `Section`, `Exclamation`, `Male`, `Female`, `Accessibility`, `Checkbox`, `CheckboxChecked`, `RadioButton`, `RadioButtonChecked`, `Command`, `Option`, `Shift`, `CapsLock`, `Enter`, `Tab`, `Backspace`, `Delete`, `Space`, `Escape`, `Hash` |
| `PlaceIcons` | `Apartment`, `Hospital`, `School`, `Factory`, `Store`, `Castle`, `Tent`, `Lighthouse`, `Stadium`, `Hotel`, `Restaurant`, `Parking`, `FuelStation`, `Airport`, `Harbor`, `Park`, `Fountain`, `FerrisWheel`, `Warehouse`, `Garage`, `Library`, `City` |
| `HomeIcons` | `Bed`, `Sofa`, `Chair`, `Table`, `Desk`, `Door`, `DoorOpen`, `HouseWindow`, `Bathtub`, `Shower`, `Toilet`, `Sink`, `Fridge`, `WashingMachine`, `Stove`, `Oven`, `Microwave`, `Kettle`, `Television`, `FloorLamp`, `CeilingLight`, `CeilingFan`, `Radiator`, `Socket`, `Faucet`, `Broom`, `Plant`, `Mirror`, `Closet`, `Stairs`, `Clothes`, `Hanger`, `Iron`, `Fireplace`, `Wall`, `Pillar`, `FloorPlan`, `Walkway` |
| `HealthIcons` | `Heartbeat`, `HeartPulse`, `AwarenessRibbon`, `Capsule`, `Pills`, `Syringe`, `Stethoscope`, `Bandage`, `FirstAid`, `MedicalCross`, `Tooth`, `Wheelchair`, `Virus`, `Mask`, `BloodDrop`, `Lungs`, `Brain`, `Ear`, `Crutch`, `Scale`, `Sleep`, `Walking` |
| `ActivityIcons` | `Football`, `Basketball`, `Tennis`, `Baseball`, `Volleyball`, `Golf`, `Bowling`, `Dumbbell`, `Running`, `Swimming`, `Skiing`, `Skateboard`, `Puzzle`, `Dice`, `PlayingCards`, `Chess`, `Kite`, `Balloon`, `Party`, `Confetti`, `Fireworks`, `Palette`, `Guitar`, `Drum`, `Piano`, `Trumpet`, `Violin`, `TheaterMasks`, `Campfire`, `Fishing`, `Award`, `Stopwatch`, `Whistle`, `Yoga`, `Podium` |
| `FoodIcons` | `Apple`, `Pear`, `Cherry`, `Grapes`, `Banana`, `Lemon`, `Orange`, `Strawberry`, `Watermelon`, `Carrot`, `Pepper`, `Mushroom`, `Avocado`, `Bread`, `Croissant`, `Cheese`, `Egg`, `FriedEgg`, `Burger`, `HotDog`, `Taco`, `Noodles`, `Rice`, `Drumstick`, `Coffee`, `Mug`, `Teapot`, `TakeawayCup`, `WineGlass`, `Beer`, `Cocktail`, `Bottle`, `BabyBottle`, `Juice`, `IceCream`, `Cake`, `Cupcake`, `Cookie`, `Candy`, `Lollipop`, `Donut`, `Popcorn`, `ForkKnife`, `Spoon`, `CookingPot`, `ChefHat`, `Corn`, `Pizza` |
| `AnimalIcons` | `Cat`, `Dog`, `Paw`, `Fish`, `Bird`, `Butterfly`, `Bee`, `Ladybug`, `Spider`, `Snail`, `Turtle`, `Rabbit`, `Mouse`, `Owl`, `Duck`, `Pig`, `Cow`, `Sheep`, `Whale`, `Octopus`, `Crab`, `Snake`, `Frog`, `Fox`, `Bear`, `Penguin`, `Feather`, `Bone`, `Elephant`, `Horse` |
| `NatureIcons` | `Tree`, `PineTree`, `PalmTree`, `Flower`, `Tulip`, `Sunflower`, `Cactus`, `Seedling`, `Clover`, `Mountain`, `Volcano`, `Waves`, `Droplet`, `Shell`, `Rock`, `Island`, `Sparkles`, `Log`, `Footprints`, `Bouquet`, `Herb`, `Forest`, `Grass`, `Wheat` |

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
- **CountryFlags / FlagImage** - the country flags embedded in Atc.Wpf.Controls, by country code

## 🎮 Sample Application

See the sample in **Wpf.Controls > Icons > Icons**.
