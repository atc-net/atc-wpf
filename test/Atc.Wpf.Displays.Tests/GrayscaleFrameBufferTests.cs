namespace Atc.Wpf.Displays.Tests;

public sealed class GrayscaleFrameBufferTests
{
    [Fact]
    public void SetLevel_RoundTripsThroughGetLevel()
    {
        var buffer = new GrayscaleFrameBuffer(16, 4);

        buffer.SetLevel(3, 2, 9);

        Assert.Equal(9, buffer.GetLevel(3, 2));
        Assert.Equal(0, buffer.GetLevel(2, 2));
    }

    [Fact]
    public void SetLevel_OutsideTheBuffer_IsIgnored()
    {
        var buffer = new GrayscaleFrameBuffer(16, 4);
        var count = 0;
        buffer.Changed += (_, _) => count++;

        buffer.SetLevel(16, 0, 5);
        buffer.SetLevel(0, -1, 5);

        Assert.Equal(0, count);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(16)]
    public void SetLevel_LevelOutOfRange_Throws(int level)
    {
        var buffer = new GrayscaleFrameBuffer(16, 4);

        Assert.Throws<ArgumentOutOfRangeException>(() => buffer.SetLevel(0, 0, level));
    }

    [Fact]
    public void GetLevel_OutsideTheBuffer_Throws()
    {
        var buffer = new GrayscaleFrameBuffer(16, 4);

        Assert.Throws<ArgumentOutOfRangeException>(() => buffer.GetLevel(16, 0));
    }

    [Fact]
    public void LoadFrame_PutsTheLeftPixelInTheHighNibble()
    {
        var buffer = new GrayscaleFrameBuffer(4, 1);

        buffer.LoadFrame([0x1F, 0xA3]);

        Assert.Equal(1, buffer.GetLevel(0, 0));
        Assert.Equal(15, buffer.GetLevel(1, 0));
        Assert.Equal(10, buffer.GetLevel(2, 0));
        Assert.Equal(3, buffer.GetLevel(3, 0));
    }

    [Fact]
    public void LoadFrame_RoundTripsThroughGetFrame()
    {
        var buffer = new GrayscaleFrameBuffer(8, 3);
        var frame = new byte[4 * 3];
        for (var i = 0; i < frame.Length; i++)
        {
            frame[i] = (byte)((i * 37) + 5);
        }

        buffer.LoadFrame(frame);

        Assert.Equal(frame, buffer.GetFrame());
    }

    [Fact]
    public void LoadFrame_OddWidth_RowsArePaddedToWholeBytes()
    {
        var buffer = new GrayscaleFrameBuffer(3, 2);

        buffer.LoadFrame([0x12, 0x3F, 0x45, 0x6F]);

        Assert.Equal(1, buffer.GetLevel(0, 0));
        Assert.Equal(2, buffer.GetLevel(1, 0));
        Assert.Equal(3, buffer.GetLevel(2, 0));
        Assert.Equal(4, buffer.GetLevel(0, 1));
        Assert.Equal(5, buffer.GetLevel(1, 1));
        Assert.Equal(6, buffer.GetLevel(2, 1));
    }

    [Fact]
    public void GetFrame_OddWidth_PadsTheLastNibbleWithZero()
    {
        var buffer = new GrayscaleFrameBuffer(3, 1);
        buffer.SetLevel(0, 0, 1);
        buffer.SetLevel(1, 0, 2);
        buffer.SetLevel(2, 0, 3);

        Assert.Equal(new byte[] { 0x12, 0x30 }, buffer.GetFrame());
    }

    [Fact]
    public void LoadFrame_WrongLength_ThrowsAndKeepsThePicture()
    {
        var buffer = new GrayscaleFrameBuffer(8, 2);
        buffer.SetLevel(0, 0, 7);
        var count = 0;
        buffer.Changed += (_, _) => count++;

        var exception = Assert.Throws<ArgumentException>(() => buffer.LoadFrame(new byte[7]));

        Assert.Contains("8", exception.Message, StringComparison.Ordinal);
        Assert.Equal(7, buffer.GetLevel(0, 0));
        Assert.Equal(0, count);
    }

    [Fact]
    public void LoadArea_ChangesOnlyItsRectangle()
    {
        var buffer = new GrayscaleFrameBuffer(8, 4);
        var all = new byte[4 * 4];
        Array.Fill(all, (byte)0x11);
        buffer.LoadFrame(all);

        buffer.LoadArea(2, 1, 3, 2, [0xAB, 0xC0, 0xDE, 0xF0]);
        int[] areaLevels = [0xA, 0xB, 0xC, 0xD, 0xE, 0xF];

        for (var y = 0; y < 4; y++)
        {
            for (var x = 0; x < 8; x++)
            {
                var inside = x is >= 2 and < 5 && y is >= 1 and < 3;
                var expected = inside
                    ? areaLevels[((y - 1) * 3) + (x - 2)]
                    : 1;
                Assert.Equal(expected, buffer.GetLevel(x, y));
            }
        }
    }

    [Fact]
    public void LoadArea_WrongLength_ThrowsAndKeepsThePicture()
    {
        var buffer = new GrayscaleFrameBuffer(8, 4);
        buffer.SetLevel(2, 1, 4);

        Assert.Throws<ArgumentException>(() => buffer.LoadArea(2, 1, 3, 2, new byte[3]));

        Assert.Equal(4, buffer.GetLevel(2, 1));
    }

    [Theory]
    [InlineData(6, 0, 3, 1)]
    [InlineData(0, 3, 1, 2)]
    [InlineData(-1, 0, 1, 1)]
    [InlineData(0, 0, 0, 1)]
    public void LoadArea_OutsideThePicture_ThrowsAndKeepsThePicture(
        int x,
        int y,
        int width,
        int height)
    {
        var buffer = new GrayscaleFrameBuffer(8, 4);
        buffer.SetLevel(7, 3, 4);
        var data = new byte[((System.Math.Max(width, 1) + 1) / 2) * System.Math.Max(height, 1)];

        Assert.Throws<ArgumentOutOfRangeException>(() => buffer.LoadArea(x, y, width, height, data));

        Assert.Equal(4, buffer.GetLevel(7, 3));
    }

    [Theory]
    [InlineData(0, 64)]
    [InlineData(257, 64)]
    [InlineData(256, 0)]
    [InlineData(256, 129)]
    public void Constructor_SizeOutOfRange_Throws(
        int width,
        int height)
        => Assert.Throws<ArgumentOutOfRangeException>(() => new GrayscaleFrameBuffer(width, height));

    [Fact]
    public void Constructor_TakesTheLargestSize()
    {
        var buffer = new GrayscaleFrameBuffer(GrayscaleFrameBuffer.MaxWidth, GrayscaleFrameBuffer.MaxHeight);

        Assert.Equal(256, buffer.Width);
        Assert.Equal(128, buffer.Height);
        Assert.Equal(128 * 128, buffer.GetFrame().Length);
    }

    [Fact]
    public void Resize_KeepsTheLevelsThatRemain()
    {
        var buffer = new GrayscaleFrameBuffer(8, 4);
        buffer.SetLevel(1, 1, 6);
        buffer.SetLevel(7, 3, 9);

        buffer.Resize(5, 3);

        Assert.Equal(5, buffer.Width);
        Assert.Equal(3, buffer.Height);
        Assert.Equal(6, buffer.GetLevel(1, 1));
        Assert.Equal(3 * 3, buffer.GetFrame().Length);
    }

    [Fact]
    public void BeginBatch_RaisesChangedOnce()
    {
        var buffer = new GrayscaleFrameBuffer(8, 4);
        var count = 0;
        buffer.Changed += (_, _) => count++;

        using (buffer.BeginBatch())
        {
            buffer.SetLevel(0, 0, 1);
            buffer.SetLevel(1, 0, 2);
            buffer.Contrast = 0x20;
            buffer.IsInverted = true;
            buffer.IsDisplayOn = false;
            Assert.Equal(0, count);
        }

        Assert.Equal(1, count);
    }

    [Fact]
    public void UnchangedWrites_RaiseNoChanged()
    {
        var buffer = new GrayscaleFrameBuffer(8, 4);
        buffer.SetLevel(0, 0, 3);
        var count = 0;
        buffer.Changed += (_, _) => count++;

        buffer.SetLevel(0, 0, 3);
        buffer.LoadFrame(buffer.GetFrame());
        var contrast = buffer.Contrast;
        buffer.Contrast = contrast;
        buffer.IsDisplayOn = true;

        Assert.Equal(0, count);
    }

    [Fact]
    public void NewBuffer_IsOnWithMidContrastAndDark()
    {
        var buffer = new GrayscaleFrameBuffer();

        Assert.Equal(256, buffer.Width);
        Assert.Equal(64, buffer.Height);
        Assert.True(buffer.IsDisplayOn);
        Assert.False(buffer.IsInverted);
        Assert.Equal(0x7F, buffer.Contrast);
        Assert.All(buffer.GetFrame(), b => Assert.Equal(0, b));
    }

    [Fact]
    public void Clear_DarkensEveryPixel()
    {
        var buffer = new GrayscaleFrameBuffer(4, 2);
        buffer.LoadFrame([0xFF, 0xFF, 0xFF, 0xFF]);

        buffer.Clear();

        Assert.All(buffer.GetFrame(), b => Assert.Equal(0, b));
    }
}