// ReSharper disable InvertIf
// ReSharper disable ForeachCanBePartlyConvertedToQueryUsingAnotherGetEnumerator
namespace Atc.Wpf.Forms.PropertyEditing.Factories;

/// <summary>
/// Factory for creating property grid editors based on property types.
/// </summary>
/// <remarks>
/// An editor registered with <see cref="RegisterEditor"/> that can edit a property is used before the built-in
/// editors when its <see cref="Abstractions.IPropertyGridEditor.Priority"/> is 0 (the default) or more; the priority
/// chooses between registered editors (the one registered last wins a tie). A registered editor with a negative
/// priority is a fallback: it is compared with the built-in editors by priority, and wins a tie.
/// </remarks>
public sealed class PropertyGridEditorFactory
{
    private readonly List<Abstractions.IPropertyGridEditor> builtInEditors = [];
    private readonly List<Abstractions.IPropertyGridEditor> registeredEditors = [];
    private readonly Dictionary<Type, Abstractions.IPropertyGridEditor?> editorCache = [];

    /// <summary>
    /// Initializes a new instance of the <see cref="PropertyGridEditorFactory"/> class.
    /// </summary>
    public PropertyGridEditorFactory()
        => RegisterDefaultEditors();

    /// <summary>
    /// Registers a custom editor.
    /// </summary>
    /// <param name="editor">The editor to register.</param>
    public void RegisterEditor(Abstractions.IPropertyGridEditor editor)
    {
        ArgumentNullException.ThrowIfNull(editor);

        registeredEditors.Add(editor);
        editorCache.Clear(); // Clear cache when new editor is added
    }

    /// <summary>
    /// Gets the appropriate editor for the specified property item.
    /// </summary>
    /// <param name="item">The property grid item.</param>
    /// <returns>The editor for the property, or null if no suitable editor is found.</returns>
    public Abstractions.IPropertyGridEditor? GetEditor(PropertyGridItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        // Check for custom editor attribute first
        var customEditorAttr = item.GetAttribute<Attributes.PropertyGridEditorAttribute>();
        if (customEditorAttr is not null)
        {
            return CreateEditorInstance(customEditorAttr.EditorType);
        }

        // An editor can choose by the property's attributes, so only a property without attributes uses the cache.
        var propertyType = item.PropertyType;
        var canUseCache = item.Attributes.Count == 0;

        if (canUseCache &&
            editorCache.TryGetValue(propertyType, out var cachedEditor))
        {
            return cachedEditor;
        }

        var editor = FindBestEditor(registeredEditors, propertyType, item.Attributes, laterWinsATie: true);
        if (editor is null || editor.Priority < 0)
        {
            var builtInEditor = FindBestEditor(builtInEditors, propertyType, item.Attributes, laterWinsATie: false);
            if (builtInEditor is not null &&
                (editor is null || builtInEditor.Priority > editor.Priority))
            {
                editor = builtInEditor;
            }
        }

        if (canUseCache)
        {
            editorCache[propertyType] = editor;
        }

        return editor;
    }

    /// <summary>
    /// Creates an editor control for the specified property item.
    /// </summary>
    /// <param name="item">The property grid item.</param>
    /// <returns>The editor framework element, or null if no suitable editor is found.</returns>
    public FrameworkElement? CreateEditorControl(PropertyGridItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        var editor = GetEditor(item);
        if (editor is null)
        {
            return null;
        }

        var control = editor.CreateEditor(item);
        editor.BindToProperty(control, item);
        return control;
    }

    private void RegisterDefaultEditors()
    {
        builtInEditors.Add(new Editors.BooleanPropertyEditor());
        builtInEditors.Add(new Editors.StringPropertyEditor());
        builtInEditors.Add(new Editors.IntegerPropertyEditor());
        builtInEditors.Add(new Editors.DecimalPropertyEditor());
        builtInEditors.Add(new Editors.EnumPropertyEditor());
        builtInEditors.Add(new Editors.DateTimePropertyEditor());
        builtInEditors.Add(new Editors.TimeOnlyPropertyEditor());
        builtInEditors.Add(new Editors.ColorPropertyEditor());
        builtInEditors.Add(new Editors.BrushPropertyEditor());
        builtInEditors.Add(new Editors.ThicknessPropertyEditor());
        builtInEditors.Add(new Editors.FileInfoPropertyEditor());
        builtInEditors.Add(new Editors.DirectoryInfoPropertyEditor());
        builtInEditors.Add(new Editors.NestedObjectPropertyEditor());
    }

    private static Abstractions.IPropertyGridEditor? FindBestEditor(
        List<Abstractions.IPropertyGridEditor> editors,
        Type propertyType,
        IReadOnlyList<Attribute> attributes,
        bool laterWinsATie)
    {
        Abstractions.IPropertyGridEditor? bestEditor = null;
        var bestPriority = int.MinValue;

        foreach (var editor in editors)
        {
            var isBetter = editor.Priority > bestPriority ||
                           (laterWinsATie && bestEditor is not null && editor.Priority == bestPriority);
            if ((isBetter || bestEditor is null) && editor.CanEdit(propertyType, attributes))
            {
                bestEditor = editor;
                bestPriority = editor.Priority;
            }
        }

        return bestEditor;
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "OK")]
    private static Abstractions.IPropertyGridEditor? CreateEditorInstance(
        Type editorType)
    {
        try
        {
            return Activator.CreateInstance(editorType) as Abstractions.IPropertyGridEditor;
        }
        catch (Exception ex)
        {
            Trace.TraceError($"Failed to create editor instance of type {editorType}: {ex.Message}");
            return null;
        }
    }
}