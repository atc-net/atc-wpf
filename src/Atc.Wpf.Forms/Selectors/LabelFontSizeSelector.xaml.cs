// ReSharper disable CheckNamespace
namespace Atc.Wpf.Forms;

/// <summary>
/// A labeled drop-down of font sizes: the common sizes (<see cref="FontSizeSelector.DefaultSizes"/>) or the application's
/// own list (<see cref="Sizes"/>, e.g. <c>Sizes="8,12,18,24,32"</c>), with validation, a mandatory marker, an optional
/// clear button and, with <see cref="IsEditable"/>, a size of one's own typed in.
/// </summary>
public partial class LabelFontSizeSelector : ILabelFontSizeSelector
{
    /// <summary>
    /// The sizes to list instead of the common sizes; <see langword="null"/> or empty lists the common sizes.
    /// </summary>
    [DependencyProperty]
    private DoubleCollection? sizes;

    /// <summary>The selected font size, or <see langword="null"/> when none is selected; binds both ways by default.</summary>
    [DependencyProperty(
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal,
        PropertyChangedCallback = nameof(OnSelectedFontSizeChanged),
        IsAnimationProhibited = true)]
    private double? selectedFontSize;

    /// <summary>
    /// Whether an × in the drop-down clears the selected size (a mandatory field then shows its validation message).
    /// Off by default.
    /// </summary>
    [DependencyProperty(DefaultValue = false)]
    private bool showClearTextButton;

    /// <summary>
    /// Whether a size of one's own can be typed as well as picked from the list (see
    /// <see cref="FontSizeSelector.IsEditable"/>). Off by default.
    /// </summary>
    [DependencyProperty(DefaultValue = false)]
    private bool isEditable;

    /// <summary>
    /// Initializes a new instance of the <see cref="LabelFontSizeSelector"/> class.
    /// </summary>
    public LabelFontSizeSelector()
    {
        InitializeComponent();

        if (string.IsNullOrEmpty(LabelText))
        {
            LabelText = Atc.Wpf.Forms.Resources.Miscellaneous.FontSize;
        }

        CultureManager.UiCultureChanged += OnUiCultureChanged;
    }

    /// <summary>
    /// Occurs when the selected font size changes and passes validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<double?>>? SelectorChanged;

    /// <summary>
    /// Occurs when the selected font size changes and fails validation (a mandatory field with no size).
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<double?>>? SelectorLostFocusInvalid;

    /// <summary>
    /// Occurs when the selected font size changes and passes validation; the counterpart of
    /// <see cref="SelectorLostFocusInvalid"/>.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<double?>>? SelectorLostFocusValid;

    /// <inheritdoc />
    public override bool IsValid()
    {
        ValidateValue(default, this, raiseEvents: false);
        return string.IsNullOrEmpty(ValidationText) && !HasDataErrors;
    }

    private static void OnSelectedFontSizeChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ValidateValue(e, (LabelFontSizeSelector)d, raiseEvents: true);

    private static void ValidateValue(
        DependencyPropertyChangedEventArgs e,
        LabelFontSizeSelector control,
        bool raiseEvents)
    {
        var args = new ValueChangedEventArgs<double?>(
            control.Identifier,
            e.OldValue as double?,
            control.SelectedFontSize);

        if (control.IsMandatory && control.SelectedFontSize is null)
        {
            control.ValidationText = Validations.FieldIsRequired;

            if (raiseEvents)
            {
                control.SelectorLostFocusInvalid?.Invoke(control, args);
            }

            return;
        }

        control.ValidationText = string.Empty;

        if (!raiseEvents)
        {
            return;
        }

        control.SelectorChanged?.Invoke(control, args);
        control.SelectorLostFocusValid?.Invoke(control, args);
    }

    private void OnUiCultureChanged(
        object? sender,
        UiCultureEventArgs e)
    {
        var oldTranslation = Atc.Wpf.Forms.Resources.Miscellaneous.ResourceManager.GetString(
            nameof(Atc.Wpf.Forms.Resources.Miscellaneous.FontSize),
            e.OldCulture);
        if (oldTranslation is not null && oldTranslation.Equals(LabelText, StringComparison.Ordinal))
        {
            LabelText = Atc.Wpf.Forms.Resources.Miscellaneous.FontSize;
        }
    }
}