namespace Atc.Wpf.Testing.Tests.AtcSource;

/// <summary>
/// The docs site lists every control readme through docs/Controls/toc.yml, which tool/Update-ControlsToc.ps1 writes from
/// the readme files under src/. The documentation workflow checks it only after a merge to main; this test runs the same
/// check in every test run, so a readme that is added, renamed or moved without the table of contents fails before the
/// pull request.
/// </summary>
public sealed class ControlsTocTests
{
    private const string Script = "tool/Update-ControlsToc.ps1";

    [Fact]
    public async Task The_controls_table_of_contents_is_what_the_script_writes_from_the_readmes()
    {
        var start = new ProcessStartInfo("pwsh")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            WorkingDirectory = RepositoryRoot.Path,
        };
        start.ArgumentList.Add("-NoProfile");
        start.ArgumentList.Add("-NonInteractive");
        start.ArgumentList.Add("-File");
        start.ArgumentList.Add(RepositoryRoot.Combine(Script));
        start.ArgumentList.Add("-Check");
        start.Environment["NO_COLOR"] = "1";

        using var process = StartPowerShell(start);
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        timeout.CancelAfter(TimeSpan.FromMinutes(2));

        try
        {
            var reading = Task.WhenAll(
                process.StandardOutput.ReadToEndAsync(timeout.Token),
                process.StandardError.ReadToEndAsync(timeout.Token));
            await process.WaitForExitAsync(timeout.Token);
            var texts = await reading;
            var message = $"docs/Controls/toc.yml is not what {Script} writes from the readme files under src/ (a readme " +
                          $"added, renamed or moved, or entries in another order). Run: pwsh {Script}" +
                          $"{Environment.NewLine}{texts[0]}{texts[1]}";

            Assert.True(process.ExitCode == 0, message);
        }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);
            throw;
        }
    }

    private static Process StartPowerShell(ProcessStartInfo start)
    {
        try
        {
            return Process.Start(start)
                   ?? throw new InvalidOperationException("PowerShell did not start.");
        }
        catch (System.ComponentModel.Win32Exception ex)
        {
            throw new InvalidOperationException(
                $"The check needs PowerShell 7 (pwsh) on the PATH, as the documentation workflow has: {ex.Message}",
                ex);
        }
    }
}