namespace Atc.Wpf.Components.Tests.Flyouts;

/// <summary>
/// A flyout or flyout presenter that waits outside the element tree with its Fluent style, as a flyout attached to an
/// element with <c>FlyoutBase.AttachedFlyout</c> does until it is opened: no binding error while it waits, and
/// Fluent's content size once it is shown, unless the element it is shown in has a size of its own. The attached flyout
/// takes its style from the app's resources, and the app's look is in its <see cref="Application"/>, so that check runs
/// in a process of its own.
/// </summary>
public sealed class FluentFlyoutOutsideTheTreeTests
{
    private const string AttachedFlyoutView =
        """
        <Grid xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
              FONTSIZE
              xmlns:flyouts="clr-namespace:Atc.Wpf.Components.Flyouts;assembly=Atc.Wpf.Components">
            <Button Content="Open" HorizontalAlignment="Left" VerticalAlignment="Top">
                <flyouts:FlyoutBase.AttachedFlyout>
                    <flyouts:Flyout AnimationDuration="0" FlyoutWidth="350" Header="Attached flyout">
                        <TextBlock Text="Attached content" />
                    </flyouts:Flyout>
                </flyouts:FlyoutBase.AttachedFlyout>
            </Button>
        </Grid>
        """;

    [Fact]
    public Task In_a_fluent_app_an_attached_flyout_waits_without_binding_errors_and_opens_in_the_content_size()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_a_fluent_app_an_attached_flyout_waits_without_binding_errors_and_opens_in_the_content_size));

    [Fact]
    public void Inside_a_fluent_app_an_attached_flyout_waits_without_binding_errors_and_opens_in_the_content_size()
        => ProcessOfItsOwn.RunInApplication(application =>
        {
            foreach (var source in AtcLooks.GetStyleDictionaries(AtcLook.Fluent))
            {
                application.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = source });
            }

            Atc.Wpf.Theming.Helpers.ThemeManagerHelper.SetThemeAndAccent(application, "Light.Blue");
            using var capture = BindingTraceCapture.Start();

            // In a plain window, whose size is the system's, the flyout's text has Fluent's content size.
            Assert.Equal(14d, OpenAttachedFlyout(capture, fontSize: null));

            // A size set on the panel the flyout opens in wins.
            Assert.Equal(18d, OpenAttachedFlyout(capture, fontSize: 18));
        });

    private static double OpenAttachedFlyout(
        BindingTraceCapture capture,
        double? fontSize)
    {
        var xaml = AttachedFlyoutView.Replace(
            "FONTSIZE",
            fontSize is null ? string.Empty : $"TextElement.FontSize=\"{fontSize.Value.ToString(CultureInfo.InvariantCulture)}\"",
            StringComparison.Ordinal);
        var view = (Grid)XamlReader.Parse(xaml);
        var button = view.Children.OfType<Button>().Single();
        var flyout = FlyoutBase.GetAttachedFlyout(button)!;
        var window = new Window
        {
            Content = view,
            Width = 800,
            Height = 500,
            Left = -20000,
            Top = -20000,
            WindowStyle = WindowStyle.None,
            ShowActivated = false,
            ShowInTaskbar = false,
        };

        try
        {
            window.Show();
            DispatcherPump.Idle();

            Assert.Null(flyout.Parent);
            Assert.True(capture.Events.Count == 0, "While it waits: " + string.Join(Environment.NewLine, capture.Events.Select(e => e.Message)));

            FlyoutBase.ShowAttachedFlyout(button);
            DispatcherPump.Idle();

            Assert.True(flyout.IsOpen);
            Assert.True(capture.Events.Count == 0, "Once open: " + string.Join(Environment.NewLine, capture.Events.Select(e => e.Message)));
            return FluentHost.Descendants<TextBlock>(flyout).Single(x => x.Text == "Attached content").FontSize;
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_flyout_presenter_that_waits_outside_the_tree_raises_no_binding_error_and_shows_in_the_content_size()
    {
        using var capture = BindingTraceCapture.Start();
        var panel = new Grid { Width = 400, Height = 300 };
        using var host = FluentHost.Show(panel, AtcLook.Fluent);

        var presenter = new FlyoutPresenter
        {
            Style = (Style)host.Window.FindResource("AtcApps.Styles.FlyoutPresenter"),
            Header = "Settings",
            Content = new TextBlock { Text = "Presenter content" },
        };
        host.Settle();

        Assert.True(capture.Events.Count == 0, "While it waits: " + string.Join(Environment.NewLine, capture.Events.Select(e => e.Message)));

        panel.Children.Add(presenter);
        host.Settle();

        Assert.Equal(14d, FluentHost.Descendants<TextBlock>(presenter).Single(x => x.Text == "Presenter content").FontSize);
        Assert.True(capture.Events.Count == 0, "Once shown: " + string.Join(Environment.NewLine, capture.Events.Select(e => e.Message)));
    }
}