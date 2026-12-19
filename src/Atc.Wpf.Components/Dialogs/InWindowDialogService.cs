namespace Atc.Wpf.Components.Dialogs;

/// <summary>
/// An <see cref="IDialogBoxService"/> (and <see cref="IDialogService"/>) that shows the dialogs inside the window,
/// as centred modal flyouts of an <see cref="IFlyoutService"/>, instead of as separate windows. The dialogs look and answer like the windowed
/// ones (<see cref="DialogService"/>): same buttons, icons and results.
/// </summary>
/// <remarks>
/// <para>
/// When the flyout service has no host (a <see cref="FlyoutService"/> without
/// <see cref="FlyoutService.SetFlyoutHost"/> or <see cref="FlyoutService.SetHostPanel"/>), the dialogs are shown
/// by the fallback service as windows, and one warning is written to <see cref="System.Diagnostics.Trace"/>.
/// </para>
/// <para>
/// The same goes for a dialog asked for while the <see cref="FlyoutHost"/> has as many flyouts open as its
/// <see cref="FlyoutHost.MaxNestingDepth"/> allows: the host would refuse it, so it is shown as a window, and the user
/// still sees the question instead of it being answered unseen.
/// </para>
/// <para>
/// A view model can own one made with the parameterless constructor and leave the host to its view:
/// <c>&lt;atc:FlyoutHost atc:InWindowDialog.Service="{Binding Questions}" /&gt;</c> hands the host to the service
/// while it is loaded (see <see cref="InWindowDialog"/>).
/// </para>
/// </remarks>
public class InWindowDialogService : IDialogBoxService
{
    private const double MessageWidth = 500;

    private readonly IFlyoutService flyoutService;
    private readonly IDialogService fallback;
    private bool isFallbackTraced;
    private bool isMaxNestingDepthTraced;

    /// <summary>
    /// Initializes a new instance of the <see cref="InWindowDialogService"/> class without a host yet: it shows the
    /// dialogs as windows (<see cref="DialogService"/>) until <see cref="SetHost"/> or the
    /// <see cref="InWindowDialog"/>.Service attached property on a <see cref="FlyoutHost"/> gives it one.
    /// </summary>
    public InWindowDialogService()
        : this(new FlyoutService(), new DialogService())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="InWindowDialogService"/> class that falls back to a
    /// <see cref="DialogService"/> when the flyout service has no host.
    /// </summary>
    /// <param name="flyoutService">The flyout service of the window the dialogs are shown in.</param>
    public InWindowDialogService(IFlyoutService flyoutService)
        : this(flyoutService, new DialogService())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="InWindowDialogService"/> class.
    /// </summary>
    /// <param name="flyoutService">The flyout service of the window the dialogs are shown in.</param>
    /// <param name="fallback">The service that shows the dialogs when the flyout service has no host.</param>
    public InWindowDialogService(
        IFlyoutService flyoutService,
        IDialogService fallback)
    {
        this.flyoutService = flyoutService ?? throw new ArgumentNullException(nameof(flyoutService));
        this.fallback = fallback ?? throw new ArgumentNullException(nameof(fallback));
    }

    /// <summary>
    /// Gets the host set with <see cref="SetHost"/>, or <see langword="null"/>.
    /// </summary>
    internal FlyoutHost? Host { get; private set; }

    /// <summary>
    /// Sets the <see cref="FlyoutHost"/> the dialogs are shown in, or takes it away with <see langword="null"/>: the
    /// dialogs are then shown as windows again, and a question still open on the old host is answered as if Escape
    /// was pressed.
    /// </summary>
    /// <remarks>
    /// <see cref="InWindowDialog"/>.Service on a <see cref="FlyoutHost"/> calls this when the host loads and
    /// unloads, so a view needs no code-behind.
    /// </remarks>
    /// <param name="host">The host, or <see langword="null"/>.</param>
    /// <exception cref="InvalidOperationException">The service was made with a flyout service that is not a <see cref="FlyoutService"/>.</exception>
    public void SetHost(FlyoutHost? host)
    {
        if (flyoutService is not FlyoutService service)
        {
            throw new InvalidOperationException(
                $"{nameof(SetHost)} needs a {nameof(FlyoutService)}: set the host on the flyout service given to this {nameof(InWindowDialogService)} instead.");
        }

        if (ReferenceEquals(Host, host))
        {
            return;
        }

        var oldHost = Host;
        Host = host;

        if (host is null)
        {
            service.ReleaseHost(oldHost!);
            return;
        }

        service.SetFlyoutHost(host);
    }

    /// <summary>
    /// Lets go of a host that unloads: a question still open on it is answered as if Escape was pressed, and when it
    /// is the current host the dialogs are shown as windows until another host is set.
    /// </summary>
    /// <param name="host">The host that unloads.</param>
    internal void ReleaseHost(FlyoutHost host)
    {
        if (flyoutService is not FlyoutService service)
        {
            return;
        }

        if (ReferenceEquals(Host, host))
        {
            Host = null;
        }

        service.ReleaseHost(host);
    }

    /// <inheritdoc />
    public Task<bool> ShowInformation(
        string title,
        string message,
        CancellationToken cancellationToken = default)
        => Show(
            () => ShowMessage(title, message, DialogService.CreateInformationSettings(title), cancellationToken),
            () => fallback.ShowInformation(title, message, cancellationToken),
            cancellationToken);

    /// <inheritdoc />
    public Task<bool> ShowWarning(
        string title,
        string message,
        CancellationToken cancellationToken = default)
        => Show(
            () => ShowMessage(title, message, DialogService.CreateWarningSettings(title), cancellationToken),
            () => fallback.ShowWarning(title, message, cancellationToken),
            cancellationToken);

    /// <inheritdoc />
    public Task<bool> ShowError(
        string title,
        string message,
        CancellationToken cancellationToken = default)
        => Show(
            () => ShowMessage(title, message, DialogService.CreateErrorSettings(title), cancellationToken),
            () => fallback.ShowError(title, message, cancellationToken),
            cancellationToken);

    /// <inheritdoc />
    public Task<bool> ShowConfirmation(
        string title,
        string message,
        CancellationToken cancellationToken = default)
        => Show(
            () => ShowMessage(title, message, DialogService.CreateConfirmationSettings(title), cancellationToken),
            () => fallback.ShowConfirmation(title, message, cancellationToken),
            cancellationToken);

    /// <inheritdoc />
    public Task<bool> ShowConfirmation(
        string title,
        string message,
        bool defaultToNo,
        CancellationToken cancellationToken = default)
        => Show(
            () => ShowMessage(title, message, DialogService.CreateConfirmationSettings(title, defaultToNo), cancellationToken),
            () => fallback.ShowConfirmation(title, message, defaultToNo, cancellationToken),
            cancellationToken);

    /// <inheritdoc />
    public Task<bool> ConfirmAction(
        string title,
        string message,
        string actionText,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(actionText);

        // The settings are made when the dialog is shown (on the UI thread), so No is in the language in use then.
        return Show(
            () => ShowMessage(title, message, DialogService.CreateDestructiveSettings(title, actionText), cancellationToken),
            () => fallback.ConfirmAction(title, message, actionText, cancellationToken),
            cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> ShowConfirmation(
        DialogBoxSettings settings,
        string message,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(settings);

        return Show(
            () => ShowMessage(settings.TitleBarText, message, settings, cancellationToken),
            () => WindowedFallback().ShowConfirmation(settings, message, cancellationToken),
            cancellationToken);
    }

    /// <inheritdoc />
    public Task<DialogBoxResult> ShowQuestion(
        DialogBoxSettings settings,
        string message,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(settings);

        return Show(
            async () =>
            {
                var body = Helpers.DialogBoxHelper.CreateContentControl(message, settings.ContentSvgImage, settings);

                // The tick is followed on the UI thread, so it can be read when the dialog has closed.
                var isDontAskAgainChecked = false;

                if (Helpers.DialogBoxHelper.FindDontAskAgainCheckBox(body) is { } checkBox)
                {
                    checkBox.Checked += (_, _) => isDontAskAgainChecked = true;
                    checkBox.Unchecked += (_, _) => isDontAskAgainChecked = false;
                    isDontAskAgainChecked = checkBox.IsChecked == true;
                }

                // Continued on the UI thread, as in ShowInWindow.
                var answer = await ShowInWindow<DialogBoxResult?>(
                        settings.TitleBarText,
                        MessageWidth,
                        body,
                        settings,
                        button => new DialogBoxResult(button, isDontAskAgainChecked),
                        cancelled: null,
                        canAccept: null,
                        initialFocus: null,
                        cancellationToken)
                    .ConfigureAwait(true);

                // Escape and the close button answer like Escape in a dialog window: Cancel, or the negative
                // button when there is no Cancel button.
                var escapeButton = GetEscapeButton(settings);
                return answer ?? new DialogBoxResult(
                    escapeButton,
                    escapeButton is not null && isDontAskAgainChecked);
            },
            () => WindowedFallback().ShowQuestion(settings, message, cancellationToken),
            cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> ShowOkCancel(
        string title,
        string message,
        CancellationToken cancellationToken = default)
        => Show(
            () => ShowMessage(title, message, DialogService.CreateOkCancelSettings(title), cancellationToken),
            () => fallback.ShowOkCancel(title, message, cancellationToken),
            cancellationToken);

    /// <inheritdoc />
    public Task<string?> ShowInput(
        string title,
        string label,
        string? defaultValue = null,
        CancellationToken cancellationToken = default)
        => Show(
            () =>
            {
                var textBox = new LabelTextBox
                {
                    LabelText = label,
                    Text = defaultValue ?? string.Empty,
                    Orientation = Orientation.Vertical,
                };

                return ShowInWindow(
                    title,
                    MessageWidth,
                    textBox,
                    DialogService.CreateOkCancelSettings(title),
                    button => button == DialogBoxButton.Affirmative ? textBox.Text : null,
                    cancelled: null,
                    textBox.IsValid,
                    () => FindDescendant<TextBox>(textBox),
                    cancellationToken);
            },
            () => fallback.ShowInput(title, label, defaultValue, cancellationToken),
            cancellationToken);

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

        return Show(
            () =>
            {
                var textBox = new LabelTextBox
                {
                    LabelText = label,
                    Text = defaultValue ?? string.Empty,
                    Orientation = Orientation.Vertical,
                };

                InWindowDialogContent? content = null;
                var validator = new Helpers.InputTextValidator(
                    textBox,
                    validate,
                    () => content?.ButtonBar.GetButton(DialogBoxButton.Affirmative));

                return ShowInWindow(
                    title,
                    MessageWidth,
                    textBox,
                    DialogService.CreateOkCancelSettings(title),
                    button => button == DialogBoxButton.Affirmative ? textBox.Text : null,
                    cancelled: null,
                    () =>
                    {
                        // The box's own check clears its validation text, so the callback runs after it.
                        var isValid = textBox.IsValid();
                        return validator.Validate() && isValid;
                    },
                    () => FindDescendant<TextBox>(textBox),
                    cancellationToken,
                    created => content = created);
            },
            () => fallback.ShowInput(title, label, defaultValue, validate, cancellationToken),
            cancellationToken);
    }

    /// <inheritdoc />
    public Task<Color?> ShowColorPicker(
        string title,
        Color? initialColor = null,
        CancellationToken cancellationToken = default)
        => Show(
            () =>
            {
                var picker = new Atc.Wpf.Forms.ColorEditing.AdvancedColorPicker { OriginalColor = initialColor ?? Colors.Black };
                var settings = DialogService.CreateColorPickerSettings(title);

                return ShowInWindow<Color?>(
                    title,
                    settings.Width,
                    picker,
                    settings,
                    button => button == DialogBoxButton.Affirmative ? picker.Color : null,
                    cancelled: null,
                    canAccept: null,
                    initialFocus: null,
                    cancellationToken);
            },
            () => fallback.ShowColorPicker(title, initialColor, cancellationToken),
            cancellationToken);

    /// <inheritdoc />
    public Task<FontDescription?> ShowFontPicker(
        string title,
        FontDescription? initialFont = null,
        CancellationToken cancellationToken = default)
        => Show(
            () =>
            {
                var picker = new AdvancedFontPicker();
                picker.SetFontDescription(initialFont ?? new FontDescription());
                var settings = DialogService.CreateFontPickerSettings(title);

                return ShowInWindow(
                    title,
                    settings.Width,
                    picker,
                    settings,
                    button =>
                    {
                        if (button != DialogBoxButton.Affirmative)
                        {
                            return null;
                        }

                        picker.RecordCurrentFamilyAsRecent();
                        return picker.GetFontDescription();
                    },
                    cancelled: null,
                    canAccept: null,
                    initialFocus: null,
                    cancellationToken);
            },
            () => WindowedFallback().ShowFontPicker(title, initialFont, cancellationToken),
            cancellationToken);

    /// <inheritdoc />
    public Task<bool> ShowInputForm(
        string title,
        ILabelControlsForm form,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(form);

        return Show(
            () =>
            {
                var settings = DialogService.CreateOkCancelSettings(title);
                settings.Form.UseGroupBox = form.HasMultiGroupIdentifiers();
                var panel = new LabelInputFormPanel();
                panel.Render(settings.Form, form);

                // The form's own width, the scroll bar and the flyout's padding.
                var width = form.GetMaxWidth() + 20 + 32;

                return ShowInWindow(
                    title,
                    width,
                    panel,
                    settings,
                    button => button == DialogBoxButton.Affirmative,
                    cancelled: false,
                    form.IsValid,
                    initialFocus: null,
                    cancellationToken);
            },
            () => WindowedFallback().ShowInputForm(title, form, cancellationToken),
            cancellationToken);
    }

    private bool CanShowInWindow
        => flyoutService is not FlyoutService { IsHostConfigured: false };

    private static T? FindDescendant<T>(DependencyObject root)
        where T : DependencyObject
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is T match)
            {
                return match;
            }

            if (FindDescendant<T>(child) is { } found)
            {
                return found;
            }
        }

        return null;
    }

    private static DialogBoxButton? GetEscapeButton(DialogBoxSettings settings)
    {
        if (settings.ShowCancelButton)
        {
            return DialogBoxButton.Cancel;
        }

        return settings.ShowNegativeButton
            ? DialogBoxButton.Negative
            : null;
    }

    private static FlyoutOptions CreateOptions(double width)
        => new()
        {
            Position = FlyoutPosition.Center,
            Width = width,
            Height = double.NaN,
            CornerRadius = new CornerRadius(8),
            IsLightDismissEnabled = false,
            ShowOverlay = true,
            ShowCloseButton = true,
            CloseOnEscape = true,
            IsPinned = false,
            IsResizable = false,
            IsFocusTrapEnabled = true,
        };

    private Task<T> Show<T>(
        Func<Task<T>> showInWindow,
        Func<Task<T>> showWindowed,
        CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return Task.FromCanceled<T>(cancellationToken);
        }

        if (!CanShowInWindow)
        {
            TraceFallback();
            return showWindowed();
        }

        var dispatcher = Application.Current?.Dispatcher;
        return dispatcher is null || dispatcher.CheckAccess()
            ? ShowOnUiThread()
            : dispatcher.InvokeAsync(ShowOnUiThread).Task.Unwrap();

        // A host with as many flyouts open as its MaxNestingDepth allows refuses the dialog's flyout, which would
        // answer the question unseen: it is shown as a window instead. Checked on the UI thread, where the host is.
        Task<T> ShowOnUiThread()
        {
            if (IsHostAtMaxNestingDepth())
            {
                TraceMaxNestingDepth();
                return showWindowed();
            }

            return showInWindow();
        }
    }

    private bool IsHostAtMaxNestingDepth()
        => flyoutService is FlyoutService { CurrentFlyoutHost: { } host } &&
           host.CheckAccess() &&
           host.IsAtMaxNestingDepth;

    private Task<bool> ShowMessage(
        string title,
        string message,
        DialogBoxSettings settings,
        CancellationToken cancellationToken)
        => ShowInWindow(
            title,
            MessageWidth,
            Helpers.DialogBoxHelper.CreateContentControl(message, settings.ContentSvgImage, settings),
            settings,
            button => button == DialogBoxButton.Affirmative,
            cancelled: false,
            canAccept: null,
            initialFocus: null,
            cancellationToken);

    private async Task<T> ShowInWindow<T>(
        string title,
        double width,
        FrameworkElement body,
        DialogBoxSettings settings,
        Func<DialogBoxButton, T> mapButton,
        T cancelled,
        Func<bool>? canAccept,
        Func<IInputElement?>? initialFocus,
        CancellationToken cancellationToken,
        Action<InWindowDialogContent>? created = null)
    {
        // The answer is taken when a button is clicked (on the UI thread, while the controls are there);
        // Escape and the close button give no answer, which cancels.
        var content = new InWindowDialogContent(
            body,
            settings,
            button => new Answer<T>(mapButton(button)),
            canAccept,
            initialFocus);
        created?.Invoke(content);

        // Continued on the UI thread that showed the dialog, not on the thread pool: a caller on the UI thread has the
        // answer before the next input or idle work, also while the pool is busy. The flyout closes from an animation
        // in a dispatcher operation, where .NET does not run an await continuation inline.
        var result = await flyoutService
            .ShowAsync(title, content, CreateOptions(width), cancellationToken)
            .ConfigureAwait(true);

        return result is Answer<T> answer
            ? answer.Value
            : cancelled;
    }

    private sealed record Answer<T>(T Value);

    private IDialogBoxService WindowedFallback()
        => fallback as IDialogBoxService ?? new DialogService();

    private void TraceFallback()
    {
        if (isFallbackTraced)
        {
            return;
        }

        isFallbackTraced = true;
        System.Diagnostics.Trace.TraceWarning(
            $"{nameof(InWindowDialogService)}: the flyout service has no host, so dialogs are shown as windows. " +
            $"Set atc:{nameof(InWindowDialog)}.Service on a {nameof(FlyoutHost)}, or call {nameof(SetHost)}, " +
            $"{nameof(FlyoutService)}.{nameof(FlyoutService.SetFlyoutHost)} or {nameof(FlyoutService.SetHostPanel)} to show them in the window.");
    }

    private void TraceMaxNestingDepth()
    {
        if (isMaxNestingDepthTraced)
        {
            return;
        }

        isMaxNestingDepthTraced = true;
        System.Diagnostics.Trace.TraceWarning(
            $"{nameof(InWindowDialogService)}: the {nameof(FlyoutHost)} has as many flyouts open as its " +
            $"{nameof(FlyoutHost.MaxNestingDepth)} allows, so a dialog is shown as a window. Raise " +
            $"{nameof(FlyoutHost.MaxNestingDepth)} to show the dialogs in the window.");
    }
}