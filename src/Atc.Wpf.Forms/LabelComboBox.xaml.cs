namespace Atc.Wpf.Forms;

public partial class LabelComboBox : ILabelComboBox
{
    private static readonly string PleaseSelectKey = DropDownFirstItemTypeHelper
        .GetEnumGuid(DropDownFirstItemType.PleaseSelect)
        .ToString();

    private static readonly string BlankKey = DropDownFirstItemTypeHelper
        .GetEnumGuid(DropDownFirstItemType.Blank)
        .ToString();

    [DependencyProperty(PropertyChangedCallback = nameof(OnItemsChanged))]
    private Dictionary<string, string> items;

    [DependencyProperty(
        DefaultValue = "",
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal,
        PropertyChangedCallback = nameof(OnSelectedKeyLostFocus),
        IsAnimationProhibited = true,
        DefaultUpdateSourceTrigger = UpdateSourceTrigger.LostFocus)]
    private string selectedKey;

    /// <summary>
    /// Whether an × in the drop-down clears the selection (the selected key becomes empty, so a mandatory field shows
    /// its validation message). Off by default.
    /// </summary>
    [DependencyProperty(DefaultValue = false)]
    private bool showClearTextButton;

    /// <summary>
    /// Occurs when the <c>SelectedKey</c> changes and passes validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<string?>>? SelectorChanged;

    /// <summary>
    /// Occurs when the <c>SelectedKey</c> changes and fails validation (a mandatory field with no selection).
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<string?>>? SelectorLostFocusInvalid;

    /// <summary>
    /// Occurs when the selection loses focus and passes validation; the counterpart of <see cref="SelectorLostFocusInvalid"/>.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<string?>>? SelectorLostFocusValid;

    /// <summary>
    /// Initializes a new instance of the <see cref="LabelComboBox"/> class.
    /// </summary>
    public LabelComboBox()
    {
        InitializeComponent();
    }

    /// <inheritdoc />
    public override bool IsValid()
    {
        ValidateValue(default, this, SelectedKey, raiseEvents: false);
        return string.IsNullOrEmpty(ValidationText);
    }

    private static void ValidateValue(
        DependencyPropertyChangedEventArgs e,
        LabelComboBox control,
        string? selectedKey,
        bool raiseEvents)
    {
        if (control.IsMandatory &&
            (string.IsNullOrWhiteSpace(selectedKey) || IsPlaceholderKey(selectedKey)))
        {
            control.ValidationText = Validations.FieldIsRequired;

            if (raiseEvents)
            {
                OnSelectorLostFocusFireInvalidEvent(control, e);
            }

            return;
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

    /// <summary>
    /// A "please select" or blank first item stands for no selection, so it does not satisfy a mandatory field.
    /// </summary>
    private static bool IsPlaceholderKey(string selectedKey)
        => string.Equals(selectedKey, PleaseSelectKey, StringComparison.OrdinalIgnoreCase) ||
           string.Equals(selectedKey, BlankKey, StringComparison.OrdinalIgnoreCase);

    private bool isReplacingItems;

    // The combo box inside the label content (a name in the XAML would belong to the label content's own name scope).
    private ComboBox InnerComboBox => (ComboBox)((LabelContent)Content).Content;

    private static void OnSelectedKeyLostFocus(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (LabelComboBox)d;

        // While new items replace the old ones the key only seems to change; it is chosen again below.
        if (control.isReplacingItems)
        {
            return;
        }

        ValidateValue(e, control, control.SelectedKey, raiseEvents: true);
    }

    // The inner combo box drops its selected item when it gets new items, and with it the selected key. When the new
    // items (new texts after a language change, for example) still hold the key, it stays chosen and the box shows its
    // new text; no change is reported, because nothing changed.
    private static void OnItemsChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (LabelComboBox)d;
        var keptKey = control.SelectedKey;

        if (string.IsNullOrEmpty(keptKey) ||
            e.NewValue is not Dictionary<string, string> newItems ||
            !newItems.TryGetValue(keptKey, out var text))
        {
            return;
        }

        control.isReplacingItems = true;

        try
        {
            BindingOperations
                .GetBindingExpression(control.InnerComboBox, ItemsControl.ItemsSourceProperty)?
                .UpdateTarget();

            control.SetCurrentValue(SelectedKeyProperty, keptKey);
            control.InnerComboBox.SetCurrentValue(
                Selector.SelectedItemProperty,
                new KeyValuePair<string, string>(keptKey, text));
        }
        finally
        {
            control.isReplacingItems = false;
        }
    }

    private void OnSelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        if (e.AddedItems.Count != 1)
        {
            return;
        }

        var newValue = e.AddedItems[0] is KeyValuePair<string, string> item
            ? item.Key
            : e.AddedItems[0]!.ToString()!;

        Debug.WriteLine($"LabelComboBox - Change to: {newValue}");
        ValidateValue(default, this, newValue, raiseEvents: false);
    }

    private static void OnSelectorLostFocusFireInvalidEvent(
        LabelComboBox control,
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