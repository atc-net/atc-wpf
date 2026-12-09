namespace Atc.Wpf.Theming.Controls.Windows;

public partial class NiceWindow
{
    private FullScreenRestore? fullScreenRestore;
    private bool isChangingFullScreen;

    /// <summary>
    /// Whether the window is full screen: no title bar or border, covering its whole monitor including the taskbar.
    /// Setting it back to <see langword="false"/> restores the window as it was (normal or maximized, at its normal
    /// bounds). Binds two-way by default, so a view model only flips a <see cref="bool"/>; restoring the window
    /// another way (Win+Down) also leaves full screen.
    /// </summary>
    [DependencyProperty(
        DefaultValue = false,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnIsFullScreenPropertyChanged))]
    private bool isFullScreen;

    /// <summary>
    /// The key that turns full screen on and off. The default is <see cref="Key.None"/>: no key, so a dialog or tool
    /// window never goes full screen by accident. Set <see cref="Key.F11"/> on a window that offers full screen, such
    /// as a main window or a player. The key works only when no modifier key is held and no element inside the window
    /// has handled it.
    /// </summary>
    [DependencyProperty(DefaultValue = Key.None)]
    private Key fullScreenKey;

    /// <summary>
    /// Whether Escape leaves full screen. The default is <see langword="true"/>. Escape is left to the elements
    /// inside the window first (a drop-down, a flyout), so it leaves full screen only when none of them used it.
    /// </summary>
    [DependencyProperty(DefaultValue = true)]
    private bool leaveFullScreenOnEscape;

    /// <summary>
    /// Occurs when the window has entered or left full screen (see <see cref="IsFullScreen"/>).
    /// </summary>
    [RoutedEvent(RoutingStrategy.Bubble)]
    private static readonly RoutedEvent fullScreenChanged;

    /// <summary>
    /// Gets the command that turns full screen on and off for the window it is used in, for a button or a menu item
    /// anywhere inside a <see cref="NiceWindow"/>:
    /// <c>Command="{x:Static atc:NiceWindow.ToggleFullScreenCommand}"</c>.
    /// </summary>
    public static RoutedCommand ToggleFullScreenCommand { get; } = new(nameof(ToggleFullScreenCommand), typeof(NiceWindow));

    /// <summary>
    /// Gets the window state to come back to when the window leaves full screen, or <see langword="null"/> when it is
    /// not full screen. The saved placement uses it, so a window closed while full screen is saved as it was before.
    /// </summary>
    internal WindowState? WindowStateBeforeFullScreen
        => fullScreenRestore?.WindowState;

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        base.OnKeyDown(e);

        if (e.Handled ||
            Keyboard.Modifiers != ModifierKeys.None)
        {
            return;
        }

        var key = e.Key == Key.System
            ? e.SystemKey
            : e.Key;

        if (key != Key.None &&
            key == FullScreenKey)
        {
            SetCurrentValue(IsFullScreenProperty, !IsFullScreen);
            e.Handled = true;
        }
        else if (key == Key.Escape &&
                 IsFullScreen &&
                 LeaveFullScreenOnEscape)
        {
            SetCurrentValue(IsFullScreenProperty, false);
            e.Handled = true;
        }
    }

    /// <inheritdoc />
    protected override void OnStateChanged(EventArgs e)
    {
        base.OnStateChanged(e);

        // Restored by the user (Win+Down, the system menu) while full screen: it is no longer full screen. A minimized
        // full-screen window comes back maximized, so minimizing keeps it.
        if (!isChangingFullScreen &&
            IsFullScreen &&
            WindowState == WindowState.Normal)
        {
            SetCurrentValue(IsFullScreenProperty, false);
        }
    }

    private static void RegisterFullScreenCommand()
        => CommandManager.RegisterClassCommandBinding(
            typeof(NiceWindow),
            new CommandBinding(
                ToggleFullScreenCommand,
                static (sender, e) =>
                {
                    var window = (NiceWindow)sender;
                    window.SetCurrentValue(IsFullScreenProperty, !window.IsFullScreen);
                    e.Handled = true;
                },
                static (_, e) =>
                {
                    e.CanExecute = true;
                    e.Handled = true;
                }));

    private static void OnIsFullScreenPropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var window = (NiceWindow)d;

        if ((bool)e.NewValue)
        {
            window.EnterFullScreen();
        }
        else
        {
            window.LeaveFullScreen();
        }
    }

    private void EnterFullScreen()
    {
        if (fullScreenRestore is not null)
        {
            return;
        }

        fullScreenRestore = new FullScreenRestore(
            WindowState == WindowState.Maximized ? WindowState.Maximized : WindowState.Normal,
            IgnoreTaskbarOnMaximize,
            UseNoneWindowStyle);

        isChangingFullScreen = true;

        try
        {
            // A maximized window is maximized again, so its size is worked out without the taskbar. The state is set
            // last: set first, some Windows versions leave a gap where the taskbar was.
            if (WindowState != WindowState.Normal)
            {
                SetCurrentValue(WindowStateProperty, WindowState.Normal);
            }

            SetCurrentValue(IgnoreTaskbarOnMaximizeProperty, true);
            SetCurrentValue(UseNoneWindowStyleProperty, true);
            SetCurrentValue(WindowStateProperty, WindowState.Maximized);
        }
        finally
        {
            isChangingFullScreen = false;
        }

        RaiseEvent(new RoutedEventArgs(FullScreenChangedEvent, this));
    }

    private void LeaveFullScreen()
    {
        if (fullScreenRestore is not { } restore)
        {
            return;
        }

        fullScreenRestore = null;
        isChangingFullScreen = true;

        try
        {
            SetCurrentValue(WindowStateProperty, WindowState.Normal);
            SetCurrentValue(UseNoneWindowStyleProperty, restore.UseNoneWindowStyle);
            SetCurrentValue(IgnoreTaskbarOnMaximizeProperty, restore.IgnoreTaskbarOnMaximize);

            if (restore.WindowState == WindowState.Maximized)
            {
                SetCurrentValue(WindowStateProperty, WindowState.Maximized);
            }
        }
        finally
        {
            isChangingFullScreen = false;
        }

        RaiseEvent(new RoutedEventArgs(FullScreenChangedEvent, this));
    }

    private sealed record FullScreenRestore(
        WindowState WindowState,
        bool IgnoreTaskbarOnMaximize,
        bool UseNoneWindowStyle);
}