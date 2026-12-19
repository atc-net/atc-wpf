namespace Atc.Wpf.Forms.PropertyEditing;

/// <summary>
/// Represents a property item in the PropertyGrid control.
/// </summary>
public sealed class PropertyGridItem : INotifyPropertyChanged
{
    private object? value;
    private bool isExpanded;

    /// <summary>
    /// Initializes a new instance of the <see cref="PropertyGridItem"/> class.
    /// </summary>
    /// <param name="propertyInfo">The property info for this item.</param>
    /// <param name="parentObject">The parent object that contains the property.</param>
    /// <param name="attributes">The attributes applied to the property.</param>
    public PropertyGridItem(
        PropertyInfo propertyInfo,
        object parentObject,
        IReadOnlyList<Attribute> attributes)
    {
        ArgumentNullException.ThrowIfNull(propertyInfo);
        ArgumentNullException.ThrowIfNull(parentObject);
        ArgumentNullException.ThrowIfNull(attributes);

        PropertyInfo = propertyInfo;
        ParentObject = parentObject;
        Attributes = attributes;

        PropertyName = propertyInfo.Name;
        PropertyType = propertyInfo.PropertyType;
        DisplayName = ModelDisplay.GetLabel(propertyInfo);
        Description = ModelDisplay.GetDescription(propertyInfo);
        Order = ModelDisplay.GetOrder(propertyInfo);
        (CategoryKey, Category, HasOwnCategory) = GetCategory(propertyInfo, attributes);
        IsReadOnly = DetermineIsReadOnly(propertyInfo, attributes);
        value = propertyInfo.GetValue(parentObject);
        Children = new ObservableCollection<PropertyGridItem>();
    }

    /// <inheritdoc />
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Gets the property name.
    /// </summary>
    public string PropertyName { get; }

    /// <summary>
    /// Gets the display name for the property, in the app's language when it has a resource type: from
    /// <see cref="DisplayAttribute.Name"/>, else <see cref="DisplayNameAttribute"/>, else formatted from the property name.
    /// </summary>
    public string DisplayName { get; }

    /// <summary>
    /// Gets the description of the property: from <see cref="DisplayAttribute.Description"/>, else
    /// <see cref="DescriptionAttribute"/>.
    /// </summary>
    public string Description { get; }

    /// <summary>
    /// Gets the category of the property: the text of its <see cref="DisplayAttribute.GroupName"/>, else its
    /// <see cref="CategoryAttribute"/>, else "Misc".
    /// </summary>
    public string Category { get; }

    /// <summary>
    /// Gets the type of the property.
    /// </summary>
    public Type PropertyType { get; }

    /// <summary>
    /// Gets or sets the current value of the property.
    /// </summary>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "OK")]
    public object? Value
    {
        get => value;
        set
        {
            if (Equals(this.value, value))
            {
                return;
            }

            var oldValue = this.value;
            this.value = value;

            // Update the property on the parent object
            if (!IsReadOnly && PropertyInfo.CanWrite)
            {
                try
                {
                    PropertyInfo.SetValue(ParentObject, value);
                }
                catch (Exception ex)
                {
                    // Revert to old value if setting fails
                    this.value = oldValue;
                    Trace.TraceError($"Failed to set property {PropertyName}: {ex.Message}");
                    return;
                }
            }

            OnPropertyChanged();
        }
    }

    /// <summary>
    /// Gets a value indicating whether the property is read-only.
    /// </summary>
    public bool IsReadOnly { get; }

    /// <summary>
    /// Gets or sets a value indicating whether the nested object is expanded.
    /// </summary>
    public bool IsExpanded
    {
        get => isExpanded;
        set
        {
            if (isExpanded == value)
            {
                return;
            }

            isExpanded = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// Gets a value indicating whether this property has nested children.
    /// </summary>
    public bool HasChildren => Children.Count > 0;

    /// <summary>
    /// Gets the child property items for complex/nested objects.
    /// </summary>
    public ObservableCollection<PropertyGridItem> Children { get; }

    /// <summary>
    /// Gets the attributes applied to this property.
    /// </summary>
    public IReadOnlyList<Attribute> Attributes { get; }

    /// <summary>
    /// Gets the PropertyInfo for this property.
    /// </summary>
    internal PropertyInfo PropertyInfo { get; }

    /// <summary>
    /// Gets the parent object that contains this property.
    /// </summary>
    internal object ParentObject { get; }

    /// <summary>
    /// Gets the key the grid groups the property's category by: the <see cref="DisplayAttribute.GroupName"/> as
    /// written, or the <see cref="Category"/>; two group names with the same text in a language stay apart.
    /// </summary>
    internal string CategoryKey { get; }

    /// <summary>
    /// Gets a value indicating whether the property names its category, by a group name or a category attribute; the
    /// grid names the category of the rest.
    /// </summary>
    internal bool HasOwnCategory { get; }

    /// <summary>
    /// Gets the property's <see cref="DisplayAttribute.Order"/>, or a large number when it has none.
    /// </summary>
    internal int Order { get; }

    /// <summary>
    /// Gets or sets the place of the property among its type's properties as they were read: the declared order, which
    /// <see cref="PropertySortMode.NoSort"/> keeps and the other sort orders fall back on.
    /// </summary>
    internal int DeclaredIndex { get; set; }

    /// <summary>
    /// Refreshes the value from the parent object. A getter that throws keeps the last value, with a trace warning.
    /// </summary>
    public void RefreshValue()
    {
        try
        {
            var currentValue = PropertyInfo.GetValue(ParentObject);
            if (!Equals(value, currentValue))
            {
                value = currentValue;
                OnPropertyChanged(nameof(Value));
            }
        }
        catch (TargetInvocationException ex)
        {
            Trace.TraceWarning($"PropertyGrid is keeping the last value of a property whose getter threw: {ParentObject.GetType().Name}.{PropertyName}: {ex.InnerException?.Message}");
        }

        // Refresh children as well
        foreach (var child in Children)
        {
            child.RefreshValue();
        }
    }

    /// <summary>
    /// Gets an attribute of the specified type from this property.
    /// </summary>
    /// <typeparam name="T">The type of attribute to get.</typeparam>
    /// <returns>The attribute if found; otherwise, null.</returns>
    public T? GetAttribute<T>()
        where T : Attribute
        => Attributes
            .OfType<T>()
            .FirstOrDefault();

    /// <summary>
    /// Gets the property's category: its <see cref="DisplayAttribute.GroupName"/>, with the name's text in the app's
    /// language; else its <see cref="CategoryAttribute"/>; else the grid's own category for the rest.
    /// </summary>
    private static (string Key, string Text, bool IsOwn) GetCategory(
        PropertyInfo propertyInfo,
        IReadOnlyList<Attribute> attributes)
    {
        if (ModelDisplay.GetGroupName(propertyInfo) is { } groupName)
        {
            return (groupName.Key, groupName.Text, true);
        }

        var categoryAttr = attributes.OfType<CategoryAttribute>().FirstOrDefault();
        return categoryAttr is null
            ? ("Misc", "Misc", false)
            : (categoryAttr.Category, categoryAttr.Category, true);
    }

    private static bool DetermineIsReadOnly(
        PropertyInfo propertyInfo,
        IReadOnlyList<Attribute> attributes)
    {
        // Check if property has a setter
        if (!propertyInfo.CanWrite)
        {
            return true;
        }

        // Check for ReadOnlyAttribute
        var readOnlyAttr = attributes.OfType<ReadOnlyAttribute>().FirstOrDefault();
        return readOnlyAttr is { IsReadOnly: true };
    }

    private void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}