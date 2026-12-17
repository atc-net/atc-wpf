namespace Atc.Wpf.Controls.Tests.Navigation;

[Collection(nameof(PackResourceTestGroup))]
public sealed class NavigationViewPaneDisplayModeTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void TheDefault_IsTheLeftPane_ExpandedAndOpenBesideTheContent_AsBefore(
        AtcLook look)
    {
        var content = new Border();
        var view = new NavigationView { Content = content, OpenPaneLength = 200, CompactPaneLength = 50 };
        var window = Show(view, look);

        try
        {
            Assert.Equal(NavigationViewPaneDisplayMode.Left, view.PaneDisplayMode);
            Assert.Equal(NavigationViewDisplayMode.Expanded, view.DisplayMode);
            Assert.True(view.IsPaneOpen);
            Assert.Equal(200, Part(view, "PART_Pane").ActualWidth);
            Assert.Equal(200, ContentLeft(view, content));
            Assert.Equal(Visibility.Collapsed, Part(view, "PART_HeaderPaneToggleButton").Visibility);
            Assert.Equal(Visibility.Collapsed, Part(view, "PART_HeaderBackButton").Visibility);
            Assert.Equal(Visibility.Collapsed, Part(view, "PART_LightDismissLayer").Visibility);

            view.IsPaneOpen = false;
            ThemedHost.Pump();

            Assert.Equal(50, Part(view, "PART_Pane").ActualWidth);
            Assert.Equal(50, ContentLeft(view, content));
            Assert.Equal(Visibility.Collapsed, Part(view, "PART_LightDismissLayer").Visibility);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void LeftCompact_ShowsTheCompactPane_AndOpensItOverTheContent(
        AtcLook look)
    {
        var content = new Border();
        var view = new NavigationView
        {
            Content = content,
            OpenPaneLength = 200,
            CompactPaneLength = 50,
            PaneDisplayMode = NavigationViewPaneDisplayMode.LeftCompact,
        };
        var window = Show(view, look);

        try
        {
            Assert.Equal(NavigationViewDisplayMode.Compact, view.DisplayMode);
            Assert.False(view.IsPaneOpen);
            Assert.Equal(50, Part(view, "PART_Pane").ActualWidth);
            Assert.Equal(50, ContentLeft(view, content));

            view.IsPaneOpen = true;
            ThemedHost.Pump();

            Assert.Equal(200, Part(view, "PART_Pane").ActualWidth);
            Assert.Equal(50, ContentLeft(view, content));
            Assert.Equal(Visibility.Visible, Part(view, "PART_LightDismissLayer").Visibility);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void LeftMinimal_HidesThePane_AndPutsItsButtonInTheHeaderRow(
        AtcLook look)
    {
        var content = new Border();
        var view = new NavigationView
        {
            Content = content,
            OpenPaneLength = 200,
            PaneDisplayMode = NavigationViewPaneDisplayMode.LeftMinimal,
        };
        var window = Show(view, look);

        try
        {
            Assert.Equal(NavigationViewDisplayMode.Minimal, view.DisplayMode);
            Assert.False(view.IsPaneOpen);
            Assert.Equal(Visibility.Collapsed, Part(view, "PART_Pane").Visibility);
            Assert.Equal(0, ContentLeft(view, content));
            Assert.Equal(Visibility.Visible, Part(view, "PART_HeaderRow").Visibility);

            var button = ThemedHost.Part<ToggleButton>(view, "PART_HeaderPaneToggleButton");
            Assert.Equal(Visibility.Visible, button.Visibility);
            Assert.False(string.IsNullOrEmpty(AutomationProperties.GetName(button)));

            button.IsChecked = true;
            ThemedHost.Pump();

            Assert.True(view.IsPaneOpen);
            Assert.Equal(Visibility.Visible, Part(view, "PART_Pane").Visibility);
            Assert.Equal(200, Part(view, "PART_Pane").ActualWidth);
            Assert.Equal(0, ContentLeft(view, content));
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void LeftMinimal_ShowsTheBackButtonInTheHeaderRow_AndItGoesBack(
        AtcLook look)
    {
        var service = new NavigationService(type => Activator.CreateInstance(type)!);
        var home = new NavigationViewItem { Content = "Home", TargetViewModelType = typeof(HomeViewModel) };
        var settings = new NavigationViewItem { Content = "Settings", TargetViewModelType = typeof(SettingsViewModel) };
        var view = new NavigationView
        {
            PaneDisplayMode = NavigationViewPaneDisplayMode.LeftMinimal,
            NavigationService = service,
        };
        view.MenuItems.Add(home);
        view.MenuItems.Add(settings);
        var window = Show(view, look);

        try
        {
            var back = ThemedHost.Part<ButtonBase>(view, "PART_HeaderBackButton");
            Assert.Equal(Visibility.Visible, back.Visibility);
            Assert.False(back.IsEnabled);
            Assert.False(string.IsNullOrEmpty(AutomationProperties.GetName(back)));

            Invoke(home);
            Invoke(settings);
            ThemedHost.Pump();
            Assert.True(back.IsEnabled);

            back.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent, back));

            Assert.IsType<HomeViewModel>(service.CurrentViewModel);

            view.IsBackButtonVisible = false;
            ThemedHost.Pump();

            Assert.Equal(Visibility.Collapsed, back.Visibility);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Auto_FollowsTheWidthOfTheView(AtcLook look)
    {
        var view = new NavigationView { PaneDisplayMode = NavigationViewPaneDisplayMode.Auto };
        var window = Show(view, look);

        try
        {
            Assert.Equal(NavigationViewDisplayMode.Minimal, view.DisplayMode);
            Assert.False(view.IsPaneOpen);

            window.Width = 800;
            ThemedHost.Pump();
            Assert.Equal(NavigationViewDisplayMode.Compact, view.DisplayMode);
            Assert.False(view.IsPaneOpen);

            window.Width = 1100;
            ThemedHost.Pump();
            Assert.Equal(NavigationViewDisplayMode.Expanded, view.DisplayMode);
            Assert.True(view.IsPaneOpen);

            window.Width = 800;
            ThemedHost.Pump();
            Assert.Equal(NavigationViewDisplayMode.Compact, view.DisplayMode);
            Assert.False(view.IsPaneOpen);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Auto_UsesTheThresholdsTheAppSets(AtcLook look)
    {
        var view = new NavigationView
        {
            PaneDisplayMode = NavigationViewPaneDisplayMode.Auto,
            CompactModeThresholdWidth = 300,
            ExpandedModeThresholdWidth = 500,
        };
        var window = Show(view, look);

        try
        {
            Assert.Equal(NavigationViewDisplayMode.Expanded, view.DisplayMode);

            view.ExpandedModeThresholdWidth = 700;
            ThemedHost.Pump();
            Assert.Equal(NavigationViewDisplayMode.Compact, view.DisplayMode);

            view.CompactModeThresholdWidth = 650;
            ThemedHost.Pump();
            Assert.Equal(NavigationViewDisplayMode.Minimal, view.DisplayMode);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void ACrossedThreshold_ClosesAnOpenOverlay(AtcLook look)
    {
        var view = new NavigationView { PaneDisplayMode = NavigationViewPaneDisplayMode.Auto };
        var window = Show(view, look);

        try
        {
            window.Width = 800;
            ThemedHost.Pump();
            view.IsPaneOpen = true;
            ThemedHost.Pump();

            window.Width = 600;
            ThemedHost.Pump();

            Assert.Equal(NavigationViewDisplayMode.Minimal, view.DisplayMode);
            Assert.False(view.IsPaneOpen);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void InTheOverlay_PickingAnItemClosesThePane_ButOpeningAParentDoesNot(
        AtcLook look)
    {
        var cameras = new NavigationViewItem { Content = "Cameras" };
        var devices = new NavigationViewItem { Content = "Devices" };
        devices.MenuItems.Add(cameras);
        var view = new NavigationView { PaneDisplayMode = NavigationViewPaneDisplayMode.LeftCompact };
        view.MenuItems.Add(devices);
        var window = Show(view, look);

        try
        {
            Invoke(devices);
            ThemedHost.Pump();

            Assert.True(view.IsPaneOpen);
            Assert.True(devices.IsExpanded);

            Invoke(cameras);
            ThemedHost.Pump();

            Assert.Same(cameras, view.SelectedItem);
            Assert.False(view.IsPaneOpen);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void TheLeftPane_StaysOpenWhenAnItemIsPicked(AtcLook look)
    {
        var home = new NavigationViewItem { Content = "Home" };
        var view = new NavigationView();
        view.MenuItems.Add(home);
        var window = Show(view, look);

        try
        {
            Invoke(home);
            ThemedHost.Pump();

            Assert.True(view.IsPaneOpen);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void InTheOverlay_EscapeClosesThePane_AndPutsTheFocusOnItsButton(
        AtcLook look)
    {
        var home = new NavigationViewItem { Content = "Home" };
        var view = new NavigationView { PaneDisplayMode = NavigationViewPaneDisplayMode.LeftCompact };
        view.MenuItems.Add(home);
        var window = Show(view, look);

        try
        {
            view.IsPaneOpen = true;
            ThemedHost.Pump();
            Assert.True(home.Focus());

            KeyPress.Send(home, Key.Escape);
            ThemedHost.Pump();

            Assert.False(view.IsPaneOpen);
            Assert.True(ThemedHost.Part<ToggleButton>(view, "PART_PaneToggleButton").IsKeyboardFocused);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void InTheMinimalOverlay_EscapeGivesTheFocusToTheButtonInTheHeaderRow(
        AtcLook look)
    {
        var home = new NavigationViewItem { Content = "Home" };
        var view = new NavigationView { PaneDisplayMode = NavigationViewPaneDisplayMode.LeftMinimal };
        view.MenuItems.Add(home);
        var window = Show(view, look);

        try
        {
            view.IsPaneOpen = true;
            ThemedHost.Pump();
            Assert.True(home.Focus());

            KeyPress.Send(home, Key.Escape);
            ThemedHost.Pump();

            Assert.False(view.IsPaneOpen);
            Assert.True(ThemedHost.Part<ToggleButton>(view, "PART_HeaderPaneToggleButton").IsKeyboardFocused);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void InTheLeftPane_EscapeIsLeftAlone(AtcLook look)
    {
        var home = new NavigationViewItem { Content = "Home" };
        var view = new NavigationView();
        view.MenuItems.Add(home);
        var window = Show(view, look);

        try
        {
            Assert.True(home.Focus());

            var handled = KeyPress.Send(home, Key.Escape);

            Assert.True(view.IsPaneOpen);
            Assert.False(handled);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void InTheOverlay_AClickOutsideThePaneClosesIt(AtcLook look)
    {
        var view = new NavigationView { PaneDisplayMode = NavigationViewPaneDisplayMode.LeftCompact };
        var window = Show(view, look);

        try
        {
            view.IsPaneOpen = true;
            ThemedHost.Pump();

            Part(view, "PART_LightDismissLayer").RaiseEvent(
                new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left)
                {
                    RoutedEvent = UIElement.MouseDownEvent,
                });
            ThemedHost.Pump();

            Assert.False(view.IsPaneOpen);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void EveryMode_IsDrawnWithoutBindingErrors(AtcLook look)
    {
        using var trace = BindingTraceCapture.Start();
        var devices = new NavigationViewItem { Content = "Devices" };
        devices.MenuItems.Add(new NavigationViewItem { Content = "Cameras" });
        var view = new NavigationView { Header = "Devices" };
        view.MenuItems.Add(devices);
        var window = Show(view, look);

        try
        {
            foreach (var mode in Enum.GetValues<NavigationViewPaneDisplayMode>())
            {
                view.PaneDisplayMode = mode;
                view.IsPaneOpen = true;
                ThemedHost.Pump();
                view.IsPaneOpen = false;
                ThemedHost.Pump();
            }

            Assert.Empty(trace.Events);
        }
        finally
        {
            window.Close();
        }
    }

    private static FrameworkElement Part(
        NavigationView view,
        string name)
        => ThemedHost.Part<FrameworkElement>(view, name);

    private static double ContentLeft(
        NavigationView view,
        FrameworkElement content)
        => System.Math.Round(content.TranslatePoint(default, view).X);

    private static void Invoke(NavigationViewItem item)
        => item.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent, item));

    private static Window Show(
        NavigationView view,
        AtcLook look)
        => ThemedHost.Show(
            view,
            ThemedHost.InLook("Navigation/NavigationView.xaml", look),
            (typeof(NavigationView), "AtcApps.Styles.NavigationView"),
            (typeof(NavigationViewItem), "AtcApps.Styles.NavigationViewItem"));

    private sealed class HomeViewModel;

    private sealed class SettingsViewModel;
}