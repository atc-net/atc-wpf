namespace Atc.Wpf.Forms.Tests.PropertyEditing;

/// <summary>
/// A property whose getter throws (a model that is not ready, a computed value, a framework object such as a control)
/// is left out of the grid with a trace warning, instead of making the whole grid throw.
/// </summary>
public sealed class PropertyGridFailingGetterTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void A_property_whose_getter_throws_is_left_out_and_the_others_are_shown()
    {
        using var trace = TraceCapture.Start();
        var sut = new PropertyGrid();

        sut.SelectedObject = new Sensor();

        Assert.Equal(
            [nameof(Sensor.Name), nameof(Sensor.Unit)],
            sut.Categories.SelectMany(c => c.Properties).Select(x => x.PropertyName).Order(StringComparer.Ordinal),
            StringComparer.Ordinal);
        Assert.Contains(
            trace.Messages,
            x => x.Contains("Sensor.Reading", StringComparison.Ordinal) &&
                 x.Contains("not calibrated", StringComparison.Ordinal));
    }

    [StaFact]
    public void A_getter_that_throws_inside_a_nested_object_leaves_only_that_property_out()
    {
        using var trace = TraceCapture.Start();
        var sut = new PropertyGrid();

        sut.SelectedObject = new Station();

        var sensor = sut.Categories.SelectMany(c => c.Properties).Single(x => x.PropertyName == nameof(Station.Sensor));
        Assert.Equal(
            [nameof(Sensor.Name), nameof(Sensor.Unit)],
            sensor.Children.Select(x => x.PropertyName).Order(StringComparer.Ordinal),
            StringComparer.Ordinal);
    }

    [StaFact]
    public void A_getter_that_starts_throwing_keeps_the_last_value_when_the_grid_refreshes()
    {
        using var trace = TraceCapture.Start();
        var counter = new Counter();
        var sut = new PropertyGrid { SelectedObject = counter };
        var count = sut.Categories.SelectMany(c => c.Properties).Single(x => x.PropertyName == nameof(Counter.Count));

        counter.IsBroken = true;
        sut.Refresh();

        Assert.Equal(1, count.Value);
        Assert.Contains(trace.Messages, x => x.Contains("Counter.Count", StringComparison.Ordinal));
    }

    [StaFact]
    public void A_control_can_be_shown()
    {
        var sut = new PropertyGrid();

        sut.SelectedObject = new TextBox { Text = "Hello" };

        Assert.Equal(
            "Hello",
            sut.Categories.SelectMany(c => c.Properties).Single(x => x.PropertyName == nameof(TextBox.Text)).Value);
    }

    private sealed class Sensor
    {
        public string Name { get; set; } = "Thermometer";

        public string Unit { get; set; } = "°C";

        [SuppressMessage("Design", "CA1065:Do not raise exceptions in unexpected locations", Justification = "The test is about a getter that throws.")]
        [SuppressMessage("Major Code Smell", "S2372:Exceptions should not be thrown from property getters", Justification = "The test is about a getter that throws.")]
        public double Reading
            => throw new InvalidOperationException("The sensor is not calibrated.");
    }

    private sealed class Station
    {
        public Sensor Sensor { get; } = new();
    }

    private sealed class Counter
    {
        public bool IsBroken { get; set; }

        [SuppressMessage("Design", "CA1065:Do not raise exceptions in unexpected locations", Justification = "The test is about a getter that throws.")]
        [SuppressMessage("Major Code Smell", "S2372:Exceptions should not be thrown from property getters", Justification = "The test is about a getter that throws.")]
        public int Count
            => IsBroken ? throw new InvalidOperationException("The counter is broken.") : 1;
    }
}