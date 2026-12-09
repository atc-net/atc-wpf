namespace Atc.Wpf.Components.Layers;

/// <summary>
/// A switch the owner of a <see cref="LayersPanel"/> offers on every row, such as "show the product numbers" or, on the
/// fold-open line, "show the signals": its on and off icons and labels (also its tooltip and the name a screen reader
/// says) come from an <see cref="IconTogglePreset"/>, so they follow the app's language.
/// </summary>
public sealed class LayerSwitch
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LayerSwitch"/> class.
    /// </summary>
    /// <param name="key">The switch's key: what <see cref="LayersPanelLayer.SwitchesOn"/> or <see cref="LayersPanelLayer.HiddenContent"/> holds, and part of its automation id.</param>
    /// <param name="preset">The switch's icons, labels and colours, such as one of <see cref="IconTogglePresets"/> or the app's own.</param>
    public LayerSwitch(
        string key,
        IconTogglePreset preset)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentNullException.ThrowIfNull(preset);

        Key = key;
        Preset = preset;
    }

    /// <summary>
    /// Gets the switch's key.
    /// </summary>
    public string Key { get; }

    /// <summary>
    /// Gets the switch's icons, labels and colours.
    /// </summary>
    public IconTogglePreset Preset { get; }

    /// <summary>
    /// Gets a switch for each flag offered of a <see cref="FlagsAttribute"/> enum, in the order of the flags' values,
    /// each keyed by its flag's name: the content switches of an owner that keeps what is on a layer as flags (with
    /// <see cref="LayersPanelLayer.KeysOf{TEnum}"/> and <see cref="LayersPanelLayer.FlagsOf{TEnum}"/>). A member that
    /// combines flags offers each of its own.
    /// </summary>
    /// <typeparam name="TEnum">The flags enum.</typeparam>
    /// <param name="offered">The flags to offer a switch for.</param>
    /// <param name="preset">The switch's icons, labels and colours for a flag.</param>
    /// <returns>The switches.</returns>
    public static IReadOnlyList<LayerSwitch> FromFlags<TEnum>(
        TEnum offered,
        Func<TEnum, IconTogglePreset> preset)
        where TEnum : struct, Enum
    {
        ArgumentNullException.ThrowIfNull(preset);

        var bits = LayerFlags.BitsOf(offered);
        return LayerFlags.Of<TEnum>()
            .Where(x => (bits & x.Bits) != 0)
            .Select(x => new LayerSwitch(x.Name, preset(x.Flag)))
            .ToList();
    }
}