namespace Atc.Wpf.Sample.SamplesWpfComponents.Toolboxes;

/// <summary>
/// A thing to put on the drawing: its icon is also what is drawn, at its size.
/// </summary>
public sealed class SampleToolboxItem : IToolboxItem
{
    public SampleToolboxItem(
        string key,
        string title,
        string? groupName,
        string? kind,
        Geometry icon,
        Size size)
    {
        Key = key;
        Title = title;
        GroupName = groupName;
        Kind = kind;
        Icon = icon;
        Size = size;
    }

    public string Key { get; }

    public string AutomationId
        => "ToolboxItem_" + Key;

    public string Title { get; }

    public string? GroupName { get; }

    public string? ToolTip
        => string.Create(CultureInfo.CurrentCulture, $"{Title}: drag it onto the drawing, or double-click it");

    /// <summary>
    /// The category key: the tab sorts its items by it.
    /// </summary>
    public string? Kind { get; }

    public Geometry Icon { get; }

    public Size Size { get; }

    public bool IsText
        => Kind is null && GroupName is null;
}