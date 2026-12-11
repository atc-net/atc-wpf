namespace Atc.Wpf.Controls.Tests.DataDisplay;

[Collection(nameof(PackResourceTestGroup))]
public sealed class DividerTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void Horizontal_ShowsItsContent_BetweenTwoLinesInTheLineStroke()
    {
        var sut = new Divider
        {
            Content = "Section",
            LineStroke = Brushes.Red,
            LineStrokeThickness = 3,
        };

        var window = Show(sut);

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

    [StaFact]
    public void Vertical_DrawsAnUprightLine()
    {
        var sut = new Divider { Orientation = Orientation.Vertical, Height = 100 };

        var window = Show(sut);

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

    [StaFact]
    public void TheDivider_IsNotATabStop()
    {
        var sut = new Divider { Content = "Section" };

        var window = Show(sut);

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

    private static Window Show(Divider divider)
        => ThemedHost.Show(
            divider,
            "DataDisplay/Divider.xaml",
            (typeof(Divider), "AtcApps.Styles.Divider"));
}