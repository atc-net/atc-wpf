namespace Atc.Wpf.Components.Tests.Dialogs;

/// <summary>
/// <see cref="DialogService"/> owns a dialog by the window from its owner resolver, otherwise by the active
/// window (a dialog raised from a second window belongs to that window), otherwise by the main window.
/// </summary>
public sealed class DialogServiceOwnerTests
{
    [WpfFact]
    public void ResolveOwnerWindow_ActiveSecondWindow_IsTheOwner()
    {
        var main = CreateShownWindow();
        var second = CreateShownWindow();

        try
        {
            var owner = DialogService.ResolveOwnerWindow(
                resolvedOwner: null,
                [main, second],
                main,
                window => ReferenceEquals(window, second));

            Assert.Same(second, owner);
        }
        finally
        {
            second.Close();
            main.Close();
        }
    }

    [WpfFact]
    public void ResolveOwnerWindow_NoActiveWindow_FallsBackToTheMainWindow()
    {
        var main = CreateShownWindow();
        var second = CreateShownWindow();

        try
        {
            var owner = DialogService.ResolveOwnerWindow(
                resolvedOwner: null,
                [main, second],
                main,
                _ => false);

            Assert.Same(main, owner);
        }
        finally
        {
            second.Close();
            main.Close();
        }
    }

    [WpfFact]
    public void ResolveOwnerWindow_ActiveWindowHidden_FallsBackToTheMainWindow()
    {
        var main = CreateShownWindow();
        var hidden = new Window();

        try
        {
            var owner = DialogService.ResolveOwnerWindow(
                resolvedOwner: null,
                [main, hidden],
                main,
                window => ReferenceEquals(window, hidden));

            Assert.Same(main, owner);
        }
        finally
        {
            hidden.Close();
            main.Close();
        }
    }

    [WpfFact]
    public void ResolveOwnerWindow_OwnerResolverWindow_WinsOverTheActiveWindow()
    {
        var main = CreateShownWindow();
        var second = CreateShownWindow();
        var resolved = new Window();

        try
        {
            var owner = DialogService.ResolveOwnerWindow(
                resolved,
                [main, second],
                main,
                window => ReferenceEquals(window, second));

            Assert.Same(resolved, owner);
        }
        finally
        {
            resolved.Close();
            second.Close();
            main.Close();
        }
    }

    [WpfFact]
    public void ResolveOwnerWindow_NoWindows_ReturnsNull()
    {
        var owner = DialogService.ResolveOwnerWindow(
            resolvedOwner: null,
            [],
            mainWindow: null,
            _ => true);

        Assert.Null(owner);
    }

    /// <summary>
    /// A main window that was never shown (the off-screen test kit's own) can't own a dialog: WPF refuses it as an
    /// owner. The window the user sees, such as the app's window a test shows, owns it instead.
    /// </summary>
    [WpfFact]
    public void ResolveOwnerWindow_MainWindowNeverShown_TheVisibleWindowIsTheOwner()
    {
        var main = new Window();
        var shown = CreateShownWindow();

        try
        {
            var owner = DialogService.ResolveOwnerWindow(
                resolvedOwner: null,
                [main, shown],
                main,
                _ => false);

            Assert.Same(shown, owner);
        }
        finally
        {
            shown.Close();
            main.Close();
        }
    }

    [WpfFact]
    public void ResolveOwnerWindow_MainWindowNeverShown_AndNoOtherWindow_ReturnsNull()
    {
        var main = new Window();

        try
        {
            var owner = DialogService.ResolveOwnerWindow(
                resolvedOwner: null,
                [main],
                main,
                _ => false);

            Assert.Null(owner);
        }
        finally
        {
            main.Close();
        }
    }

    /// <summary>
    /// A tray app hides its main window: with no other window shown, the main window still owns the dialog.
    /// </summary>
    [WpfFact]
    public void ResolveOwnerWindow_MainWindowHiddenAfterItWasShown_AndNoOtherWindow_IsTheOwner()
    {
        var main = CreateShownWindow();
        main.Hide();

        try
        {
            var owner = DialogService.ResolveOwnerWindow(
                resolvedOwner: null,
                [main],
                main,
                _ => false);

            Assert.Same(main, owner);
        }
        finally
        {
            main.Close();
        }
    }

    [WpfFact]
    public void ResolveOwnerWindow_MainWindowHidden_TheVisibleWindowIsTheOwner()
    {
        var main = CreateShownWindow();
        main.Hide();
        var shown = CreateShownWindow();

        try
        {
            var owner = DialogService.ResolveOwnerWindow(
                resolvedOwner: null,
                [main, shown],
                main,
                _ => false);

            Assert.Same(shown, owner);
        }
        finally
        {
            shown.Close();
            main.Close();
        }
    }

    /// <summary>
    /// The desktop toast overlay is transparent and closes on its own: a dialog owned by it would be hidden or close
    /// with it. In a tray app it can be the only, and the main, window.
    /// </summary>
    [WpfFact]
    public void ResolveOwnerWindow_ToastOverlayAsTheMainAndOnlyWindow_IsNotTheOwner()
    {
        var overlay = CreateShownToastOverlay();

        try
        {
            var owner = DialogService.ResolveOwnerWindow(
                resolvedOwner: null,
                [overlay],
                overlay,
                _ => true);

            Assert.Null(owner);
        }
        finally
        {
            overlay.Close();
        }
    }

    [WpfFact]
    public void ResolveOwnerWindow_ToastOverlayNewestVisibleWindow_TheHiddenMainWindowIsTheOwner()
    {
        var main = CreateShownWindow();
        main.Hide();
        var overlay = CreateShownToastOverlay();

        try
        {
            var owner = DialogService.ResolveOwnerWindow(
                resolvedOwner: null,
                [main, overlay],
                main,
                _ => false);

            Assert.Same(main, owner);
        }
        finally
        {
            overlay.Close();
            main.Close();
        }
    }

    private static ToastNotificationsOverlayWindow CreateShownToastOverlay()
    {
        var overlay = new ToastNotificationsOverlayWindow
        {
            Width = 100,
            Height = 100,
            Left = -10000,
            Top = -10000,
        };

        overlay.Show();
        return overlay;
    }

    private static Window CreateShownWindow()
    {
        var window = new Window
        {
            Width = 100,
            Height = 100,
            Left = -10000,
            Top = -10000,
            WindowStartupLocation = WindowStartupLocation.Manual,
            WindowStyle = WindowStyle.None,
            ShowInTaskbar = false,
            ShowActivated = false,
        };

        window.Show();
        return window;
    }
}