namespace Atc.Wpf.Controls.Selectors;

/// <summary>
/// A drop-down of font sizes (in points): the common sizes (<see cref="DefaultSizes"/>) or a list of the application's
/// own (<see cref="Sizes"/>, e.g. <c>Sizes="8,12,18,24,32"</c> in XAML). A selected size that isn't in the list is
/// added to it, so it is always shown. With <see cref="IsEditable"/> on, a size of one's own can be typed as well.
/// </summary>
public partial class FontSizeSelector
{
    /// <summary>
    /// The sizes the application lists instead of <see cref="DefaultSizes"/>; <see langword="null"/> or empty lists the
    /// default sizes. Sizes are shown in ascending order, without duplicates; sizes of zero or less are left out.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnSizesChanged))]
    private DoubleCollection? sizes;

    /// <summary>The selected font size, or <see langword="null"/> when none is selected; binds both ways by default.</summary>
    [DependencyProperty(
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal,
        PropertyChangedCallback = nameof(OnSelectedFontSizeChanged),
        CoerceValueCallback = nameof(CoerceSelectedFontSize))]
    private double? selectedFontSize;

    /// <summary>
    /// Whether a size of one's own can be typed as well as picked from the list. The typed text is read in the UI
    /// culture (<c>10,5</c> in Danish) when the field is left or Enter is pressed: a size above zero is selected and
    /// added to the list, an emptied field clears the size, and anything else puts the last size back, as Esc does.
    /// Off by default.
    /// </summary>
    [DependencyProperty(DefaultValue = false, PropertyChangedCallback = nameof(OnIsEditableChanged))]
    private bool isEditable;

    private bool isSyncing;

    /// <summary>Initializes a new instance of the <see cref="FontSizeSelector"/> class.</summary>
    public FontSizeSelector()
    {
        InitializeComponent();
        UpdateItems();

        // Set here, not bound, so a size given before the control is loaded can be selected at once.
        CbSizes.ItemsSource = Items;
        SyncSizes();
    }

    /// <summary>Occurs when the selected font size changes (to <see langword="null"/> when the selection is cleared).</summary>
    public event EventHandler<ValueChangedEventArgs<double?>>? SelectorChanged;

    /// <summary>
    /// Gets the common font sizes, in points: 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48 and 72.
    /// </summary>
    public static IReadOnlyList<double> DefaultSizes { get; } = [8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72];

    /// <summary>Gets the sizes listed in the drop-down: <see cref="Sizes"/> or <see cref="DefaultSizes"/>, plus the selected size.</summary>
    public ObservableCollection<double> Items { get; } = [];

    private static void OnSizesChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((FontSizeSelector)d).UpdateItems();

    /// <summary>
    /// The size is added to the list before it is selected, so the drop-down can show it (and doesn't drop it again).
    /// </summary>
    private static object CoerceSelectedFontSize(
        DependencyObject d,
        object value)
    {
        if (value is double size and > 0)
        {
            ((FontSizeSelector)d).UpdateItems(size);
        }

        return value;
    }

    private static void OnSelectedFontSizeChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var selector = (FontSizeSelector)d;
        selector.SyncSizes();
        selector.SelectorChanged?.Invoke(
            selector,
            new ValueChangedEventArgs<double?>(
                Guid.Empty.ToString(),
                (double?)e.OldValue,
                (double?)e.NewValue));
    }

    private static void OnIsEditableChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var selector = (FontSizeSelector)d;
        var editable = (bool)e.NewValue;

        // Text search would complete "1" to a listed "10" while a size of one's own is typed.
        selector.CbSizes.SetCurrentValue(ItemsControl.IsTextSearchEnabledProperty, !editable);
        selector.CbSizes.SetCurrentValue(ComboBox.IsEditableProperty, editable);
        selector.SyncSizes();
    }

    private static string FormatSize(double? size)
        => size is > 0
            ? size.Value.ToString(CultureManager.UiCulture)
            : string.Empty;

    /// <summary>
    /// Shows SelectedFontSize in the drop-down (and as the editable text), without reporting it back.
    /// </summary>
    private void SyncSizes()
    {
        isSyncing = true;

        try
        {
            CbSizes.SetCurrentValue(
                Selector.SelectedItemProperty,
                SelectedFontSize is > 0 ? SelectedFontSize.Value : null);

            if (IsEditable)
            {
                CbSizes.SetCurrentValue(ComboBox.TextProperty, FormatSize(SelectedFontSize));
            }
        }
        finally
        {
            isSyncing = false;
        }
    }

    private void OnSizesSelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        if (isSyncing)
        {
            return;
        }

        var picked = CbSizes.SelectedItem as double?;

        // While a size of one's own is typed the drop-down has no match; the text is taken when the field is left.
        if (picked is null && IsEditable && !string.IsNullOrWhiteSpace(CbSizes.Text))
        {
            return;
        }

        SetCurrentValue(SelectedFontSizeProperty, picked);
    }

    private void OnSizesPreviewKeyDown(
        object sender,
        KeyEventArgs e)
    {
        if (!IsEditable || CbSizes.IsDropDownOpen)
        {
            return;
        }

        switch (e.Key)
        {
            case Key.Enter:
                TakeTypedSize();
                break;
            case Key.Escape when !string.Equals(CbSizes.Text, FormatSize(SelectedFontSize), StringComparison.Ordinal):
                SyncSizes();
                e.Handled = true;
                break;
        }
    }

    private void OnSizesLostKeyboardFocus(
        object sender,
        KeyboardFocusChangedEventArgs e)
    {
        if (IsEditable && !CbSizes.IsKeyboardFocusWithin && !CbSizes.IsDropDownOpen)
        {
            TakeTypedSize();
        }
    }

    private void TakeTypedSize()
    {
        var text = CbSizes.Text?.Trim();
        if (string.IsNullOrEmpty(text))
        {
            SetCurrentValue(SelectedFontSizeProperty, value: null);
        }
        else if (double.TryParse(text, NumberStyles.Float, CultureManager.UiCulture, out var size) &&
                 size > 0 &&
                 !double.IsInfinity(size))
        {
            SetCurrentValue(SelectedFontSizeProperty, size);
        }

        // Shows the size taken, or puts the last size back.
        SyncSizes();
    }

    /// <summary>
    /// Updates the list in place (ascending, no duplicates): the selected size is never removed, so the selection stays.
    /// </summary>
    private void UpdateItems(double? selecting = null)
    {
        var selected = selecting ?? SelectedFontSize;
        var wanted = (Sizes is { Count: > 0 } ? Sizes.AsEnumerable() : DefaultSizes)
            .Where(x => x > 0 && !double.IsNaN(x) && !double.IsInfinity(x))
            .Concat(selected is > 0 ? [selected.Value] : [])
            .Distinct()
            .Order()
            .ToList();

        for (var i = Items.Count - 1; i >= 0; i--)
        {
            if (!wanted.Contains(Items[i]))
            {
                Items.RemoveAt(i);
            }
        }

        for (var i = 0; i < wanted.Count; i++)
        {
            if (i >= Items.Count || !Items[i].IsEqual(wanted[i]))
            {
                Items.Insert(i, wanted[i]);
            }
        }
    }
}