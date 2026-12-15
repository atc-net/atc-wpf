namespace Atc.Wpf.Theming.Tests.Internal;

/// <summary>
/// A registration with the theme manager can fail (a collection view of its themes made on another thread). Done in a
/// type initializer, that failure broke the type for the rest of the process; now it is reported and tried again.
/// </summary>
public sealed class RetryingRegistrationTests
{
    [Fact]
    public void A_failed_registration_does_not_throw_and_is_tried_again_on_the_next_use()
    {
        var sut = new RetryingRegistration("the test's registration");
        var calls = 0;

        var first = sut.TryRun(() =>
        {
            calls++;
            throw new NotSupportedException("This type of CollectionView does not support changes from another thread.");
        });
        var second = sut.TryRun(() => calls++);

        Assert.False(first);
        Assert.True(second);
        Assert.Equal(2, calls);
        Assert.True(sut.IsDone);
    }

    [Fact]
    public void A_registration_that_worked_is_not_run_again()
    {
        var sut = new RetryingRegistration("the test's registration");
        var calls = 0;

        Assert.True(sut.TryRun(() => calls++));
        Assert.True(sut.TryRun(() => calls++));

        Assert.Equal(1, calls);
    }

    [Fact]
    public void Registrations_from_many_threads_at_once_run_once()
    {
        var sut = new RetryingRegistration("the test's registration");
        var calls = 0;

        Parallel.For(0, 16, _ => sut.TryRun(() => Interlocked.Increment(ref calls)));

        Assert.Equal(1, calls);
    }

    [StaFact]
    public void The_shared_provider_is_registered_with_the_theme_manager()
    {
        // Theme.Template.xaml uses the StaticResource markup type from Atc.Wpf, and the themes load from pack URIs.
        _ = typeof(Atc.Wpf.MarkupExtensions.StaticResourceExtension).Assembly;
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);

        Assert.True(AtcAppsLibraryThemeProvider.EnsureRegistered());
        Assert.Contains(ThemeManager.Current.LibraryThemeProviders, x => x is AtcAppsLibraryThemeProvider);
    }
}