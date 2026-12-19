namespace Atc.Wpf.Controls.Tests.TestSupport;

/// <summary>
/// Shows a control in an off-screen window in the Fluent look (or the Classic look, to compare), switches the theme as
/// an app does, and reads the control's template parts and the theme's colors.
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
        FlowDirection flowDirection = FlowDirection.LeftToRight)
    {
        ArgumentNullException.ThrowIfNull(view);

        view.HorizontalAlignment = HorizontalAlignment.Left;
        view.VerticalAlignment = VerticalAlignment.Top;

        return ShowInShownWindow(
            view,
            new OffScreenHostOptions
            {
                Look = look,
                ThemeBaseColor = baseColor,
                FlowDirection = flowDirection,
                Width = 500,
                Height = 400,
            });
    }

    /// <summary>
    /// Shows an empty window with <paramref name="options"/> and then puts <paramref name="view"/> in it, so the view's
    /// controls find the window's resources from the start, as an app's controls find the app's resources.
    /// </summary>
    /// <remarks>
    /// A control without a theme style (all of Atc's, in both looks) that is put in a window inside a larger tree,
    /// with its implicit style in the window's resources, gets the inherited foreground instead of its style's
    /// dynamic resource (a WPF control with a theme style, such as <see cref="Button"/>, does not). A control put
    /// in a shown window on its own, as here, gets its style's foreground; the controls inside a view put in it do not.
    /// </remarks>
    public static OffScreenHost ShowInShownWindow(
        FrameworkElement view,
        OffScreenHostOptions options)
    {
        ArgumentNullException.ThrowIfNull(view);

        var holder = new Border();
        var host = OffScreenHost.Show(holder, options);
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
    /// The color <paramref name="key"/> of the theme in the host's window.
    /// </summary>
    public static Color Color(
        OffScreenHost host,
        string key)
    {
        ArgumentNullException.ThrowIfNull(host);

        return (Color)host.Window.FindResource(key);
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
    /// Asserts that each brush differs from what is drawn behind it: the window's background, or the fill it sits on.
    /// </summary>
    public static void AssertVisible(
        OffScreenHost host,
        params (string What, Brush? Brush, Brush? Behind)[] drawn)
    {
        ArgumentNullException.ThrowIfNull(host);
        ArgumentNullException.ThrowIfNull(drawn);

        var window = Color(host, "AtcApps.Colors.ThemeBackground");
        var invisible = drawn
            .Where(x => SameColor(BrushColor(x.Brush), x.Behind is null ? window : BrushColor(x.Behind)))
            .Select(x => x.What)
            .ToList();

        Assert.True(invisible.Count == 0, "Not visible: " + string.Join(", ", invisible));
    }
}