using FormsMiscellaneous = Atc.Wpf.Forms.Resources.Miscellaneous;

namespace Atc.Wpf.Forms.Dialogs;

public partial class FontPickerDialogBox
{
    /// <summary>
    /// Gets or sets an optional control shown in the dialog header.
    /// </summary>
    [DependencyProperty]
    private ContentControl? headerControl;

    [DependencyProperty]
    private FontDescription? selectedFontDescription;

    [DependencyProperty(DefaultValue = true)]
    private bool showFontFamily;

    [DependencyProperty(DefaultValue = true)]
    private bool showFontSize;

    [DependencyProperty(DefaultValue = true)]
    private bool showFontWeight;

    [DependencyProperty(DefaultValue = true)]
    private bool showFontStyle;

    [DependencyProperty(DefaultValue = true)]
    private bool showFontStretch;

    [DependencyProperty(DefaultValue = true)]
    private bool showForegroundColor;

    [DependencyProperty(DefaultValue = true)]
    private bool showBackgroundColor;

    [DependencyProperty(DefaultValue = true)]
    private bool showTextDecorations;

    [DependencyProperty(DefaultValue = true)]
    private bool showQuickToggles;

    [DependencyProperty(DefaultValue = true)]
    private bool showPreview;

    [DependencyProperty(DefaultValue = true)]
    private bool isFontFamilyEnabled;

    [DependencyProperty(DefaultValue = true)]
    private bool isFontSizeEnabled;

    [DependencyProperty(DefaultValue = true)]
    private bool isFontWeightEnabled;

    [DependencyProperty(DefaultValue = true)]
    private bool isFontStyleEnabled;

    [DependencyProperty(DefaultValue = true)]
    private bool isFontStretchEnabled;

    [DependencyProperty(DefaultValue = true)]
    private bool isForegroundColorEnabled;

    [DependencyProperty(DefaultValue = true)]
    private bool isBackgroundColorEnabled;

    [DependencyProperty(DefaultValue = true)]
    private bool isTextDecorationsEnabled;

    [DependencyProperty(DefaultValue = FontColorEditorMode.WellKnownColorSelector)]
    private FontColorEditorMode colorEditorMode;

    [DependencyProperty(DefaultValue = "Black")]
    private SolidColorBrush? selectedForegroundBrush;

    [DependencyProperty(DefaultValue = "Transparent")]
    private SolidColorBrush? selectedBackgroundBrush;

    [DependencyProperty]
    private TextDecorationCollection? selectedTextDecorations;

    [DependencyProperty(
        DefaultValue = "The quick brown fox jumps over the lazy dog 0123456789")]
    private string previewText;

    /// <summary>
    /// Initializes a new instance of the <see cref="FontPickerDialogBox"/> class with default OK/Cancel settings.
    /// </summary>
    /// <param name="owningWindow">
    /// The window that owns the dialog; <see langword="null"/> for none (the dialog then opens centred on the screen
    /// and in the taskbar).
    /// </param>
    /// <param name="fontDescription">The initially selected font.</param>
    public FontPickerDialogBox(
        Window? owningWindow,
        FontDescription fontDescription)
        : this(
            owningWindow,
            CreateDefaultSettings(),
            fontDescription)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="FontPickerDialogBox"/> class.
    /// </summary>
    /// <param name="owningWindow">
    /// The window that owns the dialog; <see langword="null"/> for none (the dialog then opens centred on the screen
    /// and in the taskbar).
    /// </param>
    /// <param name="settings">The dialog settings, such as size, title and button texts.</param>
    /// <param name="fontDescription">The initially selected font.</param>
    public FontPickerDialogBox(
        Window? owningWindow,
        DialogBoxSettings settings,
        FontDescription fontDescription)
    {
        ArgumentNullException.ThrowIfNull(fontDescription);

        OwningWindow = owningWindow;

        if (owningWindow is not null)
        {
            FlowDirection = owningWindow.FlowDirection;
        }

        Settings = settings;
        SelectedFontDescription = fontDescription;
        Width = Settings.Width;
        Height = Settings.Height;

        InitializeDialogBox();

        DialogBoxWindowHelper.ApplyOwnerAndFitToWorkArea(this, OwningWindow);
    }

    /// <summary>
    /// Gets the window given to own the dialog, or <see langword="null"/> when none was given. A window that has not
    /// been shown (or was closed) cannot own it; the dialog then opens centred on the screen and in the taskbar.
    /// </summary>
    public Window? OwningWindow { get; private set; }

    /// <summary>
    /// Gets the dialog settings.
    /// </summary>
    public DialogBoxSettings Settings { get; }

    private void InitializeDialogBox()
    {
        InitializeComponent();

        DataContext = this;

        if (SelectedFontDescription is not null)
        {
            UcAdvancedFontPicker.SetFontDescription(SelectedFontDescription);
        }

        ContentRendered += (_, _) => UcAdvancedFontPicker.Focus();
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
        SelectedFontDescription = UcAdvancedFontPicker.GetFontDescription();
        UcAdvancedFontPicker.RecordCurrentFamilyAsRecent();

        DialogResult = true;
        Close();
    }

    private void Decline()
    {
        DialogResult = false;
        Close();
    }

    private static DialogBoxSettings CreateDefaultSettings()
    {
        var settings = DialogBoxSettings.Create(DialogBoxType.OkCancel);
        settings.Width = 925;
        settings.Height = 720;
        settings.TitleBarText = FormsMiscellaneous.FontPicker;
        return settings;
    }
}