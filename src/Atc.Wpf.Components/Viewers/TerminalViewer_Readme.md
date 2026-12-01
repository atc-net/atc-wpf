# 🖥️ TerminalViewer

A terminal-style output display with color-coded text based on keyword matching.

## 🔍 Overview

`TerminalViewer` displays streaming text output with automatic color coding. It matches configurable keyword lists against each line and applies corresponding colors (error, success, and three custom term sets). The viewer processes data asynchronously through a bounded queue (at most `MaxLines` lines wait, also while paused) and supports copy-to-clipboard and clear-screen commands.

## 📍 Namespace

```csharp
using Atc.Wpf.Components.Viewers;
```

## 🚀 Usage

### Basic Usage

```xml
<viewers:TerminalViewer
    TerminalBackground="Black"
    TerminalFontFamily="Consolas"
    TerminalFontSize="12"
    DefaultTextColor="Teal" />
```

### With Custom Term Colors

```xml
<viewers:TerminalViewer
    DefaultTextColor="Teal"
    ErrorTextColor="Red"
    SuccessfulTextColor="LimeGreen"
    Terms1TextColor="Chocolate"
    Terms2TextColor="DarkOrange"
    Terms3TextColor="CornflowerBlue">
</viewers:TerminalViewer>
```

### Setting Error/Success Terms

```csharp
terminalViewer.TermsError = new List<string> { "ERROR", "FAIL", "EXCEPTION" };
terminalViewer.TermsSuccessful = new List<string> { "OK", "SUCCESS", "PASSED" };
terminalViewer.Terms1 = new List<string> { "WARNING", "WARN" };
terminalViewer.Terms2 = new List<string> { "INFO", "DEBUG" };
terminalViewer.Terms3 = new List<string> { "TRACE", "VERBOSE" };
```

### Sending Output

Output and clear requests arrive through the messenger:

```csharp
Messenger.Default.Send(new TerminalReceivedDataEventArgs(["build started"]));
Messenger.Default.Send(new TerminalClearEventArgs());
```

### Several Terminals on One Screen

Messages without a `TerminalId` are a broadcast and are shown by every `TerminalViewer`.
Give each viewer a `TerminalId` and address messages to it to keep their output apart:

```xml
<viewers:TerminalViewer TerminalId="build" />
<viewers:TerminalViewer TerminalId="tests" />
```

```csharp
Messenger.Default.Send(new TerminalReceivedDataEventArgs(["compiling..."]) { TerminalId = "build" });
Messenger.Default.Send(new TerminalClearEventArgs { TerminalId = "tests" });
```

## ⚙️ Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `TerminalId` | `string?` | `null` | Identifies this viewer for addressed messages (see *Several terminals on one screen*) |
| `TerminalBackground` | `Brush` | Black | Terminal background color |
| `TerminalFontFamily` | `FontFamily` | Consolas | Font family for terminal text |
| `TerminalFontSize` | `double` | `12.0` | Font size |
| `DefaultTextColor` | `Brush` | Teal | Default text color |
| `ErrorTextColor` | `Brush` | Red | Color for lines matching error terms |
| `TermsError` | `IList<string>?` | `null` | Keywords that trigger error coloring |
| `SuccessfulTextColor` | `Brush` | LimeGreen | Color for lines matching success terms |
| `TermsSuccessful` | `IList<string>?` | `null` | Keywords that trigger success coloring |
| `Terms1TextColor` | `Brush` | Chocolate | Color for terms1 matches |
| `Terms1` | `IList<string>?` | `null` | First custom keyword list |
| `Terms2TextColor` | `Brush` | DarkOrange | Color for terms2 matches |
| `Terms2` | `IList<string>?` | `null` | Second custom keyword list |
| `Terms3TextColor` | `Brush` | CornflowerBlue | Color for terms3 matches |
| `Terms3` | `IList<string>?` | `null` | Third custom keyword list |
| `IconColorMode` | `IconToggleColorMode` | `Colored` | How the toolbar icons are drawn: `Colored` (the accent colour for commands, a colour per state for toggles) or `Monochrome` (the theme's text colour) |

## 🔧 Commands

| Command | Description |
|---------|-------------|
| `CopyToClipboardCommand` | Copy all terminal content to clipboard |
| `ClearScreenCommand` | Clear all terminal output |

## ⌨️ Keyboard Shortcuts

Shortcuts fire when the `TerminalViewer` (or any of its descendants) has keyboard focus. They are wired via `UserControl.InputBindings` in the control's XAML, so they require no setup by the host.

| Shortcut | Action |
|----------|--------|
| `Ctrl+F` | Focus the search box |
| `Ctrl+L` | Clear the screen |
| `Ctrl+S` | Export visible content to `.txt` / `.log` |
| `Ctrl+G` | Jump back to the live tail (when detached) |
| `Ctrl+P` | Pause / resume incoming lines |
| `F3` | Jump to next search match |
| `Shift+F3` | Jump to previous search match |
| `Esc` | Clear the current search |
| `Ctrl++` / `Ctrl+=` | Zoom in (font size) |
| `Ctrl+-` | Zoom out (font size) |
| `Ctrl+0` | Reset zoom to default |

The zoom shortcuts accept both the main keyboard row and the numeric keypad (`Ctrl+NumPad +`, `Ctrl+NumPad -`, `Ctrl+NumPad 0`).

## 📝 Notes

- The toolbar buttons are `IconToggleButton`s with line icons: Clear, Copy and Export show one icon; Auto-scroll, Pause, Regex, Hide non-matching and Wrap show their state (a crossed-out or different icon when off). The context-menu icons are line icons in the theme's text colour
- Data arrives via messenger events (`TerminalReceivedDataEventArgs`); set `TerminalId` on the message to address a single viewer
- Received lines wait in a bounded queue (the newest `MaxLines`) drained by one background loop and committed in batches at Background priority; a clear also discards a batch already on its way
- Term matching is word-boundary-aware: a term matches as a whole word, delimited by anything that is not a letter, digit or underscore, so `error` matches `error:` and `[error]` but not `errors`
- With `EnableAnsiParsing` on (the default), ANSI escape sequences are rendered as colours and removed from `TerminalLineItem.Text`, so copy, export, search and term matching work on the plain text
- The background loop runs only while the viewer is loaded. Lines that arrive while it is unloaded (for example in a tab that is not selected) wait in the queue and show when it is loaded again
- The control implements `IDisposable` — dispose when no longer needed; a viewer that is unloaded without being disposed leaves no loop running
- Priority order for color matching: Error > Success > Terms1 > Terms2 > Terms3 > Default

## 🔗 Related Controls

- **JsonViewer** - Structured data display with tree view
- **ApplicationMonitorView** - Application monitoring display

## 🎮 Sample Application

See the TerminalViewer sample in the Atc.Wpf.Sample application under **Wpf.Components > Viewers > TerminalViewer** for interactive examples.
