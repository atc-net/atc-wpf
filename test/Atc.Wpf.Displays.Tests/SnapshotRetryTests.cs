namespace Atc.Wpf.Displays.Tests;

public sealed class SnapshotRetryTests
{
    [Fact]
    public void TryRead_ReadsAgainUntilTheReadIsConsistent()
    {
        var source = new ScriptedReads(-1, -1, 7, 8);

        var isRead = SnapshotRetry.TryRead(source, static reads => reads.Next(), static value => value >= 0, out var snapshot);

        Assert.True(isRead);
        Assert.Equal(7, snapshot);
        Assert.Equal(3, source.Count);
    }

    [Fact]
    public void TryRead_GivesUpAfterTheLimit()
    {
        var source = new ScriptedReads(-1, -1, -1, -1, -1, -1, -1, -1);

        var isRead = SnapshotRetry.TryRead(source, static reads => reads.Next(), static value => value >= 0, out _);

        Assert.False(isRead);
        Assert.Equal(SnapshotRetry.MaxAttempts, source.Count);
        Assert.Equal(4, SnapshotRetry.MaxAttempts);
    }

    [Fact]
    public void TryRead_WithOwnLimit_GivesUpAfterIt()
    {
        var source = new ScriptedReads(-1, -1, 5);

        var isRead = SnapshotRetry.TryRead(source, static reads => reads.Next(), static value => value >= 0, out _, maxAttempts: 2);

        Assert.False(isRead);
        Assert.Equal(2, source.Count);
    }

    [Fact]
    public void MonochromeFrameSnapshot_Read_CopiesTheFrameWithItsSize()
    {
        var buffer = new MonochromeFrameBuffer(10, 12);
        buffer.SetPixel(0, 0);
        buffer.SetPixel(9, 11);
        buffer.SetPixel(4, 8);

        var snapshot = MonochromeFrameSnapshot.Read(buffer);

        Assert.Equal(10, snapshot.Width);
        Assert.Equal(12, snapshot.Height);
        Assert.Equal(buffer.GetFrame(), snapshot.Frame);

        for (var y = 0; y < 12; y++)
        {
            for (var x = 0; x < 10; x++)
            {
                Assert.Equal(buffer.GetPixel(x, y), snapshot.IsPixelOn(x, y));
            }
        }

        // A dot outside the frame that was read is dark: the control may be larger than the buffer.
        Assert.False(snapshot.IsPixelOn(10, 0));
        Assert.False(snapshot.IsPixelOn(0, 12));
        buffer.SetPixel(1, 1);
        Assert.False(snapshot.IsPixelOn(1, 1));
    }

    [Fact]
    public void MonochromeFrameSnapshot_Empty_HasNoLitPixel()
    {
        var snapshot = MonochromeFrameSnapshot.Empty;

        Assert.Equal(0, snapshot.Width);
        Assert.Equal(0, snapshot.Height);
        Assert.Empty(snapshot.Frame);
        Assert.False(snapshot.IsPixelOn(0, 0));
    }

    private sealed class ScriptedReads(params int[] values)
    {
        public int Count { get; private set; }

        public int Next()
            => values[Count++];
    }
}