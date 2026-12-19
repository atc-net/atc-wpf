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
        return string.IsNullOrEmpty(ValidationText) && !HasDataErrors;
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

    /// <summary>
    /// The inner combo box drops its selected item when it gets new items, and would write that loss into the selected
    /// key and on to a bound source. New items are not a choice, so nothing is written: the inner box's key is let go
    /// while its items are replaced and taken up again afterwards, which selects the key in the new items (with its new
    /// text after a language change, for example). A key that the new items don't hold shows no choice and stays as it
    /// is, so a view model that announces its new key right after its new items gets no old or empty key in between.
    /// </summary>
    private static void OnItemsChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (LabelComboBox)d;
        if (string.IsNullOrEmpty(control.SelectedKey) ||
            control.Content is not LabelContent { Content: ComboBox comboBox } ||
            BindingOperations.GetBinding(comboBox, Selector.SelectedValueProperty) is not { } selectedValueBinding)
        {
            return;
        }

        control.isReplacingItems = true;

        try
        {
            BindingOperations.ClearBinding(comboBox, Selector.SelectedValueProperty);
            BindingOperations
                .GetBindingExpression(comboBox, ItemsControl.ItemsSourceProperty)?
                .UpdateTarget();
            BindingOperations.SetBinding(comboBox, Selector.SelectedValueProperty, selectedValueBinding);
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