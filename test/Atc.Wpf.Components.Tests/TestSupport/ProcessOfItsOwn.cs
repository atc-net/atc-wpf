namespace Atc.Wpf.Components.Tests.TestSupport;

/// <summary>
/// Runs a test in a process of its own: for tests that make an <see cref="Application"/>, which there is one of per
/// process, for good, so it can't be made in this test run without changing every other test.
/// </summary>
internal static class ProcessOfItsOwn
{
    private const string InsideVariable = "ATC_WPF_COMPONENTS_TESTS_IN_PROCESS_OF_ITS_OWN";

    /// <summary>
    /// Runs the named test method of this assembly in a process of its own, and fails when it fails.
    /// </summary>
    /// <param name="testMethod">The name of the test method.</param>
    /// <returns>The run.</returns>
    public static async Task RunAsync(string testMethod)
    {
        var start = new ProcessStartInfo("dotnet")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };
        start.ArgumentList.Add(typeof(ProcessOfItsOwn).Assembly.Location);
        start.ArgumentList.Add("--filter-method");
        start.ArgumentList.Add("*." + testMethod);
        start.Environment[InsideVariable] = "1";

        using var process = Process.Start(start)!;
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        timeout.CancelAfter(TimeSpan.FromMinutes(2));

        try
        {
            var reading = Task.WhenAll(
                process.StandardOutput.ReadToEndAsync(timeout.Token),
                process.StandardError.ReadToEndAsync(timeout.Token));
            await process.WaitForExitAsync(timeout.Token);
            var texts = await reading;

            Assert.True(
                process.ExitCode == 0 && texts[0].Contains("succeeded: 1", StringComparison.Ordinal),
                $"The test in a process of its own ended with {process.ExitCode}:{Environment.NewLine}{texts[0]}{texts[1]}");
        }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);
            throw;
        }
    }

    /// <summary>
    /// Runs <paramref name="test"/> on an STA thread with the process's <see cref="Application"/>, which stays until
    /// shut down explicitly; skips the test unless it runs in the process of its own started by <see cref="RunAsync"/>.
    /// </summary>
    /// <param name="test">The test, given the application.</param>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "The failure is handed to the test's thread.")]
    public static void RunInApplication(Action<Application> test)
    {
        if (!string.Equals(Environment.GetEnvironmentVariable(InsideVariable), "1", StringComparison.Ordinal))
        {
            Assert.Skip("Runs in a process of its own, started by the test that names it.");
        }

        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                test(new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown });
            }
            catch (Exception ex)
            {
                failure = ex;
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();

        Assert.True(thread.Join(TimeSpan.FromMinutes(1)), "The application thread did not end.");

        if (failure is not null)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Throw(failure);
        }
    }
}