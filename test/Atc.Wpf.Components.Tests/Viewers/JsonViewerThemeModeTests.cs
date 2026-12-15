namespace Atc.Wpf.Components.Tests.Viewers;

/// <summary>
/// Each <see cref="JsonViewer"/> has a <see cref="JsonViewer.ThemeMode"/> of its own: two viewers side by side show
/// their own colours, and a change of one viewer's mode redraws that viewer and leaves the other alone.
/// </summary>
[Collection(nameof(PackResourceTestGroup))]
public sealed class JsonViewerThemeModeTests
{
    private const string Json = """{"name":"text"}""";

    private static readonly Color LightKey = Color.FromRgb(64, 101, 195);
    private static readonly Color DarkKey = Color.FromRgb(79, 195, 247);
    private static readonly Color LightString = Color.FromRgb(210, 99, 40);
    private static readonly Color DarkString = Color.FromRgb(255, 152, 0);

    [StaFact]
    public void TwoViewers_WithOtherModes_ShowTheirOwnColoursAtTheSameTime()
    {
        using var bindingErrors = BindingTraceCapture.Start();
        var light = new JsonViewer { SuppressErrorMessages = true, ThemeMode = ThemeMode.Light };
        var dark = new JsonViewer { SuppressErrorMessages = true, ThemeMode = ThemeMode.Dark };
        var window = CreateWindow(light, dark);
        window.Show();

        try
        {
            light.Data = Json;
            dark.Data = Json;
            window.UpdateLayout();

            Assert.Equal(LightKey, ColorOf(KeyText(light)));
            Assert.Equal(LightString, ColorOf(ValueText(light)));
            Assert.Equal(DarkKey, ColorOf(KeyText(dark)));
            Assert.Equal(DarkString, ColorOf(ValueText(dark)));

            // The legend of the value types too
            Assert.Contains(FindVisualChildren<Border>(light), x => x.Background is SolidColorBrush brush && brush.Color == LightString);
            Assert.Contains(FindVisualChildren<Border>(dark), x => x.Background is SolidColorBrush brush && brush.Color == DarkString);
            Assert.DoesNotContain(FindVisualChildren<Border>(light), x => x.Background is SolidColorBrush brush && brush.Color == DarkString);
            bindingErrors.ThrowIfAny();
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void ChangingOneViewersMode_RedrawsThatViewer_AndLeavesTheOtherAlone()
    {
        var first = new JsonViewer { SuppressErrorMessages = true, ThemeMode = ThemeMode.Light };
        var second = new JsonViewer { SuppressErrorMessages = true, ThemeMode = ThemeMode.Light };
        var window = CreateWindow(first, second);
        window.Show();

        try
        {
            first.Data = Json;
            second.Data = Json;
            window.UpdateLayout();
            var secondKey = KeyText(second);
            var secondValue = ValueText(second);
            var secondKeyBrush = secondKey.Foreground;

            first.ThemeMode = ThemeMode.Dark;
            window.UpdateLayout();

            Assert.Equal(DarkKey, ColorOf(KeyText(first)));
            Assert.Equal(DarkString, ColorOf(ValueText(first)));
            Assert.Contains(FindVisualChildren<Border>(first), x => x.Background is SolidColorBrush brush && brush.Color == DarkString);

            Assert.Same(secondKey, KeyText(second));
            Assert.Same(secondValue, ValueText(second));
            Assert.Same(secondKeyBrush, secondKey.Foreground);
            Assert.Equal(LightKey, ColorOf(secondKey));
            Assert.Equal(LightString, ColorOf(secondValue));
            Assert.Equal(ThemeMode.Light, second.ThemeMode);
        }
        finally
        {
            window.Close();
        }
    }

    private static Window CreateWindow(
        JsonViewer left,
        JsonViewer right)
    {
        var grid = new Grid();
        grid.ColumnDefinitions.Add(new ColumnDefinition());
        grid.ColumnDefinitions.Add(new ColumnDefinition());
        Grid.SetColumn(right, 1);
        grid.Children.Add(left);
        grid.Children.Add(right);

        return new Window
        {
            Content = grid,
            Width = 1200,
            Height = 600,
            Left = -10000,
            Top = -10000,
            ShowActivated = false,
            ShowInTaskbar = false,
            WindowStyle = WindowStyle.None,
        };
    }

    /// <summary>
    /// The row of the "name" property: its key and its value.
    /// </summary>
    private static IEnumerable<TextBlock> PropertyTexts(JsonViewer viewer)
    {
        var root = (TreeViewItem)viewer.JsonTreeView.ItemContainerGenerator.ContainerFromIndex(0);
        var property = (TreeViewItem)root.ItemContainerGenerator.ContainerFromIndex(0);
        return FindVisualChildren<TextBlock>(property);
    }

    private static TextBlock KeyText(JsonViewer viewer)
        => PropertyTexts(viewer).First(x => x.Inlines.OfType<Run>().Any(run => string.Equals(run.Text, "name", StringComparison.Ordinal)));

    private static TextBlock ValueText(JsonViewer viewer)
        => PropertyTexts(viewer).First(x => x.Text.Contains("text", StringComparison.Ordinal));

    private static Color ColorOf(TextBlock textBlock)
        => Assert.IsType<SolidColorBrush>(textBlock.Foreground).Color;

    private static IEnumerable<T> FindVisualChildren<T>(DependencyObject parent)
        where T : DependencyObject
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is T match)
            {
                yield return match;
            }

            foreach (var nested in FindVisualChildren<T>(child))
            {
                yield return nested;
            }
        }
    }
}