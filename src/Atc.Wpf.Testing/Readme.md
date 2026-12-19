# 🧪 Atc.Wpf.Testing

Test WPF views without a screen. Show a view in a themed window off the screen, drive its view model, and check what it
shows: which parts are there, visible and enabled, what UI Automation sees, and a picture to look at. These tests are
fast, run in `dotnet test` and leave the screen free, so only real gestures (a drag, a context menu) need a UI test that
drives the mouse.

The package works with any test framework: it has no dependency on xunit, NUnit or MSTest.

## Overview

| Type | What it does |
|------|--------------|
| `StaRunner` | Runs test code on a new STA thread, hands back its result or its exception with its own stack trace, and shuts the thread's dispatcher down afterwards; an `async` body awaits on that thread while its dispatcher runs. Bodies run one at a time in the process, with `OffScreenApplication`'s (`RunsOneAtATime`) |
| `OffScreenHost` | Shows a view in a themed window off the screen; `Settle`, `Find` / `TryFind` (by `x:Name` or automation id, shown or not), `AutomationPeers` / `AutomationIds`, `Picture` / `SavePicture` |
| `OffScreenHostOptions` | The theme (Light or Dark and an accent), the Atc styles, the app's own dictionaries, the theme background, the culture, the flow direction and the size |
| `DispatcherPump` | Runs the current thread's dispatcher: `Idle`, `Until` a condition holds, `For` a time |
| `BindingTraceCapture` | Records the binding errors ("System.Windows.Data Error: 40") of this thread, or of all threads, while it lives; `ThrowIfAny` |
| `KeyPress` | Sends a key press as the keyboard does: PreviewKeyDown, then KeyDown unless the preview was handled |
| `ControlLeakProbe` | Creates a control (loaded, unloaded or both) and hands back a weak reference to check that nothing keeps it alive |
| `WpfStaticInitialization` | Runs WPF's type initializers once per process, so parallel tests that load XAML do not deadlock, and keeps WPF set up on a background thread for the run; `RunOnInitializationThread` runs code there, such as another library's theme provider |
| `WpfInitializationFixture` | The same as an assembly fixture, for test frameworks that make one |
| `WpfTestBase` | A test base class that shuts down the thread's dispatcher after each test, for tests on the test framework's own STA threads |
| `TestDialogService` | An `IDialogService` for view model tests: answers each question as the test says, without a window, and records every question (`DialogQuestion`: which method, title, message, the action text of `ConfirmAction`, the default answer, the input's start text and check); with `KeepsQuestionsOpen` a question waits for the test's answer (`OpenQuestions`, `OpenDialogQuestion`) |
| `TestDialogBoxService` | The same for an `IDialogBoxService` (Atc.Wpf.Components): also answers and records a question with its own buttons (`ShowQuestion`: the clicked button and the "Don't ask again" tick), a confirmation with settings, the font picker and an input form |
| `XamlRules` | Checks of the XAML files as text, with no WPF thread: literal texts instead of translations, translation keys that do not exist, group boxes inside group boxes, dialogs larger than the main window |
| `XamlAllowList`, `XamlLiteralTextOptions`, `XamlFinding` | The literal texts a view may keep (each with a reason), what counts as a text a person reads, and one finding (`file:line: message`) |
| `ResxResourceManagers` | A `ResourceManager` for every resx of some assemblies, for the translation key check |
| `RepositoryRoot` | The repository root above the test binaries (the folder with a `.sln`, `.slnx` or `.git`), to name source folders from |

For apps, `Atc.Wpf` has `BindingErrorTrace`: binding errors written to a file named by an environment variable, for a UI
test to read after a run (`src/Atc.Wpf/Diagnostics/BindingErrorTrace_Readme.md`).

## Namespace

```csharp
using Atc.Wpf.Testing;
```

## Usage

### A view test

```csharp
[Fact]
public void A_locked_track_cannot_be_moved()
    => StaRunner.Run(() =>
    {
        var editor = NewEditorWithLockedTrack();
        using var host = OffScreenHost.Show(
            new TrackPropertiesView { DataContext = editor },
            new OffScreenHostOptions { Width = 320 });

        Assert.False(host.Find<FrameworkElement>("PropertiesCentreXBox").IsEnabled);
        Assert.Contains("PropertiesTrackCard", host.AutomationIds());
    });
```

### After the view model changes

```csharp
viewModel.Filter = "gate";
host.Settle(); // layout, bindings and the list's rows

Assert.Equal(3, host.Find<ListBox>("Items").Items.Count);
```

### No binding errors

```csharp
StaRunner.Run(() =>
{
    using var capture = BindingTraceCapture.Start();
    using var host = OffScreenHost.Show(new SettingsView { DataContext = new SettingsViewModel() });

    capture.ThrowIfAny(); // every "System.Windows.Data Error" of this thread, with its number
});
```

### Dark theme, Danish, right to left

```csharp
using var host = OffScreenHost.Show(view, new OffScreenHostOptions
{
    ThemeBaseColor = "Dark",
    Culture = CultureInfo.GetCultureInfo("da-DK"),
    FlowDirection = FlowDirection.RightToLeft,
    ExtraResources = [new Uri("pack://application:,,,/MyApp;component/Styles/MyApp.xaml")],
});
```

### In the Fluent look

```csharp
using var host = OffScreenHost.Show(view, new OffScreenHostOptions
{
    Look = AtcLook.Fluent,
    ThemeBaseColor = "Dark",
});
```

The window gets the Fluent styles of the Atc libraries instead of the Classic ones, so `AtcLooks.FindLook` finds the
Fluent look from the view; `ShowWindow` puts the same dictionaries in `Application.Resources`. See
[AtcLooks](../Atc.Wpf.Theming/Theming/AtcLooks_Readme.md) for the two looks.

### A picture to look at

```csharp
host.SavePicture(Path.Combine(Path.GetTempPath(), "my-app-tests", "settings-dark.png"));

// The drawing's canvas at its own size, also what the scroll viewer around it keeps out of sight
var canvas = host.Find<Canvas>("DrawingCanvas");
host.SavePicture(Path.Combine(Path.GetTempPath(), "my-app-tests", "drawing.png"), canvas);
```

### An asynchronous view model

```csharp
[Fact]
public void Loading_shows_the_rows()
    => StaRunner.Run(async () =>
    {
        var viewModel = new OrdersViewModel(fakeService);
        using var host = OffScreenHost.Show(new OrdersView { DataContext = viewModel });

        await viewModel.LoadCommand.ExecuteAsync(null); // comes back to the view's thread
        host.Settle();

        Assert.Equal(12, host.Find<DataGrid>("Orders").Items.Count);
    });
```

### A view model that asks

`TestDialogService` answers without a window and records each question, so a test checks what was asked without a
mocking library:

```csharp
[Fact]
public async Task Remove_asks_first_and_removes_on_yes()
{
    var dialogs = new TestDialogService { ConfirmAnswer = true };
    var viewModel = new UsersViewModel(dialogs);

    await viewModel.RemoveCommand.ExecuteAsync(ann);

    var question = Assert.Single(dialogs.Questions);
    Assert.Equal(DialogQuestionKind.ConfirmAction, question.Kind);
    Assert.Equal("Remove", question.ActionText);
    Assert.DoesNotContain(ann, viewModel.Users);
}
```

- Messages (information, warning, error) are answered OK. Yes/No, OK/Cancel and `ConfirmAction` get `ConfirmAnswer`
  (No by default), or `ConfirmAnswerFor(question)` per question; an input gets `InputAnswer`, a color `ColorAnswer`
  (`null` cancels).
- Every member is its own, also the ones with a default implementation: a `ConfirmAction` is recorded as one, not as
  the confirmation it falls back on.
- An input asked with a check is cancelled when the check refuses `InputAnswer`, as its OK button would stay off; the
  error is in `ValidationError`.
- A cancelled token cancels the answer, after the question is recorded. `ClearQuestions` forgets the questions.
- With `KeepsQuestionsOpen = true` a question waits in `OpenQuestions` until the test answers it, so the test can check
  a busy state, a second call or a cancel while it is open. An `OpenDialogQuestion` is answered with `Answer(bool)`
  (messages, Yes/No, OK/Cancel, `ConfirmAction`), `AnswerInput(text)` (`false` and still open when the input's check
  refuses the text) or `AnswerColor(color)`, or cancelled with `Cancel()`; its token cancels it too.

```csharp
var dialogs = new TestDialogService { KeepsQuestionsOpen = true };
var viewModel = new UsersViewModel(dialogs);

var removing = viewModel.RemoveCommand.ExecuteAsync(ann);
var question = Assert.Single(dialogs.OpenQuestions);
Assert.True(viewModel.IsBusy);

question.Answer(true);
await removing;
Assert.DoesNotContain(ann, viewModel.Users);
```

### A view model that asks with dialog boxes

A view model that takes an `IDialogBoxService` (from Atc.Wpf.Components) gets `TestDialogBoxService`: the same
answers and records as `TestDialogService`, and the dialog box members too.

```csharp
[Fact]
public void Close_saves_on_yes_and_remembers_the_tick()
    => StaRunner.Run(async () =>
    {
        var dialogs = new TestDialogBoxService
        {
            QuestionAnswer = new DialogBoxResult(DialogBoxButton.Affirmative, IsDontAskAgainChecked: true),
        };
        var viewModel = new PlanViewModel(dialogs);

        await viewModel.CloseCommand.ExecuteAsync(null).ConfigureAwait(true);

        var question = Assert.Single(dialogs.Questions);
        Assert.Equal(DialogQuestionKind.Question, question.Kind);
        Assert.True(question.Settings!.ShowCancelButton);
        Assert.True(viewModel.IsSaved);
        Assert.False(viewModel.AsksBeforeClosing);
    });
```

- `ShowQuestion` gets `QuestionAnswer` (the No button, not ticked, by default), or `QuestionAnswerFor(question)` per
  question. The question is recorded with its `DialogBoxSettings` (`Settings`), their title bar text as its title and
  `DefaultToNo` when No is the settings' default button.
- `ShowConfirmation` with settings is a `Confirmation` and gets `ConfirmAnswer`, as the other confirmations.
- The font picker gets `FontAnswer` (`null` cancels) and records the font it started with (`InitialFont`); an input
  form gets `InputFormAnswer` (Cancel by default) and records the form (`Form`).
- With `KeepsQuestionsOpen` an open question is answered with `AnswerQuestion(result)`, a font picker with
  `AnswerFont(font)`, a confirmation or an input form with `Answer(bool)`; a test can fill in `Question.Form` before
  it answers.
- `DialogBoxSettings` makes its icon when it is created, so a test that creates settings runs on an STA thread
  (`StaRunner.Run` or the test framework's STA attribute); the double itself works on any thread.

### An app's own window

A window whose XAML takes `StaticResource`s from `App.xaml` while it is built (a converter, a style `BasedOn` the
theme's) needs them, and the theme, in `Application.Resources` before it is made. A process has one `Application`, for
good, so `OffScreenApplication` keeps it on a thread of its own for the whole test run; the tests that use it run there,
one at a time.

```csharp
// Once for the test project, before the first Run: the app's own App with its App.xaml
OffScreenApplication.Configure(() =>
{
    var app = new App();
    app.InitializeComponent();
    return app;
});

[Fact]
public void The_calculator_shows_the_result()
    => OffScreenApplication.Run(() =>
    {
        using var host = OffScreenHost.ShowWindow(() => new MainWindow { DataContext = new MainWindowViewModel() });

        host.Find<Button>("Calculate").Command.Execute(null);
        host.Settle();

        Assert.Equal("42", host.Find<TextBlock>("Result").Text);
    });
```

`ShowWindow` puts the options' theme (and `ExtraResources`) first in `Application.Resources`, in place of the one the
window before had, then moves the window off the screen. The window keeps its own resources, style and background; a
maximized one is shown normal. Views shown with `Show` on other threads at the same time keep their own window's theme,
and look up what it lacks in `Application.Resources`.

### With xunit v3

Tests that run in `StaRunner` need nothing else. Tests that run on xunit's own STA threads (`[StaFact]` from
Xunit.StaFact) get WPF initialized once with an assembly fixture, and their dispatcher shut down with `WpfTestBase`:

```csharp
[assembly: AssemblyFixture(typeof(Atc.Wpf.Testing.WpfInitializationFixture))]

public sealed class MyViewTests : WpfTestBase
{
    [StaFact]
    public void Shows_the_title()
    {
        using var host = OffScreenHost.Show(new MyView());
        // ...
    }
}
```

A view with Fluent.Ribbon's or MahApps' styles needs their theme provider registered on the kit's thread first (trap
10). An assembly fixture of the project's own does it once:

```csharp
[assembly: AssemblyFixture(typeof(MyApp.Tests.FluentThemeFixture))]

public sealed class FluentThemeFixture
{
    public FluentThemeFixture()
        => WpfStaticInitialization.RunOnInitializationThread(
            () => RuntimeHelpers.RunClassConstructor(typeof(Fluent.Theming.RibbonLibraryThemeProvider).TypeHandle));
}
```

## XAML rules

Rules that no compiler checks, for an app that is translated and has many dialogs. The XAML files are read as XML
with line numbers and never loaded as WPF objects, so these tests need no STA thread and no theme. Each check returns
its findings, empty when the rule holds; a folder that does not exist throws, so a typo cannot make a check pass.

```csharp
using Atc.Wpf.Testing.Xaml;

public sealed class ViewRulesTests
{
    private static readonly string[] Views = [RepositoryRoot.Combine("src/MyApp.Wpf"), RepositoryRoot.Combine("src/MyApp.Wpf.App")];

    [Fact]
    public void A_view_has_no_literal_text()
        => Assert.Empty(XamlRules.FindLiteralTexts(Views, XamlAllowList.Load("literal-text-allowed.txt")));

    [Fact]
    public void Every_key_a_view_names_exists()
        => Assert.Empty(XamlRules.FindMissingResxKeys(Views, ResxResourceManagers.From(typeof(Translations).Assembly)));

    [Fact]
    public void A_group_box_holds_no_group_box()
        => Assert.Empty(XamlRules.FindNestedGroupBoxes(Views));

    [Fact]
    public void A_dialog_is_no_larger_than_the_main_window()
    {
        var main = XamlRules.ReadWindowSize(RepositoryRoot.Combine("src/MyApp.Wpf.App/MainWindow.xaml"))!.Value;
        Assert.Empty(XamlRules.FindOversizedDialogs(Views, main.Width, main.Height));
    }
}
```

A finding reads `src/MyApp.Wpf/Dialogs/UsersDialog.xaml:42: Content="Remove" is not translated; use
{atcTranslation:Resx ...}, or add 'src/MyApp.Wpf/Dialogs/UsersDialog.xaml|Remove|why' to the allow list`.

| Check | Finds |
|-------|-------|
| `FindLiteralTexts(folders, allowList, options)` | A text a person reads, or a screen reader speaks, written as a literal: an attribute (`Text`, `Content`, `Header`, `ToolTip`, `Title`, `LabelText`, `WatermarkText`, `AutomationProperties.Name`, ...), an attached property by the part after the dot (`atc:TextBoxHelper.Watermark`), a setter (`<Setter Property="ToolTip" Value="..." />`), or an element's own text (`<TextBlock>Remove</TextBlock>`). A markup extension is not a literal, but a value escaped with `{}` is. A text without a word of two letters or more (a number, a symbol, a single letter, path data) is not counted, nor is a unit symbol with or without a number (`mm`, `0.5 mm`, `km/h`; see `UnitSymbols`) |
| `FindMissingResxKeys(folders, resources)` | A `{atcTranslation:Resx ResxName=..., Key=...}` whose key is not in the neutral resx, or whose resx is none of the resources given: the view builds and runs, and shows no translated text. Any prefix mapped to the translation namespace counts, with named or positional arguments, and as an element |
| `FindNestedGroupBoxes(folders, groupTypeNames)` | A `GroupBox` or `GroupBoxExpander` inside another, also through a view shown inside one (an element whose type is the `x:Class` of another file in the folders); each inner box once, and views that show each other stop |
| `FindOversizedDialogs(folders, maxWidth, maxHeight, windowTypeNames)` | A `Window`, `NiceWindow`, `NiceDialogBox` or `RibbonWindow` whose `Width`, `MinWidth` or `MaxWidth` (or height) is larger than the limit, or that sizes itself to its content without a `MaxWidth` (or `MaxHeight`). The main window (`MainWindow.xaml`) and windows that open maximized or full screen (`IsFullScreen="True"`) are left out |

What only a designer reads is left out of every check: the namespaces `mc:Ignorable` names (`d:`), and `x:Code` and
`x:XData`. So are the folders `bin`, `obj` and those whose names start with a dot.

### The allow list

One entry per line, `path|text|why`, such as `src/MyApp/MainWindow.xaml|.:: My App ::.|the product name`. The path
is relative to the repository root (any ending of the file's path at a folder boundary matches), or `*` for every
file; lines that start with `#` are comments. A line without a reason is a finding, and so is an entry for a checked
file whose text is no longer there. Copy the file to the test output (`<None Update="literal-text-allowed.txt"
CopyToOutputDirectory="PreserveNewest" />`); `Load` reads a relative path from there.

### XamlLiteralTextOptions

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Attributes` | `ISet<string>` | the text properties of WPF and Atc's controls | Properties that hold a text a person reads; add a control's own |
| `Elements` | `ISet<string>` | `TextBlock`, `Run`, `Label`, `Button`, `CheckBox`, `MenuItem`, `TabItem`, ... | Elements whose own text a person reads |
| `UnitSymbols` | `ISet<string>` | `mm`, `cm`, `km`, `in`, `ft`, `px`, `ms`, `min`, `Hz`, `kHz`, `kg`, `MB`, `kWh`, `dB`, `bar`, ... | Unit symbols allowed everywhere, by case: a text of these, numbers and symbols is not counted (`mm`, `0.5 mm`, `(ms)`, `km/h`). Add an app's own; clear it to count them |
| `IsAllowedText` | `Func<string, bool>?` | `null` | Other texts allowed everywhere, such as product names |

Texts inside a binding's `StringFormat` are not checked.

A `[StaFact]` test doesn't go through the kit, so its body doesn't take turns with the others (trap 12). Put the
classes of such view tests in one collection that runs alone:

```csharp
[CollectionDefinition(nameof(ViewTests), DisableParallelization = true)]
public sealed class ViewTests;

[Collection(nameof(ViewTests))]
public sealed class MyViewTests : WpfTestBase
{
    // ...
}
```

## The traps it handles

1. **WPF needs an STA thread**, and test frameworks run tests on pool threads. `StaRunner` runs the test on one and
   brings a failure back with its own stack trace.
2. **Parallel first use deadlocks.** Two threads that load XAML at once can deadlock in WPF's type initializers (the
   BAML schema lock against a template built in a static constructor). `WpfStaticInitialization` runs them once, first;
   `StaRunner` and `OffScreenHost` call it themselves.
3. **The test host does not exit** when a test thread's dispatcher is left running and something static (a theme, a
   culture) still points at it. Even with nothing pointing at it, WPF cleans up each thread's weak events when the
   process exits and waits 300 ms for every thread that ended with its dispatcher running: a few dozen of them take
   longer than the 10 seconds xunit waits ("[FATAL ERROR] Foreground threads were left running"). `StaRunner` and
   `WpfTestBase` shut the dispatcher down. Each shut-down dispatcher would make the next test set WPF's rendering up
   again, about 150 ms a test, so `WpfStaticInitialization` keeps WPF set up for the whole run on a background thread
   with a hidden window. `PresentationSource.CurrentSources` lists that window too, as it lists the windows of other
   test threads: keep to the ones whose `CheckAccess()` is `true`.
4. **The theme goes on the window, not the application.** There is no `Application`: test threads would share it. The
   view gets the theme's brushes through `DynamicResource`, as in the app.
5. **The theme belongs to one thread.** Brushes made on one thread cannot be used on another, so a theme loaded once
   and shared fails as soon as two tests show views at the same time. `OffScreenHost` loads the dictionaries anew for
   each window, on its thread: tests on other threads, with other themes, show views at the same time.
6. **Layout and bindings settle asynchronously.** A check right after `Show()` sees an unmeasured view. `Show` settles
   the view, and `Settle` does it again after a change.
7. **A synthetic mouse press carries no position.** `Mouse.GetPosition` reads the real pointer, so a view that finds
   what was clicked from the pointer position cannot be clicked off the screen. Let the view turn the position into a
   model point and call a view model method with it; the test calls that method.
8. **Modifier keys cannot be sent.** `Keyboard.Modifiers` reads the real keyboard. Let the key handler call a method
   that takes the modifiers (the handler with `Keyboard.Modifiers`, the test with what it wants).
9. **An `Application` is one per process, for good, and belongs to the thread that made it.** Don't make one yourself
   in tests: views shown with `Show` need none (`WpfStaticInitialization` makes `pack://application` URIs work without
   one), and for an app's own window `OffScreenApplication` makes it, on a thread that lives as long as the test run. A
   test project that made one on whichever test thread came first saw a later test's window not load, and Atc's theme
   provider fail to register with the theme manager (a collection view of its themes on the other thread). The host
   shows views beside an `Application` on another thread, and the theme provider tries a failed registration again; if
   the host's window still does not load, `Show` throws and names the `Application`'s thread instead of handing back a
   view without templates.
10. **The theme manager's lists belong to the kit's thread.** `WpfStaticInitialization` registers Atc's theme provider
    with ControlzEx's process-wide theme manager on the thread that keeps WPF set up, so its collection views of the
    themes belong to that thread. Another library that registers its own provider when its type is first used, such as
    Fluent.Ribbon (`RibbonLibraryThemeProvider`) or MahApps (`MahAppsLibraryThemeProvider`), fails from a test thread
    ("This type of CollectionView does not support changes to its SourceCollection from a thread different from the
    Dispatcher thread"), inside a type initializer, so it stays failed for the whole process. Run its type initializer
    with `WpfStaticInitialization.RunOnInitializationThread` before a test loads its styles.
11. **A window that shuts the app down when it closes ends the shared application.** `OffScreenHost.Dispose` closes
    the window, and a main window's view model that calls `Application.Current.Shutdown` in its `OnClosing`
    (`MainWindowViewModelBase` does, for any window) ends the process's one `Application`; another can't be made.
    WPF makes the first window made on the application's thread its `MainWindow`, so `OffScreenApplication` makes a
    window of its own first, never shown, as the `MainWindow`: a closing that shuts the app down only for the main
    window leaves the application to the next test. One that shuts it down for any window still ends it: the next
    `OffScreenApplication.Run` throws and says so, instead of the later tests failing on an `Application.Current` that
    is gone. Run such a window's tests in a process each, or keep its closing from shutting the app down in tests.
12. **Two threads that build views at once can fail in WPF's resource package.** `InitializeComponent` reads a
    component's XAML through the application's resource package (`Application.LoadComponent`), whose bookkeeping isn't
    safe for two threads at once. Now and then a control's constructor fails with a `XamlParseException` around an
    `ArgumentOutOfRangeException` from `PackagePart.CleanUpRequestedStreamsList`, or a `NullReferenceException`; four
    threads building the same `Label*` controls failed in about one run of three. `StaRunner` and
    `OffScreenApplication` run test bodies one at a time in the process (`StaRunner.RunsOneAtATime`, on by default);
    tests without WPF still run in parallel. A run started from inside a body, on its thread or on a thread it starts,
    shares the body's turn, so threads that must run at the same time are started from one body. Two bodies that wait
    for each other would never finish: after ten minutes the waiting one fails with a `TimeoutException` that says so
    and names the body that holds the turn. A `StaRunner` body that holds the turn longer than
    `StaRunner.BodyTimeLimit` (five minutes) fails by its own name, and its turn is given back so the tests behind it go
    on. Its dispatcher is shut down first, so work it still has queued never runs beside the next body; its thread is
    left to itself. A body that takes longer than five minutes on purpose fails too: raise the limit for it (before
    this version there was no limit). An `OffScreenApplication` body has the same limit, also when it shares a turn,
    and so has work it left to the application's thread (the wait at the end of its run). That thread is one for the
    whole run and can't be left behind: past the limit the body fails by its own name, the application's dispatcher
    is shut down, the turn is given back so the `StaRunner` tests go on, and the application is stuck. Every later
    `OffScreenApplication.Run`, also one that waited for its turn meanwhile, fails at once with an
    `InvalidOperationException` that names the body that hung, instead of each waiting ten minutes.

## Properties

### OffScreenHostOptions

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `ThemeBaseColor` | `string` | `Light` | `Light` or `Dark` |
| `ThemeAccent` | `string` | `Blue` | The accent, as the Atc themes name them (`Blue`, `Red`, `Emerald`, ...) |
| `IncludeAtcStyles` | `bool` | `true` | Merge the Atc control styles: Atc.Wpf.Theming's, and Atc.Wpf.Controls' and Atc.Wpf.Components' when the test can load them; without them only the theme's brushes |
| `Look` | `AtcLook` | `Classic` | The look of the Atc styles: `Fluent` merges Atc.Wpf.Theming's Fluent controls, sizes and fonts and the `Styles/Fluent.xaml` of Atc.Wpf.Controls and Atc.Wpf.Components when the test can load them; used with `IncludeAtcStyles` |
| `ExtraResources` | `IReadOnlyList<Uri>` | empty | The app's own dictionaries, merged last |
| `ThemeBackground` | `bool` | `true` | The window (and the picture) gets the theme's background |
| `Culture` | `CultureInfo?` | `null` | The thread's culture and the window's `Language`, for numbers and dates |
| `UiCulture` | `CultureInfo?` | `null` | The thread's UI culture; Atc's own texts follow `CultureManager.UiCulture`, which is the same for the whole process |
| `FlowDirection` | `FlowDirection` | `LeftToRight` | The window's flow direction |
| `Width`, `Height` | `double?` | `null` | The view's size, also when it is larger than the screen; `null` sizes the view (and the window) to the view's own size |

### OffScreenHost

| Member | Description |
|--------|-------------|
| `Show(view, options)` | Shows the view off the screen and settles it; on an STA thread. Throws when the window does not load, naming an `Application` on another thread as the likely cause |
| `ShowWindow(create, options)` | Shows an app's own window off the screen and settles it, with the theme first in `Application.Resources` before the window is made; in `OffScreenApplication.Run`. `View` is the window, which can't be bigger than the screen allows |
| `Window`, `View` | The window and the view |
| `Settle()` | Lays the view out and runs the dispatcher until it is idle, a few times |
| `Find<T>(name)` / `TryFind<T>(name)` | A part by `x:Name` or automation id: in the name scope, in what is shown (templates too), then in what is not (a closed tab) |
| `AutomationPeers(below)` / `AutomationIds(below)` | What UI Automation sees of the view or a part, items of lists included |
| `Picture()` / `SavePicture(path)` | The view as shown, on the window's background, at 96 dpi; a PNG file with its folder |
| `Picture(part)` / `SavePicture(path, part)` | A part of the view at the part's own size: a drawing's canvas inside a scroll viewer comes out whole, also what is out of sight. A part outside the view is refused |
| `Dispose()` | Closes the window |

### StaRunner

| Member | Description |
|--------|-------------|
| `Run(action)` / `Run<T>(function)` | Runs test code on a new STA thread and waits for it; a failure comes back with its own stack trace |
| `Run(async () => ...)` | Runs asynchronous test code on a new STA thread, whose dispatcher runs while it awaits |
| `RunsOneAtATime` | Whether bodies run one at a time in the process, `OffScreenApplication`'s too (trap 12). `true` by default; set it once, before the tests run |
| `BodyTimeLimit` | How long a body that holds the turn may run before it fails with a `TimeoutException` that names it; its dispatcher is shut down, its turn given back and its thread left to itself. Also the limit of an `OffScreenApplication` body and the work it left, after which the application is stuck (trap 12). Five minutes by default; `Timeout.InfiniteTimeSpan` waits for good |

### OffScreenApplication

| Member | Description |
|--------|-------------|
| `Configure(create)` | How the process's `Application` is made, such as the app's own `App` with its `App.xaml`; a plain `Application` when not set. Before the first `Run`; another way later throws |
| `Run(action)` / `Run<T>(function)` | Runs a test's code on the application's thread, after the tests that came first and taking turns with `StaRunner`'s bodies; a failure comes back with its own stack trace, and so does one in work the code left to the dispatcher: the run waits for that work (up to two seconds) before it ends, so its failure is this test's and never the next one's. The thread's culture and UI culture are put back when the run ends (`ShowWindow` sets them from the options). A body, or work it left, that runs longer than `StaRunner.BodyTimeLimit` fails with a `TimeoutException` that names it and leaves the application stuck (trap 12). Throws when the process already has an `Application` made elsewhere, when a test before shut the application down (trap 11), or when the application is stuck, naming the body that hung |
| `IsStarted` | Whether the application has been made |

`Application.MainWindow` is a window of the kit's own that is never shown, so the app's windows the tests show are
never the main window (trap 11). `DialogService.GetOwnerWindow()` in Atc.Wpf.Components passes it over: a dialog is
owned by the active window, otherwise the newest visible window, as WPF refuses a window that was never shown as an owner.

## Notes

- `CultureManager.UiCulture` (Atc's language switch) and the data binding trace level are the same for the whole
  process. A test that changes the language must not run in parallel with others; `BindingTraceCapture` handles
  captures that come and go at the same time, and records only its own thread's errors unless asked for all.
- The window is off the screen and never activated, so it takes no focus from the developer's work.
- A window can't be bigger than the screen allows, so the view does not take the window's size: it is laid out at
  the size asked for in the options, or at its own size, also when that is taller or wider than the screen, and its
  picture comes out whole. A `Width` or `Height` the test gives `host.Window` after `Show` resizes the view.
- Each window loads its dictionaries anew; with `IncludeAtcStyles` that is the whole Atc style set. Turn it off for
  tests that only need the theme's brushes, and they show faster.

## Related

- `BindingErrorTrace` (Atc.Wpf): binding errors to a file in the app, for UI tests
- The FlaUI UI tests in `test/Atc.Wpf.UiTests`: for the gestures an off-screen test cannot make