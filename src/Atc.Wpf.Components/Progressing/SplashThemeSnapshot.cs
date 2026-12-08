namespace Atc.Wpf.Components.Progressing;

/// <summary>
/// Frozen copies of a theme's brushes and colours, to hand to a splash on a thread of its own: whatever the theme is,
/// also one generated at run time from the Windows accent or for high contrast.
/// </summary>
internal static class SplashThemeSnapshot
{
    private const int MaxDepth = 16;

    /// <summary>
    /// The brushes, colours and other freezable values of <paramref name="theme"/> and its merged dictionaries, frozen
    /// (copies of the ones that are not), keyed as in the theme; a key found twice keeps the value WPF would find.
    /// </summary>
    public static IReadOnlyList<KeyValuePair<object, object>> Take(
        ResourceDictionary? theme)
    {
        var entries = new Dictionary<object, object>();

        if (theme is not null)
        {
            Collect(theme, entries, depth: 0);
        }

        return [.. entries];
    }

    /// <summary>
    /// The app's current theme, or <see langword="null"/> when there is no app or no theme to find. Call it on the
    /// app's UI thread.
    /// </summary>
    public static ResourceDictionary? CurrentAppTheme()
    {
        if (Application.Current is null)
        {
            return null;
        }

        try
        {
            return ThemeManager.Current.DetectTheme()?.Resources;
        }
        catch (InvalidOperationException ex)
        {
            Trace.TraceWarning($"{nameof(SplashWindow)}: the app's theme can't be read, so the splash on its own thread has the look's own colours. {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// A dictionary with the entries, made on the calling thread.
    /// </summary>
    public static ResourceDictionary ToDictionary(
        IReadOnlyList<KeyValuePair<object, object>> entries)
    {
        var dictionary = new ResourceDictionary();

        foreach (var (key, value) in entries)
        {
            dictionary[key] = value;
        }

        return dictionary;
    }

    private static void Collect(
        ResourceDictionary dictionary,
        Dictionary<object, object> entries,
        int depth)
    {
        if (depth > MaxDepth)
        {
            return;
        }

        // WPF finds a key in the dictionary itself before its merged dictionaries, and in a later merged one before
        // an earlier one: collected in this order, the one WPF finds is written last.
        foreach (var merged in dictionary.MergedDictionaries)
        {
            Collect(merged, entries, depth + 1);
        }

        foreach (var key in dictionary.Keys)
        {
            switch (dictionary[key])
            {
                case Color color:
                    entries[key] = color;
                    break;
                case Freezable { IsFrozen: true } frozen:
                    entries[key] = frozen;
                    break;
                case Freezable freezable when freezable.CheckAccess() && freezable.CanFreeze:
                    entries[key] = freezable.GetAsFrozen();
                    break;
            }
        }
    }
}