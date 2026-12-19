namespace Atc.Wpf.Forms;

/// <summary>
/// Base class for labeled form controls that add mandatory indication and validation display.
/// </summary>
public partial class LabelControl : LabelControlBase, ILabelControl
{
    private static readonly DependencyPropertyKey ActualValidationTextPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(ActualValidationText),
        typeof(string),
        typeof(LabelControl),
        new FrameworkPropertyMetadata(string.Empty));

    /// <summary>Identifies the <see cref="ActualValidationText"/> property.</summary>
    public static readonly DependencyProperty ActualValidationTextProperty = ActualValidationTextPropertyKey.DependencyProperty;

    /// <summary>
    /// The <see cref="LabelControlBase.DataErrorText"/> of the field whose content this control is (its message row),
    /// shown when this control has no error text of its own.
    /// </summary>
    internal static readonly DependencyProperty FieldDataErrorTextProperty = DependencyProperty.Register(
        "FieldDataErrorText",
        typeof(string),
        typeof(LabelControl),
        new FrameworkPropertyMetadata(string.Empty));

    private bool isValidationTextNote;

    [DependencyProperty(DefaultValue = true)]
    private bool showAsteriskOnMandatory;

    [DependencyProperty(DefaultValue = false)]
    private bool isMandatory;

    [DependencyProperty(DefaultValue = nameof(Colors.Red))]
    private SolidColorBrush mandatoryColor;

    [DependencyProperty(DefaultValue = "Application.Current?.Resources[\"AtcApps.Brushes.Control.Validation\"] as SolidColorBrush ?? new SolidColorBrush(Colors.Red)")]
    private SolidColorBrush validationColor;

    [DependencyProperty(DefaultValue = "")]
    private string validationText;

    /// <summary>
    /// Gets the message the field shows in its message row, red border and tooltip: its own rules' message
    /// (<c>ValidationText</c>) when there is one, otherwise the first error its bindings report
    /// (<see cref="LabelControlBase.DataErrorText"/>, for example a bound view model's
    /// <see cref="INotifyDataErrorInfo"/> error).
    /// </summary>
    public string ActualValidationText
    {
        get => (string)GetValue(ActualValidationTextProperty);
        private set => SetValue(ActualValidationTextPropertyKey, value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether <c>ValidationText</c> holds a note that does not make the field invalid
    /// (such as "device in use"); a binding's error is shown in place of a note.
    /// </summary>
    internal bool IsValidationTextNote
    {
        get => isValidationTextNote;
        set
        {
            isValidationTextNote = value;
            UpdateActualValidationText();
        }
    }

    /// <summary>
    /// Validates the control's current value and returns whether it is valid.
    /// </summary>
    /// <returns><see langword="true"/> if the value is valid; otherwise, <see langword="false"/>. The base implementation
    /// is <see langword="false"/> only while a binding of the control reports an error; the fields add their own rules.</returns>
    public virtual bool IsValid()
        => !HasDataErrors;

    /// <inheritdoc />
    protected override void OnPropertyChanged(
        DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        if (e.Property == ValidationTextProperty ||
            e.Property == DataErrorTextProperty ||
            e.Property == FieldDataErrorTextProperty)
        {
            UpdateActualValidationText();
        }
    }

    private void UpdateActualValidationText()
    {
        var dataErrorText = !string.IsNullOrEmpty(DataErrorText)
            ? DataErrorText
            : (string)GetValue(FieldDataErrorTextProperty);

        var text = !string.IsNullOrEmpty(ValidationText) && !IsValidationTextNote
            ? ValidationText
            : !string.IsNullOrEmpty(dataErrorText)
                ? dataErrorText
                : ValidationText;

        if (!string.Equals(ActualValidationText, text, StringComparison.Ordinal))
        {
            ActualValidationText = text;
        }
    }
}