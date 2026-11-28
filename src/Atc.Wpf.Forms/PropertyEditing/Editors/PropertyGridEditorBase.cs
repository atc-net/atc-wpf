namespace Atc.Wpf.Forms.PropertyEditing.Editors;

/// <summary>
/// Base class for property grid editors.
/// </summary>
public abstract class PropertyGridEditorBase : Abstractions.IPropertyGridEditor
{
    /// <inheritdoc />
    public abstract IReadOnlyList<Type> SupportedTypes { get; }

    /// <inheritdoc />
    public virtual int Priority => 0;

    /// <inheritdoc />
    public virtual bool CanEdit(
        Type propertyType,
        IReadOnlyList<Attribute> attributes)
    {
        var nonNullableType = Nullable.GetUnderlyingType(propertyType) ?? propertyType;
        return SupportedTypes.Any(t => t.IsAssignableFrom(nonNullableType));
    }

    /// <inheritdoc />
    public abstract FrameworkElement CreateEditor(PropertyGridItem item);

    /// <inheritdoc />
    public abstract void BindToProperty(
        FrameworkElement editor,
        PropertyGridItem item);

    /// <summary>
    /// Subscribes <paramref name="handler"/> to <paramref name="item"/>'s property changes for as long as
    /// <paramref name="editor"/> is in use: it is removed when the editor is unloaded, so a discarded editor is
    /// not kept alive by a longer-lived item, and added again (with a <see cref="PropertyGridItem.Value"/>
    /// change to catch up) when the editor is loaded again.
    /// </summary>
    /// <param name="editor">The editor control.</param>
    /// <param name="item">The property grid item the editor shows.</param>
    /// <param name="handler">The handler that updates the editor from the item.</param>
    protected static void SubscribeToItemChanges(
        FrameworkElement editor,
        PropertyGridItem item,
        PropertyChangedEventHandler handler)
    {
        ArgumentNullException.ThrowIfNull(editor);
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(handler);

        var isSubscribed = true;
        item.PropertyChanged += handler;

        editor.Unloaded += (_, _) =>
        {
            if (!isSubscribed)
            {
                return;
            }

            item.PropertyChanged -= handler;
            isSubscribed = false;
        };

        editor.Loaded += (_, _) =>
        {
            if (isSubscribed)
            {
                return;
            }

            item.PropertyChanged += handler;
            isSubscribed = true;
            handler(item, new PropertyChangedEventArgs(nameof(PropertyGridItem.Value)));
        };
    }

    /// <summary>
    /// Gets the non-nullable type from the property type.
    /// </summary>
    /// <param name="type">The property type.</param>
    /// <returns>The underlying type if nullable; otherwise, the original type.</returns>
    protected static Type GetNonNullableType(Type type)
        => Nullable.GetUnderlyingType(type) ?? type;

    /// <summary>
    /// Determines if the property type is nullable.
    /// </summary>
    /// <param name="type">The property type.</param>
    /// <returns><c>true</c> if the type is nullable; otherwise, <c>false</c>.</returns>
    protected static bool IsNullable(Type type)
    {
        ArgumentNullException.ThrowIfNull(type);
        return Nullable.GetUnderlyingType(type) is not null ||
               !type.IsValueType;
    }
}