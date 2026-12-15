// ReSharper disable InconsistentNaming
namespace Atc.Wpf.Forms;

public partial class LabelTimePicker : ILabelTimePicker
{
    [DependencyProperty(
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal,
        PropertyChangedCallback = nameof(OnSelectedTimeChanged))]
    private DateTime? selectedTime;

    /// <summary>
    /// Whether an × in the box clears the date or time. On by default.
    /// </summary>
    [DependencyProperty(DefaultValue = true)]
    private bool showClearTextButton;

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

    [DependencyProperty]
    private bool openClock;

    /// <summary>
    /// Occurs when the <c>Text</c> value changes.
    /// </summary>
    [RoutedEvent(
        RoutingStrategy.Bubble,
        HandlerType = typeof(RoutedPropertyChangedEventHandler<string>))]
    private static readonly RoutedEvent textChanged;

    /// <summary>
    /// Occurs when the entered time is committed and passes validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<DateTime?>>? LostFocusValid;

    /// <summary>
    /// Occurs when the entered time is committed and fails validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<DateTime?>>? LostFocusInvalid;

    private bool isClearingValueFromInvalidText;

    /// <summary>
    /// True while OnSelectedTimeChanged writes the text for the new time: that text is not read back.
    /// </summary>
    private bool isShowingSelectedTime;

    /// <summary>
    /// Initializes a new instance of the <see cref="LabelTimePicker"/> class.
    /// </summary>
    public LabelTimePicker()
    {
        InitializeComponent();

        Loaded += OnLoaded;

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
        var cultureInfo = CustomCulture ?? CultureManager.FormatCulture;

        SetDefaultWatermarkIfNeeded(cultureInfo);
    }

    private void OnFormatCultureChanged(
        object? sender,
        EventArgs e)
    {
        var cultureInfo = CustomCulture ?? CultureManager.FormatCulture;

        SetDefaultWatermarkIfNeeded(cultureInfo);

        if (SelectedTime.HasValue)
        {
            SetCurrentValue(
                TextProperty,
                SelectedTime.Value.ToShortTimeStringUsingSpecificCulture(cultureInfo));
        }
    }

    private void OnTimeTextKeyDown(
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

        var control = VisualTreeHelperEx.FindParent<LabelTimePicker>(parent);
        if (control is null ||
            sender is not TextBox textBox)
        {
            return;
        }

        control.SetCurrentValue(
            TextProperty,
            textBox.Text);

        var dateTime = ValidateText(control);

        UpdateSelectedTime(
            control,
            dateTime);
    }

    private static void OnTextLostFocus(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (LabelTimePicker)d;

        control.RaiseEvent(
            new RoutedPropertyChangedEventArgs<string>(
                e.OldValue as string ?? string.Empty,
                e.NewValue as string ?? string.Empty,
                TextChangedEvent));

        if (control.isShowingSelectedTime)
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

        UpdateSelectedTime(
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
        var shortTime = clockPanelPicker.SelectedDateTime.Value.ToShortTimeStringUsingSpecificCulture(cultureInfo);

        if (shortTime.Equals(
                Text,
                StringComparison.Ordinal))
        {
            return;
        }

        SetCurrentValue(
            TextProperty,
            shortTime);
    }

    private static void OnSelectedTimeChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (LabelTimePicker)d;

        if (control.isClearingValueFromInvalidText)
        {
            return;
        }

        control.isShowingSelectedTime = true;

        try
        {
            if (control.SelectedTime is null)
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
                    control.SelectedTime.Value.ToShortTimeStringUsingSpecificCulture(cultureInfo));
            }
        }
        finally
        {
            control.isShowingSelectedTime = false;
        }
    }

    private static void UpdateSelectedTime(
        LabelTimePicker control,
        DateTime? dateTime)
    {
        if (control.SelectedTime == dateTime)
        {
            return;
        }

        if (dateTime is not null &&
            string.IsNullOrEmpty(control.ValidationText))
        {
            control.SelectedTime = dateTime;
        }
        else
        {
            // The text didn't parse: clear the value but keep what the user typed, so they can correct it.
            control.isClearingValueFromInvalidText = true;

            try
            {
                control.SelectedTime = null;
            }
            finally
            {
                control.isClearingValueFromInvalidText = false;
            }
        }
    }

    private static DateTime? ValidateText(
        DependencyPropertyChangedEventArgs e,
        LabelTimePicker control,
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

    private static DateTime? ValidateText(LabelTimePicker control)
    {
        var isTimeEmpty = string.IsNullOrWhiteSpace(control.Text);

        if (control.IsMandatory)
        {
            if (isTimeEmpty)
            {
                control.ValidationText = Validations.FieldIsRequired;
                return null;
            }
        }
        else
        {
            if (isTimeEmpty)
            {
                control.ValidationText = string.Empty;
                return null;
            }
        }

        var cultureInfo = control.CustomCulture ?? CultureManager.FormatCulture;

        if (DateTimeHelper.TryParseShortTimeUsingSpecificCulture(
                control.Text,
                cultureInfo,
                out var dateTime))
        {
            control.ValidationText = string.Empty;
            return dateTime;
        }

        control.ValidationText = Validations.InvalidTime;

        return null;
    }

    private static void OnLostFocusFireValidEvent(
        LabelTimePicker control,
        DependencyPropertyChangedEventArgs e)
        => DateTimePickerEventHelper.FireLostFocusValidEvent(
            control,
            e,
            control.CustomCulture,
            DateTimeHelper.TryParseShortTimeUsingSpecificCulture,
            control.LostFocusValid);

    private static void OnLostFocusFireInvalidEvent(
        LabelTimePicker control,
        DependencyPropertyChangedEventArgs e)
        => DateTimePickerEventHelper.FireLostFocusInvalidEvent(
            control,
            e,
            control.CustomCulture,
            DateTimeHelper.TryParseShortTimeUsingSpecificCulture,
            control.LostFocusInvalid);

    private static object CoerceText(
        DependencyObject d,
        object? value)
        => DateTimePickerEventHelper.CoerceText(value);

    private void SetDefaultWatermarkIfNeeded(CultureInfo cultureInfo)
    {
        if (string.IsNullOrEmpty(WatermarkText) ||
            WatermarkText.Contains(
                ':',
                StringComparison.Ordinal) ||
            WatermarkText.Contains(
                '.',
                StringComparison.Ordinal))
        {
            WatermarkText = cultureInfo.DateTimeFormat.ShortTimePattern;
        }
    }
}