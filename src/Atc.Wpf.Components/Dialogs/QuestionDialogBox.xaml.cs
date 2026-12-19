namespace Atc.Wpf.Components.Dialogs;

public partial class QuestionDialogBox
{
    /// <summary>
    /// Gets or sets the optional header control shown above the content.
    /// </summary>
    [DependencyProperty]
    private ContentControl? headerControl;

    /// <summary>
    /// Gets or sets the control that displays the question content.
    /// </summary>
    [DependencyProperty]
    private ContentControl contentControl;

    /// <summary>
    /// Initializes a new instance of the <see cref="QuestionDialogBox"/> class with Yes/No buttons and the given content text.
    /// </summary>
    public QuestionDialogBox(
        Window? owningWindow,
        string contentText)
        : this(
            owningWindow,
            DialogBoxSettings.Create(DialogBoxType.YesNo),
            contentText)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="QuestionDialogBox"/> class with Yes/No buttons, a title bar text and the given content text.
    /// </summary>
    public QuestionDialogBox(
        Window? owningWindow,
        string titleBarText,
        string contentText)
        : this(
            owningWindow,
            DialogBoxSettings.Create(DialogBoxType.YesNo),
            contentText)
    {
        Settings.TitleBarText = titleBarText;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="QuestionDialogBox"/> class with Yes/No buttons, a title bar text, a header text and the given content text.
    /// </summary>
    public QuestionDialogBox(
        Window? owningWindow,
        string titleBarText,
        string headerText,
        string contentText)
        : this(
            owningWindow,
            titleBarText,
            contentText)
        => HeaderControl = Helpers.DialogBoxHelper.CreateHeaderControl(headerText);

    /// <summary>
    /// Initializes a new instance of the <see cref="QuestionDialogBox"/> class with the given dialog settings and content text.
    /// </summary>
    public QuestionDialogBox(
        Window? owningWindow,
        DialogBoxSettings settings,
        string contentText)
    {
        OwningWindow = owningWindow;

        if (owningWindow is not null)
        {
            FlowDirection = owningWindow.FlowDirection;
        }

        Settings = settings;
        Width = Settings.Width;
        Height = Settings.Height;

        InitializeDialogBox(contentText);

        if (Settings.AutoHeight)
        {
            Helpers.DialogBoxHelper.ApplyAutoHeight(this, owningWindow, Settings.Height);
        }

        DialogBoxWindowHelper.ApplyOwner(this, owningWindow);
    }

    /// <summary>
    /// Gets the window given to own the dialog box, or <see langword="null"/> when none was given. A window that has
    /// not been shown (or was closed) cannot own it; the dialog then opens centred on the screen and in the taskbar.
    /// </summary>
    public Window? OwningWindow { get; private set; }

    /// <summary>
    /// Gets the button the user clicked (Escape clicks Cancel, or the negative button), or <see langword="null"/>
    /// when the dialog was closed another way. Use it to tell No from Cancel in a
    /// <see cref="DialogBoxType.YesNoCancel"/> dialog; <see cref="Window.ShowDialog"/> returns <see langword="true"/>
    /// only for the affirmative button.
    /// </summary>
    public DialogBoxButton? ClickedButton { get; private set; }

    /// <summary>
    /// Gets the message text; Ctrl+C copies it with the title and the button texts, like a Windows message box.
    /// </summary>
    public string ContentText { get; private set; } = string.Empty;

    /// <summary>
    /// Gets a value indicating whether the user checked "Don't ask again"
    /// (shown with <see cref="DialogBoxSettings.ShowDontAskAgain"/>).
    /// </summary>
    public bool IsDontAskAgainChecked
        => Helpers.DialogBoxHelper.FindDontAskAgainCheckBox(ContentControl)?.IsChecked == true;

    /// <summary>
    /// Gets the settings that control the dialog box appearance and buttons.
    /// </summary>
    public DialogBoxSettings Settings { get; }

    /// <inheritdoc />
    protected override void OnPropertyChanged(
        DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        Helpers.DialogBoxHelper.OnDialogPropertyChanged(this, e);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        base.OnKeyDown(e);

        if (Helpers.DialogBoxHelper.TryCopyOnCtrlC(e, CreateClipboardText))
        {
            e.Handled = true;
        }
    }

    private void OnCopyClicked(
        object? sender,
        EventArgs e)
        => Helpers.DialogBoxHelper.TryCopy(CreateClipboardText());

    private string CreateClipboardText()
        => Helpers.DialogBoxHelper.CreateClipboardText(
            Title,
            Helpers.DialogBoxHelper.GetHeaderText(HeaderControl),
            ContentText,
            Settings);

    private void InitializeDialogBox(string contentText)
    {
        InitializeComponent();

        DataContext = this;

        PopulateContentControl(contentText);
    }

    private void PopulateContentControl(string contentText)
    {
        ContentText = contentText;
        ContentControl = Helpers.DialogBoxHelper.CreateContentControl(contentText, Settings.ContentSvgImage, Settings);
    }

    private void OnButtonClicked(
        object? sender,
        DialogBoxButtonClickedEventArgs e)
    {
        ClickedButton = e.Button;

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
        DialogResult = true;
        Close();
    }

    private void Decline()
    {
        DialogResult = false;
        Close();
    }
}