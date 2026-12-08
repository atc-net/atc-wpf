namespace Atc.Wpf.Testing;

/// <summary>
/// Creates a control in a state of its life and hands back only a <see cref="WeakReference"/> to it, so a test can
/// check whether anything (such as a static event it listens to) keeps it alive. <c>Loaded</c> and <c>Unloaded</c> are
/// raised directly, so no window, template or theme is needed.
/// </summary>
public static class ControlLeakProbe
{
    /// <summary>
    /// Creates an object with a factory, and forgets it.
    /// </summary>
    /// <param name="factory">What makes the object.</param>
    /// <returns>A weak reference to it.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static WeakReference Create(Func<object> factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return new WeakReference(factory());
    }

    /// <summary>
    /// Creates a control that is never loaded, and forgets it.
    /// </summary>
    /// <param name="controlType">The control's type; it needs a constructor without parameters.</param>
    /// <returns>A weak reference to it.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static WeakReference CreateUnloaded(Type controlType)
    {
        ArgumentNullException.ThrowIfNull(controlType);
        return new WeakReference(Activator.CreateInstance(controlType));
    }

    /// <summary>
    /// Creates a control, raises its <c>Loaded</c> event, and forgets it.
    /// </summary>
    /// <param name="controlType">The control's type; a <see cref="FrameworkElement"/> with a constructor without parameters.</param>
    /// <returns>A weak reference to it.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static WeakReference CreateLoaded(Type controlType)
    {
        var control = CreateElement(controlType);
        control.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent));
        return new WeakReference(control);
    }

    /// <summary>
    /// Creates a control, raises its <c>Loaded</c> and then its <c>Unloaded</c> event, and forgets it.
    /// </summary>
    /// <param name="controlType">The control's type; a <see cref="FrameworkElement"/> with a constructor without parameters.</param>
    /// <returns>A weak reference to it.</returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static WeakReference CreateLoadedThenUnloaded(Type controlType)
    {
        var control = CreateElement(controlType);
        control.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent));
        control.RaiseEvent(new RoutedEventArgs(FrameworkElement.UnloadedEvent));
        return new WeakReference(control);
    }

    /// <summary>
    /// Lets the dispatcher finish its work, collects the garbage and tells whether the object is gone.
    /// </summary>
    /// <param name="reference">The weak reference.</param>
    /// <returns><see langword="true"/> when the object was collected.</returns>
    [SuppressMessage("Major Code Smell", "S1215:\"GC.Collect\" should not be called", Justification = "Forcing a collection is the point of a leak probe.")]
    public static bool IsCollected(WeakReference reference)
    {
        ArgumentNullException.ThrowIfNull(reference);

        Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.ApplicationIdle, new Action(() => { }));
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        return !reference.IsAlive;
    }

    private static FrameworkElement CreateElement(Type controlType)
    {
        ArgumentNullException.ThrowIfNull(controlType);

        if (!typeof(FrameworkElement).IsAssignableFrom(controlType))
        {
            throw new ArgumentException($"{controlType.Name} is not a {nameof(FrameworkElement)}, so it has no Loaded and Unloaded events.", nameof(controlType));
        }

        return (FrameworkElement)(Activator.CreateInstance(controlType)
                                  ?? throw new ArgumentException($"{controlType.Name} could not be created.", nameof(controlType)));
    }
}