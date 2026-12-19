// ReSharper disable InvertIf
namespace Atc.Wpf.Forms;

[SuppressMessage("Naming", "CA1721:Property names should not match get methods", Justification = "OK.")]
public partial class LabelFilePicker : ILabelFilePicker
{
    [DependencyProperty]
    private FileInfo? value;

    [DependencyProperty(DefaultValue = false)]
    private bool showClearTextButton;

    /// <summary>
    /// The recently used files to offer in a drop-down next to the browse button; <see langword="null"/> (the
    /// default) shows none. See the picker's <c>RecentStore</c>.
    /// </summary>
    [DependencyProperty]
    private RecentItemsStore? recentStore;

    /// <summary>
    /// Whether the recent drop-down is shown when <see cref="RecentStore"/> is set. The default is <see langword="true"/>.
    /// </summary>
    [DependencyProperty(DefaultValue = true)]
    private bool showRecent;

    [DependencyProperty(DefaultValue = false)]
    private bool allowOnlyExisting;

    [DependencyProperty(DefaultValue = "")]
    private string filter;

    [DependencyProperty(DefaultValue = false)]
    private bool usePreviewPane;

    [DependencyProperty(DefaultValue = "")]
    private string defaultDirectory;

    [DependencyProperty(DefaultValue = "")]
    private string initialDirectory;

    [DependencyProperty(DefaultValue = "")]
    private string rootDirectory;

    [DependencyProperty(DefaultValue = "")]
    private string watermarkText;

    [DependencyProperty(DefaultValue = TextAlignment.Left)]
    private TextAlignment watermarkAlignment;

    [DependencyProperty(DefaultValue = TextTrimming.None)]
    private TextTrimming watermarkTrimming;

    /// <summary>
    /// Occurs when the selected file changes and passes validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<FileInfo?>>? LostFocusValid;

    /// <summary>
    /// Occurs when the selected file changes and fails validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<FileInfo?>>? LostFocusInvalid;

    /// <summary>
    /// Initializes a new instance of the <see cref="LabelFilePicker"/> class.
    /// </summary>
    public LabelFilePicker()
    {
        InitializeComponent();
    }

    /// <inheritdoc />
    public override bool IsValid()
    {
        Validate(
            this,
            new RoutedPropertyChangedEventArgs<FileInfo?>(oldValue: null, newValue: Value),
            raiseEvents: false);

        return string.IsNullOrEmpty(ValidationText) && !HasDataErrors;
    }

    private void OnValueChanged(
        object sender,
        RoutedPropertyChangedEventArgs<FileInfo?> e)
    {
        Validate(this, e, raiseEvents: true);
    }

    private static void Validate(
        LabelFilePicker control,
        RoutedPropertyChangedEventArgs<FileInfo?> e,
        bool raiseEvents)
    {
        control.ValidationText = string.Empty;

        if (control is { IsMandatory: true, Value: null })
        {
            control.ValidationText = Validations.FieldIsRequired;

            if (raiseEvents)
            {
                OnLostFocusFireInvalidEvent(control, e);
            }

            return;
        }

        if (control.Value is not null &&
            control.AllowOnlyExisting &&
            !File.Exists(control.Value.FullName))
        {
            control.ValidationText = Validations.FileDoNotExist;

            if (raiseEvents)
            {
                OnLostFocusFireInvalidEvent(control, e);
            }

            return;
        }

        if (raiseEvents)
        {
            OnLostFocusFireValidEvent(control, e);
        }
    }

    private static void OnLostFocusFireValidEvent(
        LabelFilePicker control,
        RoutedPropertyChangedEventArgs<FileInfo?> e)
    {
        control.LostFocusValid?.Invoke(
            control,
            new ValueChangedEventArgs<FileInfo?>(
                ControlHelper.GetIdentifier(control),
                e.OldValue,
                e.NewValue));
    }

    private static void OnLostFocusFireInvalidEvent(
        LabelFilePicker control,
        RoutedPropertyChangedEventArgs<FileInfo?> e)
    {
        control.LostFocusInvalid?.Invoke(
            control,
            new ValueChangedEventArgs<FileInfo?>(
                ControlHelper.GetIdentifier(control),
                e.OldValue,
                e.NewValue));
    }
}