namespace Atc.Wpf.Testing.Tests;

public sealed class StaRunnerTests
{
    [Fact]
    public void Runs_on_an_STA_thread_of_its_own()
    {
        // Act
        var (apartment, threadId) = StaRunner.Run(() => (Thread.CurrentThread.GetApartmentState(), Environment.CurrentManagedThreadId));

        // Assert
        apartment.Should().Be(ApartmentState.STA);
        threadId.Should().NotBe(Environment.CurrentManagedThreadId);
    }

    [Fact]
    public void A_failure_comes_back_with_its_own_stack_trace()
    {
        // Act
        var act = () => StaRunner.Run(FailDeepInside);

        // Assert
        act.Should()
            .Throw<InvalidOperationException>()
            .WithMessage("Inside")
            .Which.StackTrace.Should().Contain(nameof(FailDeepInside));
    }

    [Fact]
    public void The_thread_dispatcher_is_shut_down_afterwards()
    {
        // Act
        var dispatcher = StaRunner.Run(() =>
        {
            _ = new Button();
            return Dispatcher.CurrentDispatcher;
        });

        // Assert
        dispatcher.HasShutdownFinished.Should().BeTrue();
    }

    [Fact]
    public void Awaits_come_back_to_the_same_thread_while_its_dispatcher_runs()
    {
        // Arrange
        var threads = new List<int>();
        var loaded = false;

        // Act
        StaRunner.Run(async () =>
        {
            var button = new Button();
            button.Loaded += (_, _) => loaded = true;
            using var host = OffScreenHost.Show(new Border(), new OffScreenHostOptions { IncludeAtcStyles = false });
            ((Border)host.View).Child = button;

            threads.Add(Environment.CurrentManagedThreadId);
            await Task.Delay(20, TestContext.Current.CancellationToken).ConfigureAwait(true);
            threads.Add(Environment.CurrentManagedThreadId);
            await Task.Yield();
            threads.Add(Environment.CurrentManagedThreadId);
        });

        // Assert
        threads.Should().HaveCount(3);
        threads.Distinct().Should().ContainSingle();
        loaded.Should().BeTrue();
    }

    [Fact]
    public void An_asynchronous_failure_comes_back()
    {
        // Act
        var act = () => StaRunner.Run(async () =>
        {
            await Task.Delay(1, TestContext.Current.CancellationToken).ConfigureAwait(true);
            throw new InvalidOperationException("Later");
        });

        // Assert
        act.Should().Throw<InvalidOperationException>().WithMessage("Later");
    }

    [Fact]
    public async Task Many_threads_that_show_views_at_once_do_not_deadlock()
    {
        // Arrange
        var runs = Enumerable
            .Range(0, 8)
            .Select(i => Task.Run(
                () => StaRunner.Run(() =>
                {
                    using var host = OffScreenHost.Show(
                        new ContentControl { Content = new TextBox { Text = "View " + i.ToString(CultureInfo.InvariantCulture) } },
                        new OffScreenHostOptions { IncludeAtcStyles = i % 2 == 0, ThemeBaseColor = i % 3 == 0 ? "Dark" : "Light" });
                    return host.View.ActualWidth;
                }),
                TestContext.Current.CancellationToken))
            .ToList();

        // Act
        var all = Task.WhenAll(runs);
        var first = await Task.WhenAny(all, Task.Delay(TimeSpan.FromMinutes(2), TestContext.Current.CancellationToken));

        // Assert
        first.Should().BeSameAs(all, "the threads would wait for each other for ever");
        (await all).Should().OnlyContain(x => x > 0);
    }

    private static void FailDeepInside()
        => throw new InvalidOperationException("Inside");
}