// ReSharper disable CheckNamespace
namespace Atc.Wpf.Forms;

[SuppressMessage("Globalization", "CA1305:Specify IFormatProvider", Justification = "OK.")]
public partial class LabelCountrySelector : ILabelCountrySelector
{
    [DependencyProperty(DefaultValue = DropDownFirstItemType.None)]
    private DropDownFirstItemType dropDownFirstItemType;

    /// <summary>
    /// Whether an × in the drop-down clears the selected country (a mandatory field then shows its validation message). Off by
    /// default.
    /// </summary>
    [DependencyProperty(DefaultValue = false)]
    private bool showClearTextButton;

    [DependencyProperty(DefaultValue = RenderFlagIndicatorType.Flat16)]
    private RenderFlagIndicatorType renderFlagIndicatorType;

    [DependencyProperty(DefaultValue = true)]
    private bool useOnlySupportedCountries;

    [DependencyProperty]
    private string defaultCultureIdentifier;

    [DependencyProperty(
        DefaultValue = "",
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal,
        PropertyChangedCallback = nameof(OnSelectedLostFocus),
        IsAnimationProhibited = true,
        DefaultUpdateSourceTrigger = UpdateSourceTrigger.LostFocus)]
    private string selectedKey;

    /// <summary>Gets or sets a value indicating whether selecting a country changes the application UI culture to that country's culture. Off by default.</summary>
    [DependencyProperty(DefaultValue = false)]
    private bool switchesUiCulture;

    /// <summary>
    /// Identifies the <see cref="UpdateUiCultureOnChangeEvent"/> dependency property: the old name of
    /// <see cref="SwitchesUiCultureProperty"/>, which it sets.
    /// </summary>
    [SuppressMessage("Major Code Smell", "S1133:Deprecated code should be removed", Justification = "Kept for the apps that use the name released in 5.2.0.")]
    [Obsolete("Use SwitchesUiCulture: the same setting under a clearer name.")]
    public static readonly DependencyProperty UpdateUiCultureOnChangeEventProperty = DependencyProperty.Register(
        nameof(UpdateUiCultureOnChangeEvent),
        typeof(bool),
        typeof(LabelCountrySelector),
        new PropertyMetadata(
            false,
            (d, e) => ((LabelCountrySelector)d).SwitchesUiCulture = (bool)e.NewValue));

    /// <summary>
    /// Gets or sets the same as <see cref="SwitchesUiCulture"/>: its old name.
    /// </summary>
    [SuppressMessage("Major Code Smell", "S1133:Deprecated code should be removed", Justification = "Kept for the apps that use the name released in 5.2.0.")]
    [Obsolete("Use SwitchesUiCulture: the same setting under a clearer name.")]
    public bool UpdateUiCultureOnChangeEvent
    {
        get => SwitchesUiCulture;
        set
        {
            SetValue(UpdateUiCultureOnChangeEventProperty, value);
            SwitchesUiCulture = value;
        }
    }

    /// <summary>
    /// Occurs when the selected country changes and passes validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<string?>>? SelectorChanged;

    /// <summary>
    /// Occurs when the selected country changes and fails validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<string?>>? SelectorLostFocusInvalid;

    /// <summary>
    /// Occurs when the selection loses focus and passes validation; the counterpart of <see cref="SelectorLostFocusInvalid"/>.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<string?>>? SelectorLostFocusValid;

    /// <summary>
    /// Initializes a new instance of the <see cref="LabelCountrySelector"/> class.
    /// </summary>
    public LabelCountrySelector()
    {
        InitializeComponent();

        if (string.IsNullOrEmpty(LabelText))
        {
            LabelText = Word.Country;
        }

        CultureManager.UiCultureChanged += OnUiCultureChanged;
    }

    private void OnUiCultureChanged(
        object? sender,
        UiCultureEventArgs e)
    {
        var oldTranslation = Word.ResourceManager.GetString(nameof(Word.Country), e.OldCulture);
        if (oldTranslation is not null && oldTranslation.Equals(LabelText, StringComparison.Ordinal))
        {
            LabelText = Word.Country;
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
            key = this.FindChild<CountrySelector>()?.SelectedKey ?? string.Empty;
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
        LabelCountrySelector control,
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
                    Atc.Resources.Country._Country.ToLower(Thread.CurrentThread.CurrentUICulture));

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

    private static void OnSelectedLostFocus(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (LabelCountrySelector)d;

        ValidateValue(e, control, control.SelectedKey, raiseEvents: true);
    }

    private void OnSelectorChanged(
        object? sender,
        ValueChangedEventArgs<string?> e)
    {
        Debug.WriteLine($"LabelCountrySelector - Change to: {e.NewValue}");
        ValidateValue(default, this, e.NewValue, raiseEvents: false);
    }

    private static void OnSelectorLostFocusFireInvalidEvent(
        LabelCountrySelector control,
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