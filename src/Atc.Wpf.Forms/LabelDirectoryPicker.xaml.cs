// ReSharper disable InvertIf
namespace Atc.Wpf.Forms;

[SuppressMessage("Naming", "CA1721:Property names should not match get methods", Justification = "OK.")]
public partial class LabelDirectoryPicker : ILabelDirectoryPicker
{
    [DependencyProperty]
    private DirectoryInfo? value;

    [DependencyProperty(DefaultValue = false)]
    private bool showClearTextButton;

    /// <summary>
    /// The recently used folders to offer in a drop-down next to the browse button; <see langword="null"/> (the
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
    /// Occurs when the selected directory changes and passes validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<DirectoryInfo?>>? LostFocusValid;

    /// <summary>
    /// Occurs when the selected directory changes and fails validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<DirectoryInfo?>>? LostFocusInvalid;

    /// <summary>
    /// Initializes a new instance of the <see cref="LabelDirectoryPicker"/> class.
    /// </summary>
    public LabelDirectoryPicker()
    {
        InitializeComponent();
    }

    /// <inheritdoc />
    public override bool IsValid()
    {
        Validate(
            this,
            new RoutedPropertyChangedEventArgs<DirectoryInfo?>(oldValue: null, newValue: Value),
            raiseEvents: false);

        return string.IsNullOrEmpty(ValidationText) && !HasDataErrors;
    }

    private void OnValueChanged(
        object sender,
        RoutedPropertyChangedEventArgs<DirectoryInfo?> e)
    {
        Validate(this, e, raiseEvents: true);
    }

    private static void Validate(
        LabelDirectoryPicker control,
        RoutedPropertyChangedEventArgs<DirectoryInfo?> e,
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

        if (control.Value is not null && control.AllowOnlyExisting && !Directory.Exists(control.Value.FullName))
        {
            control.ValidationText = Validations.DirectoryDoNotExist;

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
        LabelDirectoryPicker control,
        RoutedPropertyChangedEventArgs<DirectoryInfo?> e)
    {
        control.LostFocusValid?.Invoke(
            control,
            new ValueChangedEventArgs<DirectoryInfo?>(
                ControlHelper.GetIdentifier(control),
                e.OldValue,
                e.NewValue));
    }

    private static void OnLostFocusFireInvalidEvent(
        LabelDirectoryPicker control,
        RoutedPropertyChangedEventArgs<DirectoryInfo?> e)
    {
        control.LostFocusInvalid?.Invoke(
            control,
            new ValueChangedEventArgs<DirectoryInfo?>(
                ControlHelper.GetIdentifier(control),
                e.OldValue,
                e.NewValue));
    }
}