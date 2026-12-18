namespace Atc.Wpf.UiTests;

/// <summary>
/// One sample app, with binding error tracing on, shared by all the samples; started again if a sample crashed it or
/// left it in another theme or look than the run asks for (<see cref="SampleVariant.Current"/>).
/// </summary>
public sealed class SampleAppSession : IDisposable
{
    private Application? application;
    private UIA3Automation? automation;
    private Window? mainWindow;
    private SampleShownVariant? shownVariant;
    private string? variantProblem;

    public bool HasExited
        => application?.HasExited ?? true;

    /// <summary>
    /// Gets the running app's main window, starting the app when it is not running or no longer shows the asked theme
    /// and look.
    /// </summary>
    /// <returns>The main window.</returns>
    /// <remarks>
    /// When the app does not start in the asked theme and look, this and every later call fails with the reason, without
    /// starting the app again: a run never tests another combination than the one it names.
    /// </remarks>
    public Window EnsureRunning()
    {
        if (variantProblem is not null)
        {
            Assert.Fail(variantProblem);
        }

        if (application is not null && !application.HasExited && FindVariantChange() is not null)
        {
            // A sample left the app in another theme or look; that sample's own test reports it.
            Dispose();
        }

        if (application is null || application.HasExited || mainWindow is null)
        {
            Dispose();
            application = AutoScrollTestHelpers.LaunchSample(out automation, out mainWindow, traceBindingErrors: true, checkVariant: false);
            CheckVariant(mainWindow);

            // Errors raised while the app starts (or while its theme selector is read) belong to no sample: drop them.
            _ = TakeProblemWindows(SampleSmokeTests.ProblemWindowTitles);
        }

        return mainWindow;
    }

    /// <summary>
    /// Compares the theme and look the running app shows with the ones the run asks for. It never throws: when they
    /// can't be read, that is the difference, so the app is started again.
    /// </summary>
    /// <returns><see langword="null"/> when they are the same, none are asked for, or the app is not running; otherwise what differs.</returns>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A read that fails is reported as the difference; the caller starts the app again.")]
    public string? FindVariantChange()
    {
        if (shownVariant is null || application is null || application.HasExited)
        {
            return null;
        }

        try
        {
            return SampleVariant.Current.FindMismatch(shownVariant);
        }
        catch (Exception ex)
        {
            return $"The theme and look the sample app shows could not be read, so the run can't tell it still tests {SampleVariant.Current}: {ex.GetType().Name}: {ex.Message}";
        }
    }

    /// <summary>
    /// Closes the app's error dialogs with one of the given titles and returns their texts.
    /// </summary>
    /// <param name="titles">The dialog titles that mark a problem.</param>
    /// <returns>One line per dialog: its title and texts.</returns>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Best-effort close; the failing assertion carries the outcome.")]
    public IReadOnlyList<string> TakeProblemWindows(
        IReadOnlyCollection<string> titles)
    {
        var messages = new List<string>();

        if (application is null || automation is null || application.HasExited)
        {
            return messages;
        }

        var windows = new List<Window>();

        foreach (var topLevel in application.GetAllTopLevelWindows(automation))
        {
            windows.Add(topLevel);
            windows.AddRange(topLevel.ModalWindows);
        }

        foreach (var window in windows
                     .Where(x => titles.Contains(x.Properties.Name.ValueOrDefault ?? string.Empty, StringComparer.Ordinal))
                     .GroupBy(x => x.Properties.NativeWindowHandle.ValueOrDefault)
                     .Select(x => x.First()))
        {
            var texts = window
                .FindAllDescendants(cf => cf.ByControlType(ControlType.Text))
                .Select(x => x.Name)
                .Where(x => !string.IsNullOrWhiteSpace(x));
            messages.Add($"[{window.Title}] {string.Join(" | ", texts)}");

            try
            {
                window.Close();
            }
            catch (Exception)
            {
                // Best effort.
            }
        }

        return messages;
    }

    public void Dispose()
    {
        if (application is not null && automation is not null)
        {
            AutoScrollTestHelpers.CleanupApplication(application, automation);
        }

        application = null;
        automation = null;
        mainWindow = null;
        shownVariant = null;
    }

    /// <summary>
    /// Checks that the app just started shows the asked theme and look; when it does not, the run stops testing.
    /// </summary>
    private void CheckVariant(Window window)
    {
        if (!SampleVariant.Current.IsAsked)
        {
            return;
        }

        try
        {
            shownVariant = SampleShownVariant.Find(window);
            variantProblem = SampleVariant.Current.FindMismatch(shownVariant);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            variantProblem = $"The theme and look the sample app shows could not be read, so the run can't tell it tests {SampleVariant.Current}: {ex.Message}";
        }

        if (variantProblem is not null)
        {
            Dispose();
            Assert.Fail(variantProblem);
        }
    }
}