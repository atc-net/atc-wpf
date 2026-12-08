namespace Atc.Wpf.Helpers;

/// <summary>
/// The state of one overlay with <see cref="IdleAutoHide.AfterProperty"/> set.
/// </summary>
internal sealed class IdleAutoHideOverlay
{
    public IdleAutoHideOverlay(FrameworkElement element)
        => Element = element;

    public FrameworkElement Element { get; }

    /// <summary>Gets or sets the watch of the window the overlay is in while it is loaded.</summary>
    public IdleAutoHideRoot? Root { get; set; }

    public bool IsShown { get; set; } = true;

    /// <summary>Gets or sets when the user was last active for this overlay (a <see cref="Stopwatch"/> timestamp).</summary>
    public long LastActive { get; set; }

    /// <summary>Gets or sets whether the overlay could be hit before it was hidden.</summary>
    public bool WasHitTestVisible { get; set; } = true;

    /// <summary>Gets or sets the element the overlay hid the cursor of, while it is hidden.</summary>
    public FrameworkElement? CursorHiddenOn { get; set; }
}