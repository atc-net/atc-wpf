namespace Atc.Wpf.Theming.Tests.Theming;

/// <summary>
/// <see cref="AtcLooks.FollowLookProperty"/>: a view that merges a Classic dictionary of its own (so it is styled
/// without app resources) merges the Fluent file of the same name in the Fluent look, its own styles based on the
/// merged ones follow it, and the swap runs again both ways after a look change. Nothing else changes, and the view is
/// still collected.
/// </summary>
public sealed class AtcLooksFollowLookTests
{
    private const string ControlsComponent = "pack://application:,,,/Atc.Wpf.Controls;component/";
    private const string ClassicToggles = ControlsComponent + "Buttons/IconToggleButton.xaml";
    private const string FluentToggles = ControlsComponent + "Styles/Fluent/IconToggleButton.xaml";
    private const string FluentSizes = "pack://application:,,,/Atc.Wpf.Theming;component/Styles/Fluent/Sizes.xaml";
    private const string ToggleStyleKey = "AtcApps.Styles.IconToggleButton";

    private static readonly CornerRadius ClassicCorners = new(3);
    private static readonly CornerRadius FluentCorners = new(4);

    public AtcLooksFollowLookTests()
    {
        _ = typeof(Atc.Wpf.MarkupExtensions.StaticResourceExtension).Assembly;
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
    }

    [StaFact]
    public void A_view_that_follows_the_look_merges_the_fluent_file_in_the_fluent_look()
    {
        var view = new ToolbarView(followLook: true);
        using var host = OffScreenHost.Show(view, new OffScreenHostOptions { Look = AtcLook.Fluent });
        host.Settle();

        Assert.Equal(new Uri(FluentToggles, UriKind.Absolute), Assert.Single(view.Resources.MergedDictionaries).Source);

        // The view's own style, based on the merged file's, follows it: the toggle has Fluent's corners.
        Assert.Equal(FluentCorners, RootCorners(view.Toggle));
        Assert.Same(Assert.Single(view.Resources.MergedDictionaries)[ToggleStyleKey], OwnStyle(view).BasedOn);
    }

    [StaFact]
    public void A_view_that_follows_the_look_keeps_the_classic_file_in_the_classic_look()
    {
        var view = new ToolbarView(followLook: true);
        var classic = view.Resources.MergedDictionaries[0];
        var ownStyle = OwnStyle(view);
        using var host = OffScreenHost.Show(view, new OffScreenHostOptions { Look = AtcLook.Classic });
        host.Settle();

        Assert.Same(classic, Assert.Single(view.Resources.MergedDictionaries));
        Assert.Equal(new Uri(ClassicToggles, UriKind.Absolute), classic.Source);
        Assert.Same(ownStyle, OwnStyle(view));
        Assert.Equal(ClassicCorners, RootCorners(view.Toggle));
    }

    [StaFact]
    public void Running_the_swap_again_after_the_look_changed_puts_the_other_file_in_both_ways()
    {
        var view = new ToolbarView(followLook: true);
        var classic = view.Resources.MergedDictionaries[0];
        var ownStyle = OwnStyle(view);
        var area = new Border { Child = view };
        area.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri(FluentSizes, UriKind.Absolute) });
        using var host = OffScreenHost.Show(area, new OffScreenHostOptions { Look = AtcLook.Classic });
        host.Settle();

        Assert.Equal(new Uri(FluentToggles, UriKind.Absolute), view.Resources.MergedDictionaries[0].Source);
        Assert.Equal(FluentCorners, RootCorners(view.Toggle));

        // The Fluent marker goes: the view is Classic again, with the very dictionary and style it was written with.
        area.Resources.MergedDictionaries.Clear();
        AtcLooks.ApplyFollowLook(view);
        host.Settle();

        Assert.Same(classic, Assert.Single(view.Resources.MergedDictionaries));
        Assert.Same(ownStyle, OwnStyle(view));
        Assert.Equal(ClassicCorners, RootCorners(view.Toggle));

        // And back to Fluent.
        area.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri(FluentSizes, UriKind.Absolute) });
        AtcLooks.ApplyFollowLook(view);
        host.Settle();

        Assert.Equal(new Uri(FluentToggles, UriKind.Absolute), Assert.Single(view.Resources.MergedDictionaries).Source);
        Assert.Equal(FluentCorners, RootCorners(view.Toggle));
    }

    [StaFact]
    public void Running_the_swap_for_every_loaded_view_follows_a_look_change()
    {
        var view = new ToolbarView(followLook: true);
        var area = new Border { Child = view };
        using var host = OffScreenHost.Show(area, new OffScreenHostOptions { Look = AtcLook.Classic });
        host.Settle();

        Assert.Equal(ClassicCorners, RootCorners(view.Toggle));
        Assert.Contains(view, AtcLooks.GetLookFollowers());

        area.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri(FluentSizes, UriKind.Absolute) });
        AtcLooks.ApplyFollowLookToAll();
        host.Settle();

        Assert.Equal(new Uri(FluentToggles, UriKind.Absolute), view.Resources.MergedDictionaries[0].Source);
        Assert.Equal(FluentCorners, RootCorners(view.Toggle));
    }

    [StaFact]
    public void A_view_leaves_the_followers_when_it_is_unloaded()
    {
        var view = new ToolbarView(followLook: true);
        var host = OffScreenHost.Show(view, new OffScreenHostOptions { Look = AtcLook.Classic });

        Assert.Contains(view, AtcLooks.GetLookFollowers());

        host.Dispose();

        // WPF raises Unloaded on a later dispatcher pass.
        Assert.True(DispatcherPump.Until(() => !view.IsLoaded));
        Assert.DoesNotContain(view, AtcLooks.GetLookFollowers());
    }

    [StaFact]
    public void A_merge_without_a_fluent_file_of_its_name_stays()
    {
        var view = new UserControl();

        // Atc.Wpf.Theming has no Styles/Fluent/Bootstrap.xaml.
        view.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri("pack://application:,,,/Atc.Wpf.Theming;component/Styles/Bootstrap.xaml", UriKind.Absolute) });
        var original = view.Resources.MergedDictionaries[0];
        AtcLooks.SetFollowLook(view, true);
        using var host = OffScreenHost.Show(view, new OffScreenHostOptions { Look = AtcLook.Fluent });
        host.Settle();

        Assert.Same(original, Assert.Single(view.Resources.MergedDictionaries));
    }

    [StaFact]
    public void A_view_that_does_not_follow_the_look_keeps_its_classic_merge_in_the_fluent_look()
    {
        var view = new ToolbarView(followLook: false);
        var classic = view.Resources.MergedDictionaries[0];
        using var host = OffScreenHost.Show(view, new OffScreenHostOptions { Look = AtcLook.Fluent });
        host.Settle();

        Assert.False(AtcLooks.GetFollowLook(view));
        Assert.Same(classic, Assert.Single(view.Resources.MergedDictionaries));
        Assert.Equal(ClassicCorners, RootCorners(view.Toggle));
        Assert.DoesNotContain(view, AtcLooks.GetLookFollowers());
    }

    [StaFact]
    public void Turning_it_on_while_loaded_swaps_at_once_and_turning_it_off_puts_the_classic_file_back()
    {
        var view = new ToolbarView(followLook: false);
        var classic = view.Resources.MergedDictionaries[0];
        using var host = OffScreenHost.Show(view, new OffScreenHostOptions { Look = AtcLook.Fluent });

        AtcLooks.SetFollowLook(view, true);
        host.Settle();

        Assert.Equal(new Uri(FluentToggles, UriKind.Absolute), view.Resources.MergedDictionaries[0].Source);
        Assert.Equal(FluentCorners, RootCorners(view.Toggle));

        AtcLooks.SetFollowLook(view, false);
        host.Settle();

        Assert.Same(classic, Assert.Single(view.Resources.MergedDictionaries));
        Assert.Equal(ClassicCorners, RootCorners(view.Toggle));
        Assert.DoesNotContain(view, AtcLooks.GetLookFollowers());
    }

    [StaFact]
    public void A_view_that_followed_the_look_is_collected_after_its_window_closes()
    {
        var reference = ShowInTheFluentLookAndClose();

        Assert.True(ControlLeakProbe.IsCollected(reference));
    }

    [StaFact]
    public void A_view_that_swapped_and_was_never_unloaded_is_collected()
    {
        // Loaded but never unloaded: the list of followers holds it weakly.
        var reference = ControlLeakProbe.Create(() =>
        {
            var view = new ToolbarView(followLook: true);
            view.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri(FluentSizes, UriKind.Absolute) });
            view.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent));
            Assert.Equal(new Uri(FluentToggles, UriKind.Absolute), view.Resources.MergedDictionaries[0].Source);
            return view;
        });

        Assert.True(ControlLeakProbe.IsCollected(reference));
    }

    [Fact]
    public void Following_the_look_of_no_element_throws()
    {
        Assert.Equal("element", Assert.Throws<ArgumentNullException>(() => AtcLooks.SetFollowLook(null!, true)).ParamName);
        Assert.Equal("element", Assert.Throws<ArgumentNullException>(() => AtcLooks.GetFollowLook(null!)).ParamName);
        Assert.Equal("element", Assert.Throws<ArgumentNullException>(() => AtcLooks.ApplyFollowLook(null!)).ParamName);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference ShowInTheFluentLookAndClose()
    {
        var view = new ToolbarView(followLook: true);

        using (var host = OffScreenHost.Show(view, new OffScreenHostOptions { Look = AtcLook.Fluent }))
        {
            host.Settle();
            Assert.Equal(FluentCorners, RootCorners(view.Toggle));
        }

        return new WeakReference(view);
    }

    private static Style OwnStyle(FrameworkElement view)
        => Assert.IsType<Style>(view.Resources[typeof(Atc.Wpf.Controls.Buttons.IconToggleButton)]);

    private static CornerRadius RootCorners(Control toggle)
    {
        toggle.ApplyTemplate();
        return Assert.IsType<Border>(toggle.Template.FindName("Root", toggle)).CornerRadius;
    }

    /// <summary>
    /// A view written as the library's views with a toolbar are: it merges the Classic toggle file of Atc.Wpf.Controls
    /// into its own resources, so it is styled without app resources, and bases its own implicit toggle style on the
    /// merged one.
    /// </summary>
    private sealed class ToolbarView : UserControl
    {
        public ToolbarView(bool followLook)
        {
            var toggles = new ResourceDictionary { Source = new Uri(ClassicToggles, UriKind.Absolute) };
            Resources.MergedDictionaries.Add(toggles);
            Resources[typeof(Atc.Wpf.Controls.Buttons.IconToggleButton)] = new Style(
                typeof(Atc.Wpf.Controls.Buttons.IconToggleButton),
                (Style)toggles[ToggleStyleKey]);

            if (followLook)
            {
                AtcLooks.SetFollowLook(this, true);
            }

            Toggle = new Atc.Wpf.Controls.Buttons.IconToggleButton { Kind = Atc.Wpf.Controls.Buttons.IconToggleKind.Pin };
            Content = new StackPanel { Children = { Toggle } };
        }

        public Atc.Wpf.Controls.Buttons.IconToggleButton Toggle { get; }
    }
}