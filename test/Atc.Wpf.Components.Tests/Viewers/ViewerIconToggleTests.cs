namespace Atc.Wpf.Components.Tests.Viewers;

/// <summary>
/// The toolbars of the terminal and JSON viewers and the flyout's pin are icon toggle buttons: line icons that
/// follow the view's colour mode and show their state, styled even when the app merges no Atc Controls styles.
/// </summary>
[Collection(nameof(PackResourceTestGroup))]
public sealed class ViewerIconToggleTests : WpfTestBase
{
    [StaFact]
    public void TheTerminalToolbar_FollowsTheColourMode_AndShowsEachToggleState()
    {
        var sut = new TerminalViewer();
        var window = CreateWindow(sut);
        try
        {
            ShowAndSettle(window);
            IconToggleButton[] toolbar =
            [
                sut.ClearButton,
                sut.CopyButton,
                sut.AutoScrollToggle,
                sut.PauseToggle,
                sut.UseRegexToggle,
                sut.HideNonMatchingToggle,
                sut.ExportButton,
                sut.WordWrapToggle,
            ];

            Assert.All(toolbar, x => Assert.NotNull(x.Template));
            Assert.All(toolbar, x => Assert.Equal(IconToggleColorMode.Colored, x.ColorMode));

            sut.IconColorMode = IconToggleColorMode.Monochrome;

            Assert.All(toolbar, x => Assert.Equal(IconToggleColorMode.Monochrome, x.ColorMode));

            sut.UseRegex = true;
            sut.WordWrap = false;
            sut.IsPaused = true;

            Assert.Same(IconToggleIcons.Regex, sut.UseRegexToggle.ActualIcon);
            Assert.Same(IconToggleIcons.WrapOff, sut.WordWrapToggle.ActualIcon);
            Assert.Same(IconToggleIcons.PlayOn, sut.PauseToggle.ActualIcon);

            sut.UseRegexToggle.IsOn = false;

            Assert.False(sut.UseRegex);
        }
        finally
        {
            window.Close();
            sut.Dispose();
        }
    }

    [StaFact]
    public void TheJsonExpandAllToggle_ExpandsAndCollapsesTheWholeTree()
    {
        var sut = new JsonViewer { SuppressErrorMessages = true };
        var window = CreateWindow(sut);
        try
        {
            ShowAndSettle(window);
            sut.Data = """{"a":{"x":1},"b":{"y":2}}""";
            window.UpdateLayout();

            Assert.False(sut.ExpandAllToggle.IsOn);
            Assert.Equal(IconToggleKind.ExpandAll, sut.ExpandAllToggle.Kind);

            Click(sut.ExpandAllToggle);
            window.UpdateLayout();

            Assert.True(sut.ExpandAllToggle.IsOn);
            Assert.All(RealizedItems(sut.JsonTreeView), x => Assert.True(x.IsExpanded || !x.HasItems));

            Click(sut.ExpandAllToggle);
            window.UpdateLayout();

            Assert.False(sut.ExpandAllToggle.IsOn);
            Assert.False(RealizedItems(sut.JsonTreeView)[0].IsExpanded);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void TheFlyoutPin_IsAStyledPinToggle_ThatPinsTheFlyout()
    {
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
        var host = new FlyoutHost();
        var service = new FlyoutService(host);
        var window = CreateWindow(host);
        try
        {
            window.Show();
            _ = service.ShowAsync("Header", new TextBlock { Text = "Content" });
            FlyoutWindow.Pump();
            var flyout = Assert.IsType<Flyout>(host.Items[0]);
            flyout.ShowPinButton = true;
            flyout.UpdateLayout();

            var pin = Assert.IsType<IconToggleButton>(flyout.Template.FindName("PART_PinButton", flyout));

            Assert.Equal(IconToggleKind.Pin, pin.Kind);
            Assert.NotNull(pin.Template);
            Assert.Same(IconToggleIcons.PinOff, pin.ActualIcon);

            pin.IsOn = true;

            Assert.True(flyout.IsPinned);
            Assert.Same(IconToggleIcons.PinOn, pin.ActualIcon);

            service.CloseAllFlyouts();
        }
        finally
        {
            window.Close();
        }
    }

    private static List<TreeViewItem> RealizedItems(ItemsControl parent)
    {
        var items = new List<TreeViewItem>();
        for (var i = 0; i < parent.Items.Count; i++)
        {
            if (parent.ItemContainerGenerator.ContainerFromIndex(i) is TreeViewItem item)
            {
                items.Add(item);
                items.AddRange(RealizedItems(item));
            }
        }

        return items;
    }

    private static void Click(ToggleButton button)
    {
        // A real click flips the toggle first, then raises Click.
        button.IsChecked = button.IsChecked != true;
        button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent, button));
    }

    private static void ShowAndSettle(Window window)
    {
        window.Show();
        window.UpdateLayout();
        window.Dispatcher.Invoke(static () => { }, DispatcherPriority.ApplicationIdle);
    }

    private static Window CreateWindow(object content)
        => new()
        {
            Width = 900,
            Height = 400,
            Left = -10000,
            Top = -10000,
            WindowStartupLocation = WindowStartupLocation.Manual,
            WindowStyle = WindowStyle.None,
            ShowInTaskbar = false,
            ShowActivated = false,
            Content = content,
        };
}