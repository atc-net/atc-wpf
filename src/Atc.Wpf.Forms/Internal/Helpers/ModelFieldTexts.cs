namespace Atc.Wpf.Forms.Internal.Helpers;

/// <summary>
/// The texts a field made from a model property takes from the property's attributes (label, watermark and group
/// heading), applied again in the app's new language when it changes. A text the application changes after it was
/// applied is left as the application set it.
/// </summary>
internal sealed class ModelFieldTexts
{
    private readonly DependencyProperty? watermarkProperty;
    private string? appliedLabel;
    private string? appliedWatermark;
    private string? appliedGroupHeader;

    /// <summary>
    /// Initializes a new instance of the <see cref="ModelFieldTexts"/> class.
    /// </summary>
    /// <param name="property">The model property the field is made from.</param>
    /// <param name="watermarkProperty">The field's watermark property, or null for a field without a watermark.</param>
    public ModelFieldTexts(
        PropertyInfo property,
        DependencyProperty? watermarkProperty)
    {
        ArgumentNullException.ThrowIfNull(property);

        Property = property;
        this.watermarkProperty = watermarkProperty;
    }

    /// <summary>
    /// Gets the model property the field is made from.
    /// </summary>
    public PropertyInfo Property { get; }

    /// <summary>
    /// Gets or sets the group identifier of the type the field belongs to, when the field is in a named group of its
    /// own; a form shows such groups under their type's group, in the same column. Null for every other field.
    /// </summary>
    public string? ColumnGroupIdentifier { get; set; }

    /// <summary>
    /// Gets or sets where the field's group heading comes from, read again on every switch of the language; null when
    /// the field's group has no heading of its own.
    /// </summary>
    public Func<string>? GroupHeaderSource { get; set; }

    /// <summary>
    /// Applies the texts in the app's current language.
    /// </summary>
    /// <param name="field">The field to apply them to.</param>
    public void Apply(LabelControlBase field)
    {
        ArgumentNullException.ThrowIfNull(field);

        appliedLabel = Set(field, LabelControlBase.LabelTextProperty, ModelDisplay.GetLabel(Property), appliedLabel);

        if (watermarkProperty is not null)
        {
            appliedWatermark = Set(field, watermarkProperty, ModelDisplay.GetWatermark(Property), appliedWatermark);
        }

        if (GroupHeaderSource is not null || appliedGroupHeader is not null)
        {
            appliedGroupHeader = Set(field, LabelControlBase.GroupHeaderProperty, GroupHeaderSource?.Invoke() ?? string.Empty, appliedGroupHeader);
        }
    }

    /// <summary>
    /// Sets a text unless the application changed it since it was last applied; returns what the field should be
    /// compared with next time.
    /// </summary>
    private static string? Set(
        LabelControlBase field,
        DependencyProperty property,
        string text,
        string? applied)
    {
        if (applied is not null &&
            !string.Equals(field.GetValue(property) as string, applied, StringComparison.Ordinal))
        {
            return applied;
        }

        field.SetValue(property, text);
        return text;
    }
}