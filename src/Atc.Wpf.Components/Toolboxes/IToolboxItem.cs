namespace Atc.Wpf.Components.Toolboxes;

/// <summary>
/// One thing in a <see cref="Toolbox"/> that can be dragged out. Its look comes from a <see cref="DataTemplate"/> for
/// its type in the resources around the toolbox; without one it shows its <see cref="Title"/>.
/// </summary>
/// <remarks>
/// Implement the members as public properties: the list groups by <see cref="GroupName"/> with a binding path.
/// </remarks>
public interface IToolboxItem
{
    /// <summary>
    /// Gets the automation id of the item's row, e.g. <c>Shape_Rectangle</c>.
    /// </summary>
    string AutomationId { get; }

    /// <summary>
    /// Gets the item's name: the row's UI Automation name, and what the filter searches by default.
    /// </summary>
    string Title { get; }

    /// <summary>
    /// Gets the name of the group the item is listed under, or <see langword="null"/> for none.
    /// </summary>
    string? GroupName { get; }

    /// <summary>
    /// Gets the text shown when the pointer rests on the item, or <see langword="null"/> for none.
    /// </summary>
    string? ToolTip { get; }
}