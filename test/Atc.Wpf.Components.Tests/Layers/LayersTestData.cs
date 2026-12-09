namespace Atc.Wpf.Components.Tests.Layers;

/// <summary>
/// Layers, switches and panels for the layers panel tests.
/// </summary>
internal static class LayersTestData
{
    public static LayerSwitch Numbers { get; } = new("Numbers", IconTogglePresets.Number);

    public static LayerSwitch Names { get; } = new("Names", IconTogglePresets.Text);

    public static LayerSwitch Tracks { get; } = new("Tracks", IconTogglePresets.Grid);

    public static LayerSwitch Signals { get; } = new("Signals", IconTogglePresets.Light);

    /// <summary>
    /// Gets layers <c>1</c> to <c>count</c>, bottom first, named <c>Layer-1</c> and so on, at elevations 0, 20, 40, …
    /// </summary>
    /// <param name="count">How many.</param>
    /// <returns>The layers, bottom first.</returns>
    public static List<LayersPanelLayer> Layers(int count)
        => Enumerable.Range(1, count)
            .Select(i => new LayersPanelLayer(
                i.ToString(CultureInfo.InvariantCulture),
                "Layer-" + i.ToString(CultureInfo.InvariantCulture),
                Elevation: (i - 1) * 20))
            .ToList();

    public static IReadOnlySet<string> Keys(params string[] keys)
        => new HashSet<string>(keys, StringComparer.Ordinal);

    /// <summary>
    /// Gets a panel with every feature, the two row switches and the two content switches, showing layers.
    /// </summary>
    /// <param name="count">How many layers.</param>
    /// <returns>The panel's view model.</returns>
    public static LayersPanelViewModel Panel(int count = 3)
    {
        var panel = new LayersPanelViewModel
        {
            Switches = [Numbers, Names],
            ContentSwitches = [Tracks, Signals],
        };
        panel.Show(Layers(count));
        return ShowAll(panel);
    }

    /// <summary>
    /// Shows every part that is hidden by default: the lock, the elevation, the grip and the color.
    /// </summary>
    /// <param name="panel">The panel's view model.</param>
    /// <returns>The same view model.</returns>
    public static LayersPanelViewModel ShowAll(LayersPanelViewModel panel)
    {
        panel.ShowLock = true;
        panel.ShowElevation = true;
        panel.ShowReorder = true;
        panel.ShowColor = true;
        return panel;
    }

    public static List<string> Ids(LayersPanelViewModel panel)
        => panel.Layers.Select(x => x.Id).ToList();
}