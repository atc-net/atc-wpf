namespace Atc.Wpf.Forms.PropertyEditing.Editors;

/// <summary>
/// Property editor for FileInfo values using a FilePicker control.
/// </summary>
public sealed class FileInfoPropertyEditor : PropertyGridEditorBase
{
    /// <inheritdoc />
    public override IReadOnlyList<Type> SupportedTypes { get; } = [typeof(FileInfo)];

    /// <inheritdoc />
    public override int Priority => 100;

    /// <inheritdoc />
    public override FrameworkElement CreateEditor(PropertyGridItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        var filePicker = new FilePicker
        {
            IsEnabled = !item.IsReadOnly,
            VerticalAlignment = VerticalAlignment.Center,
        };

        return filePicker;
    }

    /// <inheritdoc />
    public override void BindToProperty(
        FrameworkElement editor,
        PropertyGridItem item)
    {
        ArgumentNullException.ThrowIfNull(editor);
        ArgumentNullException.ThrowIfNull(item);

        if (editor is not FilePicker filePicker)
        {
            return;
        }

        // Set initial value
        if (item.Value is FileInfo fileInfo)
        {
            filePicker.Value = fileInfo;
        }

        // Bind for two-way updates (on every change, not only when focus leaves: the picker's
        // browse button and its UI Automation Value pattern set the value without a focus change)
        filePicker.ValueChanged += (_, _) =>
        {
            item.Value = filePicker.Value;
        };

        // Subscribe to property changes
        SubscribeToItemChanges(
            editor,
            item,
            (_, e) =>
            {
                if (e.PropertyName == nameof(PropertyGridItem.Value))
                {
                    filePicker.Value = item.Value as FileInfo;
                }
            });
    }
}