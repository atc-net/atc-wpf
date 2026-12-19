namespace Atc.Wpf.Controls.Tests.DataDisplay;

[Collection(nameof(PackResourceTestGroup))]
public sealed class DividerTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Horizontal_ShowsItsContent_BetweenTwoLinesInTheLineStroke(
        AtcLook look)
    {
        var sut = new Divider
        {
            Content = "Section",
            LineStroke = Brushes.Red,
            LineStrokeThickness = 3,
        };

        var window = Show(sut, look);

        try
        {
            var lines = Descendants<System.Windows.Shapes.Line>(sut).ToList();

            Assert.Equal(2, lines.Count);
            Assert.All(lines, x => Assert.Same(Brushes.Red, x.Stroke));
            Assert.All(lines, x => Assert.Equal(3, x.StrokeThickness));
            Assert.Contains(Descendants<TextBlock>(sut), x => x.Text == "Section");
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Vertical_DrawsAnUprightLine(AtcLook look)
    {
        var sut = new Divider { Orientation = Orientation.Vertical, Height = 100 };

        var window = Show(sut, look);

        try
        {
            var line = Assert.Single(Descendants<System.Windows.Shapes.Line>(sut));

            Assert.True(line.ActualHeight > line.ActualWidth);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void TheDivider_IsNotATabStop(AtcLook look)
    {
        var sut = new Divider { Content = "Section" };

        var window = Show(sut, look);

        try
        {
            Assert.False(sut.Focusable);
        }
        finally
        {
            window.Close();
        }
    }

    private static IEnumerable<T> Descendants<T>(DependencyObject root)
        where T : DependencyObject
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is T found)
            {
                yield return found;
            }

            foreach (var inner in Descendants<T>(child))
            {
                yield return inner;
            }
        }
    }

    private static Window Show(
        Divider divider,
        AtcLook look)
        => ThemedHost.Show(
            divider,
            ThemedHost.InLook("DataDisplay/Divider.xaml", look),
            (typeof(Divider), "AtcApps.Styles.Divider"));
}