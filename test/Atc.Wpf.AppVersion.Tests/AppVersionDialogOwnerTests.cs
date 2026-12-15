namespace Atc.Wpf.AppVersion.Tests;

/// <summary>
/// The same rule as DialogService.GetOwnerWindow in Atc.Wpf.Components.
/// </summary>
public sealed class AppVersionDialogOwnerTests
{
    [Fact]
    public void AGivenOwner_IsUsed()
        => StaRunner.Run(() =>
        {
            var given = new Window();

            AppVersionDialogService.ResolveOwner(given, [], mainWindow: null, _ => false).Should().BeSameAs(given);
        });

    [Fact]
    public void TheActiveWindow_ComesFirst()
        => StaRunner.Run(() =>
        {
            var main = Show(new Window());
            var active = Show(new Window());

            try
            {
                AppVersionDialogService.ResolveOwner(null, [main, active], main, window => ReferenceEquals(window, active))
                    .Should().BeSameAs(active);
            }
            finally
            {
                main.Close();
                active.Close();
            }
        });

    [Fact]
    public void AMainWindowThatWasNeverShown_IsPassedOver_ForTheNewestVisibleWindow()
        => StaRunner.Run(() =>
        {
            var neverShown = new Window();
            var first = Show(new Window());
            var newest = Show(new Window());

            try
            {
                AppVersionDialogService.ResolveOwner(null, [neverShown, first, newest], neverShown, _ => false)
                    .Should().BeSameAs(newest);
                AppVersionDialogService.ResolveOwner(null, [neverShown], neverShown, _ => false)
                    .Should().BeNull("WPF refuses a window that was never shown as an owner");
            }
            finally
            {
                first.Close();
                newest.Close();
            }
        });

    [Fact]
    public void AHiddenMainWindowOfATrayApp_IsKept()
        => StaRunner.Run(() =>
        {
            var main = Show(new Window());
            main.Hide();

            try
            {
                AppVersionDialogService.ResolveOwner(null, [main], main, _ => false).Should().BeSameAs(main);
            }
            finally
            {
                main.Close();
            }
        });

    /// <summary>
    /// A dialog nobody owns is shown in the taskbar, so it can be found; an owned one goes with its owner.
    /// </summary>
    [Fact]
    public void ADialogWithoutAnOwner_IsShownInTheTaskbar()
        => StaRunner.Run(() =>
        {
            var dialog = new Window { ShowInTaskbar = false };

            DialogWindowHelper.ApplyOwner(dialog, owningWindow: null);

            dialog.ShowInTaskbar.Should().BeTrue();
        });

    [Fact]
    public void AnOwnedDialog_StaysOutOfTheTaskbar()
        => StaRunner.Run(() =>
        {
            var owner = Show(new Window());
            var dialog = new Window { ShowInTaskbar = false };

            try
            {
                DialogWindowHelper.ApplyOwner(dialog, owner);

                dialog.Owner.Should().BeSameAs(owner);
                dialog.ShowInTaskbar.Should().BeFalse();
            }
            finally
            {
                dialog.Owner = null;
                owner.Close();
            }
        });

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