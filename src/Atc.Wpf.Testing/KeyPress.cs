namespace Atc.Wpf.Testing;

/// <summary>
/// Sends key presses to an element without a keyboard, as the keyboard would: the preview event first, then the event
/// itself unless the preview was handled.
/// </summary>
/// <remarks>
/// Modifier keys cannot be sent: <see cref="Keyboard.Modifiers"/> reads the real keyboard. Test a handler that looks at
/// them through a method that takes them (the handler calls it with <see cref="Keyboard.Modifiers"/>, the test with
/// what it wants).
/// </remarks>
public static class KeyPress
{
    /// <summary>
    /// Presses a key on an element: <see cref="Keyboard.PreviewKeyDownEvent"/>, then <see cref="Keyboard.KeyDownEvent"/>
    /// unless the preview was handled.
    /// </summary>
    /// <param name="target">The element, as if it had the keyboard focus.</param>
    /// <param name="key">The key.</param>
    /// <returns><see langword="true"/> when the press was handled.</returns>
    public static bool Send(
        UIElement target,
        Key key)
    {
        ArgumentNullException.ThrowIfNull(target);

        var preview = CreateArgs(Keyboard.PreviewKeyDownEvent, key, target);
        target.RaiseEvent(preview);

        if (preview.Handled)
        {
            return true;
        }

        var down = CreateArgs(Keyboard.KeyDownEvent, key, target);
        target.RaiseEvent(down);
        return down.Handled;
    }

    /// <summary>
    /// Creates the arguments of a key event, to raise or to hand to a handler.
    /// </summary>
    /// <param name="routedEvent">The event, such as <see cref="Keyboard.KeyDownEvent"/>.</param>
    /// <param name="key">The key.</param>
    /// <param name="target">The element the event is for, when it is shown; its presentation source is used.</param>
    /// <returns>The arguments.</returns>
    public static KeyEventArgs CreateArgs(
        RoutedEvent routedEvent,
        Key key,
        UIElement? target = null)
    {
        ArgumentNullException.ThrowIfNull(routedEvent);

        var source = (target is null ? null : PresentationSource.FromVisual(target)) ?? new TestPresentationSource();
        return new KeyEventArgs(Keyboard.PrimaryDevice, source, timestamp: 0, key)
        {
            RoutedEvent = routedEvent,
        };
    }

    private sealed class TestPresentationSource : PresentationSource
    {
        public override Visual? RootVisual { get; set; }

        public override bool IsDisposed
            => false;

        protected override CompositionTarget? GetCompositionTargetCore()
            => null;
    }
}