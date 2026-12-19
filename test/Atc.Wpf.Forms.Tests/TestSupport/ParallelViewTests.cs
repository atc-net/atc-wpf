namespace Atc.Wpf.Forms.Tests.TestSupport;

/// <summary>
/// WPF reads a component's XAML through the application's resource package, which isn't safe for two threads at once:
/// view tests that build the same controls on parallel threads failed in Application.LoadComponent now and then.
/// StaRunner bodies take turns, so they never meet there.
/// </summary>
public sealed class ParallelViewTests
{
    [Fact]
    public void Bodies_on_four_threads_that_build_the_same_controls_never_fail()
    {
        // Arrange
        var failures = new System.Collections.Concurrent.ConcurrentQueue<Exception>();

        void Build()
        {
            var failure = Record.Exception(() => StaRunner.Run(() =>
            {
                for (var i = 0; i < 200; i++)
                {
                    _ = new LabelTextInfo();
                    _ = new LabelDecimalBox();
                }
            }));

            if (failure is not null)
            {
                failures.Enqueue(failure);
            }
        }

        // Act
        for (var round = 0; round < 10; round++)
        {
            Parallel.Invoke(Build, Build, Build, Build);
        }

        // Assert
        failures.Should().BeEmpty();
    }
}