namespace Atc.Wpf.Components.Tests.Layers;

/// <summary>
/// <see cref="LayerOrdering"/> moves the layers and leaves the elevations where they are, and works out where a dropped
/// row lands.
/// </summary>
public sealed class LayerOrderingTests
{
    [Fact]
    public void Moving_the_bottom_layer_to_the_top_keeps_the_elevations_in_place()
    {
        var layers = LayersTestData.Layers(3);

        var moved = LayerOrdering.Move(layers, from: 0, to: 2);

        Assert.Equal(["2", "3", "1"], moved.Select(x => x.Id), StringComparer.Ordinal);
        Assert.Equal([0d, 20d, 40d], moved.Select(x => x.Elevation));
    }

    [Fact]
    public void Elevations_in_any_order_are_handed_out_from_low_to_high()
    {
        IReadOnlyList<LayersPanelLayer> layers =
        [
            new("a", "A", Elevation: 30),
            new("b", "B", Elevation: 0),
            new("c", "C", Elevation: 10),
        ];

        var moved = LayerOrdering.Move(layers, from: 2, to: 0);

        Assert.Equal(["c", "a", "b"], moved.Select(x => x.Id), StringComparer.Ordinal);
        Assert.Equal([0d, 10d, 30d], moved.Select(x => x.Elevation));
    }

    [Fact]
    public void A_move_to_the_same_place_changes_nothing()
    {
        var layers = LayersTestData.Layers(3);

        Assert.Same(layers, LayerOrdering.Move(layers, 1, 1));
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(3, 0)]
    [InlineData(0, -1)]
    [InlineData(0, 3)]
    public void A_place_outside_the_layers_is_refused(
        int from,
        int to)
        => Assert.Throws<ArgumentOutOfRangeException>(() => LayerOrdering.Move(LayersTestData.Layers(3), from, to));

    [Theory]
    [InlineData(0, 0, false, 0)] // onto itself
    [InlineData(0, 0, true, 0)]
    [InlineData(0, 1, false, 0)] // just above the next row: where it is
    [InlineData(0, 1, true, 1)]
    [InlineData(0, 2, false, 1)]
    [InlineData(2, 0, false, 0)] // above the first row
    [InlineData(2, 0, true, 1)]
    [InlineData(1, 3, true, 3)] // below the last row
    [InlineData(3, 2, true, 3)] // below the row above it: where it is
    public void A_drop_on_the_top_or_bottom_half_of_a_row_lands_above_or_below_it(
        int from,
        int target,
        bool below,
        int expected)
        => Assert.Equal(expected, LayerOrdering.DropIndex(from, target, below));
}