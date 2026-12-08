namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Says what to do when a list or grid has nothing to show: content laid over an <see cref="ItemsControl"/>
/// (a <see cref="DataGrid"/>, <see cref="ListBox"/>, <see cref="ListView"/>, ...) while it shows no items. When a
/// filter hides every item, <see cref="FilteredContentProperty">FilteredContent</see> is shown instead.
/// </summary>
/// <remarks>
/// <para>
/// The content is laid over the items area in an adorner: below a data grid's column headers, which stay. Clicks go
/// through it to the control, except on a button such as the one of an <see cref="EmptyStateMessage"/>. A text is
/// centred, wrapped, in the theme's <c>AtcApps.Brushes.Gray5</c> and font size 16.
/// </para>
/// <para>
/// "Filtered" means the control shows no items while its source has some: a filter of the collection view, a
/// <see cref="DataGrids.DataGridFilter"/> or a <see cref="System.Data.DataView.RowFilter"/> hides them all. The new-item
/// row of a <see cref="DataGrid"/> is not an item.
/// </para>
/// </remarks>
/// <example>
/// <code language="xml">
/// &lt;DataGrid
///     ItemsSource="{Binding Path=Cameras}"
///     atc:EmptyState.Content="No cameras yet"
///     atc:EmptyState.FilteredContent="No camera matches the filter" /&gt;
/// </code>
/// </example>
public static class EmptyState
{
    /// <summary>
    /// What is shown while the control has no items: a text, an <see cref="EmptyStateMessage"/> or any content.
    /// </summary>
    public static readonly DependencyProperty ContentProperty = DependencyProperty.RegisterAttached(
        "Content",
        typeof(object),
        typeof(EmptyState),
        new PropertyMetadata(defaultValue: null, OnSettingChanged));

    /// <summary>
    /// What is shown while a filter hides every item. Without it, <see cref="ContentProperty">Content</see> is shown
    /// then too.
    /// </summary>
    public static readonly DependencyProperty FilteredContentProperty = DependencyProperty.RegisterAttached(
        "FilteredContent",
        typeof(object),
        typeof(EmptyState),
        new PropertyMetadata(defaultValue: null, OnSettingChanged));

    /// <summary>
    /// The template that shows <see cref="ContentProperty">Content</see> and
    /// <see cref="FilteredContentProperty">FilteredContent</see>. Use it in a style shared by several controls: an
    /// element given as content can be shown in one place only.
    /// </summary>
    public static readonly DependencyProperty ContentTemplateProperty = DependencyProperty.RegisterAttached(
        "ContentTemplate",
        typeof(DataTemplate),
        typeof(EmptyState),
        new PropertyMetadata(defaultValue: null, OnSettingChanged));

    private static readonly DependencyPropertyKey IsEmptyPropertyKey = DependencyProperty.RegisterAttachedReadOnly(
        "IsEmpty",
        typeof(bool),
        typeof(EmptyState),
        new PropertyMetadata(BooleanBoxes.FalseBox));

    /// <summary>
    /// Whether the control shows no items (also when a filter hides them all), for triggers. Kept while
    /// <see cref="ContentProperty">Content</see> or <see cref="FilteredContentProperty">FilteredContent</see> is set.
    /// </summary>
    public static readonly DependencyProperty IsEmptyProperty = IsEmptyPropertyKey.DependencyProperty;

    private static readonly DependencyProperty TrackerProperty = DependencyProperty.RegisterAttached(
        "Tracker",
        typeof(EmptyStateTracker),
        typeof(EmptyState),
        new PropertyMetadata(defaultValue: null));

    /// <summary>
    /// Gets what is shown while the control has no items.
    /// </summary>
    /// <param name="control">The control.</param>
    /// <returns>The content, or <see langword="null"/>.</returns>
    [AttachedPropertyBrowsableForType(typeof(ItemsControl))]
    public static object? GetContent(ItemsControl control)
    {
        ArgumentNullException.ThrowIfNull(control);
        return control.GetValue(ContentProperty);
    }

    /// <summary>
    /// Sets what is shown while the control has no items.
    /// </summary>
    /// <param name="control">The control.</param>
    /// <param name="value">A text, an <see cref="EmptyStateMessage"/> or any content.</param>
    public static void SetContent(
        ItemsControl control,
        object? value)
    {
        ArgumentNullException.ThrowIfNull(control);
        control.SetValue(ContentProperty, value);
    }

    /// <summary>
    /// Gets what is shown while a filter hides every item.
    /// </summary>
    /// <param name="control">The control.</param>
    /// <returns>The content, or <see langword="null"/>.</returns>
    [AttachedPropertyBrowsableForType(typeof(ItemsControl))]
    public static object? GetFilteredContent(ItemsControl control)
    {
        ArgumentNullException.ThrowIfNull(control);
        return control.GetValue(FilteredContentProperty);
    }

    /// <summary>
    /// Sets what is shown while a filter hides every item.
    /// </summary>
    /// <param name="control">The control.</param>
    /// <param name="value">A text, an <see cref="EmptyStateMessage"/> or any content.</param>
    public static void SetFilteredContent(
        ItemsControl control,
        object? value)
    {
        ArgumentNullException.ThrowIfNull(control);
        control.SetValue(FilteredContentProperty, value);
    }

    /// <summary>
    /// Gets the template that shows the content.
    /// </summary>
    /// <param name="control">The control.</param>
    /// <returns>The template, or <see langword="null"/>.</returns>
    [AttachedPropertyBrowsableForType(typeof(ItemsControl))]
    public static DataTemplate? GetContentTemplate(ItemsControl control)
    {
        ArgumentNullException.ThrowIfNull(control);
        return (DataTemplate?)control.GetValue(ContentTemplateProperty);
    }

    /// <summary>
    /// Sets the template that shows the content.
    /// </summary>
    /// <param name="control">The control.</param>
    /// <param name="value">The template.</param>
    public static void SetContentTemplate(
        ItemsControl control,
        DataTemplate? value)
    {
        ArgumentNullException.ThrowIfNull(control);
        control.SetValue(ContentTemplateProperty, value);
    }

    /// <summary>
    /// Gets whether the control shows no items.
    /// </summary>
    /// <param name="control">The control.</param>
    /// <returns><see langword="true"/> when it shows no items.</returns>
    [AttachedPropertyBrowsableForType(typeof(ItemsControl))]
    public static bool GetIsEmpty(ItemsControl control)
    {
        ArgumentNullException.ThrowIfNull(control);
        return (bool)control.GetValue(IsEmptyProperty);
    }

    internal static void SetIsEmpty(
        ItemsControl control,
        bool value)
        => control.SetValue(IsEmptyPropertyKey, BooleanBoxes.Box(value));

    internal static void ClearIsEmpty(ItemsControl control)
        => control.ClearValue(IsEmptyPropertyKey);

    internal static EmptyStateTracker? GetTracker(ItemsControl control)
        => (EmptyStateTracker?)control.GetValue(TrackerProperty);

    private static void OnSettingChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is not ItemsControl control)
        {
            return;
        }

        var tracker = GetTracker(control);

        if (GetContent(control) is null && GetFilteredContent(control) is null)
        {
            if (tracker is not null)
            {
                tracker.Stop();
                control.ClearValue(TrackerProperty);
            }

            return;
        }

        if (tracker is null)
        {
            control.SetValue(TrackerProperty, new EmptyStateTracker(control));
        }
        else
        {
            tracker.OnSettingsChanged();
        }
    }
}