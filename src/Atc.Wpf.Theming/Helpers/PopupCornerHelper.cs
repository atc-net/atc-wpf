namespace Atc.Wpf.Theming.Helpers;

/// <summary>
/// Asks Windows 11 to round the corners of an opaque <see cref="Popup"/>'s window, as Windows rounds its own menus.
/// </summary>
/// <remarks>
/// <para>
/// Windows can round only a pop-up that can't be see-through (<see cref="Popup.AllowsTransparency"/> is
/// <see langword="false"/>): a pop-up that allows transparency is a layered window, which Windows never rounds. A
/// context menu and a tooltip are always shown in such a pop-up, so the Fluent look draws their round corners and
/// shadow itself, and this helper asks nothing for them.
/// </para>
/// <para>
/// WPF makes a new window each time a pop-up opens, so the preference is asked for on every opening. Windows 10
/// ignores it and keeps square corners. Set it on the pop-up, such as
/// <c>&lt;Popup atc:PopupCornerHelper.Preference="Round" AllowsTransparency="False"&gt;</c>.
/// </para>
/// </remarks>
public static partial class PopupCornerHelper
{
    /// <summary>
    /// The corners of the pop-up's window; <see cref="PopupCornerPreference.Default"/> asks for nothing, and a pop-up
    /// that allows transparency gets nothing.
    /// </summary>
    [AttachedProperty(
        DefaultValue = PopupCornerPreference.Default,
        PropertyChangedCallback = nameof(OnPreferenceChanged))]
    private static PopupCornerPreference preference;

    /// <summary>
    /// Gets or sets the call that asks Windows for the corners of a window; it returns the call's HRESULT. Tests
    /// replace it to see the calls.
    /// </summary>
    internal static Func<nint, PopupCornerPreference, int> SetCornerPreference { get; set; } = SetWithDwm;

    private static void OnPreferenceChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is not Popup popup)
        {
            return;
        }

        popup.Opened -= OnPopupOpened;

        if (e.NewValue is PopupCornerPreference value && value != PopupCornerPreference.Default)
        {
            popup.Opened += OnPopupOpened;

            if (popup.IsOpen)
            {
                Apply(popup);
            }
        }
    }

    private static void OnPopupOpened(
        object? sender,
        EventArgs e)
    {
        if (sender is Popup popup)
        {
            Apply(popup);
        }
    }

    /// <summary>
    /// Asks for the pop-up's preference on the window that shows its child, unless the window is layered.
    /// </summary>
    private static void Apply(Popup popup)
    {
        var value = GetPreference(popup);
        if (popup.AllowsTransparency ||
            value == PopupCornerPreference.Default ||
            popup.Child is null ||
            PresentationSource.FromVisual(popup.Child) is not HwndSource source)
        {
            return;
        }

        // A failure (an older Windows, no desktop composition) leaves the window as it is.
        _ = SetCornerPreference(source.Handle, value);
    }

    [SuppressMessage("Security", "S6640:Make sure that using \"unsafe\" is safe here", Justification = "OK - the address of a local for the length of the call.")]
    private static unsafe int SetWithDwm(
        nint handle,
        PopupCornerPreference value)
    {
        var corner = (DWM_WINDOW_CORNER_PREFERENCE)(int)value;
        return PInvoke.DwmSetWindowAttribute(
            new HWND(handle),
            DWMWINDOWATTRIBUTE.DWMWA_WINDOW_CORNER_PREFERENCE,
            &corner,
            (uint)sizeof(DWM_WINDOW_CORNER_PREFERENCE)).Value;
    }
}