namespace Atc.Wpf.Testing.Tests;

public sealed class DispatcherPumpTests
{
    [Fact]
    public void Until_runs_the_dispatcher_until_the_condition_holds()
    {
        // Act
        var held = StaRunner.Run(() =>
        {
            var done = false;
            _ = Dispatcher.CurrentDispatcher.BeginInvoke(() => done = true, DispatcherPriority.Background);
            return DispatcherPump.Until(() => done);
        });

        // Assert
        held.Should().BeTrue();
    }

    [Fact]
    public void Until_gives_up_when_the_time_is_up()
    {
        // Act
        var held = StaRunner.Run(() => DispatcherPump.Until(() => false, TimeSpan.FromMilliseconds(50)));

        // Assert
        held.Should().BeFalse();
    }

    [Fact]
    public void Idle_runs_the_work_queued_at_a_low_priority()
    {
        // Act
        var done = StaRunner.Run(() =>
        {
            var ran = false;
            _ = Dispatcher.CurrentDispatcher.BeginInvoke(() => ran = true, DispatcherPriority.ContextIdle);
            DispatcherPump.Idle(rounds: 1);
            return ran;
        });

        // Assert
        done.Should().BeTrue();
    }

    [Fact]
    public void For_lets_a_timer_tick()
    {
        // Act
        var ticks = StaRunner.Run(() =>
        {
            var count = 0;
            var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(10) };
            timer.Tick += (_, _) => count++;
            timer.Start();
            DispatcherPump.For(TimeSpan.FromMilliseconds(200));
            timer.Stop();
            return count;
        });

        // Assert
        ticks.Should().BePositive();
    }
}