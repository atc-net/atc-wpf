namespace Atc.Wpf.Displays;

/// <summary>
/// Follows one event of the buffer a display control shows: the handler is added to the new buffer and removed from the old one
/// through <see cref="WeakEventManager{TEventSource, TEventArgs}"/>, so a buffer that outlives the control does not keep it alive.
/// </summary>
/// <typeparam name="TBuffer">The type of the buffer.</typeparam>
/// <typeparam name="TEventArgs">The event data of the event.</typeparam>
/// <remarks>
/// The control holds the subscription in a field and calls <see cref="Follow"/> from its buffer property's changed callback on the UI
/// thread. The buffer may raise the event on any thread; the callback runs on that thread with the buffer that raised it.
/// </remarks>
internal sealed class WeakBufferSubscription<TBuffer, TEventArgs>
    where TBuffer : class
    where TEventArgs : EventArgs
{
    private readonly string eventName;
    private readonly Action<TBuffer> onEvent;
    private TBuffer? buffer;

    /// <param name="eventName">The name of the event, such as <c>nameof(MonochromeFrameBuffer.Changed)</c>.</param>
    /// <param name="onEvent">Called with the buffer that raised the event, on the thread that raised it.</param>
    public WeakBufferSubscription(
        string eventName,
        Action<TBuffer> onEvent)
    {
        this.eventName = eventName;
        this.onEvent = onEvent;
    }

    /// <summary>
    /// Gets the buffer followed, or <see langword="null"/>.
    /// </summary>
    public TBuffer? Buffer
        => Volatile.Read(ref buffer);

    /// <summary>
    /// Stops following the buffer followed so far and follows <paramref name="newBuffer"/> instead; <see langword="null"/> follows none.
    /// </summary>
    /// <param name="newBuffer">The buffer to follow.</param>
    public void Follow(TBuffer? newBuffer)
    {
        var oldBuffer = buffer;
        if (ReferenceEquals(oldBuffer, newBuffer))
        {
            return;
        }

        if (oldBuffer is not null)
        {
            WeakEventManager<TBuffer, TEventArgs>.RemoveHandler(oldBuffer, eventName, OnEvent);
        }

        Volatile.Write(ref buffer, newBuffer);

        if (newBuffer is not null)
        {
            WeakEventManager<TBuffer, TEventArgs>.AddHandler(newBuffer, eventName, OnEvent);
        }
    }

    /// <summary>
    /// A buffer the subscription has left may still deliver an event that was on its way (raised on another thread, or delivered
    /// to a listener list copied before the handler was removed); only the buffer followed now is passed on.
    /// </summary>
    private void OnEvent(
        object? sender,
        TEventArgs e)
    {
        if (sender is TBuffer source &&
            ReferenceEquals(source, Volatile.Read(ref buffer)))
        {
            onEvent(source);
        }
    }
}