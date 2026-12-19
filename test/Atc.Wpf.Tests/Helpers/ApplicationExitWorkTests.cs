namespace Atc.Wpf.Tests.Helpers;

/// <summary>
/// ApplicationExitWork runs asynchronous work when the app exits and waits for it within a time limit, because WPF ends
/// the process as soon as the Exit handlers return.
/// </summary>
public sealed class ApplicationExitWorkTests
{
    [Fact]
    public void Work_that_ends_in_time_is_waited_for()
    {
        // Arrange
        var done = false;

        // Act
        var inTime = ApplicationExitWork.RunAndWait(
            async cancellationToken =>
            {
                await Task.Delay(100, cancellationToken).ConfigureAwait(false);
                done = true;
            },
            TimeSpan.FromSeconds(10),
            onFailure: null);

        // Assert
        Assert.True(inTime);
        Assert.True(done);
    }

    [Fact]
    public void Work_past_the_time_limit_is_cancelled_and_the_exit_goes_on()
    {
        // Arrange
        var token = CancellationToken.None;
        var watch = Stopwatch.StartNew();

        // Act
        var inTime = ApplicationExitWork.RunAndWait(
            cancellationToken =>
            {
                token = cancellationToken;
                return Task.Delay(Timeout.Infinite, CancellationToken.None);
            },
            TimeSpan.FromMilliseconds(300),
            onFailure: null);

        // Assert
        Assert.False(inTime);
        Assert.True(token.IsCancellationRequested);
        Assert.True(watch.Elapsed < TimeSpan.FromSeconds(5), $"It waited {watch.Elapsed}");
    }

    [Fact]
    public void A_failure_is_handed_over_and_the_exit_goes_on()
    {
        // Arrange
        Exception? reported = null;

        // Act
        var inTime = ApplicationExitWork.RunAndWait(
            _ => throw new InvalidOperationException("Stop failed"),
            TimeSpan.FromSeconds(10),
            ex => reported = ex);

        // Assert
        Assert.True(inTime);
        Assert.Equal("Stop failed", reported?.Message);
    }

    [Fact]
    public Task In_an_app_the_exit_waits_for_the_work_before_the_next_handler()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_in_an_app_the_exit_waits_for_the_work_before_the_next_handler));

    [StaFact]
    public void Inside_in_an_app_the_exit_waits_for_the_work_before_the_next_handler()
    {
        // Arrange
        ProcessOfItsOwn.SkipUnlessInside();
        var order = new ConcurrentQueue<string>();
        var application = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        ApplicationExitWork.Register(
            application,
            async cancellationToken =>
            {
                await Task.Delay(200, cancellationToken).ConfigureAwait(false);
                order.Enqueue("work done");
            },
            TimeSpan.FromSeconds(10));
        application.Exit += (_, _) => order.Enqueue("next exit handler");
        application.Startup += (_, _) => application.Shutdown();

        // Act
        application.Run();
        order.Enqueue("run returned");

        // Assert
        Assert.Equal(["work done", "next exit handler", "run returned"], order.ToArray());
    }
}