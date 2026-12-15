namespace Atc.Wpf.Helpers;

/// <summary>Provides helper methods for locating assemblies.</summary>
public static class AssemblyHelper
{
    /// <summary>
    /// Assemblies whose resource classes the app named (CultureManager.FollowResources): searched first.
    /// </summary>
    private static readonly ConcurrentDictionary<Assembly, byte> RegisteredResourceAssemblies = new();

    /// <summary>
    /// Resx names found nowhere. Cleared when an assembly is loaded or registered, so a plug-in loaded later is found.
    /// </summary>
    private static readonly ConcurrentDictionary<string, byte> Misses = new(StringComparer.Ordinal);

    /// <summary>
    /// Counts the assemblies loaded or registered, so a search that one was loaded during keeps no miss.
    /// </summary>
    private static readonly Lock MissLock = new();
    private static long loadGeneration;

    private static int isWatchingAssemblyLoads;

    /// <summary>
    /// Finds the assembly that contains an embedded resx resource with the given name.
    /// </summary>
    /// <param name="resxName">The name of the resx, such as <c>MyApp.Resources.Translations</c>.</param>
    /// <returns>The assembly, or <see langword="null"/> when no assembly has it.</returns>
    /// <remarks>
    /// The search goes through the assemblies of the resource classes given to
    /// <see cref="Translation.CultureManager.FollowResources"/>, the entry assembly and the other non-framework
    /// assemblies already loaded. When none has it, an assembly of the app that is not loaded yet is loaded when its
    /// name starts the resx name (<c>MyApp.Resources</c> or <c>MyApp</c> for <c>MyApp.Resources.Translations</c>):
    /// .NET loads an assembly only when code touches one of its types, and XAML that names a resx only as text does
    /// not. A name found nowhere is not searched for again until another assembly is loaded.
    /// </remarks>
    public static Assembly? FindResourceAssembly(string resxName)
    {
        ArgumentNullException.ThrowIfNull(resxName);

        return FindResourceAssembly(resxName, Search);
    }

    /// <summary>
    /// Finds a resx with the given search, unless it was found nowhere before and no assembly has been loaded since.
    /// </summary>
    /// <param name="resxName">The name of the resx.</param>
    /// <param name="search">The search through the assemblies.</param>
    /// <returns>The assembly, or <see langword="null"/> when no assembly has it.</returns>
    internal static Assembly? FindResourceAssembly(
        string resxName,
        Func<string, Assembly?> search)
    {
        if (Misses.ContainsKey(resxName))
        {
            return null;
        }

        WatchAssemblyLoads();
        var generation = Interlocked.Read(ref loadGeneration);

        var found = search(resxName);
        if (found is null)
        {
            lock (MissLock)
            {
                if (generation == loadGeneration)
                {
                    Misses.TryAdd(resxName, 0);
                }
            }
        }

        return found;
    }

    /// <summary>
    /// Adds an assembly to search first for resx resources.
    /// </summary>
    internal static void RegisterResourceAssembly(Assembly assembly)
    {
        if (RegisteredResourceAssemblies.TryAdd(assembly, 0))
        {
            ForgetMisses();
        }
    }

    /// <summary>
    /// Forgets the resx names found nowhere: another assembly can have them now.
    /// </summary>
    internal static void ForgetMisses()
    {
        lock (MissLock)
        {
            loadGeneration++;
            Misses.Clear();
        }
    }

    private static Assembly? Search(string resxName)
    {
        foreach (var registered in RegisteredResourceAssemblies.Keys)
        {
            if (HasEmbeddedResx(registered, resxName))
            {
                return registered;
            }
        }

        return FindInLoadedAssemblies(resxName) ?? FindInAssembliesNotLoadedYet(resxName);
    }

    private static Assembly? FindInLoadedAssemblies(string resxName)
    {
        var assembly = Assembly.GetEntryAssembly();

        // Check the entry assembly first - this will short circuit a lot of searching
        if (assembly is not null && HasEmbeddedResx(
                assembly,
                resxName))
        {
            return assembly;
        }

        var assemblies = AppDomain.CurrentDomain.GetAssemblies();

        // ReSharper disable StringLiteralTypo
        var searchAssemblies = (
                from searchAssembly
                    in assemblies
                let name = searchAssembly.FullName
                where
                    !name.StartsWith("System", StringComparison.Ordinal) &&
                    !name.StartsWith("mscorlib", StringComparison.Ordinal) &&
                    !name.StartsWith("Presentation", StringComparison.Ordinal) &&
                    !name.StartsWith("WindowsBase", StringComparison.Ordinal) &&
                    !name.StartsWith("Microsoft", StringComparison.Ordinal) &&
                    !name.StartsWith("netstandard", StringComparison.Ordinal) &&
                    !name.StartsWith("UIAutomation", StringComparison.Ordinal) &&
                    !name.StartsWith("SMDiagnostics", StringComparison.Ordinal) &&
                    !name.StartsWith("DirectWriteForwarder", StringComparison.Ordinal) &&
                    !name.StartsWith("Fluent", StringComparison.Ordinal) &&
                    !name.StartsWith("ControlzEx", StringComparison.Ordinal) &&
                    !name.StartsWith("AtcApps", StringComparison.Ordinal) &&
                    !name.StartsWith("MahApps", StringComparison.Ordinal) &&
                    !name.StartsWith("WindowsFormsIntegration", StringComparison.Ordinal) &&
                    !name.StartsWith("vshost", StringComparison.Ordinal)
                select searchAssembly)
            .ToArray();

        // ReSharper restore StringLiteralTypo
        return searchAssemblies.FirstOrDefault(x => HasEmbeddedResx(
            x,
            resxName));
    }

    /// <summary>
    /// Loads the app's assemblies named like the start of the resx name, longest name first, until one has it.
    /// </summary>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "An assembly that can't be loaded is skipped.")]
    private static Assembly? FindInAssembliesNotLoadedYet(string resxName)
    {
        var loaded = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var available = new HashSet<string>(GetTrustedPlatformAssemblyNames(), StringComparer.OrdinalIgnoreCase);

        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            if (assembly.GetName().Name is { } name)
            {
                loaded.Add(name);
            }

            foreach (var reference in GetReferencedAssemblies(assembly))
            {
                if (reference.Name is { } referenceName)
                {
                    available.Add(referenceName);
                }
            }
        }

        foreach (var candidate in GetNamePrefixes(resxName))
        {
            if (loaded.Contains(candidate) ||
                !available.Contains(candidate))
            {
                continue;
            }

            try
            {
                var assembly = Assembly.Load(new AssemblyName(candidate));
                if (HasEmbeddedResx(assembly, resxName))
                {
                    return assembly;
                }
            }
            catch
            {
                // Not loadable (missing, a different version, not .NET): try the next name.
            }
        }

        return null;
    }

    /// <summary>
    /// "A.B.C.Texts" gives "A.B.C", "A.B" and "A".
    /// </summary>
    private static IEnumerable<string> GetNamePrefixes(string resxName)
    {
        var end = resxName.LastIndexOf('.');
        while (end > 0)
        {
            yield return resxName[..end];
            end = resxName.LastIndexOf('.', end - 1);
        }
    }

    /// <summary>
    /// The assemblies the host can load: the app's own and its packages (from the .deps.json) and the framework.
    /// </summary>
    private static IEnumerable<string> GetTrustedPlatformAssemblyNames()
        => AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") is string paths
            ? paths
                .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
                .Select(Path.GetFileNameWithoutExtension)
                .OfType<string>()
            : [];

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Some dynamic assemblies throw; they have no references to give.")]
    private static AssemblyName[] GetReferencedAssemblies(Assembly assembly)
    {
        try
        {
            return assembly.GetReferencedAssemblies();
        }
        catch
        {
            return [];
        }
    }

    private static void WatchAssemblyLoads()
    {
        if (Interlocked.Exchange(ref isWatchingAssemblyLoads, 1) == 0)
        {
            AppDomain.CurrentDomain.AssemblyLoad += (_, _) => ForgetMisses();
        }
    }

    /// <summary>
    /// Check if the assembly contains an embedded resx of the given name.
    /// </summary>
    /// <param name="assembly">The assembly to check.</param>
    /// <param name="resxName">The name of the resource we are looking for.</param>
    /// <returns>True if the assembly contains the resource.</returns>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "OK.")]
    private static bool HasEmbeddedResx(
        Assembly assembly,
        string resxName)
    {
        try
        {
            var resources = assembly.GetManifestResourceNames();
            var searchName = resxName + ".resources";
            return resources.Any(resource => searchName.Equals(
                resource,
                StringComparison.OrdinalIgnoreCase));
        }
        catch
        {
            // GetManifestResourceNames throws an exception for some
            // dynamic assemblies - just ignore these assemblies.
        }

        return false;
    }
}