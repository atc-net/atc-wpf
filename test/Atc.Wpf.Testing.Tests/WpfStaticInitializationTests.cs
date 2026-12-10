namespace Atc.Wpf.Testing.Tests;

public sealed class WpfStaticInitializationTests
{
    [Fact]
    public void Initialization_runs_once_and_later_calls_return_at_once()
    {
        // Arrange
        WpfStaticInitialization.EnsureInitialized();

        // Act
        var watch = System.Diagnostics.Stopwatch.StartNew();
        Parallel.For(0, 16, _ => WpfStaticInitialization.EnsureInitialized());
        _ = new WpfInitializationFixture();
        watch.Stop();

        // Assert
        watch.Elapsed.Should().BeLessThan(TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void WPF_stays_set_up_on_a_background_thread_for_the_whole_test_run()
    {
        // Act
        WpfStaticInitialization.EnsureInitialized();

        // Assert
        var dispatcher = WpfStaticInitialization.KeepAliveDispatcher;
        dispatcher.HasShutdownStarted.Should().BeFalse();
        dispatcher.Thread.IsAlive.Should().BeTrue();
        dispatcher.Thread.IsBackground.Should().BeTrue();
    }

    [Fact]
    public void A_test_base_shuts_its_threads_dispatcher_down()
    {
        // Act
        var dispatcher = StaRunner.Run(() =>
        {
            var current = Dispatcher.CurrentDispatcher;

            using (new SampleTest())
            {
                _ = new Button();
            }

            return current;
        });

        // Assert
        dispatcher.HasShutdownFinished.Should().BeTrue();
    }

    private sealed class SampleTest : WpfTestBase
    {
    }
}