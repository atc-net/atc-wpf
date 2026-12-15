namespace Atc.Wpf.Translation;

/// <content>
/// Resource classes that follow the <see cref="UiCulture"/>.
/// </content>
public static partial class CultureManager
{
    private static readonly Lock FollowLock = new();
    private static readonly List<FollowedResource> FollowedResources = [];
    private static bool resourcesFollowUiCulture = true;
    private static bool isUiCultureSet;
    private static int isWatchingFollowResourcesAttributes;

    /// <summary>
    /// Gets or sets a value indicating whether the resource classes given to <see cref="FollowResources"/> get the
    /// <see cref="UiCulture"/> as their <c>Culture</c>. The default is <see langword="true"/>.
    /// </summary>
    /// <remarks>
    /// Setting it to <see langword="false"/> sets their <c>Culture</c> back to <see langword="null"/>, so their texts
    /// follow the culture of the code that reads them again.
    /// </remarks>
    public static bool ResourcesFollowUiCulture
    {
        get => resourcesFollowUiCulture;
        set
        {
            lock (FollowLock)
            {
                resourcesFollowUiCulture = value;
                var culture = value && isUiCultureSet
                    ? UiCulture
                    : null;

                if (value && culture is null)
                {
                    return;
                }

                foreach (var resource in FollowedResources)
                {
                    resource.SetCulture(culture);
                }
            }
        }
    }

    /// <summary>
    /// Makes resource classes follow the <see cref="UiCulture"/>, and lets <see cref="ResxExtension"/> find their
    /// resx files.
    /// </summary>
    /// <param name="resourceTypes">
    /// Resource classes made from resx files (by ResXFileCodeGenerator or PublicResXFileCodeGenerator), such as
    /// <c>typeof(Translations)</c>: classes with a static <c>Culture</c> property.
    /// </param>
    /// <remarks>
    /// <para>
    /// Once the <see cref="UiCulture"/> has been set, each class gets it as its <c>Culture</c>, now and on every
    /// change. A text read in code (<c>Translations.Save</c>) is then in the language the app shows, on any thread and
    /// in any async flow. Without it, a resource class reads the culture of the code that reads it: .NET keeps a
    /// culture set in an async method in that method's flow, so a click handler can still read the previous language.
    /// </para>
    /// <para>
    /// The classes' assemblies are searched first for a <c>ResxName</c>, so a resx in an assembly that is not
    /// loaded yet, or whose name is not the start of the resx name, is found. Call it once at start-up, or from the
    /// static constructor of a control library's controls, or let the library say it with
    /// <see cref="FollowResourcesAttribute"/>. A class given again is ignored.
    /// </para>
    /// </remarks>
    /// <exception cref="ArgumentException">A type has no static, settable <c>Culture</c> property of type <see cref="CultureInfo"/>.</exception>
    public static void FollowResources(params Type[] resourceTypes)
    {
        ArgumentNullException.ThrowIfNull(resourceTypes);

        var resources = new List<FollowedResource>(resourceTypes.Length);

        foreach (var type in resourceTypes)
        {
            if (type is null)
            {
                throw new ArgumentException("A resource type is null.", nameof(resourceTypes));
            }

            resources.Add(FollowedResource.Create(type, nameof(resourceTypes)));
        }

        lock (FollowLock)
        {
            foreach (var resource in resources)
            {
                if (FollowedResources.Exists(x => x.Type == resource.Type))
                {
                    continue;
                }

                FollowedResources.Add(resource);
                Helpers.AssemblyHelper.RegisterResourceAssembly(resource.Type.Assembly);

                if (resourcesFollowUiCulture && isUiCultureSet)
                {
                    resource.SetCulture(UiCulture);
                }
            }
        }
    }

    /// <summary>
    /// Called when the UI culture is set.
    /// </summary>
    private static void ApplyUiCultureToFollowedResources(CultureInfo culture)
    {
        WatchFollowResourcesAttributes();

        lock (FollowLock)
        {
            isUiCultureSet = true;

            if (!resourcesFollowUiCulture)
            {
                return;
            }

            foreach (var resource in FollowedResources)
            {
                resource.SetCulture(culture);
            }
        }
    }

    /// <summary>
    /// The libraries that ask with [assembly: FollowResources]: those loaded now, and each one that loads later.
    /// </summary>
    private static void WatchFollowResourcesAttributes()
    {
        if (Interlocked.Exchange(ref isWatchingFollowResourcesAttributes, 1) != 0)
        {
            return;
        }

        // Watched before the loaded ones are read, so none loads in between unseen; one read twice is ignored.
        AppDomain.CurrentDomain.AssemblyLoad += (_, e) => FollowResourcesOf(e.LoadedAssembly);

        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            FollowResourcesOf(assembly);
        }
    }

    private static void FollowResourcesOf(Assembly assembly)
    {
        if (assembly.IsDynamic)
        {
            return;
        }

        Attribute[] attributes;

        try
        {
            attributes = Attribute.GetCustomAttributes(assembly, typeof(FollowResourcesAttribute));
        }
        catch (Exception ex) when (ex is FileNotFoundException or FileLoadException or TypeLoadException or BadImageFormatException
                                       or CustomAttributeFormatException or MissingMemberException or TargetInvocationException)
        {
            // An assembly whose attributes can't be read has none of ours that could be used; this runs while .NET
            // loads the assembly, so nothing may be thrown into the code that made it load.
            return;
        }

        foreach (var type in attributes.OfType<FollowResourcesAttribute>().SelectMany(x => x.ResourceTypes))
        {
            try
            {
                FollowResources(type);
            }
            catch (ArgumentException)
            {
                TraceOnce.Warn(
                    $"follow-resources:{assembly.GetName().Name}:{type?.FullName}",
                    $"CultureManager: [assembly: FollowResources] in '{assembly.GetName().Name}' names '{type?.FullName}', which is not a resource class with a static, settable 'Culture'; it is left out.");
            }
            catch (Exception ex) when (ex is TypeInitializationException or TargetInvocationException or TypeLoadException or FileNotFoundException or FileLoadException)
            {
                // Setting Culture can run the class's static constructor; a failure there must not reach the code
                // that loaded the assembly.
                TraceOnce.Warn(
                    $"follow-resources:{assembly.GetName().Name}:{type?.FullName}",
                    $"CultureManager: [assembly: FollowResources] in '{assembly.GetName().Name}' names '{type?.FullName}', which failed when its 'Culture' was set ({ex.GetType().Name}: {ex.Message}); it is left out.");
            }
        }
    }

    private sealed record FollowedResource(
        Type Type,
        Action<CultureInfo?> SetCulture)
    {
        public static FollowedResource Create(
            Type type,
            string parameterName)
        {
            var property = type.GetProperty(
                "Culture",
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

            if (property is null ||
                property.PropertyType != typeof(CultureInfo) ||
                property.SetMethod is not { } setter)
            {
                throw new ArgumentException(
                    $"'{type.FullName}' has no static 'Culture' property of type CultureInfo with a setter, as a resource class made from a resx file has.",
                    parameterName);
            }

            return new FollowedResource(type, setter.CreateDelegate<Action<CultureInfo?>>());
        }
    }
}