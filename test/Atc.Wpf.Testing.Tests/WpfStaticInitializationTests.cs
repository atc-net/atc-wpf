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

    /// <summary>
    /// Fluent.Ribbon's and MahApps' theme providers register with the theme manager when their type is first used, and
    /// only the thread that keeps WPF set up may change the theme manager's lists.
    /// </summary>
    [Fact]
    public void Code_run_on_the_initialization_thread_runs_on_the_thread_that_keeps_WPF_set_up()
    {
        // Act
        Thread? first = null;
        Thread? second = null;
        WpfStaticInitialization.RunOnInitializationThread(() => first = Thread.CurrentThread);
        StaRunner.Run(() => WpfStaticInitialization.RunOnInitializationThread(() => second = Thread.CurrentThread));

        // Assert
        first.Should().BeSameAs(WpfStaticInitialization.KeepAliveDispatcher.Thread);
        second.Should().BeSameAs(first);
        first.Should().NotBeSameAs(Thread.CurrentThread);
    }

    [Fact]
    public void A_failure_on_the_initialization_thread_comes_back_and_the_thread_goes_on()
    {
        // Act
        var act = () => WpfStaticInitialization.RunOnInitializationThread(
            () => throw new InvalidOperationException("Fluent's provider failed."));

        // Assert
        act.Should().Throw<InvalidOperationException>().WithMessage("Fluent's provider failed.");
        WpfStaticInitialization.KeepAliveDispatcher.HasShutdownStarted.Should().BeFalse();
        var ran = false;
        WpfStaticInitialization.RunOnInitializationThread(() => ran = true);
        ran.Should().BeTrue();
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