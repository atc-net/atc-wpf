using ControlsMiscellaneous = Atc.Wpf.Controls.Resources.Miscellaneous;

namespace Atc.Wpf.Forms.Dialogs;

public partial class ColorPickerDialogBox
{
    /// <summary>
    /// Gets or sets an optional control shown in the dialog header.
    /// </summary>
    [DependencyProperty]
    private ContentControl? headerControl;

    [DependencyProperty(
        DefaultValue = nameof(Brushes.Black))]
    private Color color;

    /// <summary>
    /// Initializes a new instance of the <see cref="ColorPickerDialogBox"/> class with default OK/Cancel settings.
    /// </summary>
    /// <param name="owningWindow">
    /// The window that owns the dialog; <see langword="null"/> for none (the dialog then opens centred on the screen
    /// and in the taskbar).
    /// </param>
    /// <param name="color">The initial color.</param>
    public ColorPickerDialogBox(
        Window? owningWindow,
        Color color)
        : this(
            owningWindow,
            CreateDefaultSettings(),
            color)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ColorPickerDialogBox"/> class.
    /// </summary>
    /// <param name="owningWindow">
    /// The window that owns the dialog; <see langword="null"/> for none (the dialog then opens centred on the screen
    /// and in the taskbar).
    /// </param>
    /// <param name="settings">The dialog settings, such as size, title and button texts.</param>
    /// <param name="color">The initial color.</param>
    public ColorPickerDialogBox(
        Window? owningWindow,
        DialogBoxSettings settings,
        Color color)
    {
        OwningWindow = owningWindow;

        if (owningWindow is not null)
        {
            FlowDirection = owningWindow.FlowDirection;
        }

        Settings = settings;
        Color = color;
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

    /// <summary>
    /// Gets a new <see cref="SolidColorBrush"/> for the current color.
    /// </summary>
    public SolidColorBrush ColorAsBrush => new(Color);

    private void InitializeDialogBox()
    {
        InitializeComponent();

        DataContext = this;

        UcAdvancedColorPicker.OriginalColor = Color;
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
        Color = UcAdvancedColorPicker.Color;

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
        settings.Width = 770;
        settings.Height = 700;
        settings.TitleBarText = ControlsMiscellaneous.ColorPicker;
        return settings;
    }
}