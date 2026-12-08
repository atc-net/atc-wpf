namespace Atc.Wpf.Tests.DependencyObjects;

[Collection(nameof(ProgressListenerTestGroup))]
public sealed class SplashProgressTests(ProgressListenerThread ui)
{
    [Fact]
    public void Report_sets_the_message_and_the_percent_and_a_message_alone_keeps_the_percent()
        => ui.Run(() =>
        {
            SplashProgress.Report("Loading settings", 10);

            Assert.Equal("Loading settings", MessageListener.Instance.Message);
            Assert.Equal(10, PercentListener.Instance.Percent);

            SplashProgress.Report("Connecting");

            Assert.Equal("Connecting", MessageListener.Instance.Message);
            Assert.Equal(10, PercentListener.Instance.Percent);
        });

    [Fact]
    public void Reported_is_raised_on_the_reporting_thread_before_the_listeners_change()
    {
        ui.Run(() => SplashProgress.Report("Before", 5));
        var seen = new List<string>();

        void OnReported(
            object? sender,
            SplashProgressEventArgs e)
        {
            Assert.Null(sender);
            seen.Add($"{e.Message}|{e.Percent}|{Environment.CurrentManagedThreadId}");

            if (ui.Dispatcher.CheckAccess())
            {
                Assert.Equal("Before", MessageListener.Instance.Message);
            }
        }

        SplashProgress.Reported += OnReported;

        try
        {
            var uiThreadId = 0;
            ui.Run(() =>
            {
                uiThreadId = Environment.CurrentManagedThreadId;
                SplashProgress.Report("On the UI thread", 20);
            });

            SplashProgress.Report("On a worker");

            Assert.Equal(
                $"On the UI thread|20|{uiThreadId}, On a worker||{Environment.CurrentManagedThreadId}",
                string.Join(", ", seen));
        }
        finally
        {
            SplashProgress.Reported -= OnReported;
        }
    }

    [Fact]
    public void A_report_from_another_thread_is_handed_to_the_listeners_thread()
    {
        ui.Run(() => SplashProgress.Report("Made on the UI thread", 1));

        SplashProgress.Report("From a worker", 40);

        ui.Run(() =>
        {
            Assert.Equal("From a worker", MessageListener.Instance.Message);
            Assert.Equal(40, PercentListener.Instance.Percent);
        });
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(100.5)]
    [InlineData(double.NaN)]
    public void A_percent_out_of_range_is_refused_and_nothing_is_reported(
        double percent)
        => ui.Run(() =>
        {
            SplashProgress.Report("Kept", 30);
            var reported = 0;

            void OnReported(
                object? sender,
                SplashProgressEventArgs e)
            {
                reported += 1;
            }

            SplashProgress.Reported += OnReported;

            try
            {
                Assert.Throws<ArgumentOutOfRangeException>(() => SplashProgress.Report("Refused", percent));
                Assert.Throws<ArgumentNullException>(() => SplashProgress.Report(null!, 50));
            }
            finally
            {
                SplashProgress.Reported -= OnReported;
            }

            Assert.Equal(0, reported);
            Assert.Equal("Kept", MessageListener.Instance.Message);
            Assert.Equal(30, PercentListener.Instance.Percent);
        });
}