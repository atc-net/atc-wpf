# 🎠 Carousel

A rotating display control for showcasing images or content with navigation, indicators, and animations.

## 🔍 Overview

`Carousel` provides a modern, animated rotating display for images, cards, or any content. It supports navigation arrows, dot indicators, auto-play functionality, multiple transition animations, infinite loop behavior, drag/swipe navigation, and full keyboard accessibility.

## 📍 Namespace

```csharp
using Atc.Wpf.Controls.DataDisplay;
```

## 🚀 Usage

### Basic Carousel

```xml
<dataDisplay:Carousel Width="500" Height="300" CornerRadius="8">
    <Border Background="#4A90D9">
        <TextBlock Text="Slide 1" HorizontalAlignment="Center" VerticalAlignment="Center" />
    </Border>
    <Border Background="#7B68EE">
        <TextBlock Text="Slide 2" HorizontalAlignment="Center" VerticalAlignment="Center" />
    </Border>
    <Border Background="#20B2AA">
        <TextBlock Text="Slide 3" HorizontalAlignment="Center" VerticalAlignment="Center" />
    </Border>
</dataDisplay:Carousel>
```

### 🔄 Auto-Play Carousel

```xml
<dataDisplay:Carousel
    AutoPlay="True"
    AutoPlayInterval="3000"
    PauseOnHover="True"
    TransitionType="Fade">
    <!-- Slides -->
</dataDisplay:Carousel>
```

### 🃏 Carousel with Custom Cards

```xml
<dataDisplay:Carousel TransitionType="SlideAndFade">
    <dataDisplay:Card Header="Product A" Elevation="3" Margin="20">
        <StackPanel Margin="10">
            <TextBlock Text="Premium Widget" FontSize="18" />
            <TextBlock Text="$99.99" FontSize="24" FontWeight="Bold" />
        </StackPanel>
    </dataDisplay:Card>
    <dataDisplay:Card Header="Product B" Elevation="3" Margin="20">
        <StackPanel Margin="10">
            <TextBlock Text="Standard Widget" FontSize="18" />
            <TextBlock Text="$49.99" FontSize="24" FontWeight="Bold" />
        </StackPanel>
    </dataDisplay:Card>
</dataDisplay:Carousel>
```

### 🎨 Custom Styling

```xml
<!-- Custom indicator colors, no navigation arrows -->
<dataDisplay:Carousel
    ShowNavigationArrows="False"
    IndicatorActiveBrush="#FF6347"
    IndicatorInactiveBrush="#FFB6C1"
    IndicatorSize="12"
    IndicatorSpacing="12"
    IndicatorPosition="Top">
    <!-- Slides -->
</dataDisplay:Carousel>
```

### 🔚 Bounded Mode (Non-Infinite Loop)

```xml
<dataDisplay:Carousel IsInfiniteLoop="False">
    <!-- Previous button disabled at first slide, Next disabled at last -->
</dataDisplay:Carousel>
```

### 📋 Data Binding with ItemTemplate

```xml
<dataDisplay:Carousel ItemsSource="{Binding Images}">
    <dataDisplay:Carousel.ItemTemplate>
        <DataTemplate>
            <Image Source="{Binding Url}" Stretch="UniformToFill" />
        </DataTemplate>
    </dataDisplay:Carousel.ItemTemplate>
</dataDisplay:Carousel>
```

## ⚙️ Properties

### Navigation Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `ShowNavigationArrows` | `bool` | `true` | Show/hide the previous and next navigation buttons |
| `ShowIndicators` | `bool` | `true` | Show/hide the dot indicators |
| `IndicatorPosition` | `IndicatorPosition` | `Bottom` | Position of indicators (Bottom, Top, Left, Right) |

### Auto-Play Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `AutoPlay` | `bool` | `false` | Enable automatic slide advancement |
| `AutoPlayInterval` | `double` | `5000` | Interval between slides in milliseconds |
| `PauseOnHover` | `bool` | `true` | Pause auto-play when mouse hovers over the carousel |
| `IsAutoPlayPaused` | `bool` | `false` | Whether auto-play is paused; the pause/play button switches it. Binds two-way by default. Starts as `true` when Windows does not show animations |

### Behavior Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `IsInfiniteLoop` | `bool` | `true` | Enable infinite looping (wrap from last to first and vice versa) |
| `TransitionType` | `CarouselTransitionType` | `Slide` | Animation type (None, Slide, Fade, SlideAndFade) |
| `TransitionDuration` | `double` | `300` | Animation duration in milliseconds |
| `IsDragEnabled` | `bool` | `true` | Enable drag/swipe navigation |
| `DragThreshold` | `double` | `0.2` | Minimum drag distance (percentage of width) to trigger navigation |

### Styling Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `IndicatorActiveBrush` | `Brush` | Theme accent | Brush for active (selected) indicator |
| `IndicatorInactiveBrush` | `Brush` | Gray | Brush for inactive indicators |
| `IndicatorSize` | `double` | `10` | Diameter of indicator dots |
| `IndicatorSpacing` | `double` | `8` | Spacing between indicators |
| `CornerRadius` | `CornerRadius` | `0` | Corner radius for the carousel container |

## 📊 Enumerations

### CarouselTransitionType

| Value | Description |
|-------|-------------|
| `None` | Instant change with no animation |
| `Slide` | Horizontal slide animation |
| `Fade` | Crossfade animation |
| `SlideAndFade` | Combined slide and fade animation |

### IndicatorPosition

| Value | Description |
|-------|-------------|
| `Bottom` | Indicators at the bottom center |
| `Top` | Indicators at the top center |
| `Left` | Indicators on the left side (vertical) |
| `Right` | Indicators on the right side (vertical) |

## 📡 Events

| Event | Args | Description |
|-------|------|-------------|
| `SlideChanged` | `CarouselSlideChangedEventArgs` | Fired after a slide change completes |
| `SlideChanging` | `CarouselSlideChangingEventArgs` | Fired before a slide change begins (cancelable) |

### Event Args

**CarouselSlideChangedEventArgs:**
- `OldIndex` - The previous slide index
- `NewIndex` - The new slide index

**CarouselSlideChangingEventArgs:**
- `CurrentIndex` - The current slide index
- `TargetIndex` - The target slide index
- `Cancel` - Set to `true` to cancel the navigation

## 🔧 Methods

| Method | Description |
|--------|-------------|
| `Previous()` | Navigate to the previous slide |
| `Next()` | Navigate to the next slide |
| `GoToSlide(int index)` | Navigate to a specific slide by index |

## ⌨️ Keyboard Navigation

| Key | Action |
|-----|--------|
| Left Arrow | Navigate to previous slide (swapped right to left) |
| Right Arrow | Navigate to next slide (swapped right to left) |
| Up / Down Arrow | Navigate to previous / next slide, on a dot when the dots are on the left or right |
| Home | Navigate to first slide |
| End | Navigate to last slide |
| Tab | Moves through the pause/play button, the slide's own content, the arrows and the dot of the slide shown |

The dots are focusable, and the dot of the slide shown is their single tab stop. On a dot, the arrow keys change the slide and the focus moves with it to the new slide's dot.

## ♿ Accessibility

- **Pause/play button**: with `AutoPlay`, a button in the bottom-right corner pauses and resumes auto-play (WCAG 2.2.2), named "Pause slide show" or "Play slide show" in the UI culture. It is the first tab stop in the carousel
- **No moving under the user**: auto-play stops while the mouse is over the carousel (`PauseOnHover`), during a drag, and while a keyboard user is in it (a key pressed with the focus inside, or the focus moved in with the keyboard). A mouse click that leaves the focus on an arrow does not stop it once the mouse has left
- **Animations off**: when "Show animations in Windows" is off, slides change without a transition and auto-play starts paused; the user can still start it
- **Dots**: each dot is a radio button to UI Automation, named "Slide 3", with its position (3 of 5) and selected when its slide is shown. Selecting a dot through UI Automation goes to its slide. The dots react to the mouse in an 18 px square around them, and the keyboard focus draws a ring around the dot (in the carousel's `Foreground`)
- **The carousel** is a group with the selection pattern (the dot of the slide shown) and the item status "Slide 3 of 5". When the user or the app changes the slide, screen readers announce "Slide 3 of 5"; slides that auto-play changes are not announced
- **Focus kept**: when the slide holding the focus goes, or an arrow is turned off at the end of a bounded carousel, the focus stays on the carousel

## 👆 Drag/Swipe Navigation

When `IsDragEnabled` is `true`, users can drag left or right to navigate between slides. The navigation is triggered when the drag distance exceeds `DragThreshold` (default 20% of carousel width).

## 📝 Notes

- The carousel inherits from `Selector`, providing `SelectedIndex`, `SelectedItem`, and `Items` properties
- When `IsInfiniteLoop` is `false`, the previous button is disabled on the first slide and the next button on the last
- Auto-play pauses when dragging regardless of `PauseOnHover` setting
- Transitions are queued - rapid clicks won't cause animation overlap
- Use `TransitionType="None"` for instant switching (useful for testing)
- To UI Automation (screen readers, UI tests) the carousel is a group holding the slide shown, the pause/play button, the previous and next buttons, named "Previous" and "Next" in the UI culture (a name your own template gives them is kept), and the dots (see Accessibility)
- An own template can add a `PART_PlayPauseButton`; the carousel switches `IsAutoPlayPaused` when it is clicked

## 🔗 Related Controls

- **Card** - Can be used as carousel slide content
- **Badge** - Can overlay carousel for notification counts
- **ResponsivePanel** - Alternative for responsive grid layouts

## 🎮 Sample Application

See the Carousel sample in the Atc.Wpf.Sample application under **Wpf.Controls > Data Display > Carousel** for interactive examples.
