namespace Atc.Wpf.Controls.Tests.Layouts;

[Collection(nameof(PackResourceTestGroup))]
public sealed class GroupBoxExpanderTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void Collapsing_HidesTheContent_AndRaisesCollapsed_ExpandingShowsItAgain()
    {
        var content = new TextBlock { Text = "Body" };
        var sut = new GroupBoxExpander { Header = "Group", Content = content };
        var events = new List<string>();
        sut.Expanded += (_, _) => events.Add("Expanded");
        sut.Collapsed += (_, _) => events.Add("Collapsed");

        var window = Show(sut);

        try
        {
            Assert.True(sut.IsExpanded);
            Assert.True(content.IsVisible);

            sut.IsExpanded = false;
            ThemedHost.Pump();
            Assert.False(content.IsVisible);

            sut.IsExpanded = true;
            ThemedHost.Pump();
            Assert.True(content.IsVisible);

            Assert.Equal(["Collapsed", "Expanded"], events);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void TheToggleButton_CollapsesAndExpands()
    {
        var sut = new GroupBoxExpander { Header = "Group", Content = "Body" };

        var window = Show(sut);

        try
        {
            var toggle = ThemedHost.Part<ToggleButton>(sut, "ExpanderToggleButton");
            Assert.True(toggle.IsChecked);

            toggle.IsChecked = false;
            Assert.False(sut.IsExpanded);

            sut.IsExpanded = true;
            Assert.True(toggle.IsChecked);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void ButtonOnTheRight_MovesTheToggleToTheLastColumn()
    {
        var sut = new GroupBoxExpander
        {
            Header = "Group",
            Content = "Body",
            ExpanderButtonLocation = ExpanderButtonLocation.Right,
        };

        var window = Show(sut);

        try
        {
            Assert.Equal(2, Grid.GetColumn(ThemedHost.Part<ToggleButton>(sut, "ExpanderToggleButton")));
        }
        finally
        {
            window.Close();
        }
    }

    private static Window Show(GroupBoxExpander expander)
        => ThemedHost.Show(
            expander,
            "Layouts/GroupBoxExpander.xaml",
            (typeof(GroupBoxExpander), "AtcApps.Styles.GroupBoxExpander"));
}