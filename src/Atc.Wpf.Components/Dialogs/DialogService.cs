namespace Atc.Wpf.Components.Dialogs;

/// <summary>
/// Default implementation of <see cref="IDialogBoxService"/> (and <see cref="IDialogService"/>) that wraps
/// the existing dialog box controls for MVVM-friendly dialog display.
/// </summary>
/// <remarks>
/// Dialogs are shown on the application dispatcher without blocking a thread-pool thread.
/// Cancelling the token closes an open dialog and cancels the returned task.
/// </remarks>
public class DialogService : IDialogBoxService
{
    private readonly Func<Window?>? ownerResolver;

    /// <summary>
    /// Initializes a new instance of the <see cref="DialogService"/> class.
    /// </summary>
    public DialogService()
        : this(ownerResolver: null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DialogService"/> class.
    /// </summary>
    /// <param name="ownerResolver">Function to resolve the owner window for dialogs.</param>
    public DialogService(Func<Window?>? ownerResolver)
        => this.ownerResolver = ownerResolver;

    /// <inheritdoc />
    public Task<bool> ShowInformation(
        string title,
        string message,
        CancellationToken cancellationToken = default)
        => ShowDialogAsync(
            Application.Current?.Dispatcher,
            () => new InfoDialogBox(GetOwner()!, CreateInformationSettings(title), message),
            (_, dialogResult) => dialogResult == true,
            fallback: false,
            cancellationToken);

    /// <inheritdoc />
    public Task<bool> ShowWarning(
        string title,
        string message,
        CancellationToken cancellationToken = default)
        => ShowDialogAsync(
            Application.Current?.Dispatcher,
            () => new InfoDialogBox(GetOwner()!, CreateWarningSettings(title), message),
            (_, dialogResult) => dialogResult == true,
            fallback: false,
            cancellationToken);

    /// <inheritdoc />
    public Task<bool> ShowError(
        string title,
        string message,
        CancellationToken cancellationToken = default)
        => ShowDialogAsync(
            Application.Current?.Dispatcher,
            () => new InfoDialogBox(GetOwner()!, CreateErrorSettings(title), message),
            (_, dialogResult) => dialogResult == true,
            fallback: false,
            cancellationToken);

    /// <inheritdoc />
    public Task<bool> ShowConfirmation(
        string title,
        string message,
        CancellationToken cancellationToken = default)
        => ShowDialogAsync(
            Application.Current?.Dispatcher,
            () => new QuestionDialogBox(GetOwner()!, title, message),
            (_, dialogResult) => dialogResult == true,
            fallback: false,
            cancellationToken);

    /// <inheritdoc />
    public Task<bool> ShowConfirmation(
        string title,
        string message,
        bool defaultToNo,
        CancellationToken cancellationToken = default)
        => ShowDialogAsync(
            Application.Current?.Dispatcher,
            () => new QuestionDialogBox(GetOwner()!, CreateConfirmationSettings(title, defaultToNo), message),
            (_, dialogResult) => dialogResult == true,
            fallback: false,
            cancellationToken);

    /// <inheritdoc />
    public Task<bool> ShowConfirmation(
        DialogBoxSettings settings,
        string message,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(settings);

        return ShowDialogAsync(
            Application.Current?.Dispatcher,
            () => new QuestionDialogBox(GetOwner()!, settings, message),
            (_, dialogResult) => dialogResult == true,
            fallback: false,
            cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> ConfirmAction(
        string title,
        string message,
        string actionText,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(actionText);

        // The settings are made when the dialog is shown, so No is in the language in use then.
        return ShowDialogAsync(
            Application.Current?.Dispatcher,
            () => new QuestionDialogBox(GetOwner()!, CreateDestructiveSettings(title, actionText), message),
            (_, dialogResult) => dialogResult == true,
            fallback: false,
            cancellationToken);
    }

    /// <inheritdoc />
    public Task<DialogBoxResult> ShowQuestion(
        DialogBoxSettings settings,
        string message,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(settings);

        return ShowDialogAsync(
            Application.Current?.Dispatcher,
            () => new QuestionDialogBox(GetOwner()!, settings, message),
            (dialog, _) =>
            {
                var questionDialogBox = (QuestionDialogBox)dialog;
                var button = questionDialogBox.ClickedButton;
                return new DialogBoxResult(button, button is not null && questionDialogBox.IsDontAskAgainChecked);
            },
            fallback: new DialogBoxResult(Button: null, IsDontAskAgainChecked: false),
            cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> ShowOkCancel(
        string title,
        string message,
        CancellationToken cancellationToken = default)
        => ShowDialogAsync(
            Application.Current?.Dispatcher,
            () => new QuestionDialogBox(GetOwner()!, CreateOkCancelSettings(title), message),
            (_, dialogResult) => dialogResult == true,
            fallback: false,
            cancellationToken);

    /// <inheritdoc />
    public Task<string?> ShowInput(
        string title,
        string label,
        string? defaultValue = null,
        CancellationToken cancellationToken = default)
    {
        LabelTextBox? labelTextBox = null;

        return ShowDialogAsync(
            Application.Current?.Dispatcher,
            () =>
            {
                labelTextBox = new LabelTextBox
                {
                    LabelText = label,
                    Text = defaultValue ?? string.Empty,
                };

                return new InputDialogBox(GetOwner()!, title, labelTextBox);
            },
            (_, dialogResult) => dialogResult == true
                ? labelTextBox?.Text
                : null,
            fallback: null,
            cancellationToken);
    }

    /// <inheritdoc />
    public Task<string?> ShowInput(
        string title,
        string label,
        string? defaultValue,
        Func<string, string?>? validate,
        CancellationToken cancellationToken = default)
    {
        if (validate is null)
        {
            return ShowInput(title, label, defaultValue, cancellationToken);
        }

        LabelTextBox? labelTextBox = null;

        return ShowDialogAsync(
            Application.Current?.Dispatcher,
            () =>
            {
                labelTextBox = new LabelTextBox
                {
                    LabelText = label,
                    Text = defaultValue ?? string.Empty,
                };

                return new InputDialogBox(GetOwner()!, title, labelTextBox, validate);
            },
            (_, dialogResult) => dialogResult == true
                ? labelTextBox?.Text
                : null,
            fallback: null,
            cancellationToken);
    }

    /// <summary>
    /// Asks for a text like <see cref="ShowInput(string, string, string?, Func{string, string?}?, CancellationToken)"/>,
    /// but waits for the answer, for a caller that is not async. Call it on the UI thread: the dialog runs its own
    /// message loop, so the window stays responsive while it is open.
    /// </summary>
    /// <param name="title">The dialog title.</param>
    /// <param name="label">The label of the text box.</param>
    /// <param name="defaultValue">The text to start with.</param>
    /// <param name="validate">
    /// Checks the text while the user types: returns the error for a refused text, or null or empty for an accepted
    /// one; <see langword="null"/> accepts any text.
    /// </param>
    /// <returns>The text, or <see langword="null"/> when the user cancelled.</returns>
    public string? ShowInputDialog(
        string title,
        string label,
        string? defaultValue = null,
        Func<string, string?>? validate = null)
    {
        var labelTextBox = new LabelTextBox
        {
            LabelText = label,
            Text = defaultValue ?? string.Empty,
        };

        var dialog = validate is null
            ? new InputDialogBox(GetOwner()!, title, labelTextBox)
            : new InputDialogBox(GetOwner()!, title, labelTextBox, validate);

        return dialog.ShowDialog() == true
            ? labelTextBox.Text
            : null;
    }

    /// <inheritdoc />
    public Task<Color?> ShowColorPicker(
        string title,
        Color? initialColor = null,
        CancellationToken cancellationToken = default)
        => ShowDialogAsync<Color?>(
            Application.Current?.Dispatcher,
            () => new ColorPickerDialogBox(GetOwner()!, CreateColorPickerSettings(title), initialColor ?? Colors.Black),
            (dialog, dialogResult) => dialogResult == true
                ? ((ColorPickerDialogBox)dialog).Color
                : null,
            fallback: null,
            cancellationToken);

    /// <inheritdoc />
    public Task<FontDescription?> ShowFontPicker(
        string title,
        FontDescription? initialFont = null,
        CancellationToken cancellationToken = default)
        => ShowDialogAsync<FontDescription?>(
            Application.Current?.Dispatcher,
            () => new FontPickerDialogBox(GetOwner()!, CreateFontPickerSettings(title), initialFont ?? new FontDescription()),
            (dialog, dialogResult) => dialogResult == true
                ? ((FontPickerDialogBox)dialog).SelectedFontDescription
                : null,
            fallback: null,
            cancellationToken);

    /// <inheritdoc />
    public Task<bool> ShowInputForm(
        string title,
        ILabelControlsForm form,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(form);

        return ShowDialogAsync(
            Application.Current?.Dispatcher,
            () => new InputFormDialogBox(GetOwner()!, title, form),
            (_, dialogResult) => dialogResult == true,
            fallback: false,
            cancellationToken);
    }

    // The settings of each dialog, shared with InWindowDialogService so both show the same buttons and icons.
    internal static DialogBoxSettings CreateInformationSettings(string title)
    {
        var settings = DialogBoxSettings.Create(DialogBoxType.Ok);
        settings.TitleBarText = title;
        settings.ContentSvgImageColor = Colors.DodgerBlue;
        return settings;
    }

    internal static DialogBoxSettings CreateWarningSettings(string title)
        => new(DialogBoxType.Ok, LogCategoryType.Warning) { TitleBarText = title };

    internal static DialogBoxSettings CreateErrorSettings(string title)
        => new(DialogBoxType.Ok, LogCategoryType.Error) { TitleBarText = title };

    internal static DialogBoxSettings CreateConfirmationSettings(
        string title,
        bool defaultToNo = false)
    {
        var settings = DialogBoxSettings.Create(DialogBoxType.YesNo);
        settings.TitleBarText = title;

        if (defaultToNo)
        {
            settings.DefaultButton = DialogBoxButton.Negative;
        }

        return settings;
    }

    internal static DialogBoxSettings CreateDestructiveSettings(
        string title,
        string actionText)
    {
        var settings = DialogBoxSettings.CreateDestructive(actionText);
        settings.TitleBarText = title;
        return settings;
    }

    internal static DialogBoxSettings CreateOkCancelSettings(string title)
    {
        var settings = DialogBoxSettings.Create(DialogBoxType.OkCancel);
        settings.TitleBarText = title;
        return settings;
    }

    internal static DialogBoxSettings CreateColorPickerSettings(string title)
    {
        var settings = CreateOkCancelSettings(title);
        settings.Width = 770;
        settings.Height = 700;
        return settings;
    }

    internal static DialogBoxSettings CreateFontPickerSettings(string title)
    {
        var settings = CreateOkCancelSettings(title);
        settings.Width = 925;
        settings.Height = 720;
        return settings;
    }

    /// <summary>
    /// Shows a modal dialog on <paramref name="dispatcher"/> and maps its outcome.
    /// </summary>
    /// <remarks>
    /// The dialog runs on the dispatcher's own message loop, so no thread-pool thread is held while it is open.
    /// Cancelling <paramref name="cancellationToken"/> closes an open dialog and cancels the returned task;
    /// a token that is already cancelled prevents the dialog from being created.
    /// </remarks>
    /// <returns><paramref name="fallback"/> when there is no usable dispatcher; otherwise the mapped dialog result.</returns>
    internal static async Task<T> ShowDialogAsync<T>(
        Dispatcher? dispatcher,
        Func<Window> createDialog,
        Func<Window, bool?, T> mapResult,
        T fallback,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (dispatcher is not { HasShutdownStarted: false })
        {
            return fallback;
        }

        return await dispatcher
            .InvokeAsync(() =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                var dialog = createDialog();
                using var registration = cancellationToken.Register(
                    () => _ = dispatcher.BeginInvoke(() =>
                    {
                        if (dialog.IsVisible)
                        {
                            dialog.Close();
                        }
                    }));

                var dialogResult = dialog.ShowDialog();

                cancellationToken.ThrowIfCancellationRequested();
                return mapResult(dialog, dialogResult);
            })
            .Task
            .ConfigureAwait(false);
    }

    /// <summary>
    /// The owner for a dialog: the window from the owner resolver when there is one, otherwise the application's
    /// active window (so a dialog raised from a second window is owned by and centred on that window), otherwise
    /// the main window when it is shown, otherwise the newest visible window, otherwise the main window when it was
    /// shown before and is hidden now (a tray app's). A main window that was never shown can't own a dialog.
    /// </summary>
    /// <param name="resolvedOwner">The window returned by the owner resolver, if any.</param>
    /// <param name="openWindows">The application's open windows.</param>
    /// <param name="mainWindow">The application's main window, if any.</param>
    /// <param name="isActive">Whether a window is the active window.</param>
    /// <returns>The owner window, or <see langword="null"/> when there is none.</returns>
    internal static Window? ResolveOwnerWindow(
        Window? resolvedOwner,
        IEnumerable<Window> openWindows,
        Window? mainWindow,
        Func<Window, bool> isActive)
    {
        if (resolvedOwner is not null)
        {
            return resolvedOwner;
        }

        // The desktop toast overlay is transparent and closes on its own, so it never owns a dialog.
        var windows = openWindows
            .Where(window => window is not ToastNotificationsOverlayWindow)
            .ToList();

        if (mainWindow is ToastNotificationsOverlayWindow)
        {
            mainWindow = null;
        }

        return windows.Find(window => window.IsVisible && isActive(window))
               ?? (mainWindow is { IsVisible: true } ? mainWindow : null)
               ?? windows.FindLast(window => window.IsVisible)
               ?? (mainWindow is not null && WasShown(mainWindow) ? mainWindow : null);
    }

    /// <summary>
    /// Gets the window a dialog box should be owned by and centred on: the application's active window, so a dialog
    /// raised from a second window belongs to that window, otherwise the main window when it is shown, otherwise the
    /// newest visible window. A hidden main window owns it only when no window is shown and it was shown before; one that
    /// was never shown (such as the off-screen test kit's own) never does, as WPF refuses it as an owner. Use it for a
    /// dialog box an app builds itself. When it gives no window, open the dialog box without an owner, centred on the
    /// screen: Atc's own dialogs, the print preview and the export failure messages all do that, and never fail or
    /// stay away for want of an owner.
    /// </summary>
    /// <returns>The owner window, or <see langword="null"/> when there is no application or no window yet (during start-up).</returns>
    public static Window? GetOwnerWindow()
    {
        var application = Application.Current;

        return ResolveOwnerWindow(
            resolvedOwner: null,
            application?.Windows.OfType<Window>() ?? [],
            application?.MainWindow,
            window => window.IsActive);
    }

    // WPF refuses a window as an owner until it has been shown once, which gives it its handle.
    internal static bool WasShown(Window window)
        => new WindowInteropHelper(window).Handle != nint.Zero;

    // No owner (a tray app with no window shown, an error before the main window is shown): the dialog boxes accept
    // a missing owner and open on their own, centred on the screen.
    private Window? GetOwner()
    {
        var application = Application.Current;
        var openWindows = application?.Windows.OfType<Window>() ?? [];

        return ResolveOwnerWindow(
            ownerResolver?.Invoke(),
            openWindows,
            application?.MainWindow,
            window => window.IsActive);
    }
}