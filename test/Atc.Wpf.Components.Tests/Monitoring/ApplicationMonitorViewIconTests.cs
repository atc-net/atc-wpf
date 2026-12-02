namespace Atc.Wpf.Components.Tests.Monitoring;

/// <summary>
/// The monitor's icons: one shared, frozen line icon and colour per log level (so a long list allocates none per
/// entry), and a colour mode that the toolbar and the entries' icons follow.
/// </summary>
public sealed class ApplicationMonitorViewIconTests : WpfTestBase
{
    [Fact]
    public void EveryLogLevel_HasItsOwnFrozenIconAndColour_SharedAcrossCalls()
    {
        var levels = Enum.GetValues<LogCategoryType>();

        foreach (var level in levels)
        {
            var icon = LogCategoryIcons.GetIcon(level);
            var brush = LogCategoryIcons.GetBrush(level);

            Assert.True(icon.IsFrozen);
            Assert.True(brush.IsFrozen);
            Assert.Same(icon, LogCategoryIcons.GetIcon(level));
            Assert.Same(brush, LogCategoryIcons.GetBrush(level));
        }

        Assert.Equal(levels.Length, levels.Select(LogCategoryIcons.GetIcon).Distinct().Count());
        Assert.Equal(levels.Length, levels.Select(LogCategoryIcons.GetBrush).Distinct().Count());
    }

    [Fact]
    public void TheConverters_GiveTheSharedIconAndColour_AndNothingForOtherValues()
    {
        Assert.Same(
            LogCategoryIcons.GetIcon(LogCategoryType.Warning),
            LogCategoryTypeToIconValueConverter.Instance.Convert(LogCategoryType.Warning, typeof(Geometry), parameter: null, CultureInfo.InvariantCulture));
        Assert.Same(
            LogCategoryIcons.GetBrush(LogCategoryType.Warning),
            LogCategoryTypeToBrushValueConverter.Instance.Convert(LogCategoryType.Warning, typeof(Brush), parameter: null, CultureInfo.InvariantCulture));
        Assert.Null(LogCategoryTypeToIconValueConverter.Instance.Convert("Warning", typeof(Geometry), parameter: null, CultureInfo.InvariantCulture));
        Assert.Null(LogCategoryTypeToBrushValueConverter.Instance.Convert(value: null, typeof(Brush), parameter: null, CultureInfo.InvariantCulture));
    }

    [StaFact]
    public void TheEntriesIcons_FollowTheColourMode_ByOneTemplateSwapOnTheColumn()
    {
        var view = new ApplicationMonitorView();
        var colored = view.LogLevelColumn.CellTemplate;

        Assert.Equal(IconToggleColorMode.Colored, view.IconColorMode);
        Assert.Same(view.Resources["ColoredLogLevelIconTemplate"], colored);

        view.IconColorMode = IconToggleColorMode.Monochrome;

        Assert.Same(view.Resources["MonochromeLogLevelIconTemplate"], view.LogLevelColumn.CellTemplate);

        view.IconColorMode = IconToggleColorMode.Colored;

        Assert.Same(colored, view.LogLevelColumn.CellTemplate);
    }

    [StaFact]
    public void TheToolbar_FollowsTheColourMode_AndTheFiltersFollowTheViewModel()
    {
        using var viewModel = new ApplicationMonitorViewModel { ListenOnToastNotificationMessage = false };
        var view = new ApplicationMonitorView { DataContext = viewModel };
        var window = CreateWindow(view);
        try
        {
            window.Show();
            view.UpdateLayout();
            IconToggleButton[] toolbar =
            [
                view.ClearButton,
                view.AutoScrollToggle,
                view.PauseToggle,
                view.ErrorFilterToggle,
                view.WarningFilterToggle,
                view.InformationFilterToggle,
                view.ExportButton,
            ];

            Assert.All(toolbar, x => Assert.Equal(IconToggleColorMode.Colored, x.ColorMode));
            Assert.Same(LogCategoryIcons.ErrorBrush, view.ErrorFilterToggle.ActualIconBrush);

            view.IconColorMode = IconToggleColorMode.Monochrome;

            Assert.All(toolbar, x => Assert.Equal(IconToggleColorMode.Monochrome, x.ColorMode));

            viewModel.Filter.SeverityError = false;

            Assert.False(view.ErrorFilterToggle.IsOn);
            Assert.Same(IconToggleIcons.ErrorOff, view.ErrorFilterToggle.ActualIcon);
        }
        finally
        {
            window.Close();
        }
    }

    private static Window CreateWindow(object content)
        => new()
        {
            Width = 800,
            Height = 400,
            Left = -10000,
            Top = -10000,
            WindowStartupLocation = WindowStartupLocation.Manual,
            WindowStyle = WindowStyle.None,
            ShowInTaskbar = false,
            ShowActivated = false,
            Content = content,
        };
}