namespace Atc.Wpf.Testing.Tests;

/// <summary>
/// The host with an <see cref="Application"/> in the process, made by another test on another thread: each check runs
/// in a process of its own.
/// </summary>
public sealed class OffScreenHostApplicationTests
{
    [Fact]
    public Task With_an_Application_made_on_another_thread_a_view_is_still_shown_with_its_theme()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_a_view_is_shown_with_its_theme_beside_an_Application_on_another_thread));

    [Fact]
    public void Inside_a_view_is_shown_with_its_theme_beside_an_Application_on_another_thread()
    {
        ProcessOfItsOwn.SkipUnlessInside();
        StaRunner.Run(() => _ = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown });

        var (isLoaded, hasTemplate, hasItems) = StaRunner.Run(() =>
        {
            var list = new ListBox { ItemsSource = new[] { "a", "b" } };
            using var host = OffScreenHost.Show(list);
            return (host.Window.IsLoaded, list.Template is not null, list.ItemContainerGenerator.ContainerFromIndex(1) is not null);
        });

        Assert.True(isLoaded);
        Assert.True(hasTemplate);
        Assert.True(hasItems);
    }

    [Fact]
    public void A_window_that_did_not_load_names_an_Application_on_another_thread_as_the_likely_cause()
    {
        var applicationThread = new Thread(() => { }) { Name = "The first test's thread" };

        var (withApplication, without) = StaRunner.Run(() => (
            OffScreenHost.DescribeWindowNotLoaded(new Window(), applicationThread),
            OffScreenHost.DescribeWindowNotLoaded(new Window(), applicationThread: null)));

        Assert.NotNull(withApplication);
        Assert.Contains("did not load", withApplication, StringComparison.Ordinal);
        Assert.Contains("The first test's thread", withApplication, StringComparison.Ordinal);
        Assert.Contains("Don't make an Application", withApplication, StringComparison.Ordinal);
        Assert.NotNull(without);
        Assert.DoesNotContain("Application", without, StringComparison.Ordinal);
    }

    [Fact]
    public void A_window_that_loaded_needs_no_explanation()
    {
        var explanation = StaRunner.Run(() =>
        {
            using var host = OffScreenHost.Show(new Border(), new OffScreenHostOptions { IncludeAtcStyles = false });
            return OffScreenHost.DescribeWindowNotLoaded(host.Window, applicationThread: null);
        });

        Assert.Null(explanation);
    }
}