namespace Atc.Wpf.Forms.Dialogs;

/// <summary>
/// Settings for a dialog box: size, title, icon, button texts and colors, and form layout.
/// </summary>
public sealed class DialogBoxSettings
{
    private const string DefaultButtonBackgroundResourceKey = "AtcApps.Brushes.Gray10";
    private const string DefaultButtonForegroundResourceKey = "AtcApps.Brushes.ThemeForeground";
    private const string DefaultButtonForegroundIdealResourceKey = "AtcApps.Brushes.IdealForeground";
    private const string DangerBackgroundResourceKey = "AtcApps.Brushes.Danger";
    private const string DangerForegroundResourceKey = "AtcApps.Brushes.DangerForeground";

    private static readonly Color DangerFallbackColor = Color.FromRgb(0xC8, 0x23, 0x33);
    private readonly DialogBoxType dialogBoxType;
    private readonly LogCategoryType logCategoryTypeToContentSvgImage;
    private bool usePrimaryAccentColor;
    private bool isDestructive;
    private DialogBoxButton? defaultButton;
    private SolidColorBrush? affirmativeButtonBackground;
    private SolidColorBrush? affirmativeButtonForeground;
    private SolidColorBrush? negativeButtonBackground;
    private SolidColorBrush? negativeButtonForeground;
    private Color? contentSvgImageColor;

    /// <summary>
    /// Initializes a new instance of the <see cref="DialogBoxSettings"/> class.
    /// </summary>
    /// <param name="dialogBoxType">The dialog box type, which sets the buttons shown.</param>
    /// <param name="iconShape">The log category that selects the icon; defaults to information.</param>
    /// <param name="iconColor">The icon color; defaults to dodger blue.</param>
    public DialogBoxSettings(
        DialogBoxType dialogBoxType,
        LogCategoryType? iconShape = null,
        Color? iconColor = null)
    {
        this.dialogBoxType = dialogBoxType;
        logCategoryTypeToContentSvgImage = iconShape ?? LogCategoryType.Information;
        ContentSvgImageColor = iconColor ?? Colors.DodgerBlue;

        switch (dialogBoxType)
        {
            case DialogBoxType.Unknown:
                break;
            case DialogBoxType.Ok:
                SetContentSvgImage();
                AffirmativeButtonText = Word.Ok;
                AffirmativeButtonIcon = DialogButtonIcons.Ok;
                NegativeButtonText = string.Empty;
                ShowNegativeButton = false;
                break;
            case DialogBoxType.OkCancel:
                SetContentSvgImage();
                AffirmativeButtonText = Word.Ok;
                AffirmativeButtonIcon = DialogButtonIcons.Ok;
                NegativeButtonText = Word.Cancel;
                NegativeButtonIcon = DialogButtonIcons.Cancel;
                ShowNegativeButton = true;
                break;
            case DialogBoxType.YesNo:
                SetContentSvgImage();
                AffirmativeButtonText = Word.Yes;
                AffirmativeButtonIcon = DialogButtonIcons.Yes;
                NegativeButtonText = Word.No;
                NegativeButtonIcon = DialogButtonIcons.No;
                ShowNegativeButton = true;
                break;
            case DialogBoxType.YesNoCancel:
                SetContentSvgImage();
                AffirmativeButtonText = Word.Yes;
                AffirmativeButtonIcon = DialogButtonIcons.Yes;
                NegativeButtonText = Word.No;
                NegativeButtonIcon = DialogButtonIcons.No;
                ShowNegativeButton = true;
                ShowCancelButton = true;
                break;
            default:
                throw new SwitchCaseDefaultException(dialogBoxType);
        }

        Form = new LabelInputFormPanelSettings();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DialogBoxSettings"/> class with a custom icon color.
    /// </summary>
    /// <param name="dialogBoxType">The dialog box type, which sets the buttons shown.</param>
    /// <param name="iconColor">The icon color.</param>
    public DialogBoxSettings(
        DialogBoxType dialogBoxType,
        Color iconColor)
        : this(
            dialogBoxType,
            iconShape: null,
            iconColor)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DialogBoxSettings"/> class with an icon whose shape and color come from a log category.
    /// </summary>
    /// <param name="dialogBoxType">The dialog box type, which sets the buttons shown.</param>
    /// <param name="iconShapeAndColor">The log category that selects both the icon and its color.</param>
    public DialogBoxSettings(
        DialogBoxType dialogBoxType,
        LogCategoryType iconShapeAndColor)
        : this(
            dialogBoxType,
            iconShapeAndColor,
            Convert(iconShapeAndColor))
    {
    }

    private static Color Convert(LogCategoryType iconShapeAndColor)
    {
        var converter = new LogCategoryTypeToColorValueConverter();

        var o = converter.Convert(
            iconShapeAndColor,
            typeof(Color),
            parameter: null,
            CultureInfo.CurrentUICulture);

        return o is null
            ? Colors.DeepPink
            : (Color)o;
    }

    /// <summary>
    /// Gets or sets the dialog width. The default is 500, room for a sentence or two next to the icon.
    /// </summary>
    public double Width { get; set; } = 500;

    /// <summary>
    /// Gets or sets the dialog height.
    /// </summary>
    public double Height { get; set; } = 200;

    /// <summary>
    /// Gets or sets a value indicating whether an information, question or input dialog grows taller than
    /// <see cref="Height"/> to fit its text, up to 80 % of the work area of the owner's monitor, before the
    /// text scrolls. <see cref="Height"/> stays the smallest height. The default is <see langword="true"/>.
    /// </summary>
    public bool AutoHeight { get; set; } = true;

    /// <summary>
    /// Gets or sets the text shown in the dialog title bar.
    /// </summary>
    public string TitleBarText { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the color of the content icon; changing it rebuilds the icon.
    /// </summary>
    public Color? ContentSvgImageColor
    {
        get => contentSvgImageColor;
        set
        {
            contentSvgImageColor = value;

            if (ContentSvgImage is not null)
            {
                SetContentSvgImage();
            }
        }
    }

    /// <summary>
    /// Gets or sets the icon shown next to the dialog content.
    /// </summary>
    public SvgImage? ContentSvgImage { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the affirmative button uses the theme's primary accent color.
    /// </summary>
    public bool UsePrimaryAccentColor
    {
        get => usePrimaryAccentColor;
        set
        {
            usePrimaryAccentColor = value;

            // The affirmative button follows the theme (accent or default) again.
            affirmativeButtonBackground = null;
            affirmativeButtonForeground = null;
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether the affirmative button starts an action that cannot be undone (remove,
    /// revoke, stop): it is shown in the theme's danger color (<c>AtcApps.Brushes.Danger</c>) and, unless
    /// <see cref="DefaultButton"/> is set, the negative button is the default, so Enter does not confirm it.
    /// </summary>
    /// <remarks>
    /// <see cref="CreateDestructive"/> makes Yes/No settings with it and the action as the affirmative button's text.
    /// </remarks>
    public bool IsDestructive
    {
        get => isDestructive;
        set
        {
            isDestructive = value;

            // The affirmative button follows the theme (danger, accent or default) again.
            affirmativeButtonBackground = null;
            affirmativeButtonForeground = null;
        }
    }

    /// <summary>
    /// Gets a value indicating whether the negative button is shown.
    /// </summary>
    public bool ShowNegativeButton { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the Cancel button of a <see cref="DialogBoxType.YesNoCancel"/> dialog is shown.
    /// </summary>
    public bool ShowCancelButton { get; private set; }

    /// <summary>
    /// Gets or sets the text of the Cancel button of a <see cref="DialogBoxType.YesNoCancel"/> dialog.
    /// </summary>
    public string CancelButtonText { get; set; } = Word.Cancel;

    /// <summary>
    /// Gets or sets a value indicating whether the buttons show an icon before their text (Icon + Text) or only their
    /// text. <see langword="null"/> (the default) follows the dialog's footer, which starts with
    /// <see cref="Atc.Wpf.Theming.Controls.DialogFooter.DefaultShowButtonIcons"/>.
    /// </summary>
    public bool? ShowButtonIcons { get; set; }

    /// <summary>
    /// Gets or sets the icon of the affirmative button when icons are shown. Default
    /// <see cref="Atc.Wpf.Theming.Controls.DialogButtonIcons.Ok"/> (a check mark); set it with a custom text, e.g.
    /// <see cref="Atc.Wpf.Theming.Controls.DialogButtonIcons.Save"/> for "Save", or to <see langword="null"/> for none.
    /// </summary>
    public Geometry? AffirmativeButtonIcon { get; set; }

    /// <summary>
    /// Gets or sets the icon of the negative button when icons are shown. Default
    /// <see cref="Atc.Wpf.Theming.Controls.DialogButtonIcons.Cancel"/> in an OK/Cancel dialog and
    /// <see cref="Atc.Wpf.Theming.Controls.DialogButtonIcons.No"/> in a Yes/No dialog.
    /// </summary>
    public Geometry? NegativeButtonIcon { get; set; }

    /// <summary>
    /// Gets or sets the icon of the Cancel button of a <see cref="DialogBoxType.YesNoCancel"/> dialog when icons are
    /// shown. Default <see cref="Atc.Wpf.Theming.Controls.DialogButtonIcons.Cancel"/>.
    /// </summary>
    public Geometry? CancelButtonIcon { get; set; } = DialogButtonIcons.Cancel;

    /// <summary>
    /// Gets or sets optional details, such as an error's technical text or stack trace, shown by information and
    /// question dialogs in a collapsed "Details" area under the message (read-only, selectable, scrollable).
    /// </summary>
    public string? DetailsText { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether information and question dialogs show a "Don't ask again" check box
    /// under the message. Read the choice from the dialog's <c>IsDontAskAgainChecked</c> after it closes.
    /// </summary>
    public bool ShowDontAskAgain { get; set; }

    /// <summary>
    /// Gets or sets the text of the "Don't ask again" check box; the localized "Don't ask again" when not set.
    /// </summary>
    public string? DontAskAgainText { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether information and question dialogs show a copy button (a copy icon
    /// before the other buttons) that copies the dialog text, as Ctrl+C does, without closing the dialog.
    /// </summary>
    public bool ShowCopyButton { get; set; }

    /// <summary>
    /// Gets or sets the button that Enter clicks. The default is <see cref="DialogBoxButton.Affirmative"/>, or
    /// <see cref="DialogBoxButton.Negative"/> with <see cref="IsDestructive"/>, so Enter does not confirm it.
    /// A button the dialog does not show falls back to the affirmative button.
    /// </summary>
    public DialogBoxButton DefaultButton
    {
        get => defaultButton ?? (isDestructive ? DialogBoxButton.Negative : DialogBoxButton.Affirmative);
        set => defaultButton = value;
    }

    /// <summary>
    /// Gets or sets the text used for the Affirmative button.
    /// </summary>
    /// <example>
    /// "OK" or "Yes"
    /// </example>
    public string AffirmativeButtonText { get; set; } = "? Affirmative ?";

    /// <summary>
    /// Gets or sets the background brush of the affirmative button. Unless set, it comes from the theme in use when it
    /// is read (the danger color with <see cref="IsDestructive"/>, the primary accent color with
    /// <see cref="UsePrimaryAccentColor"/>), so a dialog follows theme changes.
    /// </summary>
    public SolidColorBrush AffirmativeButtonBackground
    {
        get
        {
            if (affirmativeButtonBackground is not null)
            {
                return affirmativeButtonBackground;
            }

            if (isDestructive)
            {
                return GetThemeBrush(DangerBackgroundResourceKey, DangerFallbackColor);
            }

            return usePrimaryAccentColor
                ? GetPrimaryAccentBrush()
                : GetThemeBrush(DefaultButtonBackgroundResourceKey, Colors.LightGray);
        }

        set => affirmativeButtonBackground = value;
    }

    /// <summary>
    /// Gets or sets the foreground brush of the affirmative button. Unless set, it comes from the theme in use when it
    /// is read.
    /// </summary>
    public SolidColorBrush AffirmativeButtonForeground
    {
        get
        {
            if (affirmativeButtonForeground is not null)
            {
                return affirmativeButtonForeground;
            }

            if (isDestructive)
            {
                return GetThemeBrush(DangerForegroundResourceKey, Colors.White);
            }

            return usePrimaryAccentColor
                ? GetThemeBrush(DefaultButtonForegroundIdealResourceKey, Colors.White)
                : GetThemeBrush(DefaultButtonForegroundResourceKey, Colors.Black);
        }

        set => affirmativeButtonForeground = value;
    }

    /// <summary>
    /// Gets or sets the text used for the Negative button.
    /// </summary>
    /// <example>
    /// "Cancel" or "No"
    /// </example>
    public string NegativeButtonText { get; set; } = "? Negative ?";

    /// <summary>
    /// Gets or sets the background brush of the negative button. Unless set, it comes from the theme in use when it is
    /// read.
    /// </summary>
    public SolidColorBrush NegativeButtonBackground
    {
        get => negativeButtonBackground ?? GetThemeBrush(DefaultButtonBackgroundResourceKey, Colors.LightGray);
        set => negativeButtonBackground = value;
    }

    /// <summary>
    /// Gets or sets the foreground brush of the negative button. Unless set, it comes from the theme in use when it is
    /// read.
    /// </summary>
    public SolidColorBrush NegativeButtonForeground
    {
        get => negativeButtonForeground ?? GetThemeBrush(DefaultButtonForegroundResourceKey, Colors.Black);
        set => negativeButtonForeground = value;
    }

    /// <summary>
    /// Gets a value indicating whether the app gave the affirmative button a brush of its own
    /// (<see cref="AffirmativeButtonBackground"/> or <see cref="AffirmativeButtonForeground"/> set), rather than the
    /// theme's.
    /// </summary>
    internal bool HasOwnAffirmativeButtonBrush
        => affirmativeButtonBackground is not null || affirmativeButtonForeground is not null;

    /// <summary>
    /// Gets a value indicating whether the app gave the negative and Cancel buttons a brush of its own
    /// (<see cref="NegativeButtonBackground"/> or <see cref="NegativeButtonForeground"/> set), rather than the theme's.
    /// </summary>
    internal bool HasOwnNegativeButtonBrush
        => negativeButtonBackground is not null || negativeButtonForeground is not null;

    /// <summary>
    /// Gets or sets the layout settings for a form shown in the dialog.
    /// </summary>
    public LabelInputFormPanelSettings Form { get; set; }

    /// <summary>
    /// Creates settings for the given dialog box type with the default icon.
    /// </summary>
    /// <param name="dialogBoxType">The dialog box type.</param>
    /// <returns>The new settings.</returns>
    public static DialogBoxSettings Create(DialogBoxType dialogBoxType)
        => new(dialogBoxType);

    /// <summary>
    /// Creates settings for a question before an action that cannot be undone: Yes/No with a warning icon, the
    /// affirmative button named after the action (<c>Remove</c>, <c>Stop</c>) in the theme's danger color, and No as
    /// the default button (Enter and Escape answer No).
    /// </summary>
    /// <param name="actionText">The text of the affirmative button: the action.</param>
    /// <returns>The new settings; set <see cref="TitleBarText"/> for the title.</returns>
    public static DialogBoxSettings CreateDestructive(string actionText)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(actionText);

        return new DialogBoxSettings(DialogBoxType.YesNo, LogCategoryType.Warning)
        {
            IsDestructive = true,
            AffirmativeButtonText = actionText,

            // The check mark of Yes does not fit an action such as Remove; set an icon that does, if any.
            AffirmativeButtonIcon = null,
        };
    }

    /// <inheritdoc />
    public override string ToString()
        => $"{nameof(Width)}: {Width}, {nameof(Height)}: {Height}, {nameof(AutoHeight)}: {AutoHeight}, {nameof(TitleBarText)}: {TitleBarText}, {nameof(Form)}: ({Form})";

    /// <summary>
    /// Gets a brush of the theme in use now; without a theme (no application), a brush of the fallback color.
    /// </summary>
    private static SolidColorBrush GetThemeBrush(
        string resourceKey,
        Color fallback)
        => ThemeManager.Current.DetectTheme()?.Resources[resourceKey] as SolidColorBrush
           ?? Application.Current?.TryFindResource(resourceKey) as SolidColorBrush
           ?? new SolidColorBrush(fallback);

    private static SolidColorBrush GetPrimaryAccentBrush()
        => ThemeManager.Current.DetectTheme() is { } theme
            ? new SolidColorBrush(theme.PrimaryAccentColor)
            : GetThemeBrush("AtcApps.Brushes.Accent", Colors.DodgerBlue);

    private void SetContentSvgImage()
    {
        switch (dialogBoxType)
        {
            case DialogBoxType.Unknown:
                break;
            case DialogBoxType.Ok:

                var svgImageSource = logCategoryTypeToContentSvgImage switch
                {
                    LogCategoryType.Critical => "/Atc.Wpf.Forms;component/Resources/LogCategoryIcons/error.svg",
                    LogCategoryType.Error => "/Atc.Wpf.Forms;component/Resources/LogCategoryIcons/error.svg",
                    LogCategoryType.Warning => "/Atc.Wpf.Forms;component/Resources/LogCategoryIcons/warning.svg",
                    LogCategoryType.Security => "/Atc.Wpf.Forms;component/Resources/LogCategoryIcons/information.svg",
                    LogCategoryType.Audit => "/Atc.Wpf.Forms;component/Resources/LogCategoryIcons/information.svg",
                    LogCategoryType.Service => "/Atc.Wpf.Forms;component/Resources/LogCategoryIcons/information.svg",
                    LogCategoryType.UI => "/Atc.Wpf.Forms;component/Resources/LogCategoryIcons/information.svg",
                    LogCategoryType.Information => "/Atc.Wpf.Forms;component/Resources/LogCategoryIcons/information.svg",
                    LogCategoryType.Debug => "/Atc.Wpf.Forms;component/Resources/LogCategoryIcons/information.svg",
                    LogCategoryType.Trace => "/Atc.Wpf.Forms;component/Resources/LogCategoryIcons/information.svg",
                    _ => throw new SwitchCaseDefaultException(logCategoryTypeToContentSvgImage),
                };

                ContentSvgImage = new SvgImage
                {
                    Margin = new Thickness(0.0, 0.0, 20.0, 0.0),
                    Width = 32,
                    Height = 32,
                    Source = svgImageSource,
                    OverrideColor = ContentSvgImageColor,
                };
                break;
            case DialogBoxType.OkCancel:
            case DialogBoxType.YesNo:
            case DialogBoxType.YesNoCancel:
                ContentSvgImage = new SvgImage
                {
                    Margin = new Thickness(0.0, 0.0, 20.0, 0.0),
                    Width = 32,
                    Height = 32,
                    Source = "/Atc.Wpf.Controls;component/Resources/Icons/question-mark.svg",
                    OverrideColor = ContentSvgImageColor,
                };
                break;
            default:
                throw new SwitchCaseDefaultException(dialogBoxType);
        }
    }
}