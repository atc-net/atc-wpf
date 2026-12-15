// ReSharper disable InvertIf
// ReSharper disable ConvertIfStatementToSwitchStatement
namespace Atc.Wpf.Forms;

public partial class LabelDateTimePicker : ILabelDateTimePicker
{
    [DependencyProperty(DefaultValue = "DateTime.Now")]
    private DateTime displayDate;

    /// <summary>
    /// Whether an × in the box clears the date or time. On by default.
    /// </summary>
    [DependencyProperty(DefaultValue = true)]
    private bool showClearTextButton;

    [DependencyProperty]
    private DateTime? displayDateStart;

    [DependencyProperty]
    private DateTime? displayDateEnd;

    [DependencyProperty(DefaultValue = DayOfWeek.Monday)]
    private DayOfWeek firstDayOfWeek;

    [DependencyProperty(DefaultValue = true)]
    private bool isTodayHighlighted;

    [DependencyProperty(
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal,
        PropertyChangedCallback = nameof(OnSelectedDateChanged))]
    private DateTime? selectedDate;

    [DependencyProperty(DefaultValue = DatePickerFormat.Short)]
    private DatePickerFormat selectedDateFormat;

    [DependencyProperty]
    private CultureInfo? customCulture;

    [DependencyProperty(
        DefaultValue = "",
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal,
        PropertyChangedCallback = nameof(OnTextLostFocus),
        CoerceValueCallback = nameof(CoerceText),
        IsAnimationProhibited = true,
        DefaultUpdateSourceTrigger = UpdateSourceTrigger.LostFocus)]
    private string textDate;

    [DependencyProperty(
        DefaultValue = "",
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal,
        PropertyChangedCallback = nameof(OnTextLostFocus),
        CoerceValueCallback = nameof(CoerceText),
        IsAnimationProhibited = true,
        DefaultUpdateSourceTrigger = UpdateSourceTrigger.LostFocus)]
    private string textTime;

    [DependencyProperty(DefaultValue = "")]
    private string watermarkDateText;

    [DependencyProperty(DefaultValue = "")]
    private string watermarkTimeText;

    [DependencyProperty(DefaultValue = TextAlignment.Left)]
    private TextAlignment watermarkAlignment;

    [DependencyProperty(DefaultValue = TextTrimming.None)]
    private TextTrimming watermarkTrimming;

    [DependencyProperty(DefaultValue = false)]
    private bool openCalender;

    [DependencyProperty(DefaultValue = false)]
    private bool openClock;

    /// <summary>
    /// Occurs when the entered date and time is committed and passes validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<DateTime?>>? LostFocusValid;

    /// <summary>
    /// Occurs when the entered date and time is committed and fails validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<DateTime?>>? LostFocusInvalid;

    private string? themeNameWhenUnloaded;

    private bool isClearingValueFromInvalidText;

    /// <summary>
    /// True while OnSelectedDateChanged writes the texts for the new date and time: those texts are not read back.
    /// </summary>
    private bool isShowingSelectedDate;
    private bool isReformattingTexts;

    /// <summary>
    /// Initializes a new instance of the <see cref="LabelDateTimePicker"/> class.
    /// </summary>
    public LabelDateTimePicker()
    {
        InitializeComponent();

        Loaded += OnLoaded;
        Unloaded += OnUnloaded;

        // Dates and times are shown, read and checked in the format culture, which can change without the language,
        // and the language without it.
        CultureManager.FormatCultureChanged += OnFormatCultureChanged;
    }

    /// <inheritdoc />
    public override bool IsValid()
    {
        ValidateText(this);
        return string.IsNullOrEmpty(ValidationText) && !HasDataErrors;
    }

    private void OnLoaded(
        object sender,
        RoutedEventArgs e)
    {
        // ThemeManager is process-wide: only listen while in the visual tree, otherwise it keeps this control alive.
        ThemeManager.Current.ThemeChanged -= OnThemeChanged;
        ThemeManager.Current.ThemeChanged += OnThemeChanged;

        // Catch up on a theme change that happened while this control was unloaded (e.g. in a hidden tab).
        var currentTheme = ThemeManager.Current.DetectTheme();
        if (themeNameWhenUnloaded is not null &&
            currentTheme is not null &&
            !string.Equals(currentTheme.Name, themeNameWhenUnloaded, StringComparison.Ordinal))
        {
            ApplyAccentColorToIcons();
        }

        themeNameWhenUnloaded = null;

        SetDefaultWatermarkIfNeeded(CustomCulture ?? CultureManager.FormatCulture);
    }

    private void OnUnloaded(
        object sender,
        RoutedEventArgs e)
    {
        themeNameWhenUnloaded = ThemeManager.Current.DetectTheme()?.Name;
        ThemeManager.Current.ThemeChanged -= OnThemeChanged;
    }

    private void OnFormatCultureChanged(
        object? sender,
        EventArgs e)
    {
        var cultureInfo = CustomCulture ?? CultureManager.FormatCulture;

        SetDefaultWatermarkIfNeeded(cultureInfo);

        if (SelectedDate is not { } selected)
        {
            return;
        }

        // Both texts in the new culture before either is read: the new date text with the old time text would not
        // parse, and would clear the selected date.
        isReformattingTexts = true;

        try
        {
            SetCurrentValue(
                TextDateProperty,
                DateTimeTextBoxHelper.GetSelectedDateAsText(
                    selected,
                    SelectedDateFormat,
                    cultureInfo));
            SetCurrentValue(
                TextTimeProperty,
                selected.ToShortTimeStringUsingSpecificCulture(cultureInfo));
        }
        finally
        {
            isReformattingTexts = false;
        }
    }

    private void OnThemeChanged(
        object? sender,
        ThemeChangedEventArgs e)
        => ApplyAccentColorToIcons();

    private void ApplyAccentColorToIcons()
    {
        var datePickerImages = this.FindChildren<SvgImage>();
        foreach (var datePickerImage in datePickerImages)
        {
            datePickerImage.OverrideColor = (Color)FindResource("AtcApps.Colors.Accent");
            datePickerImage.ReRenderSvg();
        }
    }

    private void OnDateTextKeyDown(
        object sender,
        KeyEventArgs e)
        => CommonKeyDownHandler(
            sender,
            e,
            (control, textBox) => control.SetCurrentValue(
                TextDateProperty,
                textBox.Text));

    private void OnTimeTextKeyDown(
        object sender,
        KeyEventArgs e)
        => CommonKeyDownHandler(
            sender,
            e,
            (control, textBox) => control.SetCurrentValue(
                TextTimeProperty,
                textBox.Text));

    private static void OnTextLostFocus(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (LabelDateTimePicker)d;

        if (control.isReformattingTexts ||
            control.isShowingSelectedDate)
        {
            return;
        }

        // The clear button of the date or the time clears both.
        if (Atc.Wpf.Theming.Helpers.AtcAppsCommands.IsClearing(control))
        {
            control.SetCurrentValue(
                TextDateProperty,
                string.Empty);
            control.SetCurrentValue(
                TextTimeProperty,
                string.Empty);
        }

        var dateTime = ValidateText(
            e,
            control,
            raiseEvents: true);

        UpdateSelectedDate(
            control,
            dateTime);
    }

    private void OnClockPanelPickerSelectedClockChanged(
        object? sender,
        RoutedEventArgs e)
    {
        var clockPanelPicker = (ClockPanelPicker)sender!;

        if (!clockPanelPicker.SelectedDateTime.HasValue)
        {
            return;
        }

        var cultureInfo = CustomCulture ?? CultureManager.FormatCulture;
        var shortTime = clockPanelPicker
            .SelectedDateTime
            .Value
            .ToShortTimeStringUsingSpecificCulture(cultureInfo);

        if (shortTime.Equals(
                TextTime,
                StringComparison.Ordinal))
        {
            return;
        }

        SetCurrentValue(
            TextTimeProperty,
            shortTime);
    }

    private static void OnSelectedDateChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (LabelDateTimePicker)d;

        if (control.isClearingValueFromInvalidText)
        {
            return;
        }

        control.isShowingSelectedDate = true;

        try
        {
            if (control.SelectedDate is null)
            {
                control.SetCurrentValue(
                    TextDateProperty,
                    string.Empty);
                control.SetCurrentValue(
                    TextTimeProperty,
                    string.Empty);
            }
            else
            {
                var cultureInfo = control.CustomCulture ?? CultureManager.FormatCulture;

                control.SetCurrentValue(
                    TextDateProperty,
                    DateTimeTextBoxHelper.GetSelectedDateAsText(
                        control.SelectedDate.Value,
                        control.SelectedDateFormat,
                        cultureInfo));

                control.SetCurrentValue(
                    TextTimeProperty,
                    control.SelectedDate
                        .Value
                        .ToShortTimeStringUsingSpecificCulture(cultureInfo));
            }
        }
        finally
        {
            control.isShowingSelectedDate = false;
        }
    }

    private static void CommonKeyDownHandler(
        object sender,
        KeyEventArgs e,
        Action<LabelDateTimePicker, TextBox> updatePropertyAction)
    {
        if (e.Key != Key.Enter)
        {
            return;
        }

        if (sender is not DependencyObject parent)
        {
            return;
        }

        var control = VisualTreeHelperEx.FindParent<LabelDateTimePicker>(parent);
        if (control is null ||
            sender is not TextBox textBox)
        {
            return;
        }

        updatePropertyAction(
            control,
            textBox);

        var dateTime = ValidateText(control);

        UpdateSelectedDate(
            control,
            dateTime);
    }

    private static void UpdateSelectedDate(
        LabelDateTimePicker control,
        DateTime? dateTime)
    {
        if (control.SelectedDate == dateTime)
        {
            return;
        }

        if (dateTime is not null &&
            string.IsNullOrEmpty(control.ValidationText))
        {
            control.SelectedDate = dateTime;
        }
        else
        {
            // The text didn't parse: clear the value but keep what the user typed, so they can correct it.
            control.isClearingValueFromInvalidText = true;

            try
            {
                control.SelectedDate = null;
            }
            finally
            {
                control.isClearingValueFromInvalidText = false;
            }
        }
    }

    private static DateTime? ValidateText(
        DependencyPropertyChangedEventArgs e,
        LabelDateTimePicker control,
        bool raiseEvents)
    {
        var dateTime = ValidateText(control);

        if (raiseEvents)
        {
            if (string.IsNullOrEmpty(control.ValidationText))
            {
                OnLostFocusFireValidEvent(
                    control,
                    e);
            }
            else
            {
                OnLostFocusFireInvalidEvent(
                    control,
                    e);
            }
        }

        return dateTime;
    }

    [SuppressMessage("Globalization", "CA1305:Specify IFormatProvider", Justification = "OK.")]
    private static DateTime? ValidateText(LabelDateTimePicker control)
    {
        var isDateEmpty = string.IsNullOrWhiteSpace(control.TextDate);
        var isTimeEmpty = string.IsNullOrWhiteSpace(control.TextTime);

        if (control.IsMandatory)
        {
            if (isDateEmpty || isTimeEmpty)
            {
                control.ValidationText = Validations.FieldIsRequired;
                return null;
            }
        }
        else
        {
            if (isDateEmpty && isTimeEmpty)
            {
                control.ValidationText = string.Empty;
                return null;
            }
        }

        var cultureInfo = control.CustomCulture ?? CultureManager.FormatCulture;

        if (DateTimeTextBoxHelper.TryParseUsingSpecificCulture(
                control.TextDate,
                control.TextTime,
                cultureInfo,
                out var dateTime))
        {
            control.ValidationText = string.Empty;
            return dateTime;
        }

        control.ValidationText = control.SelectedDateFormat == DatePickerFormat.Short
            ? string.Format(
                CultureInfo.CurrentUICulture,
                Validations.InvalidDate2,
                cultureInfo.DateTimeFormat.ShortDatePattern,
                cultureInfo.DateTimeFormat.ShortTimePattern)
            : string.Format(
                CultureInfo.CurrentUICulture,
                Validations.InvalidDate2,
                cultureInfo.DateTimeFormat.LongDatePattern,
                cultureInfo.DateTimeFormat.ShortTimePattern);

        return null;
    }

    private static void OnLostFocusFireValidEvent(
        LabelDateTimePicker control,
        DependencyPropertyChangedEventArgs e)
        => DateTimePickerEventHelper.FireLostFocusValidEvent(
            control,
            e,
            control.CustomCulture,
            GetDateAndTimeParser(control, e),
            control.LostFocusValid);

    private static void OnLostFocusFireInvalidEvent(
        LabelDateTimePicker control,
        DependencyPropertyChangedEventArgs e)
        => DateTimePickerEventHelper.FireLostFocusInvalidEvent(
            control,
            e,
            control.CustomCulture,
            GetDateAndTimeParser(control, e),
            control.LostFocusInvalid);

    /// <summary>
    /// Gets a parser for the old/new text of the changed part (date or time) that combines it with
    /// the current text of the other part, so the event reports the full date and time.
    /// </summary>
    private static DateTimePickerEventHelper.TryParseDateTime GetDateAndTimeParser(
        LabelDateTimePicker control,
        DependencyPropertyChangedEventArgs e)
    {
        var isTimeChanged = e.Property == TextTimeProperty;
        return (string value, CultureInfo culture, out DateTime result) =>
            DateTimeTextBoxHelper.TryParseUsingSpecificCulture(
                isTimeChanged ? control.TextDate : value,
                isTimeChanged ? value : control.TextTime,
                culture,
                out result);
    }

    private static object CoerceText(
        DependencyObject d,
        object? value)
        => DateTimePickerEventHelper.CoerceText(value);

    private void SetDefaultWatermarkIfNeeded(CultureInfo cultureInfo)
    {
        if (string.IsNullOrEmpty(WatermarkDateText) ||
            WatermarkDateText.Contains(
                '/',
                StringComparison.Ordinal) ||
            WatermarkDateText.Contains(
                '.',
                StringComparison.Ordinal) ||
            WatermarkDateText.Contains(
                ',',
                StringComparison.Ordinal))
        {
            WatermarkDateText = SelectedDateFormat == DatePickerFormat.Short
                ? cultureInfo.DateTimeFormat.ShortDatePattern
                : cultureInfo.DateTimeFormat.LongDatePattern;
        }

        if (string.IsNullOrEmpty(WatermarkTimeText) ||
            WatermarkTimeText.Contains(
                ':',
                StringComparison.Ordinal) ||
            WatermarkTimeText.Contains(
                '.',
                StringComparison.Ordinal))
        {
            WatermarkTimeText = cultureInfo.DateTimeFormat.ShortTimePattern;
        }
    }
}