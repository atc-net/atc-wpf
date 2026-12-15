namespace Atc.Wpf.Components.Tests.Monitoring;

/// <summary>
/// The monitor's list as the user sees it: the search box filters once the typing pauses, not once per key press, and a
/// large batch, which reaches the list as one change, keeps the selected entries that are still there.
/// </summary>
public sealed class ApplicationMonitorViewListTests
{
    [StaFact]
    public void Typing_FiltersOnceWhenTheTypingPauses()
    {
        using var viewModel = new ApplicationMonitorViewModel { ListenOnToastNotificationMessage = false };
        var view = new ApplicationMonitorView { DataContext = viewModel };
        using var host = OffScreenHost.Show(view, new OffScreenHostOptions { Width = 900, Height = 400 });
        var search = SearchBox(view);
        var filtered = new List<string>();
        viewModel.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(ApplicationMonitorViewModel.MatchOnText))
            {
                filtered.Add(viewModel.MatchOnText);
            }
        };

        search.Text = "e";
        search.Text = "er";
        search.Text = "err";

        Assert.Empty(filtered);

        DispatcherPump.Until(() => filtered.Count > 0);
        DispatcherPump.For(TimeSpan.FromMilliseconds(400));

        Assert.Equal(["err"], filtered);
    }

    /// <summary>
    /// The view model's own search (from code, or a binding of the app's own) still filters at once.
    /// </summary>
    [StaFact]
    public void MatchOnText_SetFromCode_ShowsInTheSearchBoxAtOnce()
    {
        using var viewModel = new ApplicationMonitorViewModel { ListenOnToastNotificationMessage = false };
        var view = new ApplicationMonitorView { DataContext = viewModel };
        using var host = OffScreenHost.Show(view, new OffScreenHostOptions { Width = 900, Height = 400 });

        viewModel.MatchOnText = "warning";
        host.Settle();

        Assert.Equal("warning", SearchBox(view).Text);
    }

    [StaFact]
    public void ALargeBatch_KeepsTheSelectedEntriesThatAreStillThere()
    {
        using var viewModel = new ApplicationMonitorViewModel { ListenOnToastNotificationMessage = false, MaxEntries = 1_000, AutoScroll = false };
        var view = new ApplicationMonitorView { DataContext = viewModel };
        using var host = OffScreenHost.Show(view, new OffScreenHostOptions { Width = 900, Height = 400 });

        for (var i = 0; i < 500; i++)
        {
            viewModel.AddEntry(Entry(i));
        }

        DispatcherPump.Until(() => viewModel.Entries.Count == 500);
        host.Settle();
        var kept = viewModel.Entries[400];
        var trimmed = viewModel.Entries[10];
        view.LvEntries.SelectedItems.Add(kept);
        view.LvEntries.SelectedItems.Add(trimmed);
        host.Settle();

        viewModel.IsPaused = true;

        for (var i = 500; i < 1_200; i++)
        {
            viewModel.AddEntry(Entry(i));
        }

        viewModel.IsPaused = false;
        DispatcherPump.Until(() => viewModel.Entries[^1].Message == "1199");
        host.Settle();

        Assert.Equal("200", viewModel.Entries[0].Message);
        Assert.Same(kept, Assert.Single(view.LvEntries.SelectedItems));
        Assert.Same(kept, Assert.Single(viewModel.SelectedEntries));
    }

    private static ApplicationEventEntry Entry(int i)
        => new(LogCategoryType.Information, "Test", i.ToString(CultureInfo.InvariantCulture));

    private static TextBox SearchBox(ApplicationMonitorView view)
        => Assert.Single(
            view.FindChildren<TextBox>(forceUsingTheVisualTreeHelper: true),
            t => BindingOperations.GetBinding(t, TextBox.TextProperty)?.Path.Path == nameof(ApplicationMonitorViewModel.MatchOnText));
}