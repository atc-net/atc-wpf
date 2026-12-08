// ReSharper disable once CheckNamespace
#pragma warning disable IDE0130
namespace Atc.Wpf.Components.Toolboxes;

/// <summary>
/// Picks an item's look: the <see cref="DataTemplate"/> for its type (or a base type) in the resources around the
/// toolbox, else the plain one that shows its title.
/// </summary>
internal sealed class ToolboxItemTemplateSelector : DataTemplateSelector
{
    /// <summary>
    /// Gets or sets the template used when the item's type has none.
    /// </summary>
    public DataTemplate? Fallback { get; set; }

    /// <inheritdoc />
    public override DataTemplate? SelectTemplate(
        object item,
        DependencyObject container)
    {
        if (item is not null && container is FrameworkElement element)
        {
            for (var type = item.GetType(); type is not null && type != typeof(object); type = type.BaseType)
            {
                if (element.TryFindResource(new DataTemplateKey(type)) is DataTemplate template)
                {
                    return template;
                }
            }
        }

        return Fallback;
    }
}