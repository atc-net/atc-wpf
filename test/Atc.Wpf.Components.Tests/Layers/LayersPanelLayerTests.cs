namespace Atc.Wpf.Components.Tests.Layers;

/// <summary>
/// <see cref="LayersPanelLayer"/> compares its keys as sets, so the same layers handed back in new sets are equal.
/// </summary>
public sealed class LayersPanelLayerTests
{
    [Fact]
    public void Layers_with_the_same_keys_in_new_sets_are_equal()
    {
        var a = new LayersPanelLayer("1", "One", SwitchesOn: LayersTestData.Keys("Numbers", "Names"), HiddenContent: LayersTestData.Keys("Signals"));
        var b = new LayersPanelLayer("1", "One", SwitchesOn: LayersTestData.Keys("Names", "Numbers"), HiddenContent: LayersTestData.Keys("Signals"));

        Assert.Equal(a, b);
        Assert.True(a == b);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    [Fact]
    public void The_color_takes_part_in_equality()
    {
        var a = new LayersPanelLayer("1", "A", Color: Color.FromRgb(1, 2, 3));

        Assert.Equal(a, a with { Color = Color.FromRgb(1, 2, 3) });
        Assert.Equal(a.GetHashCode(), (a with { Color = Color.FromRgb(1, 2, 3) }).GetHashCode());
        Assert.NotEqual(a, a with { Color = null });
        Assert.NotEqual(a, a with { Color = Color.FromArgb(0, 1, 2, 3) });
    }

    [Fact]
    public void No_set_and_an_empty_set_are_the_same()
    {
        var a = new LayersPanelLayer("1", "One");
        var b = new LayersPanelLayer("1", "One", SwitchesOn: LayersTestData.Keys(), HiddenContent: LayersTestData.Keys());

        Assert.Equal(a, b);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    [Fact]
    public void Layers_that_differ_in_anything_are_not_equal()
    {
        var a = new LayersPanelLayer("1", "One", SwitchesOn: LayersTestData.Keys("Numbers"), Tag: "x");

        Assert.NotEqual(a, a with { Id = "2" });
        Assert.NotEqual(a, a with { Name = "Two" });
        Assert.NotEqual(a, a with { IsShown = false });
        Assert.NotEqual(a, a with { IsLocked = true });
        Assert.NotEqual(a, a with { Elevation = 1 });
        Assert.NotEqual(a, a with { SwitchesOn = LayersTestData.Keys("Names") });
        Assert.NotEqual(a, a with { HiddenContent = LayersTestData.Keys("Signals") });
        Assert.NotEqual(a, a with { Tag = "y" });
    }

    [Fact]
    public void A_switch_is_on_when_its_key_is_in_and_content_is_shown_unless_its_key_is_hidden()
    {
        var layer = new LayersPanelLayer("1", "One", SwitchesOn: LayersTestData.Keys("Numbers"), HiddenContent: LayersTestData.Keys("Signals"));

        Assert.True(layer.IsSwitchOn("Numbers"));
        Assert.False(layer.IsSwitchOn("Names"));
        Assert.False(layer.IsContentShown("Signals"));
        Assert.True(layer.IsContentShown("Tracks"));
        Assert.False(new LayersPanelLayer("1", "One").IsSwitchOn("Numbers"));
        Assert.True(new LayersPanelLayer("1", "One").IsContentShown("Signals"));
    }
}