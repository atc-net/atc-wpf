namespace Atc.Wpf.Network.Tests.Scanner;

/// <summary>
/// Sorting by clicking a column header of <see cref="NetworkScannerView"/>; the sample app shows every
/// data binding error in a dialog, so loading the view must not log one.
/// </summary>
public sealed class NetworkScannerViewSortTests
{
    [StaFact]
    public void Loading_the_view_logs_no_binding_errors()
    {
        using var trace = BindingTraceCapture.Start();
        using var viewModel = new NetworkScannerViewModel();

        // The sample app creates the view first and puts it in the sample viewer afterwards.
        var view = new NetworkScannerView { DataContext = viewModel };
        Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
        var window = Show(view);
        window.Close();

        Assert.DoesNotContain(trace.Events, x => x.Message.Contains("UcNetworkScanner", StringComparison.Ordinal));
    }

    [StaFact]
    public void Clicking_a_column_header_sorts_by_that_column()
    {
        using var viewModel = new NetworkScannerViewModel();
        var window = Show(new NetworkScannerView { DataContext = viewModel });
        var header = FindHeaders(window).Single(x => Equals(x.Tag, "Hostname"));

        header.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent, header));
        window.Close();

        var sort = Assert.Single(CollectionViewSource.GetDefaultView(viewModel.Entries).SortDescriptions);
        Assert.Equal("Hostname", sort.PropertyName);
    }

    [StaFact]
    public void SortCommand_with_a_column_key_sorts_by_that_column()
    {
        using var viewModel = new NetworkScannerViewModel();

        viewModel.SortCommand.Execute("Hostname");

        var sort = Assert.Single(CollectionViewSource.GetDefaultView(viewModel.Entries).SortDescriptions);
        Assert.Equal("Hostname", sort.PropertyName);
        Assert.Equal(System.ComponentModel.ListSortDirection.Ascending, sort.Direction);
    }

    /// <summary>
    /// The key is the column's tag, not the header: a template or theme change makes the headers again, and the
    /// same column still turns its direction.
    /// </summary>
    [StaFact]
    public void SortCommand_with_the_same_key_again_turns_the_direction()
    {
        using var viewModel = new NetworkScannerViewModel();
        var sorts = CollectionViewSource.GetDefaultView(viewModel.Entries).SortDescriptions;

        viewModel.SortCommand.Execute("Hostname");
        viewModel.SortCommand.Execute("Hostname");

        Assert.Equal(System.ComponentModel.ListSortDirection.Descending, Assert.Single(sorts).Direction);

        viewModel.SortCommand.Execute("Hostname");

        Assert.Equal(System.ComponentModel.ListSortDirection.Ascending, Assert.Single(sorts).Direction);
    }

    [StaFact]
    public void SortCommand_with_another_key_sorts_ascending_by_it()
    {
        using var viewModel = new NetworkScannerViewModel();

        viewModel.SortCommand.Execute("Hostname");
        viewModel.SortCommand.Execute("Hostname");
        viewModel.SortCommand.Execute("MacAddress");

        var sort = Assert.Single(CollectionViewSource.GetDefaultView(viewModel.Entries).SortDescriptions);
        Assert.Equal("MacAddress", sort.PropertyName);
        Assert.Equal(System.ComponentModel.ListSortDirection.Ascending, sort.Direction);
    }

    /// <summary>
    /// The view reads the header; the view model takes only the column's key.
    /// </summary>
    [StaFact]
    public void SortCommand_with_a_header_click_leaves_the_sort_alone()
    {
        using var viewModel = new NetworkScannerViewModel();
        var header = new GridViewColumnHeader { Tag = "Hostname" };

        viewModel.SortCommand.Execute(new RoutedEventArgs(ButtonBase.ClickEvent, header));

        Assert.Empty(CollectionViewSource.GetDefaultView(viewModel.Entries).SortDescriptions);
    }

    [StaTheory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(42)]
    public void SortCommand_without_a_column_key_leaves_the_sort_alone(
        object? parameter)
    {
        using var viewModel = new NetworkScannerViewModel();
        viewModel.SortCommand.Execute("Hostname");

        viewModel.SortCommand.Execute(parameter!);
        viewModel.SortCommand.Execute("Hostname");

        // The bad parameter neither sorted nor counted as a click: the second click on Hostname turns it.
        var sort = Assert.Single(CollectionViewSource.GetDefaultView(viewModel.Entries).SortDescriptions);
        Assert.Equal("Hostname", sort.PropertyName);
        Assert.Equal(System.ComponentModel.ListSortDirection.Descending, sort.Direction);
    }

    /// <summary>
    /// The padding header fills the row after the last column; it is no column, so a click on it sorts nothing,
    /// even with a tag.
    /// </summary>
    [StaFact]
    public void Clicking_the_padding_header_sorts_nothing()
    {
        using var viewModel = new NetworkScannerViewModel();
        var view = new NetworkScannerView { DataContext = viewModel };
        var window = Show(view);
        var list = (ListView)view.FindName("NetworkHostsListView");
        var padding = FindAll<GridViewColumnHeader>(list).Single(x => x.Role == GridViewColumnHeaderRole.Padding);
        padding.Tag = "Hostname";

        padding.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent, padding));
        window.Close();

        Assert.Empty(CollectionViewSource.GetDefaultView(viewModel.Entries).SortDescriptions);
    }

    private static Window Show(NetworkScannerView view)
    {
        var window = new Window
        {
            Width = 1200,
            Height = 600,
            Left = -3000,
            ShowInTaskbar = false,
            Resources = CreateAppResources(),
            Content = view,
        };
        window.Show();
        window.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
        return window;
    }

    private static ResourceDictionary CreateAppResources()
    {
        // The same dictionaries as the sample app's App.xaml; the busy overlay that hosts the list needs them.
        // pack://application URIs need the Application type initialized (not an instance).
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);

        var resources = new ResourceDictionary();

        foreach (var uri in new[]
                 {
                     "pack://application:,,,/Atc.Wpf.Theming;component/Styles/Default.xaml",
                     "pack://application:,,,/Atc.Wpf.Controls;component/Styles/Controls.xaml",
                     "pack://application:,,,/Atc.Wpf.Components;component/Styles/Controls.xaml",
                 })
        {
            resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri(uri, UriKind.Absolute) });
        }

        return resources;
    }

    private static List<T> FindAll<T>(DependencyObject parent)
        where T : DependencyObject
    {
        var found = new List<T>();

        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is T match)
            {
                found.Add(match);
            }

            found.AddRange(FindAll<T>(child));
        }

        return found;
    }

    private static List<GridViewColumnHeader> FindHeaders(
        DependencyObject parent)
    {
        var headers = new List<GridViewColumnHeader>();

        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is GridViewColumnHeader { Tag: not null } header)
            {
                headers.Add(header);
            }

            headers.AddRange(FindHeaders(child));
        }

        return headers;
    }
}