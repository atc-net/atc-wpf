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
        Task<double[]>? all = null;
        Task? first = null;

        // Act: started from inside one body, the threads share its turn and run at the same time.
        StaRunner.Run(async () =>
        {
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

            all = Task.WhenAll(runs);
            first = await Task.WhenAny(all, Task.Delay(TimeSpan.FromMinutes(2), TestContext.Current.CancellationToken)).ConfigureAwait(false);
        });

        // Assert
        first.Should().BeSameAs(all, "the threads would wait for each other for ever");
        (await all!).Should().OnlyContain(x => x > 0);
    }

    [Fact]
    public void Bodies_on_many_threads_run_one_at_a_time()
    {
        // Arrange
        var gate = new Lock();
        var inside = 0;
        var most = 0;

        void TakeATurn()
            => StaRunner.Run(() =>
            {
                lock (gate)
                {
                    inside++;
                    most = System.Math.Max(most, inside);
                }

                DispatcherPump.For(TimeSpan.FromMilliseconds(50));

                lock (gate)
                {
                    inside--;
                }
            });

        // Act
        Parallel.Invoke(TakeATurn, TakeATurn, TakeATurn, TakeATurn);

        // Assert
        most.Should().Be(1);
    }

    [Fact]
    public void A_run_started_inside_a_body_shares_its_turn()
    {
        // Act: one run on the body's own thread, and one on a thread the body starts and waits for.
        var (nested, fromThread) = StaRunner.Run(() =>
        {
            var nested = StaRunner.Run(() => 1);
            var fromThread = 0;
            var thread = new Thread(() => fromThread = StaRunner.Run(() => 2)) { IsBackground = true };
            thread.Start();
            return (nested, thread.Join(TimeSpan.FromMinutes(1)) ? fromThread : -1);
        });

        // Assert
        nested.Should().Be(1);
        fromThread.Should().Be(2, "the thread would wait for the body that waits for it");
    }

    [Fact]
    public Task With_turns_switched_off_bodies_run_at_the_same_time()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_with_turns_switched_off_bodies_run_at_the_same_time));

    [Fact]
    public Task Two_bodies_that_wait_for_each_other_fail_and_say_why()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_two_bodies_that_wait_for_each_other_fail_and_say_why));

    [Fact]
    public void Inside_with_turns_switched_off_bodies_run_at_the_same_time()
    {
        // Arrange
        ProcessOfItsOwn.SkipUnlessInside();
        StaRunner.RunsOneAtATime = false;
        using var bothInside = new Barrier(2);
        var met = new bool[2];

        // Act
        Parallel.Invoke(
            () => met[0] = StaRunner.Run(() => bothInside.SignalAndWait(TimeSpan.FromSeconds(30))),
            () => met[1] = StaRunner.Run(() => bothInside.SignalAndWait(TimeSpan.FromSeconds(30))));

        // Assert
        met.Should().AllBeEquivalentTo(true);
    }

    [Fact]
    public void Inside_two_bodies_that_wait_for_each_other_fail_and_say_why()
    {
        // Arrange
        ProcessOfItsOwn.SkipUnlessInside();
        Atc.Wpf.Testing.Internal.WpfTestTurn.WaitLimit = TimeSpan.FromSeconds(1);
        using var bothInside = new Barrier(2);
        var failures = new System.Collections.Concurrent.ConcurrentQueue<Exception>();

        void Meet()
        {
            var failure = Record.Exception(() => StaRunner.Run(() => bothInside.SignalAndWait(TimeSpan.FromSeconds(5))));
            if (failure is not null)
            {
                failures.Enqueue(failure);
            }
        }

        // Act
        Parallel.Invoke(Meet, Meet);

        // Assert
        failures.Should().ContainSingle()
            .Which.Should().BeOfType<TimeoutException>()
            .Which.Message.Should().Contain(nameof(StaRunner.RunsOneAtATime));
    }

    private static void FailDeepInside()
        => throw new InvalidOperationException("Inside");
}