namespace Atc.Wpf.Theming.Tests.Helpers;

/// <summary>
/// <see cref="PopupCornerHelper.PreferenceProperty"/> asks Windows for rounded corners on an opaque pop-up's window each
/// time it opens; a pop-up that allows transparency, a context menu and a tooltip get no call. The calls are recorded per
/// window handle, because other tests may open pop-ups at the same time.
/// </summary>
public sealed class PopupCornerHelperTests
{
    private readonly System.Collections.Concurrent.ConcurrentQueue<(nint Handle, PopupCornerPreference Preference)> calls = new();

    [StaFact]
    public void Each_opening_of_a_popup_sets_its_corner_preference()
        => WithRecorder(0, host =>
        {
            var child = new Border { Width = 40, Height = 40 };
            var popup = new Popup { Child = child, PlacementTarget = host.Window };
            PopupCornerHelper.SetPreference(popup, PopupCornerPreference.Round);

            popup.IsOpen = true;
            host.Settle();
            var first = HandleOf(child);
            popup.IsOpen = false;
            host.Settle();
            popup.IsOpen = true;
            host.Settle();
            var second = HandleOf(child);
            popup.IsOpen = false;

            Assert.Equal([(first, PopupCornerPreference.Round)], CallsFor(first));
            Assert.Equal([(second, PopupCornerPreference.Round)], CallsFor(second));
        });

    [StaFact]
    public void A_transparent_popup_gets_no_call()
        => WithRecorder(0, host =>
        {
            // Windows can't round a layered window, which a pop-up that allows transparency is.
            var child = new Border { Width = 40, Height = 40 };
            var popup = new Popup { Child = child, PlacementTarget = host.Window, AllowsTransparency = true };
            PopupCornerHelper.SetPreference(popup, PopupCornerPreference.Round);

            popup.IsOpen = true;
            host.Settle();
            var handle = HandleOf(child);
            popup.IsOpen = false;

            Assert.Empty(CallsFor(handle));
        });

    [StaFact]
    public void A_context_menu_and_a_tooltip_get_no_call()
        => WithRecorder(0, host =>
        {
            // WPF always shows them in a pop-up that allows transparency.
            var menu = new ContextMenu { Items = { new MenuItem { Header = "One" } }, PlacementTarget = host.Window };
            var toolTip = new ToolTip { Content = "Tip", PlacementTarget = host.Window };
            PopupCornerHelper.SetPreference(menu, PopupCornerPreference.Round);
            PopupCornerHelper.SetPreference(toolTip, PopupCornerPreference.RoundSmall);

            menu.IsOpen = true;
            toolTip.IsOpen = true;
            host.Settle();
            var menuHandle = HandleOf(menu);
            var toolTipHandle = HandleOf(toolTip);
            menu.IsOpen = false;
            toolTip.IsOpen = false;

            Assert.Empty(CallsFor(menuHandle));
            Assert.Empty(CallsFor(toolTipHandle));
        });

    [StaFact]
    public void Default_makes_no_call()
        => WithRecorder(0, host =>
        {
            var child = new Border { Width = 40, Height = 40 };
            var popup = new Popup { Child = child, PlacementTarget = host.Window };

            popup.IsOpen = true;
            host.Settle();
            var handle = HandleOf(child);
            popup.IsOpen = false;

            Assert.Empty(CallsFor(handle));
        });

    [StaFact]
    public void A_failing_call_is_ignored()
        => WithRecorder(unchecked((int)0x80070057), host =>
        {
            var child = new Border { Width = 40, Height = 40 };
            var popup = new Popup { Child = child, PlacementTarget = host.Window };
            PopupCornerHelper.SetPreference(popup, PopupCornerPreference.Round);

            popup.IsOpen = true;
            host.Settle();
            var handle = HandleOf(child);
            popup.IsOpen = false;

            Assert.Single(CallsFor(handle));
        });

    [StaFact]
    public void Clearing_the_preference_stops_the_calls()
        => WithRecorder(0, host =>
        {
            var child = new Border { Width = 40, Height = 40 };
            var popup = new Popup { Child = child, PlacementTarget = host.Window };
            PopupCornerHelper.SetPreference(popup, PopupCornerPreference.Round);
            popup.ClearValue(PopupCornerHelper.PreferenceProperty);

            popup.IsOpen = true;
            host.Settle();
            var handle = HandleOf(child);
            popup.IsOpen = false;

            Assert.Empty(CallsFor(handle));
        });

    [StaFact]
    public void A_popup_open_when_the_preference_is_set_gets_it_at_once()
        => WithRecorder(0, host =>
        {
            var child = new Border { Width = 40, Height = 40 };
            var popup = new Popup { Child = child, PlacementTarget = host.Window, IsOpen = true };
            host.Settle();
            var handle = HandleOf(child);

            PopupCornerHelper.SetPreference(popup, PopupCornerPreference.DoNotRound);
            popup.IsOpen = false;

            Assert.Equal([(handle, PopupCornerPreference.DoNotRound)], CallsFor(handle));
        });

    private static nint HandleOf(Visual visual)
    {
        var source = Assert.IsType<HwndSource>(PresentationSource.FromVisual(visual));
        return source.Handle;
    }

    private List<(nint Handle, PopupCornerPreference Preference)> CallsFor(
        nint handle)
        => calls.Where(call => call.Handle == handle).ToList();

    private void WithRecorder(
        int result,
        Action<OffScreenHost> test)
    {
        var original = PopupCornerHelper.SetCornerPreference;
        PopupCornerHelper.SetCornerPreference = (handle, preference) =>
        {
            calls.Enqueue((handle, preference));
            return result;
        };

        try
        {
            using var host = OffScreenHost.Show(new Border { Width = 100, Height = 100 });
            test(host);
        }
        finally
        {
            PopupCornerHelper.SetCornerPreference = original;
        }
    }
}