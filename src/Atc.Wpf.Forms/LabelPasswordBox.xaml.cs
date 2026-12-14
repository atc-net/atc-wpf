namespace Atc.Wpf.Forms;

public partial class LabelPasswordBox : ILabelPasswordBox
{
    /// <summary>
    /// Occurs when the password text changes.
    /// </summary>
    [RoutedEvent(
        RoutingStrategy.Bubble,
        HandlerType = typeof(RoutedPropertyChangedEventHandler<string>))]
    private static readonly RoutedEvent textChanged;

    [DependencyProperty(DefaultValue = "")]
    private string watermarkText;

    [DependencyProperty(DefaultValue = TextAlignment.Left)]
    private TextAlignment watermarkAlignment;

    [DependencyProperty(DefaultValue = TextTrimming.None)]
    private TextTrimming watermarkTrimming;

    [DependencyProperty(DefaultValue = 100)]
    private uint maxLength;

    [DependencyProperty(DefaultValue = 0)]
    private uint minLength;

    [DependencyProperty(DefaultValue = true)]
    private bool showClearTextButton;

    /// <summary>
    /// The rule the password must meet, e.g. <see cref="TextBoxValidationRuleType.PasswordStrong"/>; checked when the
    /// field is left and by <see cref="IsValid"/>. <see cref="TextBoxValidationRuleType.None"/> by default.
    /// </summary>
    [DependencyProperty(DefaultValue = TextBoxValidationRuleType.None)]
    private TextBoxValidationRuleType validationFormat;

    /// <summary>
    /// The password. It is validated when the field is left (raising <see cref="TextLostFocusValid"/> or
    /// <see cref="TextLostFocusInvalid"/>) and by <see cref="IsValid"/>; while typing, an error already shown is only
    /// checked again, so it goes away once the password is right. It is not kept in a navigation journal.
    /// </summary>
    [DependencyProperty(
        DefaultValue = "",
        PropertyChangedCallback = nameof(OnTextPropertyChanged),
        CoerceValueCallback = nameof(CoerceText),
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        IsAnimationProhibited = true,
        DefaultUpdateSourceTrigger = UpdateSourceTrigger.LostFocus)]
    private string text;

    private string textOnFocus = string.Empty;

    /// <summary>
    /// Occurs when the field is left and the password passes validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<string?>>? TextLostFocusValid;

    /// <summary>
    /// Occurs when the field is left and the password fails validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<string?>>? TextLostFocusInvalid;

    /// <summary>
    /// Initializes a new instance of the <see cref="LabelPasswordBox"/> class.
    /// </summary>
    public LabelPasswordBox()
    {
        InitializeComponent();

        AddHandler(GotFocusEvent, new RoutedEventHandler(OnGotFocus), handledEventsToo: true);
        AddHandler(LostFocusEvent, new RoutedEventHandler(OnLostFocus), handledEventsToo: true);
    }

    /// <inheritdoc />
    public override bool IsValid()
    {
        ValidateText(default, this, raiseEvents: false);
        return string.IsNullOrEmpty(ValidationText) && !HasDataErrors;
    }

    private static object CoerceText(
        DependencyObject d,
        object? value)
        => value ?? string.Empty;

    private void OnTextChanged(
        object sender,
        RoutedEventArgs e)
    {
        var control = (PasswordBox)sender;

        Text = control.Password;

        RaiseEvent(new RoutedPropertyChangedEventArgs<string>(string.Empty, control.Password, TextChangedEvent));
    }

    private static void OnTextPropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (LabelPasswordBox)d;

        // Validating per key would show "too short" after the first character: only an error already shown is
        // checked again, so it goes away once the password is right.
        if (!string.IsNullOrEmpty(control.ValidationText))
        {
            ValidateText(e, control, raiseEvents: false);
        }
    }

    private void OnGotFocus(
        object sender,
        RoutedEventArgs e)
        => textOnFocus = Text;

    private void OnLostFocus(
        object sender,
        RoutedEventArgs e)
    {
        var oldText = textOnFocus;
        textOnFocus = Text;

        ValidateText(
            new DependencyPropertyChangedEventArgs(TextProperty, oldText, Text),
            this,
            raiseEvents: true);
    }

    [SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK.")]
    [SuppressMessage("Globalization", "CA1305:Specify IFormatProvider", Justification = "OK.")]
    private static void ValidateText(
        DependencyPropertyChangedEventArgs e,
        LabelPasswordBox control,
        bool raiseEvents)
    {
        if (control.IsMandatory &&
            string.IsNullOrWhiteSpace(control.Text))
        {
            control.ValidationText = Validations.FieldIsRequired;

            if (raiseEvents)
            {
                OnTextLostFocusFireInvalidEvent(control, e);
            }

            return;
        }

        if (control.Text.Length < control.MinLength)
        {
            control.ValidationText = string.Format(
                CultureInfo.CurrentUICulture,
                Validations.MinValueFormat1,
                control.MinLength);

            if (raiseEvents)
            {
                OnTextLostFocusFireInvalidEvent(control, e);
            }

            return;
        }

        if (control.Text.Length > control.MaxLength)
        {
            control.ValidationText = string.Format(
                CultureInfo.CurrentUICulture,
                Validations.MaxValueFormat1,
                control.MaxLength);

            if (raiseEvents)
            {
                OnTextLostFocusFireInvalidEvent(control, e);
            }

            return;
        }

        if (control.Text.Length > 0)
        {
            var (isValid, errorMessage) = TextBoxValidationHelper.Validate(
                control.ValidationFormat,
                control.Text);

            if (!isValid)
            {
                control.ValidationText = errorMessage;

                if (raiseEvents)
                {
                    OnTextLostFocusFireInvalidEvent(control, e);
                }

                return;
            }
        }

        control.ValidationText = string.Empty;

        if (raiseEvents)
        {
            OnTextLostFocusFireValidEvent(control, e);
        }
    }

    private static void OnTextLostFocusFireValidEvent(
        LabelPasswordBox control,
        DependencyPropertyChangedEventArgs e)
    {
        var newValue = e.NewValue is null
            ? string.Empty
            : e.NewValue.ToString();

        control.TextLostFocusValid?.Invoke(
            control,
            new ValueChangedEventArgs<string?>(
                control.Identifier,
                oldValue: null,
                newValue));
    }

    private static void OnTextLostFocusFireInvalidEvent(
        LabelPasswordBox control,
        DependencyPropertyChangedEventArgs e)
    {
        var oldValue = e.OldValue is null
            ? string.Empty
            : e.OldValue.ToString();

        var newValue = e.NewValue is null
            ? string.Empty
            : e.NewValue.ToString();

        control.TextLostFocusInvalid?.Invoke(
            control,
            new ValueChangedEventArgs<string?>(
                control.Identifier,
                oldValue,
                newValue));
    }
}