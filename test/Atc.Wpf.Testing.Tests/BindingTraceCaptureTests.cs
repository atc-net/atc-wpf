namespace Atc.Wpf.Testing.Tests;

public sealed class BindingTraceCaptureTests
{
    private static readonly OffScreenHostOptions Plain = new() { IncludeAtcStyles = false };

    [Fact]
    public void A_broken_binding_is_recorded_with_its_number()
    {
        // Act
        var events = StaRunner.Run(() =>
        {
            using var capture = BindingTraceCapture.Start();
            ShowBrokenBinding("MissingOnTheSameThread");
            return capture.Events;
        });

        // Assert
        events.Should().Contain(x => x.Id == 40 && x.Message.Contains("MissingOnTheSameThread", StringComparison.Ordinal));
    }

    [Fact]
    public void ThrowIfAny_throws_with_every_message_and_not_without_any()
    {
        // Act
        var (clean, broken) = StaRunner.Run(() =>
        {
            using var quiet = BindingTraceCapture.Start();
            quiet.ThrowIfAny();
            var cleanResult = quiet.Events.Count;

            using var capture = BindingTraceCapture.Start();
            ShowBrokenBinding("MissingForThrowIfAny");
            var thrown = Record.Exception(capture.ThrowIfAny);
            return (cleanResult, thrown);
        });

        // Assert
        clean.Should().Be(0);
        broken.Should().BeOfType<InvalidOperationException>()
            .Which.Message.Should().Contain("MissingForThrowIfAny");
    }

    [Fact]
    public void A_disposed_capture_records_no_more()
    {
        // Act
        var events = StaRunner.Run(() =>
        {
            var capture = BindingTraceCapture.Start();
            capture.Dispose();
            ShowBrokenBinding("MissingAfterDispose");
            return capture.Events;
        });

        // Assert
        events.Should().BeEmpty();
    }

    [Fact]
    public void Another_threads_messages_are_left_out_unless_asked_for()
    {
        // Arrange
        using var mine = BindingTraceCapture.Start();
        using var everyone = BindingTraceCapture.Start(allThreads: true);

        // Act
        StaRunner.Run(() => ShowBrokenBinding("MissingOnAnotherThread"));

        // Assert
        mine.Events.Should().NotContain(x => x.Message.Contains("MissingOnAnotherThread", StringComparison.Ordinal));
        everyone.Events.Should().Contain(x => x.Message.Contains("MissingOnAnotherThread", StringComparison.Ordinal));
    }

    [Fact]
    public void A_capture_keeps_recording_when_an_earlier_one_ends()
    {
        // Act
        var events = StaRunner.Run(() =>
        {
            var first = BindingTraceCapture.Start();
            using var second = BindingTraceCapture.Start();
            first.Dispose();
            ShowBrokenBinding("MissingAfterTheFirstEnded");
            return second.Events;
        });

        // Assert
        events.Should().Contain(x => x.Message.Contains("MissingAfterTheFirstEnded", StringComparison.Ordinal));
    }

    private static void ShowBrokenBinding(string path)
    {
        var view = new TextBlock { DataContext = new object() };
        view.SetBinding(TextBlock.TextProperty, new Binding(path));
        using var host = OffScreenHost.Show(view, Plain);
    }
}