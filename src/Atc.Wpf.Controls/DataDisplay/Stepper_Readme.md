# 🔢 Stepper

A step-by-step progress indicator with navigation support, click-to-navigate, and cancelable step transitions.

## 🔍 Overview

`Stepper` displays a sequence of steps with visual indicators for pending, active, completed, and error states. It supports both horizontal and vertical orientations, programmatic navigation with cancelable transitions, click-to-navigate on step indicators, custom step icons, configurable colors for each state, and opacity-based visual depth. Connecting lines between steps show completion progress. All colors use theme brushes for full light/dark theme support.

## 📍 Namespace

```csharp
using Atc.Wpf.Controls.DataDisplay;
```

## 🚀 Usage

### Basic Stepper

```xml
<dataDisplay:Stepper ActiveStepIndex="1">
    <dataDisplay:StepperItem Title="Account" Subtitle="Create your account" />
    <dataDisplay:StepperItem Title="Profile" Subtitle="Set up your profile" />
    <dataDisplay:StepperItem Title="Confirm" Subtitle="Review and confirm" />
</dataDisplay:Stepper>
```

### Vertical Stepper

```xml
<dataDisplay:Stepper Orientation="Vertical" ActiveStepIndex="0">
    <dataDisplay:StepperItem Title="Step 1" Content="First step content here." />
    <dataDisplay:StepperItem Title="Step 2" Content="Second step content here." />
    <dataDisplay:StepperItem Title="Step 3" Content="Final step content here." />
</dataDisplay:Stepper>
```

### Click-to-Navigate

By default, the user can go to a step by clicking its indicator or with the keyboard (see Keyboard Navigation below). Disable both with `IsClickable="False"`; the steps are then not focusable:

```xml
<dataDisplay:Stepper IsClickable="False" ActiveStepIndex="0">
    <dataDisplay:StepperItem Title="Step 1" />
    <dataDisplay:StepperItem Title="Step 2" />
</dataDisplay:Stepper>
```

### 🎨 Custom Colors

```xml
<dataDisplay:Stepper
    ActiveStepIndex="1"
    ActiveBrush="DodgerBlue"
    CompletedBrush="Green"
    PendingBrush="LightGray"
    ErrorBrush="Red"
    CompletedLineBrush="Green"
    LineBrush="LightGray"
    IndicatorSize="40">
    <dataDisplay:StepperItem Title="Done" Status="Completed" />
    <dataDisplay:StepperItem Title="Current" Status="Active" />
    <dataDisplay:StepperItem Title="Next" Status="Pending" />
</dataDisplay:Stepper>
```

### Programmatic Navigation

```csharp
stepper.Next();          // Go to next step
stepper.Previous();      // Go to previous step
stepper.GoToStep(2);     // Go to specific step
```

### Cancelable Step Change

```csharp
stepper.StepChanging += (s, e) =>
{
    if (!IsStepValid(e.CurrentIndex))
    {
        e.Cancel = true; // Prevent navigation
    }
};
```

## ⚙️ Properties

### Stepper Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Orientation` | `Orientation` | `Horizontal` | Layout direction |
| `ActiveStepIndex` | `int` | `0` | Currently active step index; binds two-way by default |
| `IndicatorSize` | `double` | `32` | Size of step indicator circles |
| `IsClickable` | `bool` | `True` | Whether the user can go to a step: by clicking its indicator, with the keyboard or through UI Automation |
| `ActiveBrush` | `Brush?` | Theme accent | Color for active step |
| `CompletedBrush` | `Brush?` | Theme accent | Color for completed steps |
| `PendingBrush` | `Brush?` | Theme gray | Color for pending steps |
| `ErrorBrush` | `Brush?` | `#D32F2F` | Color for error steps |
| `LineBrush` | `Brush?` | Theme gray | Color for incomplete connector lines |
| `CompletedLineBrush` | `Brush?` | Theme accent | Color for completed connector lines |
| `LineThickness` | `double` | `2` | Connector line thickness |
| `StepSpacing` | `double` | `0` | Spacing between steps |
| `Items` | `ObservableCollection<StepperItem>` | empty | Step items |

### StepperItem Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Status` | `StepperStepStatus` | `Pending` | Current status of this step |
| `Title` | `string?` | `null` | Step title text |
| `Subtitle` | `string?` | `null` | Step subtitle text |
| `IconContent` | `object?` | `null` | Custom icon inside the indicator |
| `IconTemplate` | `DataTemplate?` | `null` | Template for icon content |

## 📡 Events

| Event | Type | Description |
|-------|------|-------------|
| `StepChanged` | `EventHandler<StepperStepChangedEventArgs>` | Raised after a step change |
| `StepChanging` | `EventHandler<StepperStepChangingEventArgs>` | Raised before a step change (cancelable) |

## 🔧 Methods

| Method | Description |
|--------|-------------|
| `Previous()` | Navigate to the previous step |
| `Next()` | Navigate to the next step |
| `GoToStep(int index)` | Navigate to a specific step |

## 📊 Enumerations

### StepperStepStatus

| Value | Description |
|-------|-------------|
| `Pending` | Step not yet reached |
| `Active` | Currently active step |
| `Completed` | Successfully completed |
| `Error` | Step has an error |

## 🎨 Visual States & Opacity

Step indicators use opacity to provide visual depth:

| Status | Opacity | Description |
|--------|---------|-------------|
| `Active` | 1.0 | Full opacity — current step |
| `Completed` | 0.85 | Slightly dimmed — already done |
| `Pending` | 0.5 | Half opacity — not yet reached |
| `Error` | 1.0 | Full opacity — needs attention |

## 🌗 Theme Integration

All brushes default to theme-aware `DynamicResource` values:

- **Active/Completed indicators**: `AtcApps.Brushes.Accent`
- **Pending indicators/lines**: `AtcApps.Brushes.Gray6`
- **Indicator foreground**: `AtcApps.Brushes.IdealForeground` (active/completed/error), `AtcApps.Brushes.Text` (pending)
- **Title text**: `AtcApps.Brushes.Text`
- **Subtitle text**: `AtcApps.Brushes.Gray6`

The control automatically updates when switching between light and dark themes.

## ⌨️ Keyboard Navigation

When `IsClickable` is `true`, the steps are focusable and the active step is the stepper's single tab stop.

| Key | Action |
|-----|--------|
| `Left` / `Right` (horizontal) | Move the focus to the previous / next step (swapped right to left) |
| `Up` / `Down` (vertical) | Move the focus to the previous / next step |
| `Home` / `End` | Move the focus to the first / last step |
| `Enter` / `Space` | Go to the focused step (`StepChanging` can still cancel) |

The arrows only move the focus; the active step changes when the user presses Enter or Space. Keys pressed in a step's own content (a text box in a vertical step) are left to that content.

## ♿ Accessibility

- To UI Automation (screen readers, UI tests) the stepper is a list with the selection pattern, and each step is a list item:
  - Name: `AutomationProperties.Name` of the `StepperItem`, otherwise `Title`, otherwise "Step 2 of 4"
  - Position: "2 of 4" (`PositionInSet` / `SizeOfSet`)
  - Item status: "Completed", "Current step", "Not started" or "Error", in the UI culture
  - Help text: `Subtitle`
  - Selected: the active step; selecting a step goes to it when `IsClickable` is `true`
- The number, check mark or "!" in the circle repeats the position and status, so it is not read out separately
- When the active step changes, screen readers announce it ("Step 2 of 4: Profile")
- The status is not shown by colour alone: completed steps have a check mark and error steps an "!"

## 📝 Notes

- `StepChanging` event can cancel navigation by setting `e.Cancel = true`
- Click, keyboard and UI Automation navigation respect the `StepChanging` cancelation mechanism
- Completed connector lines use `CompletedLineBrush`, pending lines use `LineBrush`
- Step indicators show the step number by default, or custom `IconContent`
- `GoToStep`, `Next`, `Previous` and the user's own choices raise `StepChanging` (cancelable) and `StepChanged`; setting `ActiveStepIndex` directly or through a binding raises neither
- `ActiveStepIndex` binds two-way by default, so a step the user chooses reaches the bound property. To bind it to a property without a setter, use `Mode=OneWay`; a choice of the user then changes the stepper without removing the binding
- Changing the active step updates the steps in place, so a step with the keyboard focus keeps it

## 🔗 Related Controls

- **Timeline** - Chronological event display
- **Breadcrumb** - Navigation path indicator
- **Divider** - Simple visual separator

## 🎮 Sample Application

See the Stepper sample in the Atc.Wpf.Sample application under **Wpf.Controls > Data Display > Stepper** for interactive examples including the Usage section with live property controls.
