namespace Atc.Wpf.Components.Toolboxes;

/// <summary>
/// The item being dragged out of a <see cref="Toolbox"/>. The toolbox starts a session when an item is pressed and the
/// pointer moves past the drag distance, and lets the mouse go; the place it is dragged to (a canvas, a plan) takes the
/// item with <see cref="Take{T}"/> when the pointer reaches it with the button still down, and runs its own drag from
/// there. A session nobody takes ends when the button is let go.
/// </summary>
/// <remarks>
/// <para>
/// This is not Windows drag and drop (<see cref="System.Windows.DragDrop.DoDragDrop"/>): during that the target gets no key presses
/// (such as R to turn the piece being placed) and cannot run its own drag with its own preview and snapping.
/// </para>
/// <para>
/// A session belongs to the UI thread it started on, and so does <see cref="Changed"/>: views on another thread see
/// neither. The event never keeps a subscriber alive (as <c>CultureManager.UiCultureChanged</c>): an instance-method
/// handler lives as long as its object.
/// </para>
/// </remarks>
public static class ToolboxDragSession
{
    [ThreadStatic]
    private static IToolboxItem? current;

    [ThreadStatic]
    private static Atc.Wpf.Internal.WeakEventList? changedHandlers;

    /// <summary>
    /// Occurs on this thread when a session starts or ends; read <see cref="Current"/>.
    /// </summary>
    public static event EventHandler? Changed
    {
        add => (changedHandlers ??= new Atc.Wpf.Internal.WeakEventList()).Add(value);
        remove => changedHandlers?.Remove(value);
    }

    /// <summary>
    /// Gets the item being dragged on this thread, or <see langword="null"/> when there is none.
    /// </summary>
    public static IToolboxItem? Current
        => current;

    /// <summary>
    /// Starts dragging an item, instead of the one being dragged if any.
    /// </summary>
    /// <param name="item">The item.</param>
    public static void Start(IToolboxItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        current = item;
        RaiseChanged();
    }

    /// <summary>
    /// Takes the item being dragged when it is of a type the caller can place; the session ends.
    /// </summary>
    /// <typeparam name="T">The type of item the caller can place.</typeparam>
    /// <returns>The item, or <see langword="null"/> when none of that type is being dragged.</returns>
    public static T? Take<T>()
        where T : class, IToolboxItem
    {
        if (current is not T item)
        {
            return null;
        }

        current = null;
        RaiseChanged();
        return item;
    }

    /// <summary>
    /// Ends the session without placing anything.
    /// </summary>
    public static void Cancel()
    {
        if (current is null)
        {
            return;
        }

        current = null;
        RaiseChanged();
    }

    private static void RaiseChanged()
        => changedHandlers?.Raise(sender: null, EventArgs.Empty);
}