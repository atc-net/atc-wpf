// ReSharper disable once CheckNamespace
namespace System.Windows.Markup;

/// <summary>
/// Defines a base class for markup extensions which are managed by a central.
/// This allows the associated markup targets to be updated via the manager.
/// </summary>
/// <remarks>
/// The ManagedMarkupExtension holds a weak reference to the target object to allow it to update
/// the target.  A weak reference is used to avoid a circular dependency which would prevent the
/// target being garbage collected.
/// </remarks>
public abstract class ManagedMarkupExtension : MarkupExtension
{
    /// <summary>
    /// The smallest number of targets at which an add prunes dead references.
    /// </summary>
    private const int MinimumPruneThreshold = 16;

    /// <summary>
    /// List of weak reference to the target DependencyObjects to allow them to
    /// be garbage collected.
    /// </summary>
    private readonly List<WeakReference> targetObjects = new();

    /// <summary>
    /// Guards <see cref="targetObjects"/>, <see cref="pruneThreshold"/> and <see cref="hasHadTarget"/>: an extension
    /// shared by a template gains targets on every UI thread that uses the template, while a culture change updates
    /// them from another thread. Taken after the manager's lock, never before it, and never held while a target is
    /// written.
    /// </summary>
    private readonly Lock targetLock = new();

    /// <summary>
    /// The number of targets at which the next add prunes dead references. It grows with the live targets,
    /// so pruning stays amortized constant per add.
    /// </summary>
    private int pruneThreshold = MinimumPruneThreshold;

    /// <summary>
    /// Whether a target has ever been registered; once all of them are collected the extension is dead
    /// even though the pruned list is empty.
    /// </summary>
    private bool hasHadTarget;

    /// <summary>
    /// The target property.
    /// </summary>
    private object? targetProperty;

    /// <summary>
    /// Initializes a new instance of the <see cref="ManagedMarkupExtension" /> class.
    /// </summary>
    /// <param name="manager">The manager.</param>
    protected ManagedMarkupExtension(MarkupExtensionManager manager)
    {
        ArgumentNullException.ThrowIfNull(manager);

        manager.RegisterExtension(this);
    }

    /// <summary>
    /// Gets a value indicating whether this instance is target alive.
    /// </summary>
    /// <value>
    ///   <see langword="true" /> if this instance is target alive; otherwise, <see langword="false" />.
    /// </value>
    public bool IsTargetAlive
    {
        get
        {
            lock (targetLock)
            {
                return !hasHadTarget || targetObjects.Exists(reference => reference.IsAlive);
            }
        }
    }

    /// <summary>
    /// Gets the number of target references currently held, alive or not yet pruned.
    /// </summary>
    internal int TargetReferenceCount
    {
        get
        {
            lock (targetLock)
            {
                return targetObjects.Count;
            }
        }
    }

    /// <summary>
    /// Gets a value indicating whether this instance is in design mode.
    /// </summary>
    /// <value>
    ///   <see langword="true" /> if this instance is in design mode; otherwise, <see langword="false" />.
    /// </value>
    protected bool IsInDesignMode =>
        GetTargetSnapshot(pruneDead: false)
            .Select(reference => reference.Target as DependencyObject)
            .Any(element => element is not null && DesignerProperties.GetIsInDesignMode(element));

    /// <summary>
    /// Gets the Target Property the extension is associated with.
    /// </summary>
    /// <remarks>
    /// Can either be a <see cref="DependencyProperty" /> or <see cref="PropertyInfo" />.
    /// </remarks>
    protected object? TargetProperty => targetProperty as DependencyProperty;

    /// <summary>
    /// Gets the type of the Target Property.
    /// </summary>
    protected Type? TargetPropertyType
    {
        get
        {
            var propertyType = targetProperty switch
            {
                DependencyProperty dependencyProperty => dependencyProperty.PropertyType,
                PropertyInfo info => info.PropertyType,
                _ => null,
            };

            return propertyType;
        }
    }

    /// <summary>
    /// When implemented in a derived class, returns an object that is set as the value of the target
    /// property for this markup extension.
    /// </summary>
    /// <returns>
    /// The object value to set on the property where the extension is applied.
    /// </returns>
    /// <param name="serviceProvider">Object that can provide services for the markup extension.</param>
    public override object? ProvideValue(IServiceProvider serviceProvider)
    {
        ArgumentNullException.ThrowIfNull(serviceProvider);

        var targetHelper = serviceProvider.GetService(typeof(IProvideValueTarget)) as IProvideValueTarget;
        if (targetHelper?.TargetObject is null)
        {
            return null;
        }

        targetProperty = targetHelper.TargetProperty;
        if (targetHelper.TargetObject is not DependencyObject && targetProperty is DependencyProperty)
        {
            return this;
        }

        AddTarget(targetHelper.TargetObject);
        return GetValue();
    }

    /// <summary>
    /// Update the associated target.
    /// </summary>
    public void UpdateTarget()
    {
        if (targetProperty is null)
        {
            return;
        }

        // Drop references to collected targets while visiting them, so the list does not grow forever, and
        // iterate a snapshot: setting a value can re-apply a template that registers more targets here.
        foreach (var reference in GetTargetSnapshot(pruneDead: true))
        {
            // ReSharper disable once ConvertIfStatementToSwitchStatement
            if (targetProperty is DependencyProperty dependencyProperty)
            {
                if (reference.Target is DependencyObject target)
                {
                    OnTargetThread(target, () => target.SetValue(dependencyProperty, GetValue()));
                }
            }
            else if (targetProperty is PropertyInfo info)
            {
                // A style setter cannot change once its style is in use (sealed), so it keeps the value it got.
                var target = reference.Target;
                if (target is not null and not SetterBase { IsSealed: true })
                {
                    OnTargetThread(target, () => info.SetValue(target, GetValue(), index: null));
                }
            }
        }
    }

    /// <summary>
    /// Registers a target, first pruning references to collected targets once the list has grown past
    /// the threshold. An extension shared by a template gains a target per instantiation, so without this the
    /// list would keep every dead reference.
    /// </summary>
    private void AddTarget(object target)
    {
        lock (targetLock)
        {
            if (targetObjects.Count >= pruneThreshold)
            {
                targetObjects.RemoveAll(reference => !reference.IsAlive);
                pruneThreshold = Math.Max(MinimumPruneThreshold, targetObjects.Count * 2);
            }

            targetObjects.Add(new WeakReference(target));
            hasHadTarget = true;
        }
    }

    /// <summary>
    /// Copies the target references, first dropping those whose target is collected when <paramref name="pruneDead"/>
    /// is set, so they can be visited without holding the lock.
    /// </summary>
    private WeakReference[] GetTargetSnapshot(bool pruneDead)
    {
        lock (targetLock)
        {
            if (pruneDead)
            {
                targetObjects.RemoveAll(reference => !reference.IsAlive);
            }

            return targetObjects.ToArray();
        }
    }

    /// <summary>
    /// Runs <paramref name="apply"/> on the thread that owns <paramref name="target"/>. A culture change is
    /// process-wide and may be raised on any UI thread, while the targets belong to the windows that created
    /// them; writing them from another thread throws. Targets whose dispatcher is shutting down are skipped.
    /// </summary>
    private static void OnTargetThread(
        object target,
        Action apply)
    {
        if (target is not DispatcherObject { Dispatcher: { } dispatcher } || dispatcher.CheckAccess())
        {
            apply();
            return;
        }

        if (dispatcher.HasShutdownStarted)
        {
            return;
        }

        _ = dispatcher.BeginInvoke(apply);
    }

    /// <summary>
    /// Return the value associated with the key from the resource manager.
    /// </summary>
    /// <returns>The value from the resources if possible otherwise the default value.</returns>
    protected abstract object GetValue();
}