namespace Atc.Wpf.Components.Tests.Viewers;

/// <summary>
/// The toolbars of the terminal viewer, the JSON viewer and the application monitor merge the Classic icon toggle file
/// of Atc.Wpf.Controls into the view's own resources, so they are styled without app resources. They follow the look
/// (<see cref="AtcLooks.FollowLookProperty"/>): in the Fluent look their toggles are Fluent's, in the Classic look they
/// stay as they were.
/// </summary>
[Collection(nameof(PackResourceTestGroup))]
public sealed class ViewToolbarLookTests
{
    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void The_terminal_viewers_toolbar_follows_the_look(AtcLook look)
    {
        var view = new TerminalViewer();

        try
        {
            using var host = Show(view, look);

            Assert.True(AtcLooks.GetFollowLook(view));
            AssertToolbarLook(view, view.ClearButton, look);
            AssertToolbarLook(view, view.WordWrapToggle, look);
        }
        finally
        {
            view.Dispose();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void The_json_viewers_toolbar_follows_the_look(AtcLook look)
    {
        var view = new JsonViewer { SuppressErrorMessages = true };
        using var host = Show(view, look);

        Assert.True(AtcLooks.GetFollowLook(view));
        AssertToolbarLook(view, view.ExpandAllToggle, look);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void The_application_monitors_toolbar_follows_the_look(AtcLook look)
    {
        using var viewModel = new ApplicationMonitorViewModel { ListenOnToastNotificationMessage = false };
        var view = new ApplicationMonitorView { DataContext = viewModel };
        using var host = Show(view, look);

        Assert.True(AtcLooks.GetFollowLook(view));
        AssertToolbarLook(view, view.ClearButton, look);
        AssertToolbarLook(view, view.ErrorFilterToggle, look);
    }

    private static OffScreenHost Show(
        FrameworkElement view,
        AtcLook look)
    {
        var host = OffScreenHost.Show(view, new OffScreenHostOptions { Look = look, Width = 900, Height = 400 });
        host.Settle();
        return host;
    }

    /// <summary>
    /// The Fluent toggle has Fluent's corners of 4 and 8 before its label; the Classic toggle corners of 3 and 6.
    /// </summary>
    private static void AssertToolbarLook(
        FrameworkElement view,
        IconToggleButton toggle,
        AtcLook look)
    {
        var merged = Assert.Single(view.Resources.MergedDictionaries);
        var root = Part<Border>(toggle, "Root");
        var label = Part<TextBlock>(toggle, "Label");

        if (look == AtcLook.Fluent)
        {
            Assert.Equal(new Uri("pack://application:,,,/Atc.Wpf.Controls;component/Styles/Fluent/IconToggleButton.xaml", UriKind.Absolute), merged.Source);
            Assert.Equal(new CornerRadius(4), root.CornerRadius);
            Assert.Equal(new Thickness(8, 0, 2, 0), label.Margin);
        }
        else
        {
            Assert.Equal(new Uri("pack://application:,,,/Atc.Wpf.Controls;component/Buttons/IconToggleButton.xaml", UriKind.Absolute), merged.Source);
            Assert.Equal(new CornerRadius(3), root.CornerRadius);
            Assert.Equal(new Thickness(6, 0, 2, 0), label.Margin);
        }
    }

    private static T Part<T>(
        Control control,
        string name)
        where T : class
    {
        control.ApplyTemplate();
        return Assert.IsType<T>(control.Template.FindName(name, control), exactMatch: false);
    }
}