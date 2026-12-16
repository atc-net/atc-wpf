namespace Atc.Wpf.Theming.Helpers;

/// <summary>
/// Asks Windows 11 to round the corners of a pop-up's window and give it the Windows shadow: a <see cref="Popup"/>,
/// <see cref="ContextMenu"/> or <see cref="ToolTip"/>, as Windows rounds its own menus and tooltips.
/// </summary>
/// <remarks>
/// WPF makes a new window each time a pop-up opens, so the preference is asked for on every opening. Windows 10
/// ignores it and keeps square corners. Set it in a style, such as
/// <c>&lt;Setter Property="atc:PopupCornerHelper.Preference" Value="Round" /&gt;</c> in a context menu's style.
/// </remarks>
public static partial class PopupCornerHelper
{
    /// <summary>
    /// The corners of the pop-up's window; <see cref="PopupCornerPreference.Default"/> asks for nothing.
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
        var isSet = e.NewValue is PopupCornerPreference value && value != PopupCornerPreference.Default;

        switch (d)
        {
            case Popup popup:
                popup.Opened -= OnPopupOpened;

                if (isSet)
                {
                    popup.Opened += OnPopupOpened;

                    if (popup.IsOpen)
                    {
                        Apply(popup.Child, popup);
                    }
                }

                break;

            case ContextMenu contextMenu:
                contextMenu.Opened -= OnElementOpened;

                if (isSet)
                {
                    contextMenu.Opened += OnElementOpened;

                    if (contextMenu.IsOpen)
                    {
                        Apply(contextMenu, contextMenu);
                    }
                }

                break;

            case ToolTip toolTip:
                toolTip.Opened -= OnElementOpened;

                if (isSet)
                {
                    toolTip.Opened += OnElementOpened;

                    if (toolTip.IsOpen)
                    {
                        Apply(toolTip, toolTip);
                    }
                }

                break;
        }
    }

    private static void OnPopupOpened(
        object? sender,
        EventArgs e)
    {
        if (sender is Popup popup)
        {
            Apply(popup.Child, popup);
        }
    }

    private static void OnElementOpened(
        object sender,
        RoutedEventArgs e)
    {
        if (sender is FrameworkElement element)
        {
            Apply(element, element);
        }
    }

    /// <summary>
    /// Asks for the owner's preference on the window that shows <paramref name="content"/>.
    /// </summary>
    private static void Apply(
        Visual? content,
        DependencyObject owner)
    {
        var value = GetPreference(owner);
        if (content is null ||
            value == PopupCornerPreference.Default ||
            PresentationSource.FromVisual(content) is not HwndSource source)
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