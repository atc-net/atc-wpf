namespace Atc.Wpf.Components.Tests.Layers;

/// <summary>
/// An owner that keeps what is on a layer as a <see cref="FlagsAttribute"/> enum: the content switches from the flags
/// (<see cref="LayerSwitch.FromFlags{TEnum}"/>), and the flags as keys and back (<see cref="LayersPanelLayer.KeysOf{TEnum}"/>,
/// <see cref="LayersPanelLayer.FlagsOf{TEnum}"/>), keyed by the flags' names.
/// </summary>
public sealed class LayerFlagsTests
{
    [Flags]
    public enum Content
    {
        None = 0,
        Tracks = 1,
        Signals = 2,
        Buildings = 4,
        Roads = 8,
        Terrain = 16,
        Rails = Tracks | Signals,
    }

    [Flags]
    [SuppressMessage("Design", "CA1028:Enum Storage should be Int32", Justification = "A flags enum on a byte is what the test is about.")]
    public enum SmallContent : byte
    {
        None = 0,
        Labels = 1,
        Numbers = 128,
    }

    [Fact]
    public void The_switches_are_the_offered_flags_in_their_order_named_by_them()
    {
        var offered = Content.Terrain | Content.Tracks | Content.Buildings;
        var asked = new List<Content>();

        var switches = LayerSwitch.FromFlags(offered, x =>
        {
            asked.Add(x);
            return x == Content.Tracks ? IconTogglePresets.Text : IconTogglePresets.Number;
        });

        Assert.Equal(["Tracks", "Buildings", "Terrain"], switches.Select(x => x.Key), StringComparer.Ordinal);
        Assert.Equal([Content.Tracks, Content.Buildings, Content.Terrain], asked);
        Assert.Same(IconTogglePresets.Text, switches[0].Preset);
        Assert.Same(IconTogglePresets.Number, switches[1].Preset);
    }

    [Fact]
    public void A_combined_flag_offers_each_of_its_own_and_no_flags_offer_nothing()
    {
        Assert.Equal(["Tracks", "Signals"], LayerSwitch.FromFlags(Content.Rails, _ => IconTogglePresets.Text).Select(x => x.Key), StringComparer.Ordinal);
        Assert.Empty(LayerSwitch.FromFlags(Content.None, _ => IconTogglePresets.Text));
    }

    [Fact]
    public void The_keys_of_flags_are_their_names_and_back()
    {
        var keys = LayersPanelLayer.KeysOf(Content.Signals | Content.Roads);

        Assert.True(keys.SetEquals(["Signals", "Roads"]));
        Assert.True(LayersPanelLayer.KeysOf(Content.Rails).SetEquals(["Tracks", "Signals"]));
        Assert.Empty(LayersPanelLayer.KeysOf(Content.None));
        Assert.Equal(Content.Signals | Content.Roads, LayersPanelLayer.FlagsOf<Content>(keys));
    }

    [Fact]
    public void Keys_that_are_no_flag_are_left_out_and_no_keys_are_no_flags()
    {
        var keys = LayersTestData.Keys("Signals", "Labels", "signals", "Rails", "2");

        Assert.Equal(Content.Signals, LayersPanelLayer.FlagsOf<Content>(keys));
        Assert.Equal(Content.None, LayersPanelLayer.FlagsOf<Content>(null));
    }

    [Fact]
    public void Flags_on_a_byte_work_as_well()
    {
        var keys = LayersPanelLayer.KeysOf(SmallContent.Numbers | SmallContent.Labels);

        Assert.True(keys.SetEquals(["Labels", "Numbers"]));
        Assert.Equal(SmallContent.Numbers | SmallContent.Labels, LayersPanelLayer.FlagsOf<SmallContent>(keys));
        Assert.Equal(["Labels", "Numbers"], LayerSwitch.FromFlags(SmallContent.Numbers | SmallContent.Labels, _ => IconTogglePresets.Text).Select(x => x.Key), StringComparer.Ordinal);
    }

    [Fact]
    public void A_layer_from_flags_is_the_layer_from_keys()
    {
        var fromFlags = new LayersPanelLayer("1", "One", HiddenContent: LayersPanelLayer.KeysOf(Content.Roads | Content.Terrain));
        var fromKeys = new LayersPanelLayer("1", "One", HiddenContent: LayersTestData.Keys("Terrain", "Roads"));

        Assert.Equal(fromKeys, fromFlags);
        Assert.True(fromFlags.IsContentShown(nameof(Content.Tracks)));
        Assert.False(fromFlags.IsContentShown(nameof(Content.Roads)));
    }
}