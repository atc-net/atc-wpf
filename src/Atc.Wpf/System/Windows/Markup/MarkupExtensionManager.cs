// ReSharper disable once CheckNamespace
namespace System.Windows.Markup;

/// <summary>
/// Defines a class for managing <see cref="ManagedMarkupExtension" /> objects.
/// </summary>
/// <remarks>
/// This class provides a single point for updating all markup targets that use the given Markup
/// Extension managed by this class. Registering, updating and cleaning up are safe to call from several
/// threads at once: each UI thread registers the extensions of the XAML it parses, while a culture change
/// updates them from the thread that sets the culture.
/// </remarks>
public sealed class MarkupExtensionManager
{
    /// <summary>
    /// The interval at which to clean up and remove extensions.
    /// </summary>
    private readonly int cleanupInterval;

    /// <summary>
    /// Guards <see cref="activeExtensions"/> and <see cref="cleanupCount"/>. Taken before an extension's own lock,
    /// never after it.
    /// </summary>
    private readonly Lock syncRoot = new();

    /// <summary>
    /// The registered extensions.
    /// </summary>
    private readonly List<ManagedMarkupExtension> activeExtensions = [];

    /// <summary>
    /// The number of extensions added since the last cleanup.
    /// </summary>
    private int cleanupCount;

    /// <summary>
    /// Initializes a new instance of the <see cref="MarkupExtensionManager" /> class.
    /// </summary>
    /// <param name="cleanupInterval">
    /// The interval at which to clean up and remove extensions associated with garbage
    /// collected targets.  This specifies the number of new Markup Extensions that are
    /// created before a cleanup is triggered.
    /// </param>
    public MarkupExtensionManager(int cleanupInterval)
    {
        this.cleanupInterval = cleanupInterval;
    }

    /// <summary>
    /// Gets the active extensions.
    /// </summary>
    /// <remarks>
    /// This is the manager's own list, not a copy, and the manager changes it from the threads that parse XAML.
    /// Read or change it only while no other thread parses XAML or changes the culture.
    /// </remarks>
    public IList<ManagedMarkupExtension> ActiveExtensions => activeExtensions;

    /// <summary>
    /// Force the update of all active targets that use the markup extension.
    /// </summary>
    public void UpdateAllTargets()
    {
        // Updating a target can register new extensions (a new value may re-apply a template that
        // contains more of them), so iterate a snapshot of the list.
        ManagedMarkupExtension[] snapshot;

        lock (syncRoot)
        {
            snapshot = activeExtensions.ToArray();
        }

        foreach (var extension in snapshot)
        {
            extension.UpdateTarget();
        }
    }

    /// <summary>
    /// Cleanup references to extensions for targets which have been garbage collected.
    /// </summary>
    /// <remarks>
    /// This method is called periodically as new <see cref="ManagedMarkupExtension" /> objects
    /// are registered to release <see cref="ManagedMarkupExtension" /> objects which are no longer
    /// required (because their target has been garbage collected).  This method does
    /// not need to be called externally, however it can be useful to call it prior to calling
    /// GC.Collect to verify that objects are being garbage collected correctly.
    /// </remarks>
    public void CleanupInactiveExtensions()
    {
        lock (syncRoot)
        {
            activeExtensions.RemoveAll(extension => !extension.IsTargetAlive);
        }
    }

    /// <summary>
    /// Register a new extension and remove extensions which reference target objects
    /// that have been garbage collected.
    /// </summary>
    /// <param name="extension">The extension to register.</param>
    internal void RegisterExtension(ManagedMarkupExtension extension)
    {
        ArgumentNullException.ThrowIfNull(extension);

        lock (syncRoot)
        {
            // Cleanup extensions for target objects which have been garbage collected
            // for performance only do this periodically
            if (cleanupCount > cleanupInterval)
            {
                activeExtensions.RemoveAll(activeExtension => !activeExtension.IsTargetAlive);
                cleanupCount = 0;
            }

            activeExtensions.Add(extension);
            cleanupCount++;
        }
    }
}