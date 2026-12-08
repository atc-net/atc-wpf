namespace Atc.Wpf.Testing.Tests;

public sealed class ControlLeakProbeTests
{
    private static readonly List<object> Holder = [];

    [Fact]
    public void A_control_nothing_holds_is_collected_in_every_state()
    {
        // Act
        var collected = StaRunner.Run(() =>
        {
            var unloaded = ControlLeakProbe.CreateUnloaded(typeof(Border));
            var loaded = ControlLeakProbe.CreateLoaded(typeof(Border));
            var both = ControlLeakProbe.CreateLoadedThenUnloaded(typeof(Border));
            return ControlLeakProbe.IsCollected(unloaded) &&
                   ControlLeakProbe.IsCollected(loaded) &&
                   ControlLeakProbe.IsCollected(both);
        });

        // Assert
        collected.Should().BeTrue();
    }

    [Fact]
    public void A_control_something_holds_is_not_collected()
    {
        // Act
        var collected = StaRunner.Run(() =>
        {
            var reference = ControlLeakProbe.Create(() =>
            {
                var control = new Border();

                lock (Holder)
                {
                    Holder.Add(control);
                }

                return control;
            });

            var result = ControlLeakProbe.IsCollected(reference);

            lock (Holder)
            {
                Holder.Clear();
            }

            return result;
        });

        // Assert
        collected.Should().BeFalse();
    }

    [Fact]
    public void Loaded_and_unloaded_need_a_framework_element()
    {
        // Act
        var act = () => StaRunner.Run(() => ControlLeakProbe.CreateLoaded(typeof(object)));

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("*FrameworkElement*");
    }
}