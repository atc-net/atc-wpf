namespace Atc.Wpf.AppVersion.Tests;

/// <summary>
/// Runs a test in a process of its own: for tests that make an <see cref="Application"/>, which there is one of per
/// process, for good, so it can't be made in this test run without changing every other test.
/// </summary>
internal static class ProcessOfItsOwn
{
    private const string InsideVariable = "ATC_WPF_APPVERSION_TESTS_IN_PROCESS_OF_ITS_OWN";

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
        using var process = Process.Start(CreateStartInfo(testMethod, environment: null))!;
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

    /// <summary>
    /// Starts the named test method of this assembly in a process of its own, with extra environment variables, and
    /// returns while it runs: for a test that checks what the process leaves behind after it has ended.
    /// </summary>
    /// <param name="testMethod">The name of the test method.</param>
    /// <param name="environment">The environment variables the test reads.</param>
    /// <returns>The running test.</returns>
    public static RunningTest Start(
        string testMethod,
        IReadOnlyDictionary<string, string> environment)
        => new(Process.Start(CreateStartInfo(testMethod, environment))!);

    private static ProcessStartInfo CreateStartInfo(
        string testMethod,
        IReadOnlyDictionary<string, string>? environment)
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

        foreach (var (name, value) in environment ?? new Dictionary<string, string>(StringComparer.Ordinal))
        {
            start.Environment[name] = value;
        }

        return start;
    }

    /// <summary>
    /// A test running in a process of its own. Its output is complete once every process that inherited the output's
    /// handles has ended, which can be later than the test's own process.
    /// </summary>
    internal sealed class RunningTest : IDisposable
    {
        private readonly Task<string[]> output;

        public RunningTest(Process process)
        {
            Process = process;
            output = Task.WhenAll(
                process.StandardOutput.ReadToEndAsync(),
                process.StandardError.ReadToEndAsync());
        }

        public Process Process { get; }

        /// <summary>
        /// Waits for the test's own process to end; not for its output.
        /// </summary>
        /// <param name="limit">How long to wait.</param>
        /// <returns>The wait.</returns>
        public async Task WaitForExitAsync(TimeSpan limit)
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
            timeout.CancelAfter(limit);
            await Process.WaitForExitAsync(timeout.Token).ConfigureAwait(false);
        }

        /// <summary>
        /// Reads the test's output, and fails unless the test succeeded.
        /// </summary>
        /// <param name="limit">How long to wait for the output.</param>
        /// <returns>The check.</returns>
        public async Task AssertSucceededAsync(TimeSpan limit)
        {
            var texts = await output.WaitAsync(limit, TestContext.Current.CancellationToken).ConfigureAwait(false);

            Assert.True(
                Process.ExitCode == 0 && texts[0].Contains("succeeded: 1", StringComparison.Ordinal),
                $"The test in a process of its own ended with {Process.ExitCode}:{Environment.NewLine}{texts[0]}{texts[1]}");
        }

        public void Dispose()
        {
            if (!Process.HasExited)
            {
                Process.Kill(entireProcessTree: true);
            }

            Process.Dispose();
        }
    }
}