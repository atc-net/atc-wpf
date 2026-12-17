namespace Atc.Wpf.Controls.Tests.Navigation;

[Collection(nameof(PackResourceTestGroup))]
public sealed class NavigationViewKeyboardTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void ArrowKeys_MoveTheFocusThroughTheItems_SkippingDisabledOnes_AndIntoTheFooter(
        AtcLook look)
    {
        var home = new NavigationViewItem { Content = "Home" };
        var disabled = new NavigationViewItem { Content = "Reports", IsEnabled = false };
        var devices = new NavigationViewItem { Content = "Devices" };
        var settings = new NavigationViewItem { Content = "Settings" };
        var view = new NavigationView();
        view.MenuItems.Add(home);
        view.MenuItems.Add(disabled);
        view.MenuItems.Add(devices);
        view.FooterMenuItems.Add(settings);
        var window = Show(view, look);

        try
        {
            Assert.True(home.Focus());

            KeyPress.Send(home, Key.Down);
            Assert.True(devices.IsKeyboardFocused);

            KeyPress.Send(devices, Key.Down);
            Assert.True(settings.IsKeyboardFocused);

            // The last item stays focused: the arrows do not wrap around.
            KeyPress.Send(settings, Key.Down);
            Assert.True(settings.IsKeyboardFocused);

            KeyPress.Send(settings, Key.Up);
            Assert.True(devices.IsKeyboardFocused);

            KeyPress.Send(devices, Key.Home);
            Assert.True(home.IsKeyboardFocused);

            KeyPress.Send(home, Key.End);
            Assert.True(settings.IsKeyboardFocused);

            // Moving the focus does not select or navigate.
            Assert.Null(view.SelectedItem);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void InTheCompactPane_AnItemShowsItsTextAsATooltip_UnlessItHasItsOwn(
        AtcLook look)
    {
        var home = new NavigationViewItem { Content = "Home" };
        var own = new NavigationViewItem { Content = "Devices", ToolTip = "All devices" };
        var view = new NavigationView();
        view.MenuItems.Add(home);
        view.MenuItems.Add(own);
        var window = Show(view, look);

        try
        {
            Assert.Null(home.ToolTip);

            view.IsPaneOpen = false;
            Assert.Equal("Home", home.ToolTip);
            Assert.Equal("All devices", own.ToolTip);

            // An item added while the pane is compact gets one too.
            var settings = new NavigationViewItem { Content = "Settings" };
            view.FooterMenuItems.Add(settings);
            Assert.Equal("Settings", settings.ToolTip);

            view.IsPaneOpen = true;
            Assert.Null(home.ToolTip);
            Assert.Null(settings.ToolTip);
            Assert.Equal("All devices", own.ToolTip);
        }
        finally
        {
            window.Close();
        }
    }

    private static Window Show(
        NavigationView view,
        AtcLook look)
        => ThemedHost.Show(
            view,
            ThemedHost.InLook("Navigation/NavigationView.xaml", look),
            (typeof(NavigationView), "AtcApps.Styles.NavigationView"),
            (typeof(NavigationViewItem), "AtcApps.Styles.NavigationViewItem"));
}