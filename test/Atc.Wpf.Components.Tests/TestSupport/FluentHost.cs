namespace Atc.Wpf.Components.Tests.TestSupport;

/// <summary>
/// Shows a component in an off-screen window in the Fluent look (or the Classic look, to compare), switches the theme
/// as an app does, and reads the component's template parts, the theme's brushes and where things are on the screen.
/// </summary>
internal static class FluentHost
{
    /// <summary>
    /// Shows <paramref name="view"/> at the top left of the window, so it has its own size instead of the window's.
    /// </summary>
    public static OffScreenHost Show(
        FrameworkElement view,
        AtcLook look = AtcLook.Fluent,
        string baseColor = "Light",
        FlowDirection flowDirection = FlowDirection.LeftToRight,
        double width = 500,
        double height = 400)
    {
        ArgumentNullException.ThrowIfNull(view);

        view.HorizontalAlignment = HorizontalAlignment.Left;
        view.VerticalAlignment = VerticalAlignment.Top;

        var holder = new Border();
        var host = OffScreenHost.Show(
            holder,
            new OffScreenHostOptions
            {
                Look = look,
                ThemeBaseColor = baseColor,
                FlowDirection = flowDirection,
                Width = width,
                Height = height,
            });

        // Put in a shown window, as an app's controls are, so they find the window's resources from the start.
        holder.Child = view;
        host.Settle();
        return host;
    }

    /// <summary>
    /// Changes the theme of the host's window, as ControlzEx changes an app's theme: the window's theme dictionary is
    /// replaced, and the styles' dynamic resources follow.
    /// </summary>
    public static void UseTheme(
        OffScreenHost host,
        string baseColor,
        string accent = "Blue")
    {
        ArgumentNullException.ThrowIfNull(host);

        var dictionaries = host.Window.Resources.MergedDictionaries;
        var index = dictionaries
            .Select((dictionary, i) => (dictionary, i))
            .Single(x => x.dictionary.Source?.OriginalString.Contains("/Styles/Themes/", StringComparison.Ordinal) == true)
            .i;
        dictionaries[index] = new ResourceDictionary
        {
            Source = new Uri($"pack://application:,,,/Atc.Wpf.Theming;component/Styles/Themes/{baseColor}.{accent}.xaml", UriKind.Absolute),
        };
        host.Settle();
    }

    /// <summary>
    /// Adds a generated high-contrast theme (Light, with the system colors) to the host's window.
    /// </summary>
    public static void UseHighContrast(OffScreenHost host)
    {
        ArgumentNullException.ThrowIfNull(host);

        var theme = ControlzEx.Theming.RuntimeThemeGenerator.Current.GenerateRuntimeLibraryTheme(
            "Light",
            Colors.Orange,
            isHighContrast: true,
            AtcAppsLibraryThemeProvider.Instance);
        host.Window.Resources.MergedDictionaries.Add(theme!.Resources);
        host.Settle();
    }

    /// <summary>
    /// The template part <paramref name="name"/> of <paramref name="control"/>.
    /// </summary>
    /// <typeparam name="T">The type of the part.</typeparam>
    public static T Part<T>(
        Control control,
        string name)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(control);

        control.ApplyTemplate();
        return Assert.IsType<T>(control.Template.FindName(name, control), exactMatch: false);
    }

    /// <summary>
    /// The first visual descendant of <paramref name="root"/> of type <typeparamref name="T"/> (and with the name
    /// <paramref name="name"/>, when given).
    /// </summary>
    /// <typeparam name="T">The type of the descendant.</typeparam>
    public static T? Descendant<T>(
        DependencyObject root,
        string? name = null)
        where T : DependencyObject
    {
        ArgumentNullException.ThrowIfNull(root);

        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is T match &&
                (name is null || (child is FrameworkElement element && string.Equals(element.Name, name, StringComparison.Ordinal))))
            {
                return match;
            }

            if (Descendant<T>(child, name) is { } nested)
            {
                return nested;
            }
        }

        return null;
    }

    /// <summary>
    /// Every visual descendant of <paramref name="root"/> of type <typeparamref name="T"/>, in tree order.
    /// </summary>
    /// <typeparam name="T">The type of the descendants.</typeparam>
    public static IReadOnlyList<T> Descendants<T>(DependencyObject root)
        where T : DependencyObject
    {
        ArgumentNullException.ThrowIfNull(root);

        var found = new List<T>();
        Collect(root, found);
        return found;
    }

    private static void Collect<T>(
        DependencyObject root,
        List<T> found)
        where T : DependencyObject
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is T match)
            {
                found.Add(match);
            }

            Collect(child, found);
        }
    }

    /// <summary>
    /// The color of the brush <paramref name="key"/> of the theme in the host's window.
    /// </summary>
    public static Color BrushColor(
        OffScreenHost host,
        string key)
    {
        ArgumentNullException.ThrowIfNull(host);

        return BrushColor((Brush)host.Window.FindResource(key));
    }

    /// <summary>
    /// The color of a solid brush.
    /// </summary>
    public static Color BrushColor(Brush? brush)
        => Assert.IsType<SolidColorBrush>(brush, exactMatch: false).Color;

    /// <summary>
    /// Whether two colors are the same, their transparency left out.
    /// </summary>
    public static bool SameColor(
        Color color,
        Color other)
        => color.R == other.R && color.G == other.G && color.B == other.B;

    /// <summary>
    /// Asserts that each brush differs from the one drawn behind it.
    /// </summary>
    public static void AssertVisible(
        params (string What, Brush? Brush, Brush? Behind)[] drawn)
    {
        ArgumentNullException.ThrowIfNull(drawn);

        var invisible = drawn
            .Where(x => SameColor(BrushColor(x.Brush), BrushColor(x.Behind)))
            .Select(x => x.What)
            .ToList();

        Assert.True(invisible.Count == 0, "Not visible: " + string.Join(", ", invisible));
    }

    /// <summary>
    /// Where the middle of <paramref name="element"/> is on the screen, along the x axis.
    /// </summary>
    public static double ScreenCenterX(FrameworkElement element)
    {
        ArgumentNullException.ThrowIfNull(element);

        return element.PointToScreen(new Point(element.ActualWidth / 2, element.ActualHeight / 2)).X;
    }

    /// <summary>
    /// Whether <paramref name="element"/> is drawn mirrored on the screen: its start edge to the right of its end edge.
    /// </summary>
    public static bool IsDrawnMirrored(FrameworkElement element)
    {
        ArgumentNullException.ThrowIfNull(element);

        return element.PointToScreen(new Point(0, 0)).X > element.PointToScreen(new Point(element.ActualWidth, 0)).X;
    }
}