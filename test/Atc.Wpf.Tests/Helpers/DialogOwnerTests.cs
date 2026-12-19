namespace Atc.Wpf.Tests.Helpers;

/// <summary>
/// <see cref="DialogOwner"/> is the one rule for the window a dialog box is owned by, used by every Atc package.
/// </summary>
public sealed class DialogOwnerTests
{
    [StaFact]
    public void AGivenOwner_IsUsed()
    {
        var given = new Window();

        Assert.Same(given, DialogOwner.Resolve(given, [], mainWindow: null, _ => false));
    }

    [StaFact]
    public void TheActiveWindow_ComesFirst()
    {
        var main = Show(new Window());
        var active = Show(new Window());

        try
        {
            Assert.Same(active, DialogOwner.Resolve(null, [main, active], main, window => ReferenceEquals(window, active)));
        }
        finally
        {
            main.Close();
            active.Close();
        }
    }

    [StaFact]
    public void NoActiveWindow_TheVisibleMainWindowIsTheOwner()
    {
        var main = Show(new Window());
        var other = Show(new Window());

        try
        {
            Assert.Same(main, DialogOwner.Resolve(null, [main, other], main, _ => false));
        }
        finally
        {
            main.Close();
            other.Close();
        }
    }

    [StaFact]
    public void AMainWindowThatWasNeverShown_IsPassedOver_ForTheNewestVisibleWindow()
    {
        var neverShown = new Window();
        var first = Show(new Window());
        var newest = Show(new Window());

        try
        {
            Assert.Same(newest, DialogOwner.Resolve(null, [neverShown, first, newest], neverShown, _ => false));
            Assert.Null(DialogOwner.Resolve(null, [neverShown], neverShown, _ => false));
        }
        finally
        {
            first.Close();
            newest.Close();
        }
    }

    [StaFact]
    public void AHiddenMainWindowOfATrayApp_IsKept()
    {
        var main = Show(new Window());
        main.Hide();

        try
        {
            Assert.Same(main, DialogOwner.Resolve(null, [main], main, _ => false));
        }
        finally
        {
            main.Close();
        }
    }

    [StaFact]
    public void AWindowThatCannotOwnDialogs_IsNeverTheOwner()
    {
        var main = Show(new Window());
        main.Hide();
        var overlay = Show(new Window());
        DialogOwner.SetCanOwnDialogs(overlay, value: false);

        try
        {
            // Not as the active window, not as the newest visible window, and not as the main window.
            Assert.Same(main, DialogOwner.Resolve(null, [main, overlay], main, window => ReferenceEquals(window, overlay)));
            Assert.Null(DialogOwner.Resolve(null, [overlay], overlay, _ => true));
        }
        finally
        {
            main.Close();
            overlay.Close();
        }
    }

    [StaFact]
    public void CanOwnDialogs_IsTrueUnlessSet()
    {
        var window = new Window();

        Assert.True(DialogOwner.GetCanOwnDialogs(window));
    }

    [StaFact]
    public void WasShown_IsFalseUntilTheWindowHasBeenShown()
    {
        var window = new Window();
        var before = DialogOwner.WasShown(window);
        Show(window);

        try
        {
            Assert.False(before);
            Assert.True(DialogOwner.WasShown(window));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Find_WithoutAnApplication_GivesTheGivenOwnerOrNone()
    {
        if (Application.Current is not null)
        {
            return;
        }

        var given = new Window();

        Assert.Null(DialogOwner.Find());
        Assert.Same(given, DialogOwner.Find(given));
    }

    [StaFact]
    public void Find_FromAnElement_GivesItsWindow()
    {
        var button = new Button();
        var window = Show(new Window { Content = button });

        try
        {
            Assert.Same(window, DialogOwner.Find(button));
        }
        finally
        {
            window.Close();
        }
    }

    private static Window Show(Window window)
    {
        window.Left = -10000;
        window.Top = -10000;
        window.Width = 100;
        window.Height = 100;
        window.ShowInTaskbar = false;
        window.ShowActivated = false;
        window.WindowStyle = WindowStyle.None;
        window.Show();
        return window;
    }
}