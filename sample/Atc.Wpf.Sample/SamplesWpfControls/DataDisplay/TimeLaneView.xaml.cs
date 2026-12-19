namespace Atc.Wpf.Sample.SamplesWpfControls.DataDisplay;

public partial class TimeLaneView
{
    private readonly TimeLaneDemoViewModel viewModel = new();

    public TimeLaneView()
    {
        InitializeComponent();
        DataContext = viewModel;

        // The play timer stops when the sample is left.
        Unloaded += (_, _) => viewModel.IsPlaying = false;
    }

    /// <summary>
    /// The hover shows the time into the recording and the activity there, in a layout of its own.
    /// </summary>
    private void OnHoverToolTipOpening(
        object sender,
        TimeLaneHoverEventArgs e)
    {
        var elapsed = e.Hit.Time - viewModel.Start;
        var panel = new StackPanel();
        panel.Children.Add(new TextBlock { Text = elapsed.ToString(@"hh\:mm\:ss", CultureInfo.CurrentCulture), FontWeight = FontWeights.SemiBold });
        panel.Children.Add(new TextBlock { Text = e.Hit.Value is { HasValue: true } value ? $"Activity {value.Value:0} %" : "No activity measured" });

        foreach (var zone in e.Hit.Bands)
        {
            panel.Children.Add(new TextBlock { Text = zone.ToolTip });
        }

        e.Content = panel;
    }

    /// <summary>
    /// Right-click: play from the time under the mouse, or bookmark it.
    /// </summary>
    private void OnTimeContextMenuOpening(
        object sender,
        TimeLaneContextMenuEventArgs e)
    {
        var time = e.Hit.Time;
        var play = new MenuItem { Header = "Play from here" };
        play.Click += (_, _) =>
        {
            viewModel.Position = time;
            viewModel.IsPlaying = true;
        };

        var bookmark = new MenuItem { Header = "Add a bookmark" };
        bookmark.Click += (_, _) => viewModel.AddBookmark(time);

        var menu = new ContextMenu();
        menu.Items.Add(play);
        menu.Items.Add(bookmark);
        e.Menu = menu;
    }
}