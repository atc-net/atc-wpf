namespace Atc.Wpf.Controls.Tests.Navigation;

[Collection(nameof(PackResourceTestGroup))]
public sealed class NavigationViewHeaderTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void WithoutAHeader_TheHeaderRowTakesNoRoom()
    {
        var view = new NavigationView { Content = new Border() };
        var window = Show(view);

        try
        {
            var header = ThemedHost.Part<FrameworkElement>(view, "PART_HeaderRow");

            Assert.Equal(Visibility.Collapsed, header.Visibility);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void AHeader_IsShownAboveTheContent()
    {
        var content = new Border();
        var view = new NavigationView { Content = content, Header = "Devices" };
        var window = Show(view);

        try
        {
            var header = ThemedHost.Part<ContentPresenter>(view, "PART_Header");
            var headerBottom = header.TranslatePoint(new Point(0, header.ActualHeight), view).Y;
            var contentTop = content.TranslatePoint(default, view).Y;

            Assert.Equal(Visibility.Visible, ThemedHost.Part<FrameworkElement>(view, "PART_HeaderRow").Visibility);
            Assert.Equal("Devices", header.Content);
            Assert.True(header.ActualHeight > 0);
            Assert.True(headerBottom <= contentTop);

            view.Header = null;
            ThemedHost.Pump();

            Assert.Equal(Visibility.Collapsed, ThemedHost.Part<FrameworkElement>(view, "PART_HeaderRow").Visibility);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void AHeaderTemplate_ShowsTheHeader()
    {
        var template = new DataTemplate
        {
            VisualTree = new FrameworkElementFactory(typeof(TextBlock), "HeaderText"),
        };
        template.VisualTree.SetBinding(TextBlock.TextProperty, new Binding("Title"));
        var view = new NavigationView
        {
            Header = new { Title = "All devices" },
            HeaderTemplate = template,
        };
        var window = Show(view);

        try
        {
            var header = ThemedHost.Part<ContentPresenter>(view, "PART_Header");
            var text = Assert.IsType<TextBlock>(template.FindName("HeaderText", header));

            Assert.Equal("All devices", text.Text);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void TheHeader_IsDrawnWithoutBindingErrors()
    {
        using var trace = BindingTraceCapture.Start();
        var view = new NavigationView { Header = "Devices" };
        var window = Show(view);

        try
        {
            view.Header = null;
            ThemedHost.Pump();

            Assert.Empty(trace.Events);
        }
        finally
        {
            window.Close();
        }
    }

    private static Window Show(NavigationView view)
        => ThemedHost.Show(
            view,
            "Navigation/NavigationView.xaml",
            (typeof(NavigationView), "AtcApps.Styles.NavigationView"),
            (typeof(NavigationViewItem), "AtcApps.Styles.NavigationViewItem"));
}