namespace Atc.Wpf.Controls.Tests.TestSupport;

/// <summary>
/// Runs a test in a process of its own: for tests that make an <see cref="Application"/>, which there is one of per
/// process, for good, so it can't be made in this test run without changing every other test.
/// </summary>
internal static class ProcessOfItsOwn
{
    private const string InsideVariable = "ATC_WPF_CONTROLS_TESTS_IN_PROCESS_OF_ITS_OWN";

    /// <summary>
    /// Gets a value indicating whether this is the process of its own, started by <see cref="RunAsync"/>.
    /// </summary>
    public static bool IsInside
        => string.Equals(Environment.GetEnvironmentVariable(InsideVariable), "1", StringComparison.Ordinal);

    /// <summary>
    /// Skips the test unless it runs in the process of its own.
    /// </summary>
    public static void SkipUnlessInside()
    {
        if (!IsInside)
        {
            Assert.Skip("Runs in a process of its own, started by the test that names it.");
        }
    }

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
            await process.WaitForExitAsync(timeout.Token).ConfigureAwait(false);
            var texts = await reading.ConfigureAwait(false);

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
}