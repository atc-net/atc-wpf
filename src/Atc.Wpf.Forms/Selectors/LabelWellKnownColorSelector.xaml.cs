// ReSharper disable CheckNamespace
namespace Atc.Wpf.Forms;

[SuppressMessage("Globalization", "CA1305:Specify IFormatProvider", Justification = "OK.")]
public partial class LabelWellKnownColorSelector : ILabelWellKnownColorSelector
{
    private bool isFirstOnSelectedKeyLostFocus;

    /// <summary>
    /// Whether an × in the drop-down clears the selected color (a mandatory field then shows its validation message). Off by
    /// default.
    /// </summary>
    [DependencyProperty(DefaultValue = false)]
    private bool showClearTextButton;
    private string? lastSelectedKey;

    [DependencyProperty(DefaultValue = DropDownFirstItemType.None)]
    private DropDownFirstItemType dropDownFirstItemType;

    [DependencyProperty(DefaultValue = RenderColorIndicatorType.Square)]
    private RenderColorIndicatorType renderColorIndicatorType;

    [DependencyProperty(DefaultValue = false)]
    private bool showHexCode;

    [DependencyProperty(DefaultValue = false)]
    private bool useOnlyBasicColors;

    [DependencyProperty(DefaultValue = "")]
    private string defaultColorName;

    [DependencyProperty(
        DefaultValue = "",
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal,
        PropertyChangedCallback = nameof(OnSelectedKeyLostFocus),
        IsAnimationProhibited = true,
        DefaultUpdateSourceTrigger = UpdateSourceTrigger.LostFocus)]
    private string selectedKey;

    /// <summary>
    /// Occurs when the selected color changes and passes validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<string?>>? SelectorChanged;

    /// <summary>
    /// Occurs when the selected color changes and fails validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<string?>>? SelectorLostFocusInvalid;

    /// <summary>
    /// Occurs when the selection loses focus and passes validation; the counterpart of <see cref="SelectorLostFocusInvalid"/>.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<string?>>? SelectorLostFocusValid;

    /// <summary>
    /// Initializes a new instance of the <see cref="LabelWellKnownColorSelector"/> class.
    /// </summary>
    public LabelWellKnownColorSelector()
    {
        InitializeComponent();

        isFirstOnSelectedKeyLostFocus = true;

        if (string.IsNullOrEmpty(LabelText))
        {
            LabelText = Word.Color;
        }

        CultureManager.UiCultureChanged += OnUiCultureChanged;
    }

    /// <inheritdoc />
    public override bool IsValid()
    {
        var validateKey = SelectedKey;
        if (string.IsNullOrEmpty(validateKey))
        {
            validateKey = this.FindChild<WellKnownColorSelector>()?.SelectedKey ?? string.Empty;
        }

        ValidateValue(default, this, validateKey, raiseEvents: false);
        return string.IsNullOrEmpty(ValidationText) && !HasDataErrors;
    }

    private static void ValidateValue(
        DependencyPropertyChangedEventArgs e,
        LabelWellKnownColorSelector control,
        string? selectedKey,
        bool raiseEvents)
    {
        if (control.IsMandatory)
        {
            if (string.IsNullOrWhiteSpace(selectedKey))
            {
                control.ValidationText = Validations.FieldIsRequired;

                if (raiseEvents)
                {
                    OnSelectorLostFocusFireInvalidEvent(control, e);
                }

                return;
            }

            if (selectedKey == ((int)control.DropDownFirstItemType).ToString(GlobalizationConstants.EnglishCultureInfo))
            {
                control.ValidationText = string.Format(
                    CultureInfo.CurrentUICulture,
                    Validations.PleaseSelect1,
                    Wpf.Resources.ColorNames._Color.ToLower(Thread.CurrentThread.CurrentUICulture));

                if (raiseEvents)
                {
                    OnSelectorLostFocusFireInvalidEvent(control, e);
                }

                return;
            }
        }

        control.ValidationText = string.Empty;

        if (!raiseEvents)
        {
            return;
        }

        control.SelectorChanged?.Invoke(
            control,
            new ValueChangedEventArgs<string?>(
                control.Identifier,
                e.OldValue?.ToString(),
                selectedKey));

        control.SelectorLostFocusValid?.Invoke(
            control,
            new ValueChangedEventArgs<string?>(
                control.Identifier,
                e.OldValue?.ToString(),
                selectedKey));
    }

    private void OnUiCultureChanged(
        object? sender,
        UiCultureEventArgs e)
    {
        var oldTranslation = Word.ResourceManager.GetString(nameof(Word.Color), e.OldCulture);
        if (oldTranslation is not null && oldTranslation.Equals(LabelText, StringComparison.Ordinal))
        {
            LabelText = Word.Color;
        }
    }

    private static void OnSelectedKeyLostFocus(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (LabelWellKnownColorSelector)d;

        if (control.SelectedKey is null ||
            control.SelectedKey == control.lastSelectedKey)
        {
            return;
        }

        control.lastSelectedKey = control.SelectedKey;

        if (control.isFirstOnSelectedKeyLostFocus)
        {
            control.isFirstOnSelectedKeyLostFocus = false;
            return;
        }

        ValidateValue(e, control, control.SelectedKey, raiseEvents: true);
    }

    private void OnSelectorChanged(
        object? sender,
        ValueChangedEventArgs<string?> e)
    {
        Debug.WriteLine($"LabelWellKnownColorSelector - Change to: {e.NewValue}");
        ValidateValue(default, this, e.NewValue, raiseEvents: false);
    }

    private static void OnSelectorLostFocusFireInvalidEvent(
        LabelWellKnownColorSelector control,
        DependencyPropertyChangedEventArgs e)
    {
        var oldValue = e.OldValue is null
            ? string.Empty
            : e.OldValue.ToString();

        var newValue = e.NewValue is null
            ? string.Empty
            : e.NewValue.ToString();

        control.SelectorLostFocusInvalid?.Invoke(
            control,
            new ValueChangedEventArgs<string?>(
                ControlHelper.GetIdentifier(control),
                oldValue,
                newValue));
    }
}