// ReSharper disable CheckNamespace
// ReSharper disable InvertIf
namespace Atc.Wpf.Forms;

[SuppressMessage("Globalization", "CA1305:Specify IFormatProvider", Justification = "OK.")]
public partial class LabelLanguageSelector : ILabelLanguageSelector
{
    [DependencyProperty(DefaultValue = DropDownFirstItemType.None)]
    private DropDownFirstItemType dropDownFirstItemType;

    /// <summary>
    /// Whether an × in the drop-down clears the selected language (a mandatory field then shows its validation message). Off by
    /// default.
    /// </summary>
    [DependencyProperty(DefaultValue = false)]
    private bool showClearTextButton;

    [DependencyProperty(DefaultValue = RenderFlagIndicatorType.Flat16)]
    private RenderFlagIndicatorType renderFlagIndicatorType;

    [DependencyProperty(DefaultValue = true)]
    private bool useOnlySupportedLanguages;

    [DependencyProperty(DefaultValue = "")]
    private string defaultCultureIdentifier;

    [DependencyProperty(
        DefaultValue = "",
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal,
        PropertyChangedCallback = nameof(OnSelectorLostFocus),
        IsAnimationProhibited = true,
        DefaultUpdateSourceTrigger = UpdateSourceTrigger.LostFocus)]
    private string selectedKey;

    [DependencyProperty(DefaultValue = true)]
    private bool updateUiCultureOnChangeEvent;

    /// <summary>
    /// Occurs when the selected language changes and passes validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<string?>>? SelectorChanged;

    /// <summary>
    /// Occurs when the selected language changes and fails validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<string?>>? SelectorLostFocusInvalid;

    /// <summary>
    /// Occurs when the selection loses focus and passes validation; the counterpart of <see cref="SelectorLostFocusInvalid"/>.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<string?>>? SelectorLostFocusValid;

    /// <summary>
    /// Initializes a new instance of the <see cref="LabelLanguageSelector"/> class.
    /// </summary>
    public LabelLanguageSelector()
    {
        InitializeComponent();

        if (string.IsNullOrEmpty(LabelText))
        {
            LabelText = Word.Language;
        }

        CultureManager.UiCultureChanged += OnUiCultureChanged;
    }

    private void OnUiCultureChanged(
        object? sender,
        UiCultureEventArgs e)
    {
        var oldTranslation = Word.ResourceManager.GetString(nameof(Word.Language), e.OldCulture);
        if (oldTranslation is not null && oldTranslation.Equals(LabelText, StringComparison.Ordinal))
        {
            LabelText = Word.Language;
        }
    }

    /// <summary>
    /// Gets the selected key, falling back to the inner selector's key when <c>SelectedKey</c> is empty.
    /// </summary>
    /// <returns>The selected key, or an empty string when nothing is selected.</returns>
    public string GetKey()
    {
        var key = SelectedKey;
        if (string.IsNullOrEmpty(key))
        {
            key = this.FindChild<LanguageSelector>()?.SelectedKey ?? string.Empty;
        }

        return key;
    }

    /// <inheritdoc />
    public override bool IsValid()
    {
        ValidateValue(default, this, GetKey(), raiseEvents: false);
        return string.IsNullOrEmpty(ValidationText);
    }

    private static void ValidateValue(
        DependencyPropertyChangedEventArgs e,
        LabelLanguageSelector control,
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
                    Atc.Resources.Language._Language.ToLower(Thread.CurrentThread.CurrentUICulture));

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

    private static void OnSelectorLostFocus(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (LabelLanguageSelector)d;

        ValidateValue(e, control, control.SelectedKey, raiseEvents: true);
    }

    private void OnSelectorChanged(
        object? sender,
        ValueChangedEventArgs<string?> e)
    {
        Debug.WriteLine($"LabelLanguageSelector - Change to: {e.NewValue}");
        ValidateValue(default, this, e.NewValue, raiseEvents: false);
    }

    private static void OnSelectorLostFocusFireInvalidEvent(
        LabelLanguageSelector control,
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