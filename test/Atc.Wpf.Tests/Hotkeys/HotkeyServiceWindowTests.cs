namespace Atc.Wpf.Tests.Hotkeys;

/// <summary>
/// An app often listens on a first window (a login or a splash) and then on its main window; the service must move to
/// the window it was asked to listen on last, and let go of a window that closed.
/// </summary>
public sealed class HotkeyServiceWindowTests : IDisposable
{
    private readonly HotkeyService sut = new();
    private readonly Window firstWindow = new();
    private readonly Window secondWindow = new();

    public void Dispose()
    {
        sut.Dispose();
        firstWindow.Close();
        secondWindow.Close();
    }

    [StaFact]
    public void StartListening_OnASecondWindow_MovesTheLocalHotkeysToIt()
    {
        // Arrange
        sut.Register(ModifierKeys.Control, Key.B, _ => { });
        sut.StartListening(firstWindow);

        // Act
        sut.StartListening(secondWindow);

        // Assert
        Assert.True(sut.IsListening);
        Assert.Empty(firstWindow.InputBindings);
        Assert.Single(secondWindow.InputBindings);
    }

    [StaFact]
    public void StartListening_OnTheSameWindowTwice_KeepsOneBinding()
    {
        // Arrange
        sut.Register(ModifierKeys.Control, Key.B, _ => { });
        sut.StartListening(firstWindow);

        // Act
        sut.StartListening(firstWindow);

        // Assert
        Assert.Single(firstWindow.InputBindings);
    }

    [StaFact]
    public void Register_AfterMovingToASecondWindow_AddsTheBindingThere()
    {
        // Arrange
        sut.StartListening(firstWindow);
        sut.StartListening(secondWindow);

        // Act
        sut.Register(ModifierKeys.Control, Key.N, _ => { });

        // Assert
        Assert.Empty(firstWindow.InputBindings);
        Assert.Single(secondWindow.InputBindings);
    }

    [StaFact]
    public void ClosingTheWindow_LetsGoOfItAndKeepsListeningForGlobalHotkeys()
    {
        // Arrange
        var window = CreateWindowOffTheScreen();
        sut.Register(ModifierKeys.Control, Key.B, _ => { });
        sut.StartListening(window);
        window.Show();

        // Act
        window.Close();

        // Assert
        Assert.True(sut.IsListening);
        Assert.Empty(window.InputBindings);
    }

    [StaFact]
    [SuppressMessage("Major Code Smell", "S1215:\"GC.Collect\" should not be called", Justification = "Forcing a collection is how the leak is detected.")]
    public void ClosingTheWindow_TheServiceNoLongerHoldsIt()
    {
        // Arrange
        sut.Register(ModifierKeys.Control, Key.B, _ => { });
        var closedWindow = ShowAndCloseAWindowTheServiceListensOn();

        // Act (the work WPF queued for the window runs first: it holds the window until it has run)
        Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        // Assert
        Assert.False(closedWindow.IsAlive, "The service still holds the closed window.");
        Assert.True(sut.IsListening);
    }

    [StaFact]
    public void GlobalHotkeyModifiers_AskWindowsNotToRepeatAHeldHotkey()
    {
        // Act
        var modifiers = HotkeyService.GetGlobalHotkeyModifiers(ModifierKeys.Control | ModifierKeys.Alt);

        // Assert
        Assert.Equal(0x0001u | 0x0002u | 0x4000u, modifiers);
    }

    private static Window CreateWindowOffTheScreen()
        => new()
        {
            Width = 100,
            Height = 100,
            Left = -10000,
            Top = -10000,
            WindowStartupLocation = WindowStartupLocation.Manual,
            ShowInTaskbar = false,
            ShowActivated = false,
        };

    [MethodImpl(MethodImplOptions.NoInlining)]
    private WeakReference ShowAndCloseAWindowTheServiceListensOn()
    {
        var window = CreateWindowOffTheScreen();
        sut.StartListening(window);
        window.Show();
        window.Close();
        return new WeakReference(window);
    }
}