// ReSharper disable ConvertIfStatementToSwitchStatement
// ReSharper disable InconsistentNaming
// ReSharper disable InvertIf
namespace Atc.Wpf.Forms;

public partial class LabelDatePicker : ILabelDatePicker
{
    /// <summary>
    /// Occurs when the <c>Text</c> value changes.
    /// </summary>
    [RoutedEvent(
        RoutingStrategy.Bubble,
        HandlerType = typeof(RoutedPropertyChangedEventHandler<string>))]
    private static readonly RoutedEvent textChanged;

    /// <summary>
    /// Whether an × in the box clears the date or time. On by default.
    /// </summary>
    [DependencyProperty(DefaultValue = true)]
    private bool showClearTextButton;

    [DependencyProperty(DefaultValue = "DateTime.Now")]
    private DateTime displayDate;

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
    private string text;

    [DependencyProperty(DefaultValue = "")]
    private string watermarkText;

    [DependencyProperty(DefaultValue = TextAlignment.Left)]
    private TextAlignment watermarkAlignment;

    [DependencyProperty(DefaultValue = TextTrimming.None)]
    private TextTrimming watermarkTrimming;

    [DependencyProperty(DefaultValue = false)]
    private bool openCalender;

    /// <summary>
    /// Occurs when the entered date is committed and passes validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<DateTime?>>? LostFocusValid;

    /// <summary>
    /// Occurs when the entered date is committed and fails validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<DateTime?>>? LostFocusInvalid;

    private string? themeNameWhenUnloaded;

    private bool isClearingValueFromInvalidText;

    /// <summary>
    /// True while OnSelectedDateChanged writes the text for the new date: that text is not read back.
    /// </summary>
    private bool isShowingSelectedDate;

    /// <summary>
    /// Initializes a new instance of the <see cref="LabelDatePicker"/> class.
    /// </summary>
    public LabelDatePicker()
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

        var cultureInfo = CustomCulture ?? CultureManager.FormatCulture;

        SetDefaultWatermarkIfNeeded(cultureInfo);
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

        if (SelectedDate.HasValue)
        {
            SetCurrentValue(
                TextProperty,
                DateTimeTextBoxHelper.GetSelectedDateAsText(
                    SelectedDate.Value,
                    SelectedDateFormat,
                    cultureInfo));
        }
    }

    private void OnThemeChanged(
        object? sender,
        ThemeChangedEventArgs e)
        => ApplyAccentColorToIcons();

    private void ApplyAccentColorToIcons()
    {
        var datePickerImage = this.FindChild<SvgImage>()!;
        datePickerImage.OverrideColor = (Color)FindResource("AtcApps.Colors.Accent");
        datePickerImage.ReRenderSvg();
    }

    private void OnDateTextKeyDown(
        object sender,
        KeyEventArgs e)
    {
        if (e.Key != Key.Enter)
        {
            return;
        }

        if (sender is not DependencyObject parent)
        {
            return;
        }

        var control = VisualTreeHelperEx.FindParent<LabelDatePicker>(parent);
        if (control is null ||
            sender is not TextBox textBox)
        {
            return;
        }

        control.SetCurrentValue(
            TextProperty,
            textBox.Text);

        var dateTime = ValidateText(control);

        UpdateSelectedDate(
            control,
            dateTime);
    }

    private static void OnTextLostFocus(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (LabelDatePicker)d;

        control.RaiseEvent(
            new RoutedPropertyChangedEventArgs<string>(
                e.OldValue as string ?? string.Empty,
                e.NewValue as string ?? string.Empty,
                TextChangedEvent));

        if (control.isShowingSelectedDate)
        {
            return;
        }

        if (Atc.Wpf.Theming.Helpers.AtcAppsCommands.IsClearing(control))
        {
            control.SetCurrentValue(
                TextProperty,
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

    private static void OnSelectedDateChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (LabelDatePicker)d;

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
                    TextProperty,
                    string.Empty);
            }
            else
            {
                var cultureInfo = control.CustomCulture ?? CultureManager.FormatCulture;

                control.SetCurrentValue(
                    TextProperty,
                    DateTimeTextBoxHelper.GetSelectedDateAsText(
                        control.SelectedDate.Value,
                        control.SelectedDateFormat,
                        cultureInfo));
            }
        }
        finally
        {
            control.isShowingSelectedDate = false;
        }
    }

    private static void UpdateSelectedDate(
        LabelDatePicker control,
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
        LabelDatePicker control,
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
    private static DateTime? ValidateText(LabelDatePicker control)
    {
        var isDateEmpty = string.IsNullOrWhiteSpace(control.Text);

        if (control.IsMandatory)
        {
            if (isDateEmpty)
            {
                control.ValidationText = Validations.FieldIsRequired;
                return null;
            }
        }
        else
        {
            if (isDateEmpty)
            {
                control.ValidationText = string.Empty;
                return null;
            }
        }

        var cultureInfo = control.CustomCulture ?? CultureManager.FormatCulture;

        if (DateTimeTextBoxHelper.TryParseUsingSpecificCulture(
                control.SelectedDateFormat,
                control.Text,
                cultureInfo,
                out var dateTime))
        {
            control.ValidationText = string.Empty;
            return dateTime;
        }

        control.ValidationText = control.SelectedDateFormat == DatePickerFormat.Short
            ? string.Format(
                CultureInfo.CurrentUICulture,
                Validations.InvalidDate1,
                cultureInfo.DateTimeFormat.ShortDatePattern)
            : string.Format(
                CultureInfo.CurrentUICulture,
                Validations.InvalidDate1,
                cultureInfo.DateTimeFormat.LongDatePattern);

        return null;
    }

    private static void OnLostFocusFireValidEvent(
        LabelDatePicker control,
        DependencyPropertyChangedEventArgs e)
        => DateTimePickerEventHelper.FireLostFocusValidEvent(
            control,
            e,
            control.CustomCulture,
            (string value, CultureInfo culture, out DateTime result) =>
                DateTimeTextBoxHelper.TryParseUsingSpecificCulture(
                    control.SelectedDateFormat,
                    value,
                    culture,
                    out result),
            control.LostFocusValid);

    private static void OnLostFocusFireInvalidEvent(
        LabelDatePicker control,
        DependencyPropertyChangedEventArgs e)
        => DateTimePickerEventHelper.FireLostFocusInvalidEvent(
            control,
            e,
            control.CustomCulture,
            (string value, CultureInfo culture, out DateTime result) =>
                DateTimeTextBoxHelper.TryParseUsingSpecificCulture(
                    control.SelectedDateFormat,
                    value,
                    culture,
                    out result),
            control.LostFocusInvalid);

    private static object CoerceText(
        DependencyObject d,
        object? value)
        => DateTimePickerEventHelper.CoerceText(value);

    private void SetDefaultWatermarkIfNeeded(CultureInfo cultureInfo)
    {
        if (string.IsNullOrEmpty(WatermarkText) ||
            WatermarkText.Contains(
                '/',
                StringComparison.Ordinal) ||
            WatermarkText.Contains(
                '.',
                StringComparison.Ordinal) ||
            WatermarkText.Contains(
                ',',
                StringComparison.Ordinal))
        {
            WatermarkText = SelectedDateFormat == DatePickerFormat.Short
                ? cultureInfo.DateTimeFormat.ShortDatePattern
                : cultureInfo.DateTimeFormat.LongDatePattern;
        }
    }
}