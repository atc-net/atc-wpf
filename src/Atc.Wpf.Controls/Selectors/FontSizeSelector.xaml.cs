namespace Atc.Wpf.Controls.Selectors;

/// <summary>
/// A drop-down of font sizes (in points): the common sizes (<see cref="DefaultSizes"/>) or a list of the application's
/// own (<see cref="Sizes"/>, e.g. <c>Sizes="8,12,18,24,32"</c> in XAML). A selected size that isn't in the list is
/// added to it, so it is always shown.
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

    /// <summary>Initializes a new instance of the <see cref="FontSizeSelector"/> class.</summary>
    public FontSizeSelector()
    {
        InitializeComponent();
        UpdateItems();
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

    // The size is added to the list before it is selected, so the drop-down can show it (and doesn't drop it again).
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
        selector.SelectorChanged?.Invoke(
            selector,
            new ValueChangedEventArgs<double?>(
                Guid.Empty.ToString(),
                (double?)e.OldValue,
                (double?)e.NewValue));
    }

    // Updates the list in place (ascending, no duplicates): the selected size is never removed, so the selection stays.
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