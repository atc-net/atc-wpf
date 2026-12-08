namespace Atc.Wpf.Helpers;

/// <summary>
/// The GlobalizationHelper module contains procedures used to preform globalization operations.
/// </summary>
public static class GlobalizationHelper
{
    /// <summary>
    /// Cached resource managers; culture changes may come from any thread, so the cache is concurrent.
    /// </summary>
    private static readonly ConcurrentDictionary<string, WeakReference> ResourceManagers = new(StringComparer.Ordinal);

    /// <summary>
    /// Get the resource manager for this type.
    /// </summary>
    /// <param name="resxName">The name of the embedded resx.</param>
    /// <returns>The resource manager.</returns>
    /// <remarks>Caches resource managers to improve performance.</remarks>
    public static ResourceManager GetResourceManager(string resxName)
    {
        ArgumentNullException.ThrowIfNull(resxName);

        // ReSharper disable once InlineOutVariableDeclaration
        ResourceManager? resourceManager = null;

        if (ResourceManagers.TryGetValue(resxName, out var reference))
        {
            resourceManager = reference.Target as ResourceManager;

            // If the resource manager has been garbage collected then remove the cache
            // entry (it will be re-added)
            if (resourceManager is null)
            {
                ResourceManagers.TryRemove(resxName, out _);
            }
        }

        if (resourceManager is null)
        {
            var assembly = AssemblyHelper.FindResourceAssembly(resxName);
            if (assembly is not null)
            {
                resourceManager = new ResourceManager(
                    resxName,
                    assembly);

                // Two threads may both create one; either is fine, the last one is kept.
                ResourceManagers[resxName] = new WeakReference(resourceManager);
            }
        }

        if (resourceManager is null)
        {
            // ReSharper disable once LocalizableElement
            throw new ArgumentOutOfRangeException(
                nameof(resxName),
                $"Can't find resource '{resxName}' in any assemblies. If its assembly is named differently from the start of the resx name, call CultureManager.FollowResources(typeof(<its resource class>)) at start-up.");
        }

        return resourceManager;
    }

    /// <summary>
    /// Gets the object from resource.
    /// </summary>
    /// <param name="resxName">Name of the RESX.</param>
    /// <param name="key">The key.</param>
    public static object? GetObjectFromResource(
        string resxName,
        string key)
        => GetResourceManager(resxName)
            .GetObject(
                key,
                CultureInfo.CurrentUICulture);

    /// <summary>
    /// Gets the stream from resource.
    /// </summary>
    /// <param name="resxName">Name of the RESX.</param>
    /// <param name="key">The key.</param>
    public static Stream? GetStreamFromResource(
        string resxName,
        string key)
        => GetResourceManager(resxName)
            .GetStream(
                key,
                CultureInfo.CurrentUICulture);

    /// <summary>
    /// Gets the string from resource.
    /// </summary>
    /// <param name="resxName">Name of the RESX.</param>
    /// <param name="key">The key.</param>
    public static string? GetStringFromResource(
        string resxName,
        string key)
        => GetResourceManager(resxName)
            .GetString(
                key,
                CultureInfo.CurrentUICulture);
}