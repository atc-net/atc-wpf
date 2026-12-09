// ReSharper disable CheckNamespace
// ReSharper disable InvertIf
namespace Atc.Wpf.Forms;

[SuppressMessage("Globalization", "CA1305:Specify IFormatProvider", Justification = "OK.")]
public partial class LabelLanguageSelector : ILabelLanguageSelector
{
    /// <summary>Identifies the <see cref="Cultures"/> dependency property.</summary>
    public static readonly DependencyProperty CulturesProperty = DependencyProperty.Register(
        nameof(Cultures),
        typeof(IList<CultureInfo>),
        typeof(LabelLanguageSelector),
        new PropertyMetadata(defaultValue: null));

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

    /// <summary>
    /// Gets or sets how each language is named: in the UI language (the default), in the language itself ("Dansk",
    /// "English"), or both ("Dansk (Danish)").
    /// </summary>
    [DependencyProperty(DefaultValue = LanguageNameStyle.UiLanguage)]
    private LanguageNameStyle nameStyle;

    /// <summary>
    /// Gets or sets the culture name ("da-DK") of the selected language, kept in step with <see cref="SelectedKey"/> (the
    /// LCID); empty when nothing is selected. Binds two-way by default.
    /// </summary>
    [DependencyProperty(DefaultValue = "", Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault)]
    private string selectedCultureName;

    [DependencyProperty(DefaultValue = "")]
    private string defaultCultureIdentifier;

    [DependencyProperty(
        DefaultValue = "",
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal,
        PropertyChangedCallback = nameof(OnSelectorLostFocus),
        IsAnimationProhibited = true,
        DefaultUpdateSourceTrigger = UpdateSourceTrigger.LostFocus)]
    private string selectedKey;

    /// <summary>Gets or sets a value indicating whether the UI culture is switched to the selected language when the selection changes.</summary>
    [DependencyProperty(DefaultValue = true)]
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
        typeof(LabelLanguageSelector),
        new PropertyMetadata(
            true,
            (d, e) => ((LabelLanguageSelector)d).SwitchesUiCulture = (bool)e.NewValue));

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

    /// <summary>
    /// Gets or sets the languages to list, in this order, or <see langword="null"/> (the default) for the supported
    /// languages. In XAML: <c>Cultures="en-US;da-DK"</c>.
    /// </summary>
    [TypeConverter(typeof(Atc.Wpf.Controls.Selectors.Internal.CultureInfoListTypeConverter))]
    public IList<CultureInfo>? Cultures
    {
        get => (IList<CultureInfo>?)GetValue(CulturesProperty);
        set => SetValue(CulturesProperty, value);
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

    /// <summary>
    /// Gets the selected language as a culture: by its name when there is one, otherwise by its LCID.
    /// </summary>
    /// <returns>The selected culture, or <see langword="null"/> when nothing (or the first item) is selected.</returns>
    public CultureInfo? GetCulture()
    {
        var name = SelectedCultureName;
        if (string.IsNullOrEmpty(name))
        {
            name = this.FindChild<LanguageSelector>()?.SelectedCultureName;
        }

        if (!string.IsNullOrEmpty(name) &&
            TryCreateCulture(() => new CultureInfo(name)) is { } named)
        {
            return named;
        }

        // Custom cultures share LCID 4096, which names none of them.
        if (int.TryParse(GetKey(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var lcid) &&
            lcid is > 0 and not 4096)
        {
            return TryCreateCulture(() => new CultureInfo(lcid));
        }

        return null;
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

    private static CultureInfo? TryCreateCulture(Func<CultureInfo> create)
    {
        try
        {
            return create();
        }
        catch (ArgumentException)
        {
            return null;
        }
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