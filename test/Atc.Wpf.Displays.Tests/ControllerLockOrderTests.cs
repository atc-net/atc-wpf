namespace Atc.Wpf.Displays.Tests;

/// <summary>
/// Every controller lets go of its lock before its buffer raises <c>Changed</c>: a handler that waits for another
/// thread's write (as one doing <c>Dispatcher.Invoke</c> to a busy UI thread would) does not deadlock.
/// </summary>
public sealed class ControllerLockOrderTests
{
    [Fact]
    public void Sh1107_ChangedHandlerWaitingForAnotherThreadsWrite_DoesNotDeadlock()
    {
        var buffer = new MonochromeFrameBuffer(64, 128);
        using var controller = new Sh1107Controller(buffer);

        var completed = WaitInChangedForAnotherWrite(
            handler => buffer.Changed += handler,
            () => controller.WriteCommand(0xAF),
            () => controller.WriteCommand(0xAF));

        AssertCompleted(completed);
    }

    [Fact]
    public void Tft_ChangedHandlerWaitingForAnotherThreadsWrite_DoesNotDeadlock()
    {
        var buffer = new ColorFrameBuffer(240, 240);
        using var controller = new TftController(buffer, TftChip.St7789);

        var completed = WaitInChangedForAnotherWrite(
            handler => buffer.Changed += handler,
            () => controller.WriteCommand(0x29),
            () => controller.WriteCommand(0x29));

        AssertCompleted(completed);
    }

    [Fact]
    public void Ssd1331_ChangedHandlerWaitingForAnotherThreadsWrite_DoesNotDeadlock()
    {
        var buffer = new ColorFrameBuffer(96, 64);
        using var controller = new Ssd1331Controller(buffer);

        var completed = WaitInChangedForAnotherWrite(
            handler => buffer.Changed += handler,
            () => controller.WriteCommand(0xAF),
            () => controller.WriteCommand(0xAF));

        AssertCompleted(completed);
    }

    [Fact]
    public void Ssd1351_ChangedHandlerWaitingForAnotherThreadsWrite_DoesNotDeadlock()
    {
        var buffer = new ColorFrameBuffer(128, 128);
        using var controller = new Ssd1351Controller(buffer);

        var completed = WaitInChangedForAnotherWrite(
            handler => buffer.Changed += handler,
            () => controller.WriteCommand(0xAF),
            () => controller.WriteCommand(0xAF));

        AssertCompleted(completed);
    }

    [Fact]
    public void Ssd1322_ChangedHandlerWaitingForAnotherThreadsWrite_DoesNotDeadlock()
    {
        var buffer = new GrayscaleFrameBuffer(256, 64);
        using var controller = new Ssd1322Controller(buffer);

        var completed = WaitInChangedForAnotherWrite(
            handler => buffer.Changed += handler,
            () => controller.WriteCommand(0xAF),
            () => controller.WriteCommand(0xAF));

        AssertCompleted(completed);
    }

    [Fact]
    public void Ssd1327_ChangedHandlerWaitingForAnotherThreadsWrite_DoesNotDeadlock()
    {
        var buffer = new GrayscaleFrameBuffer(128, 128);
        using var controller = new Ssd1327Controller(buffer);

        var completed = WaitInChangedForAnotherWrite(
            handler => buffer.Changed += handler,
            () => controller.WriteCommand(0xAF),
            () => controller.WriteCommand(0xAF));

        AssertCompleted(completed);
    }

    [Fact]
    public void St7920_ChangedHandlerWaitingForAnotherThreadsWrite_DoesNotDeadlock()
    {
        var buffer = new MonochromeFrameBuffer(128, 64);
        using var controller = new St7920Controller(buffer);

        var completed = WaitInChangedForAnotherWrite(
            handler => buffer.Changed += handler,
            () => controller.WriteCommand(0x0C),
            () => controller.WriteCommand(0x0C));

        AssertCompleted(completed);
    }

    [Fact]
    public void Ssd1680_ChangedHandlerWaitingForAnotherThreadsWrite_DoesNotDeadlock()
    {
        var buffer = new EPaperFrameBuffer();
        using var controller = new Ssd1680Controller(buffer);

        var completed = WaitInChangedForAnotherWrite(
            handler => buffer.Changed += handler,
            () =>
            {
                // Two black bytes at the top left of the black/white RAM, then a full refresh shows them.
                controller.WriteCommand(0x24);
                controller.WriteData([0x00, 0x00]);
                controller.WriteCommand(0x22);
                controller.WriteData([0xF7]);
                controller.WriteCommand(0x20);
            },
            () => controller.WriteCommand(0x7F));

        AssertCompleted(completed);
    }

    [Fact]
    public void Max7219_ChangedHandlerWaitingForAnotherThreadsWrite_DoesNotDeadlock()
    {
        var buffer = new Max7219ChainBuffer(1);
        using var controller = new Max7219Controller(buffer);

        var completed = WaitInChangedForAnotherWrite(
            handler => buffer.Changed += handler,
            () => controller.WriteData([0x0C, 0x01]),
            () => controller.WriteData([0x0C, 0x01]));

        AssertCompleted(completed);
    }

    private static void AssertCompleted(bool? completed)
    {
        var reason = completed is null
            ? "The trigger did not make the buffer raise Changed."
            : "The write from another thread waited for the controller's lock.";

        Assert.True(completed == true, reason);
    }

    /// <summary>
    /// Subscribes a Changed handler that, the first time it runs, writes from a second thread and waits (5 s at most) for
    /// that write to finish. Returns <see langword="null"/> when Changed was not raised.
    /// </summary>
    private static bool? WaitInChangedForAnotherWrite(
        Action<EventHandler> subscribe,
        Action trigger,
        Action write)
    {
        var entered = 0;
        bool? completed = null;
        subscribe((_, _) =>
        {
            if (Interlocked.Exchange(ref entered, 1) != 0)
            {
                return;
            }

            var feeder = new Thread(() => write());
            feeder.Start();
            completed = feeder.Join(TimeSpan.FromSeconds(5));
        });

        trigger();

        return completed;
    }
}