namespace Atc.Wpf.Components.Dialogs;

/// <summary>
/// The keyboard shortcuts sheet: the window's shortcuts (<see cref="KeyboardShortcuts.Collect"/>), shown in a flyout
/// inside the window when it has a <see cref="FlyoutHost"/>, else in a dialog box. The list is made again each time,
/// so key bindings added at run time are on it.
/// </summary>
/// <remarks>
/// The flyout opens in the host nearest to where the command came from (the focused element): a host laid over the
/// content that holds it, else the first host in the window.
/// </remarks>
/// <example>
/// <code language="xml">
/// &lt;Window.InputBindings&gt;
///     &lt;KeyBinding Key="F1" Command="{x:Static atc:KeyboardShortcutsSheet.ShowCommand}" /&gt;
/// &lt;/Window.InputBindings&gt;
/// </code>
/// </example>
public static class KeyboardShortcutsSheet
{
    [SuppressMessage("Performance", "CA1810:Initialize reference type static fields inline", Justification = "The command binding is registered for every window once.")]
    static KeyboardShortcutsSheet()
    {
        CommandManager.RegisterClassCommandBinding(
            typeof(Window),
            new CommandBinding(ShowCommand, OnShowExecuted));

        // The F1 binding to ShowCommand is listed as "Keyboard shortcuts" in the user's language, with no text of its own.
        KeyboardShortcuts.DescribeCommand(ShowCommand, () => Resources.Miscellaneous.KeyboardShortcuts);
    }

    /// <summary>
    /// Gets the command that shows the sheet for the window it runs in, or closes the sheet when it is open in a
    /// flyout. Its parameter can be an <see cref="IHotkeyService"/> whose hotkeys are listed too; else
    /// <see cref="HotkeyService"/> is used.
    /// </summary>
    public static RoutedCommand ShowCommand { get; } = new(nameof(ShowCommand), typeof(KeyboardShortcutsSheet));

    /// <summary>
    /// Gets or sets the app's hotkey service, whose described hotkeys every sheet lists too.
    /// </summary>
    public static IHotkeyService? HotkeyService { get; set; }

    /// <summary>
    /// Shows the window's shortcuts in a flyout when the window has a <see cref="FlyoutHost"/> (or closes the sheet
    /// when it is already open there), else in a dialog box.
    /// </summary>
    /// <param name="window">The window.</param>
    /// <param name="hotkeys">A hotkey service to list too; the default is <see cref="HotkeyService"/>.</param>
    public static void Show(
        Window window,
        IHotkeyService? hotkeys = null)
    {
        ArgumentNullException.ThrowIfNull(window);

        var focused = Keyboard.FocusedElement as DependencyObject;
        Show(window, focused is not null && ReferenceEquals(Window.GetWindow(focused), window) ? focused : null, hotkeys);
    }

    /// <summary>
    /// Shows the window's shortcuts in a dialog box owned by the window, and waits until it is closed.
    /// </summary>
    /// <param name="owner">The window.</param>
    /// <param name="hotkeys">A hotkey service to list too; the default is <see cref="HotkeyService"/>.</param>
    public static void ShowDialog(
        Window owner,
        IHotkeyService? hotkeys = null)
    {
        ArgumentNullException.ThrowIfNull(owner);

        var settings = DialogBoxSettings.Create(DialogBoxType.Ok);
        settings.TitleBarText = Resources.Miscellaneous.KeyboardShortcuts;
        settings.AffirmativeButtonText = Word.Close;
        settings.Width = 520;

        var dialog = new InfoDialogBox(owner, settings, string.Empty)
        {
            ContentControl = new ContentControl { Content = CreateView(owner, hotkeys) },
        };

        _ = dialog.ShowDialog();
    }

    private static void Show(
        Window window,
        DependencyObject? source,
        IHotkeyService? hotkeys)
    {
        if (FlyoutHostLocator.Find(window, source) is not { } host)
        {
            ShowDialog(window, hotkeys);
            return;
        }

        var service = FlyoutHostLocator.GetService(host);

        if (service.IsAnyFlyoutOpen)
        {
            _ = service.CloseTopFlyout();
            return;
        }

        _ = service.ShowAsync(
            Resources.Miscellaneous.KeyboardShortcuts,
            CreateView(window, hotkeys),
            new FlyoutOptions { Position = FlyoutPosition.Right, Width = 440 });
    }

    private static KeyboardShortcutsView CreateView(
        Window window,
        IHotkeyService? hotkeys)
        => new() { Shortcuts = KeyboardShortcuts.Collect(window, hotkeys ?? HotkeyService) };

    private static void OnShowExecuted(
        object sender,
        ExecutedRoutedEventArgs e)
    {
        if (sender is not Window window)
        {
            return;
        }

        e.Handled = true;
        Show(window, e.OriginalSource as DependencyObject, e.Parameter as IHotkeyService);
    }
}