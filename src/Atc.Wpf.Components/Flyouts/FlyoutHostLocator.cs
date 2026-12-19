namespace Atc.Wpf.Components.Flyouts;

/// <summary>
/// Finds the <see cref="FlyoutHost"/> a window shows its flyouts in, for a component that shows something there
/// without being given a flyout service (the keyboard shortcuts sheet, the notification history's question).
/// </summary>
internal static class FlyoutHostLocator
{
    /// <summary>
    /// One service per host, shared by the components that find it, and gone with the host.
    /// </summary>
    private static readonly ConditionalWeakTable<FlyoutHost, FlyoutService> Services = new();

    /// <summary>
    /// Finds the host nearest to <paramref name="source"/>: the host it is inside, or a host laid over the content
    /// next to it; else the first host in the window.
    /// </summary>
    /// <param name="window">The window.</param>
    /// <param name="source">The element the request came from, or <see langword="null"/>.</param>
    /// <returns>The host, or <see langword="null"/> when the window has none.</returns>
    public static FlyoutHost? Find(
        Window window,
        DependencyObject? source)
    {
        // Up from the source: a flyout of a host, or a host laid over the content next to it.
        for (var current = source; current is not null && !ReferenceEquals(current, window); current = GetParent(current))
        {
            switch (current)
            {
                case FlyoutHost host:
                    return host;
                case Panel panel when panel.Children.OfType<FlyoutHost>().FirstOrDefault() is { } overlay:
                    return overlay;
            }
        }

        return FindFirst(window);
    }

    /// <summary>
    /// Gets the flyout service of a host found with <see cref="Find"/>.
    /// </summary>
    /// <param name="host">The host.</param>
    /// <returns>The service, the same one each time for the host.</returns>
    public static FlyoutService GetService(FlyoutHost host)
        => Services.GetValue(host, x => new FlyoutService(x));

    private static DependencyObject? GetParent(DependencyObject element)
        => element is Visual or System.Windows.Media.Media3D.Visual3D
            ? VisualTreeHelper.GetParent(element) ?? LogicalTreeHelper.GetParent(element)
            : LogicalTreeHelper.GetParent(element);

    private static FlyoutHost? FindFirst(DependencyObject root)
    {
        var stack = new Stack<DependencyObject>();
        stack.Push(root);

        while (stack.Count > 0)
        {
            var current = stack.Pop();

            if (current is FlyoutHost host)
            {
                return host;
            }

            for (var i = VisualTreeHelper.GetChildrenCount(current) - 1; i >= 0; i--)
            {
                stack.Push(VisualTreeHelper.GetChild(current, i));
            }
        }

        return null;
    }
}