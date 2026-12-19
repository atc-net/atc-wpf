namespace Atc.Wpf.Theming.Theming;

/// <content>
/// A view that merges a Classic dictionary of a library into its own resources, and follows the look with it.
/// </content>
public static partial class AtcLooks
{
    private const string PackApplication = "pack://application:,,,/";
    private const string ComponentSegment = ";component/";
    private const string FluentFolder = "Styles/Fluent/";

    /// <summary>
    /// Identifies the FollowLook attached property: set it on a view that merges a dictionary of a library into its own
    /// resources, such as <c>Buttons/IconToggleButton.xaml</c> of Atc.Wpf.Controls, so the view is styled even when the
    /// app merges no Atc styles.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Such a merge wins over the app's styles, so without this property the view keeps the Classic look in an app with
    /// the Fluent look. With it, when the view loads (and when the property turns on while it is loaded), each dictionary
    /// merged directly into its own resources whose source is <c>pack://application:,,,/&lt;Assembly&gt;;component/&lt;path&gt;/&lt;Name&gt;.xaml</c>
    /// is replaced in its place by <c>pack://application:,,,/&lt;Assembly&gt;;component/Styles/Fluent/&lt;Name&gt;.xaml</c>
    /// when the look found from the view (<see cref="FindLook"/>) is <see cref="AtcLook.Fluent"/> and the assembly has
    /// that file; a style of the view's own resources based on a style of the replaced dictionary is based on the
    /// Fluent dictionary's style of the same key instead. In the Classic look, or when the property turns off, the
    /// dictionaries and styles the view was written with come back.
    /// </para>
    /// <para>
    /// The view is held weakly; it is collected as it would be without the property.
    /// </para>
    /// </remarks>
    public static readonly DependencyProperty FollowLookProperty = DependencyProperty.RegisterAttached(
        "FollowLook",
        typeof(bool),
        typeof(AtcLooks),
        new PropertyMetadata(BooleanBoxes.FalseBox, OnFollowLookChanged));

    private static readonly object FollowerMark = new();

    /// <summary>
    /// The loaded views that follow the look, held weakly.
    /// </summary>
    private static readonly ConditionalWeakTable<FrameworkElement, object> Followers = new();

    /// <summary>
    /// The dictionary each Fluent dictionary took the place of.
    /// </summary>
    private static readonly ConditionalWeakTable<ResourceDictionary, ResourceDictionary> OriginalDictionaries = new();

    /// <summary>
    /// The style each style based on a Fluent dictionary's style took the place of.
    /// </summary>
    private static readonly ConditionalWeakTable<Style, Style> OriginalStyles = new();

    /// <summary>
    /// Whether a Fluent file exists, per pack URI.
    /// </summary>
    private static readonly ConcurrentDictionary<string, bool> FluentFiles = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Gets a value indicating whether <paramref name="element"/> follows the look (<see cref="FollowLookProperty"/>).
    /// </summary>
    /// <param name="element">The element.</param>
    /// <returns><see langword="true"/> when it follows the look.</returns>
    public static bool GetFollowLook(FrameworkElement element)
    {
        ArgumentNullException.ThrowIfNull(element);

        return (bool)element.GetValue(FollowLookProperty);
    }

    /// <summary>
    /// Sets a value indicating whether <paramref name="element"/> follows the look (<see cref="FollowLookProperty"/>).
    /// </summary>
    /// <param name="element">The element.</param>
    /// <param name="value"><see langword="true"/> to follow the look.</param>
    public static void SetFollowLook(
        FrameworkElement element,
        bool value)
    {
        ArgumentNullException.ThrowIfNull(element);

        element.SetValue(FollowLookProperty, BooleanBoxes.Box(value));
    }

    /// <summary>
    /// Runs the swap of <see cref="FollowLookProperty"/> again for <paramref name="element"/>, on its thread: after the
    /// look in force where it is has changed.
    /// </summary>
    /// <param name="element">The element; nothing happens unless it follows the look.</param>
    internal static void ApplyFollowLook(FrameworkElement element)
    {
        ArgumentNullException.ThrowIfNull(element);

        if (GetFollowLook(element))
        {
            Swap(element, FindLook(element));
        }
    }

    /// <summary>
    /// Runs the swap again for every loaded element that follows the look, each on its own thread: at once for the
    /// elements of this thread, later for the others.
    /// </summary>
    internal static void ApplyFollowLookToAll()
    {
        foreach (var element in GetLookFollowers())
        {
            if (element.Dispatcher.CheckAccess())
            {
                ApplyFollowLook(element);
            }
            else if (!element.Dispatcher.HasShutdownStarted)
            {
                _ = element.Dispatcher.InvokeAsync(() => ApplyFollowLook(element));
            }
        }
    }

    /// <summary>
    /// Gets the loaded elements that follow the look.
    /// </summary>
    /// <returns>The elements, on any thread.</returns>
    internal static IReadOnlyList<FrameworkElement> GetLookFollowers()
        => Followers.Select(pair => pair.Key).ToList();

    private static void OnFollowLookChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is not FrameworkElement element)
        {
            return;
        }

        if (e.NewValue is true)
        {
            element.Loaded += OnFollowerLoaded;
            element.Unloaded += OnFollowerUnloaded;

            if (element.IsLoaded)
            {
                Followers.AddOrUpdate(element, FollowerMark);
                Swap(element, FindLook(element));
            }

            return;
        }

        element.Loaded -= OnFollowerLoaded;
        element.Unloaded -= OnFollowerUnloaded;
        Followers.Remove(element);
        Swap(element, AtcLook.Classic);
    }

    private static void OnFollowerLoaded(
        object sender,
        RoutedEventArgs e)
    {
        if (sender is not FrameworkElement element || !GetFollowLook(element))
        {
            return;
        }

        Followers.AddOrUpdate(element, FollowerMark);
        Swap(element, FindLook(element));
    }

    private static void OnFollowerUnloaded(
        object sender,
        RoutedEventArgs e)
    {
        if (sender is FrameworkElement element)
        {
            Followers.Remove(element);
        }
    }

    /// <summary>
    /// Puts the dictionaries of <paramref name="look"/> in the place of the ones merged directly into the element's own
    /// resources, and bases the element's own styles on them.
    /// </summary>
    private static void Swap(
        FrameworkElement element,
        AtcLook look)
    {
        var resources = element.Resources;
        var merged = resources.MergedDictionaries;
        List<(ResourceDictionary Old, ResourceDictionary New)>? swaps = null;

        for (var i = 0; i < merged.Count; i++)
        {
            var dictionary = merged[i];
            var replacement = look == AtcLook.Fluent
                ? CreateFluentDictionary(dictionary)
                : OriginalDictionaries.TryGetValue(dictionary, out var original) ? original : null;

            if (replacement is null)
            {
                continue;
            }

            merged[i] = replacement;
            (swaps ??= []).Add((dictionary, replacement));
        }

        if (swaps is not null)
        {
            FollowOwnStyles(resources, swaps, look);
        }
    }

    /// <summary>
    /// Makes the Fluent dictionary of the same name as <paramref name="dictionary"/>, or <see langword="null"/> when it
    /// is a Fluent dictionary already, has no pack source of a library or the library has no Fluent file of its name.
    /// </summary>
    private static ResourceDictionary? CreateFluentDictionary(
        ResourceDictionary dictionary)
    {
        if (OriginalDictionaries.TryGetValue(dictionary, out _) ||
            GetFluentSource(dictionary.Source) is not { } source)
        {
            return null;
        }

        var fluent = new ResourceDictionary { Source = source };
        OriginalDictionaries.AddOrUpdate(fluent, dictionary);
        return fluent;
    }

    /// <summary>
    /// Gets <c>pack://application:,,,/&lt;Assembly&gt;;component/Styles/Fluent/&lt;Name&gt;.xaml</c> for a source
    /// <c>pack://application:,,,/&lt;Assembly&gt;;component/&lt;path&gt;/&lt;Name&gt;.xaml</c>, when the assembly has it.
    /// </summary>
    private static Uri? GetFluentSource(Uri? source)
    {
        if (source?.OriginalString is not { } text ||
            !text.StartsWith(PackApplication, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var component = text.IndexOf(ComponentSegment, PackApplication.Length, StringComparison.OrdinalIgnoreCase);
        if (component <= PackApplication.Length)
        {
            return null;
        }

        var assembly = text[PackApplication.Length..component];
        var path = text[(component + ComponentSegment.Length)..];
        if (!path.EndsWith(".xaml", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith(FluentFolder, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var fluentPath = FluentFolder + path[(path.LastIndexOf('/') + 1)..];
        var fluentSource = PackApplication + assembly + ComponentSegment + fluentPath;

        return FluentFiles.GetOrAdd(fluentSource, _ => HasResource(assembly, fluentPath))
            ? new Uri(fluentSource, UriKind.Absolute)
            : null;
    }

    /// <summary>
    /// Tells whether the WPF resources of an assembly (<c>&lt;Assembly&gt;.g.resources</c>) have a file, compiled
    /// (<c>.baml</c>) or as it is. The resources are read apart from WPF's own reading of them.
    /// </summary>
    private static bool HasResource(
        string assemblySegment,
        string path)
    {
        var assemblyName = assemblySegment.Split(';')[0];
        if (FindAssembly(assemblyName) is not { } assembly)
        {
            return false;
        }

        using var stream = assembly.GetManifestResourceStream(assemblyName + ".g.resources");
        if (stream is null)
        {
            return false;
        }

        var file = Uri.UnescapeDataString(path);
        var compiled = file[..^".xaml".Length] + ".baml";

        using var reader = new System.Resources.ResourceReader(stream);
        var entries = reader.GetEnumerator();

        while (entries.MoveNext())
        {
            if (entries.Key is string name &&
                (string.Equals(name, compiled, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(name, file, StringComparison.OrdinalIgnoreCase)))
            {
                return true;
            }
        }

        return false;
    }

    private static Assembly? FindAssembly(string assemblyName)
    {
        var loaded = AppDomain.CurrentDomain
            .GetAssemblies()
            .FirstOrDefault(x => string.Equals(x.GetName().Name, assemblyName, StringComparison.OrdinalIgnoreCase));

        if (loaded is not null)
        {
            return loaded;
        }

        try
        {
            return Assembly.Load(new AssemblyName(assemblyName));
        }
        catch (System.IO.IOException)
        {
            return null;
        }
        catch (BadImageFormatException)
        {
            return null;
        }
    }

    /// <summary>
    /// Bases each style of the element's own resources that is based on a style of a replaced dictionary on the style
    /// of the same key in its replacement; in the Classic look puts the styles the element was written with back.
    /// </summary>
    private static void FollowOwnStyles(
        ResourceDictionary resources,
        List<(ResourceDictionary Old, ResourceDictionary New)> swaps,
        AtcLook look)
    {
        foreach (var key in resources.Keys.Cast<object>().ToArray())
        {
            if (resources[key] is not Style style)
            {
                continue;
            }

            if (look != AtcLook.Fluent)
            {
                if (OriginalStyles.TryGetValue(style, out var original))
                {
                    resources[key] = original;
                }

                continue;
            }

            if (style.BasedOn is not { } basedOn)
            {
                continue;
            }

            foreach (var (old, fluent) in swaps)
            {
                if (FindKey(old, basedOn) is { } basedOnKey &&
                    fluent[basedOnKey] is Style fluentBasedOn &&
                    fluentBasedOn.TargetType.IsAssignableFrom(style.TargetType))
                {
                    var rebased = Rebase(style, fluentBasedOn);
                    OriginalStyles.AddOrUpdate(rebased, style);
                    resources[key] = rebased;
                    break;
                }
            }
        }
    }

    /// <summary>
    /// Finds the key of <paramref name="value"/> in a dictionary or the dictionaries merged into it.
    /// </summary>
    private static object? FindKey(
        ResourceDictionary dictionary,
        object value)
    {
        // The keys are copied first: reading a value can make it and change the dictionary.
        foreach (var key in dictionary.Keys.Cast<object>().ToArray())
        {
            if (ReferenceEquals(dictionary[key], value))
            {
                return key;
            }
        }

        foreach (var merged in dictionary.MergedDictionaries)
        {
            if (FindKey(merged, value) is { } key)
            {
                return key;
            }
        }

        return null;
    }

    /// <summary>
    /// A copy of <paramref name="style"/> based on <paramref name="basedOn"/>, with its setters, triggers and resources.
    /// </summary>
    private static Style Rebase(
        Style style,
        Style basedOn)
    {
        var rebased = new Style(style.TargetType, basedOn);

        foreach (var setter in style.Setters)
        {
            rebased.Setters.Add(setter);
        }

        foreach (var trigger in style.Triggers)
        {
            rebased.Triggers.Add(trigger);
        }

        if (style.Resources.Count > 0 || style.Resources.MergedDictionaries.Count > 0)
        {
            rebased.Resources = style.Resources;
        }

        return rebased;
    }
}