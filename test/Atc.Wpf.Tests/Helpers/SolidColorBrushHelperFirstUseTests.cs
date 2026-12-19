namespace Atc.Wpf.Tests.Helpers;

/// <summary>
/// The known brushes are made on first use. Threads that use the helper for the first time at the same moment all see
/// every brush: none of them builds its key lookup from the part another thread has made so far, which would then be
/// kept for the life of the process. In a process of its own, so the first use is the test's.
/// </summary>
public sealed class SolidColorBrushHelperFirstUseTests
{
    private const int ThreadCount = 48;

    [Fact]
    public Task FirstUse_FromManyThreadsAtOnce_FindsTheLastKnownColor()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_first_use_from_many_threads_at_once_finds_the_last_known_color));

    [Fact]
    public void Inside_first_use_from_many_threads_at_once_finds_the_last_known_color()
    {
        ProcessOfItsOwn.SkipUnlessInside();

        // YellowGreen is the last known color by name, so it is made last. The threads start a few microseconds apart,
        // so some of them may come while another is still making the brushes (a guard: the window is too short for
        // this to fail every time when the brushes can be seen while they are made).
        var results = new string?[ThreadCount];
        using var start = new Barrier(ThreadCount);
        var threads = Enumerable.Range(0, ThreadCount)
            .Select(i => new Thread(() =>
            {
                start.SignalAndWait();
                var stagger = Stopwatch.StartNew();
                while (stagger.Elapsed.TotalMicroseconds < i * 20)
                {
                    Thread.SpinWait(10);
                }

                results[i] = SolidColorBrushHelper.GetBrushKeyFromHex("#FF9ACD32");
            }))
            .ToList();

        threads.ForEach(x => x.Start());
        threads.ForEach(x => x.Join());

        Assert.All(results, x => Assert.Equal("YellowGreen", x));
        Assert.Equal("YellowGreen", SolidColorBrushHelper.GetBrushKeyFromHex("#FF9ACD32"));
    }
}