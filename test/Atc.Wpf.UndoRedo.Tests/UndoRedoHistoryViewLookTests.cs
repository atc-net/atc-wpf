namespace Atc.Wpf.UndoRedo.Tests;

/// <summary>
/// The history view merges the Classic icon toggle file of Atc.Wpf.Controls into its own resources, so its toolbar is
/// styled without app resources. It follows the look: under the Fluent look's dictionaries the toolbar's buttons are
/// Fluent's, under the Classic look's they stay as they were.
/// </summary>
/// <remarks>
/// The view is not shown in a window: the test classes of the project make an <see cref="Application"/> on whichever
/// thread comes first, beside which a window shown on another thread does not load its content. The view sits under an
/// element with the look's dictionaries, and the test raises <see cref="FrameworkElement.LoadedEvent"/> as WPF does.
/// </remarks>
[Collection(nameof(HistoryViewTestGroup))]
public sealed class UndoRedoHistoryViewLookTests
{
    public UndoRedoHistoryViewLookTests()
    {
        // The view bases its list item style on the app's ListViewItem style.
        HistoryViewApplication.Ensure();
    }

    [StaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void The_toolbar_follows_the_look_of_the_resources_it_is_under(
        bool isFluent)
    {
        var view = new UndoRedoHistoryView
        {
            DataContext = new UndoRedoHistoryViewModel { UndoRedoService = new UndoRedoService() },
        };
        _ = CreateHost(view, isFluent ? AtcLook.Fluent : AtcLook.Classic);

        view.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent, view));

        Assert.True(AtcLooks.GetFollowLook(view));
        var merged = Assert.Single(view.Resources.MergedDictionaries);
        view.UndoButton.ApplyTemplate();
        var root = Assert.IsType<System.Windows.Controls.Border>(view.UndoButton.Template.FindName("Root", view.UndoButton));

        if (isFluent)
        {
            Assert.Equal(new Uri("pack://application:,,,/Atc.Wpf.Controls;component/Styles/Fluent/IconToggleButton.xaml", UriKind.Absolute), merged.Source);
            Assert.Equal(new CornerRadius(4), root.CornerRadius);
        }
        else
        {
            Assert.Equal(new Uri("pack://application:,,,/Atc.Wpf.Controls;component/Buttons/IconToggleButton.xaml", UriKind.Absolute), merged.Source);
            Assert.Equal(new CornerRadius(3), root.CornerRadius);
        }

        Assert.Same(ActionIcons.Undo, view.UndoButton.ActualIcon);
    }

    private static System.Windows.Controls.Border CreateHost(
        UIElement content,
        AtcLook look)
    {
        // The look's dictionaries above the view, as an app has them in its own resources.
        var resources = new ResourceDictionary();

        foreach (var source in AtcLooks.GetStyleDictionaries(look).Take(2))
        {
            resources.MergedDictionaries.Add(new ResourceDictionary { Source = source });
        }

        return new System.Windows.Controls.Border
        {
            Resources = resources,
            Child = content,
        };
    }
}