// ReSharper disable ConvertIfStatementToReturnStatement
// ReSharper disable InconsistentNaming
// ReSharper disable InvertIf
// ReSharper disable RedundantJumpStatement
namespace Atc.Wpf.Forms;

[SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK.")]
[SuppressMessage("Globalization", "CA1305:Specify IFormatProvider", Justification = "OK.")]
public partial class LabelTextBox : ILabelTextBox
{
    /// <summary>
    /// Occurs when the <c>Text</c> value changes.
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

    [DependencyProperty(DefaultValue = "")]
    private string charactersNotAllowed;

    [DependencyProperty]
    private string? regexPattern;

    /// <summary>
    /// The options <see cref="RegexPattern"/> is matched with. The default, <see cref="RegexOptions.Multiline"/> and
    /// <see cref="RegexOptions.IgnoreCase"/>, ignores case; set <see cref="RegexOptions.None"/> to check it.
    /// </summary>
    [DependencyProperty(DefaultValue = RegexOptions.Multiline | RegexOptions.IgnoreCase)]
    private RegexOptions regexPatternOptions;

    [DependencyProperty(DefaultValue = true)]
    private bool showClearTextButton;

    [DependencyProperty(DefaultValue = true)]
    private bool triggerOnlyOnLostFocus;

    [DependencyProperty(DefaultValue = TextBoxValidationRuleType.None)]
    private TextBoxValidationRuleType validationFormat;

    [DependencyProperty(
        DefaultValue = "",
        PropertyChangedCallback = nameof(OnTextChanged),
        CoerceValueCallback = nameof(CoerceText),
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal,
        IsAnimationProhibited = true,
        DefaultUpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged)]
    private string text;

    private string textOnFocus = string.Empty;

    /// <summary>
    /// The regular expression is built once per pattern and options, not on every check.
    /// </summary>
    private Regex? cachedRegex;
    private string? cachedRegexPattern;
    private RegexOptions cachedRegexOptions;

    /// <summary>
    /// Occurs when the control loses focus and the text passes validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<string?>>? TextLostFocusValid;

    /// <summary>
    /// Occurs when the control loses focus and the text fails validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<string?>>? TextLostFocusInvalid;

    /// <summary>
    /// Initializes a new instance of the <see cref="LabelTextBox"/> class.
    /// </summary>
    public LabelTextBox()
    {
        InitializeComponent();

        AddHandler(GotFocusEvent, new RoutedEventHandler(OnGotFocus), handledEventsToo: true);
        AddHandler(LostFocusEvent, new RoutedEventHandler(OnLostFocus), handledEventsToo: true);
    }

    /// <inheritdoc />
    public override bool IsValid()
    {
        ValidateText(
            default,
            this,
            isCalledFromLostFocus: false,
            isCalledFromIsValid: true);

        return string.IsNullOrEmpty(ValidationText) && !HasDataErrors;
    }

    private static string GetOnlyUsedNotAllowedCharacters(
        string charactersNotAllowed,
        string text)
    {
        var sb = new StringBuilder();

        foreach (var ch in charactersNotAllowed.Where(ch => text.Contains(ch, StringComparison.OrdinalIgnoreCase)))
        {
            if (sb.Length != 0)
            {
                sb.Append(' ');
            }

            sb.Append(ch);
        }

        return sb.ToString();
    }

    private static object CoerceText(
        DependencyObject d,
        object? value)
    {
        if (value is not null &&
            value.ToString()!.Length == 0)
        {
            var control = (LabelTextBox)d;
            if (!string.IsNullOrEmpty(control.ValidationText) &&
                string.IsNullOrEmpty(control.Text))
            {
                control.ValidationText = string.Empty;
            }
        }

        return value ?? string.Empty;
    }

    private static void OnTextChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (LabelTextBox)d;

        ValidateText(
            e,
            control,
            isCalledFromLostFocus: false,
            isCalledFromIsValid: false);

        var oldValue = e.OldValue is null
            ? string.Empty
            : e.OldValue.ToString();

        control.RaiseEvent(
            new RoutedPropertyChangedEventArgs<string>(
                oldValue!,
                control.Text,
                TextChangedEvent));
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
            isCalledFromLostFocus: true,
            isCalledFromIsValid: false);
    }

    private static void ValidateText(
        DependencyPropertyChangedEventArgs e,
        LabelTextBox control,
        bool isCalledFromLostFocus,
        bool isCalledFromIsValid)
    {
        if (!isCalledFromIsValid &&
            !isCalledFromLostFocus &&
            control.TriggerOnlyOnLostFocus &&
            string.IsNullOrEmpty(control.ValidationText))
        {
            return;
        }

        switch (control.IsMandatory)
        {
            case true when
                string.IsNullOrWhiteSpace(control.Text):
                {
                    if (Atc.Wpf.Theming.Helpers.AtcAppsCommands.IsClearing(control))
                    {
                        control.ValidationText = string.Empty;
                        return;
                    }

                    control.ValidationText = Validations.FieldIsRequired;
                    FireTextLostFocusFireInvalidEventIfNeeded(e, control, isCalledFromLostFocus);
                    return;
                }

            case false when
                string.IsNullOrWhiteSpace(control.Text):
                {
                    control.ValidationText = string.Empty;
                    return;
                }
        }

        if (control.Text.Length < control.MinLength)
        {
            if (Atc.Wpf.Theming.Helpers.AtcAppsCommands.IsClearing(control))
            {
                control.ValidationText = string.Empty;
                return;
            }

            control.ValidationText = string.Format(
                CultureInfo.CurrentUICulture,
                Validations.MinValueFormat1,
                control.MinLength);

            FireTextLostFocusFireInvalidEventIfNeeded(e, control, isCalledFromLostFocus);
            return;
        }

        if (control.Text.Length > control.MaxLength)
        {
            control.ValidationText = string.Format(
                CultureInfo.CurrentUICulture,
                Validations.MaxValueFormat1,
                control.MaxLength);

            FireTextLostFocusFireInvalidEventIfNeeded(e, control, isCalledFromLostFocus);
            return;
        }

        if (!string.IsNullOrEmpty(control.CharactersNotAllowed) &&
            control.CharactersNotAllowed.Any(x => control.Text.Contains(x, StringComparison.OrdinalIgnoreCase)))
        {
            control.ValidationText = string.Format(
                CultureInfo.CurrentUICulture,
                Validations.NotAllowedFormat1,
                GetOnlyUsedNotAllowedCharacters(control.CharactersNotAllowed, control.Text));

            FireTextLostFocusFireInvalidEventIfNeeded(e, control, isCalledFromLostFocus);
            return;
        }

        if (!string.IsNullOrEmpty(control.RegexPattern) &&
            !control.MatchesRegexPattern(control.RegexPattern))
        {
            control.ValidationText = Validations.RegexPatternDontMatch;
            FireTextLostFocusFireInvalidEventIfNeeded(e, control, isCalledFromLostFocus);
            return;
        }

        var (isValid, errorMessage) = TextBoxValidationHelper.Validate(
            control.ValidationFormat,
            control.Text);

        if (isValid)
        {
            control.ValidationText = string.Empty;

            if (isCalledFromLostFocus)
            {
                OnTextLostFocusFireValidEvent(control, e);
            }
        }
        else
        {
            control.ValidationText = errorMessage;
            FireTextLostFocusFireInvalidEventIfNeeded(e, control, isCalledFromLostFocus);
        }
    }

    private static void FireTextLostFocusFireInvalidEventIfNeeded(
        DependencyPropertyChangedEventArgs e,
        LabelTextBox control,
        bool isCalledFromLostFocus)
    {
        if (!isCalledFromLostFocus)
        {
            return;
        }

        OnTextLostFocusFireInvalidEvent(control, e);
    }

    private static void OnTextLostFocusFireValidEvent(
        LabelTextBox control,
        DependencyPropertyChangedEventArgs e)
    {
        var oldValue = e.OldValue is null
            ? string.Empty
            : e.OldValue.ToString();

        var newValue = e.NewValue is null
            ? string.Empty
            : e.NewValue.ToString();

        control.TextLostFocusValid?.Invoke(
            control,
            new ValueChangedEventArgs<string?>(
                control.Identifier,
                oldValue,
                newValue));
    }

    private static void OnTextLostFocusFireInvalidEvent(
        LabelTextBox control,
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

    /// <summary>
    /// Checks the text against <paramref name="pattern"/>. A pattern that isn't a valid regular expression is traced
    /// and passes; a match that takes longer than a second fails.
    /// </summary>
    private bool MatchesRegexPattern(string pattern)
    {
        if (!string.Equals(cachedRegexPattern, pattern, StringComparison.Ordinal) ||
            cachedRegexOptions != RegexPatternOptions)
        {
            cachedRegexPattern = pattern;
            cachedRegexOptions = RegexPatternOptions;

            try
            {
                cachedRegex = new Regex(pattern, RegexPatternOptions, TimeSpan.FromSeconds(1));
            }
            catch (ArgumentException ex)
            {
                cachedRegex = null;
                Trace.TraceWarning($"LabelTextBox '{Identifier}': RegexPattern '{pattern}' is not a valid regular expression and is not checked: {ex.Message}");
            }
        }

        if (cachedRegex is null)
        {
            return true;
        }

        try
        {
            return cachedRegex.IsMatch(Text);
        }
        catch (RegexMatchTimeoutException)
        {
            return false;
        }
    }
}