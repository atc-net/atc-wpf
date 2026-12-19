namespace Atc.Wpf.Components.Dialogs;

public partial class InputDialogBox
{
    /// <summary>
    /// Gets or sets the optional header control shown above the input control.
    /// </summary>
    [DependencyProperty]
    private ContentControl? headerControl;

    /// <summary>
    /// Gets or sets the control that hosts the input control.
    /// </summary>
    [DependencyProperty]
    private ContentControl contentControl;

    /// <summary>
    /// Initializes a new instance of the <see cref="InputDialogBox"/> class with OK/Cancel buttons and the given input control.
    /// </summary>
    public InputDialogBox(
        Window? owningWindow,
        ILabelControlBase labelControl)
        : this(
            owningWindow,
            DialogBoxSettings.Create(DialogBoxType.OkCancel),
            labelControl)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="InputDialogBox"/> class with OK/Cancel buttons, a title bar text and the given input control.
    /// </summary>
    public InputDialogBox(
        Window? owningWindow,
        string titleBarText,
        ILabelControlBase labelControl)
        : this(
            owningWindow,
            DialogBoxSettings.Create(DialogBoxType.OkCancel),
            labelControl)
        => Settings.TitleBarText = titleBarText;

    /// <summary>
    /// Initializes a new instance of the <see cref="InputDialogBox"/> class with OK/Cancel buttons, a title bar text, a header text and the given input control.
    /// </summary>
    public InputDialogBox(
        Window? owningWindow,
        string titleBarText,
        string headerText,
        ILabelControlBase labelControl)
        : this(
            owningWindow,
            titleBarText,
            labelControl)
        => HeaderControl = Helpers.DialogBoxHelper.CreateHeaderControl(headerText);

    /// <summary>
    /// Initializes a new instance of the <see cref="InputDialogBox"/> class with the given dialog settings and input control.
    /// </summary>
    public InputDialogBox(
        Window? owningWindow,
        DialogBoxSettings settings,
        ILabelControlBase labelControl)
    {
        OwningWindow = owningWindow;

        if (owningWindow is not null)
        {
            FlowDirection = owningWindow.FlowDirection;
        }

        Settings = settings;
        Width = Settings.Width;
        Height = Settings.Height;

        Data = labelControl;

        InitializeDialogBox();

        if (Settings.AutoHeight)
        {
            Helpers.DialogBoxHelper.ApplyAutoHeight(this, owningWindow, Settings.Height);
        }

        DialogBoxWindowHelper.ApplyOwner(this, owningWindow);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="InputDialogBox"/> class for a text that
    /// <paramref name="validate"/> checks while the user types: its error shows under the box, and OK is off (and
    /// refused) until it accepts the text. Show it with <see cref="Window.ShowDialog"/> and read the text from
    /// <paramref name="labelTextBox"/>; or make it without showing it, in a test.
    /// </summary>
    /// <param name="owningWindow">The owning window.</param>
    /// <param name="titleBarText">The title bar text.</param>
    /// <param name="labelTextBox">The box for the text, with its label and the text to start with.</param>
    /// <param name="validate">Returns the error for a refused text, or null or empty for an accepted one.</param>
    public InputDialogBox(
        Window? owningWindow,
        string titleBarText,
        LabelTextBox labelTextBox,
        Func<string, string?> validate)
        : this(
            owningWindow,
            titleBarText,
            labelTextBox)
    {
        ArgumentNullException.ThrowIfNull(validate);

        var validator = new Helpers.InputTextValidator(
            labelTextBox,
            validate,
            () => ButtonBar.GetButton(DialogBoxButton.Affirmative));
        CanConfirm = validator.Validate;
    }

    /// <summary>
    /// Gets the window given to own the dialog box, or <see langword="null"/> when none was given. A window that has
    /// not been shown (or was closed) cannot own it; the dialog then opens centred on the screen and in the taskbar.
    /// </summary>
    public Window? OwningWindow { get; private set; }

    /// <summary>
    /// Gets the settings that control the dialog box appearance and buttons.
    /// </summary>
    public DialogBoxSettings Settings { get; }

    /// <summary>
    /// Gets the input control whose value the user edits.
    /// </summary>
    public ILabelControlBase Data { get; }

    /// <summary>
    /// Gets or sets an extra check that OK must pass besides the input control's own, or <see langword="null"/>.
    /// </summary>
    internal Func<bool>? CanConfirm { get; set; }

    /// <inheritdoc />
    protected override void OnPropertyChanged(
        DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        Helpers.DialogBoxHelper.OnDialogPropertyChanged(this, e);
    }

    private void InitializeDialogBox()
    {
        InitializeComponent();

        DataContext = this;

        PopulateContentControl();
    }

    private void PopulateContentControl()
    {
        Data.Orientation = Orientation.Vertical;

        ContentControl = new ContentControl
        {
            Content = Data,
        };
    }

    private void OnButtonClicked(
        object? sender,
        DialogBoxButtonClickedEventArgs e)
    {
        if (e.Button == DialogBoxButton.Affirmative)
        {
            Confirm();
        }
        else
        {
            Decline();
        }
    }

    private void Confirm()
    {
        // The control's own check clears its validation text, so the extra check runs after it.
        var isValid = Data.IsValid();

        if (CanConfirm is { } canConfirm && !canConfirm())
        {
            return;
        }

        if (!isValid)
        {
            return;
        }

        DialogResult = true;
        Close();
    }

    private void Decline()
    {
        DialogResult = false;
        Close();
    }
}