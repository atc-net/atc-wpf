# 📅 Timeline

A vertical or horizontal timeline for displaying chronological events with connecting lines and dots.

## 🔍 Overview

`Timeline` displays a sequence of events along a vertical or horizontal axis with customizable dots, connecting lines, and content. It supports left, right, and alternating layout modes, dashed/dotted/solid connector styles, per-item dot customization, and opposite-side content for alternating layouts. The items are written in XAML or made from a view model's list with `ItemsSource`.

## 📍 Namespace

```csharp
using Atc.Wpf.Controls.DataDisplay;
```

## 🚀 Usage

### Basic Vertical Timeline

```xml
<dataDisplay:Timeline>
    <dataDisplay:TimelineItem Content="Project started" />
    <dataDisplay:TimelineItem Content="Design phase completed" />
    <dataDisplay:TimelineItem Content="Development in progress" />
    <dataDisplay:TimelineItem Content="Testing" />
</dataDisplay:Timeline>
```

### Alternating Layout

```xml
<dataDisplay:Timeline Mode="Alternate">
    <dataDisplay:TimelineItem Content="2024-01-15" OppositeContent="Sprint 1 started" />
    <dataDisplay:TimelineItem Content="2024-02-01" OppositeContent="First release" />
    <dataDisplay:TimelineItem Content="2024-03-15" OppositeContent="Major update" />
</dataDisplay:Timeline>
```

### 🎨 Custom Dots

```xml
<dataDisplay:Timeline DotBrush="DodgerBlue" DotSize="16" LineBrush="LightGray">
    <dataDisplay:TimelineItem Content="Step 1">
        <dataDisplay:TimelineItem.DotContent>
            <TextBlock Text="1" Foreground="White" FontSize="10" />
        </dataDisplay:TimelineItem.DotContent>
    </dataDisplay:TimelineItem>
    <dataDisplay:TimelineItem Content="Step 2" DotBrush="Green">
        <dataDisplay:TimelineItem.DotContent>
            <TextBlock Text="✓" Foreground="White" FontSize="10" />
        </dataDisplay:TimelineItem.DotContent>
    </dataDisplay:TimelineItem>
</dataDisplay:Timeline>
```

### Dashed Connectors

```xml
<dataDisplay:Timeline ConnectorStyle="Dashed" LineThickness="2">
    <dataDisplay:TimelineItem Content="Planned" />
    <dataDisplay:TimelineItem Content="In Progress" />
    <dataDisplay:TimelineItem Content="Complete" />
</dataDisplay:Timeline>
```

### Horizontal Timeline

```xml
<dataDisplay:Timeline Orientation="Horizontal" ItemSpacing="40">
    <dataDisplay:TimelineItem Content="Q1" />
    <dataDisplay:TimelineItem Content="Q2" />
    <dataDisplay:TimelineItem Content="Q3" />
    <dataDisplay:TimelineItem Content="Q4" />
</dataDisplay:Timeline>
```

### From a View Model's List

```xml
<dataDisplay:Timeline ItemsSource="{Binding Path=Events}">
    <dataDisplay:Timeline.ItemContainerStyle>
        <Style TargetType="{x:Type dataDisplay:TimelineItem}">
            <Setter Property="DotBrush" Value="{Binding Path=Color}" />
            <Setter Property="OppositeContent" Value="{Binding Path=When}" />
        </Style>
    </dataDisplay:Timeline.ItemContainerStyle>
    <dataDisplay:Timeline.ItemTemplate>
        <DataTemplate>
            <TextBlock Text="{Binding Path=Title}" />
        </DataTemplate>
    </dataDisplay:Timeline.ItemTemplate>
</dataDisplay:Timeline>
```

Each object of `ItemsSource` gets a `TimelineItem` in `Items` whose `DataContext` and `Content` are the object; an
object that is a `TimelineItem` itself is used as it is. A list that tells of its changes (an
`ObservableCollection<T>`) is followed: an addition, removal or replacement changes only its own items, a move keeps
the same item, a reset or a new list makes them all again. A change made on another thread makes the items again on
the timeline's thread. While `ItemsSource` is set, `Items` holds the made items and can't be changed (that throws);
`Items` must be empty when `ItemsSource` is set.

## ⚙️ Properties

### Timeline Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Orientation` | `Orientation` | `Vertical` | Layout direction |
| `Mode` | `TimelineMode` | `Left` | Content positioning mode |
| `DotBrush` | `Brush?` | `null` | Default dot color |
| `DotSize` | `double` | `12` | Default dot diameter |
| `LineBrush` | `Brush?` | `null` | Default connector line color |
| `LineThickness` | `double` | `2` | Connector line thickness |
| `ConnectorStyle` | `TimelineConnectorStyle` | `Solid` | Line dash style |
| `ItemSpacing` | `double` | `20` | Spacing between items |
| `Items` | `ObservableCollection<TimelineItem>` | empty | Collection of timeline items; the made ones while `ItemsSource` is set |
| `ItemsSource` | `IEnumerable?` | `null` | The objects to make the items from; the list's changes are followed |
| `ItemTemplate` | `DataTemplate?` | `null` | The content of each item made from `ItemsSource` |
| `ItemContainerStyle` | `Style?` | `null` | The style of each item made from `ItemsSource`: bind the dot, the opposite content and the position here |

### TimelineItem Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `DotContent` | `object?` | `null` | Custom content inside the dot |
| `DotTemplate` | `DataTemplate?` | `null` | Template for dot content |
| `DotBrush` | `Brush?` | `null` | Override dot color (falls back to Timeline.DotBrush) |
| `DotSize` | `double` | `12` | Override dot size; when not set, the timeline's `DotSize` is used |
| `OppositeContent` | `object?` | `null` | Content on the opposite side (for Alternate mode) |
| `OppositeContentTemplate` | `DataTemplate?` | `null` | Template for opposite content |
| `LineStroke` | `Brush?` | `null` | Override connector line color |
| `Position` | `TimelineItemPosition` | `Default` | Force item position (overrides Mode) |

A change of an item's property (content, dot, line, position) after it is shown is shown before the next frame is
drawn. Changes made together (items added one by one, several properties set) are laid out once. A layout pass
before then, such as `UpdateLayout()` to print or render the timeline right after a change, draws the change.

## 📊 Enumerations

### TimelineMode

| Value | Description |
|-------|-------------|
| `Left` | All content on the left of the axis (default) |
| `Right` | All content on the right of the axis |
| `Alternate` | Content alternates sides (even=left, odd=right) |

### TimelineConnectorStyle

| Value | Description |
|-------|-------------|
| `Solid` | Continuous line (default) |
| `Dashed` | 4px dash, 2px gap |
| `Dotted` | 1px dot, 2px gap |

### TimelineItemPosition

| Value | Description |
|-------|-------------|
| `Default` | Use parent Timeline's Mode |
| `Left` | Force this item to the left |
| `Right` | Force this item to the right |

## 📝 Notes

- Per-item `DotBrush` and `LineStroke` override the parent Timeline's defaults
- The last item's connector line is hidden automatically
- In Alternate mode, use `OppositeContent` to display secondary information on the other side
- `TimelineItemPosition` can override the parent Mode for individual items

## 🔗 Related Controls

- **Stepper** - Step-by-step progress indicator
- **Divider** - Simple visual separator
- **Breadcrumb** - Navigation path indicator

## 🎮 Sample Application

See the Timeline sample in the Atc.Wpf.Sample application under **Wpf.Controls > Data Display > Timeline** for interactive examples.
