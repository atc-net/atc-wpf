// ReSharper disable InvertIf
namespace Atc.Wpf.Controls.DataDisplay;

/// <content>
/// Segments made from data (<see cref="ItemsSource"/> and the member paths) and the one selected key
/// (<see cref="SelectedKey"/>).
/// </content>
public sealed partial class Segmented
{
    private readonly Dictionary<SegmentedItem, object?> generatedItems = [];
    private bool isGeneratingItems;
    private bool isApplyingSelectedKey;
    private bool isPublishingSelectedKey;

    /// <summary>
    /// The objects to make the segments from, instead of writing them in <see cref="Items"/>. Each object becomes a
    /// <see cref="SegmentedItem"/> with the object as its <see cref="FrameworkElement.DataContext"/> and the member paths
    /// bound to it; an object that already is a <see cref="SegmentedItem"/> is used as it is. A source that raises
    /// <see cref="INotifyCollectionChanged.CollectionChanged"/> is followed, and the selected segment stays selected
    /// (without <see cref="SelectionChanged"/>) while its key is still there. <see cref="Items"/> must be empty when it is
    /// set and can't be changed while it is in use, as for an <see cref="ItemsControl"/>.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnItemsSourceChanged))]
    private IEnumerable? itemsSource;

    /// <summary>
    /// The property of each <see cref="ItemsSource"/> object that gives the <see cref="SegmentedItem.Key"/> of its segment.
    /// Without it the text of the segment is its key.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnItemMappingChanged))]
    private string? keyMemberPath;

    /// <summary>
    /// The property of each <see cref="ItemsSource"/> object that gives the text of its segment. Without it the object
    /// itself is shown. With <see cref="ItemTemplate"/> it gives the UI Automation name instead.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnItemMappingChanged))]
    private string? displayMemberPath;

    /// <summary>
    /// The property of each <see cref="ItemsSource"/> object that gives the icon of its segment: a
    /// <see cref="Geometry"/> (drawn as a line icon in a 24 x 24 box, as the built-in icons are, in the segment's text
    /// colour), an <see cref="ImageSource"/>, or any other content. A segment with an icon and no text shows only its
    /// icon.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnItemMappingChanged))]
    private string? iconMemberPath;

    /// <summary>
    /// The property of each <see cref="ItemsSource"/> object that gives the tooltip of its segment.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnItemMappingChanged))]
    private string? toolTipMemberPath;

    /// <summary>
    /// The property of each <see cref="ItemsSource"/> object that gives the UI Automation id of its segment, for UI tests.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnItemMappingChanged))]
    private string? automationIdMemberPath;

    /// <summary>
    /// The template for the content of each segment made from <see cref="ItemsSource"/>, when the member paths are not
    /// enough. <see cref="DisplayMemberPath"/> then gives the UI Automation name, and the key when
    /// <see cref="KeyMemberPath"/> is not set.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnItemMappingChanged))]
    private DataTemplate? itemTemplate;

    /// <summary>
    /// The key of the selected segment as one string; two-way by default. In the single modes it is the one key in
    /// <see cref="SelectedKeys"/> (<see langword="null"/> for none). A key without a segment is kept and selects its
    /// segment when that appears. In <see cref="SegmentedSelectionMode.Multiple"/> mode it is the key of the most
    /// recently selected segment; setting it selects that segment too (keeping the others), and
    /// <see langword="null"/> changes nothing. Bind <see cref="SelectedKey"/> or <see cref="SelectedKeys"/>, not both.
    /// </summary>
    [DependencyProperty(
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnSelectedKeyChanged))]
    private string? selectedKey;

    private static void OnItemsSourceChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (Segmented)d;

        if (e.OldValue is null && e.NewValue is not null && control.Items.Count > 0)
        {
            throw new InvalidOperationException(
                "Segmented: Items must be empty before ItemsSource is used. Use either Items or ItemsSource.");
        }

        if (e.OldValue is INotifyCollectionChanged oldSource)
        {
            CollectionChangedEventManager.RemoveHandler(oldSource, control.OnSourceCollectionChanged);
        }

        if (e.NewValue is INotifyCollectionChanged newSource)
        {
            CollectionChangedEventManager.AddHandler(newSource, control.OnSourceCollectionChanged);
        }

        control.GenerateItems();
    }

    private static void OnItemMappingChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (Segmented)d;
        if (control.generatedItems.Count == 0)
        {
            return;
        }

        control.isGeneratingItems = true;

        try
        {
            foreach (var item in control.generatedItems.Keys)
            {
                control.BindToSource(item);
            }
        }
        finally
        {
            control.isGeneratingItems = false;
        }

        control.OnItemsReplaced(fromSource: true);
    }

    private static void OnSelectedKeyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (Segmented)d;
        if (!control.isPublishingSelectedKey)
        {
            control.ApplySelectedKey((string?)e.NewValue);
        }
    }

    private static void Bind(
        SegmentedItem item,
        DependencyProperty property,
        string? path,
        IValueConverter? converter)
    {
        if (path is null)
        {
            BindingOperations.ClearBinding(item, property);
            return;
        }

        item.SetBinding(
            property,
            new Binding(path)
            {
                Mode = BindingMode.OneWay,
                Converter = converter,
            });
    }

    private void OnSourceCollectionChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
        => GenerateItems();

    /// <summary>
    /// Makes <see cref="Items"/> match <see cref="ItemsSource"/> in one step: the segment of an object that is still
    /// there is kept, new objects get a new segment. The selection is synced once afterwards, so segments that only
    /// moved, or were removed and added again, keep their selection without events.
    /// </summary>
    private void GenerateItems()
    {
        var unused = Items.ToList();
        var wanted = new List<SegmentedItem>();

        if (ItemsSource is { } source)
        {
            foreach (var data in source)
            {
                wanted.Add(TakeItemFor(data, unused) ?? CreateItemFor(data));
            }
        }

        foreach (var item in unused)
        {
            generatedItems.Remove(item);
        }

        if (!Items.SequenceEqual(wanted))
        {
            isGeneratingItems = true;

            try
            {
                Items.Clear();

                foreach (var item in wanted)
                {
                    Items.Add(item);
                }
            }
            finally
            {
                isGeneratingItems = false;
            }
        }

        OnItemsReplaced(fromSource: true);
    }

    private SegmentedItem? TakeItemFor(
        object? data,
        List<SegmentedItem> unused)
    {
        for (var i = 0; i < unused.Count; i++)
        {
            var item = unused[i];
            var isMatch = data is SegmentedItem own
                ? ReferenceEquals(item, own)
                : generatedItems.TryGetValue(item, out var itemData) && Equals(itemData, data);

            if (isMatch)
            {
                unused.RemoveAt(i);
                return item;
            }
        }

        return null;
    }

    private SegmentedItem CreateItemFor(object? data)
    {
        if (data is SegmentedItem own)
        {
            return own;
        }

        var item = new SegmentedItem { DataContext = data };
        generatedItems[item] = data;
        BindToSource(item);
        return item;
    }

    /// <summary>
    /// Binds a segment made from an <see cref="ItemsSource"/> object to it with the member paths, so changes of the
    /// object (a translated text, a new icon) show at once.
    /// </summary>
    private void BindToSource(SegmentedItem item)
    {
        var template = ItemTemplate;

        Bind(item, SegmentedItem.KeyProperty, KeyMemberPath ?? (template is null ? null : DisplayMemberPath), TextConverter.Instance);

        if (template is null)
        {
            Bind(item, ContentControl.ContentProperty, DisplayMemberPath ?? ".", converter: null);
            item.ClearValue(ContentControl.ContentTemplateProperty);
            Bind(item, AutomationProperties.NameProperty, path: null, converter: null);
        }
        else
        {
            Bind(item, ContentControl.ContentProperty, ".", converter: null);
            item.ContentTemplate = template;
            Bind(item, AutomationProperties.NameProperty, DisplayMemberPath, TextConverter.Instance);
        }

        Bind(item, SegmentedItem.IconProperty, IconMemberPath, SegmentedIconConverter.Instance);
        Bind(item, ToolTipProperty, ToolTipMemberPath, converter: null);
        Bind(item, AutomationProperties.AutomationIdProperty, AutomationIdMemberPath, TextConverter.Instance);
    }

    /// <summary>
    /// Brings the segments up to date after <see cref="Items"/> changed: hooks, layout metadata, the selection and the
    /// visual tree.
    /// </summary>
    private void OnItemsReplaced(bool fromSource)
    {
        SyncHookedItems();
        UpdateItemMetadata();
        SyncKeysAfterItemsChanged(fromSource);
        RebuildVisualTree();
    }

    /// <summary>
    /// Re-syncs the selection after the segments or their keys changed. A change that comes from
    /// <see cref="ItemsSource"/> can be part of a DataContext swap that updates the source before
    /// <see cref="SelectedKey"/> or <see cref="SelectedKeys"/>: when either is data-bound, the segments show the selection
    /// at once, but keys are only dropped once the bindings have settled, so the previous view model is not written to.
    /// </summary>
    private void SyncKeysAfterItemsChanged(bool fromSource)
    {
        var oldItemKeys = itemKeySet;
        itemKeySet = new HashSet<string>(
            Items.Select(x => x.EffectiveKey).OfType<string>(),
            StringComparer.Ordinal);

        if (!fromSource)
        {
            SyncAfterItemsChanged(oldItemKeys, canWrite: true);
            return;
        }

        itemsCleanup.Request(oldItemKeys);

        if (itemsCleanup.IsPending)
        {
            SyncAfterItemsChanged(oldItemKeys, canWrite: false);
        }
    }

    /// <summary>
    /// <see cref="SelectedKey"/> was set from outside: it becomes the selection (single modes) or is added to it
    /// (<see cref="SegmentedSelectionMode.Multiple"/>), as a change of <see cref="SelectedKeys"/> from outside would be.
    /// </summary>
    private void ApplySelectedKey(string? key)
    {
        isApplyingSelectedKey = true;

        try
        {
            if (SelectionMode == SegmentedSelectionMode.Multiple)
            {
                if (key is null)
                {
                    return;
                }

                WriteKeys(KeySelectionHelper.GetSelectionWith(GetCurrentKeys(), [key], []));
                SyncItemsFromKeys();

                var index = IndexOfKey(key);
                if (index >= 0)
                {
                    SetSelectedIndexSilently(index);
                }

                return;
            }

            WriteKeys(key is null ? [] : [key]);
            SyncFromExternalKeys();
        }
        finally
        {
            isApplyingSelectedKey = false;
        }
    }

    /// <summary>
    /// Sets <see cref="SelectedKey"/> from the selection: the first key in the single modes, the key of the most
    /// recently selected segment (or the last key) in <see cref="SegmentedSelectionMode.Multiple"/> mode.
    /// </summary>
    private void PublishSelectedKey()
    {
        if (isApplyingSelectedKey)
        {
            return;
        }

        var keys = GetCurrentKeys();
        string? key;

        if (SelectionMode == SegmentedSelectionMode.Multiple)
        {
            key = SelectedItem is { IsSelected: true, EffectiveKey: { } recent } && keys.Contains(recent, StringComparer.Ordinal)
                ? recent
                : keys.Count > 0 ? keys[^1] : null;
        }
        else
        {
            key = keys.Count > 0 ? keys[0] : null;
        }

        if (string.Equals(SelectedKey, key, StringComparison.Ordinal))
        {
            return;
        }

        isPublishingSelectedKey = true;

        try
        {
            SetCurrentValue(SelectedKeyProperty, key);
        }
        finally
        {
            isPublishingSelectedKey = false;
        }
    }

    /// <summary>
    /// Turns a member value (a string, a number, an enum, a Guid) into text without depending on the culture.
    /// </summary>
    private sealed class TextConverter : IValueConverter
    {
        public static readonly TextConverter Instance = new();

        public object? Convert(
            object? value,
            Type targetType,
            object? parameter,
            CultureInfo culture)
            => value is null
                ? null
                : System.Convert.ToString(value, CultureInfo.InvariantCulture);

        public object ConvertBack(
            object? value,
            Type targetType,
            object? parameter,
            CultureInfo culture)
            => throw new NotSupportedException();
    }
}