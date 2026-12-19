namespace Atc.Wpf.Displays.Tests;

public sealed class DisplayMirrorGrayAreaTests
{
    [Fact]
    public void A_whole_frame_loads_every_level_in_one_change()
    {
        using var receiver = new DisplayMirrorReceiver();
        var buffer = new GrayscaleFrameBuffer(4, 2);
        receiver.Register(1, DisplayMirrorTargets.For(buffer));
        var changes = 0;
        buffer.Changed += (_, _) => changes++;

        var reason = receiver.ProcessMessage(Area(1, 0, 0, 4, 2, [0x01, 0x23, 0x45, 0x6F]));

        Assert.Equal(DisplayMirrorRejectReason.None, reason);
        Assert.Equal(new byte[] { 0x01, 0x23, 0x45, 0x6F }, buffer.GetFrame());
        Assert.Equal(1, changes);
    }

    [Fact]
    public void An_area_changes_only_its_own_pixels()
    {
        using var receiver = new DisplayMirrorReceiver();
        var buffer = new GrayscaleFrameBuffer(6, 3);
        receiver.Register(0, DisplayMirrorTargets.For(buffer));
        buffer.LoadFrame(Enumerable.Repeat((byte)0x11, 3 * 3).ToArray());

        var reason = receiver.ProcessMessage(Area(0, 2, 1, 2, 2, [0xAB, 0xCD]));

        Assert.Equal(DisplayMirrorRejectReason.None, reason);
        Assert.Equal(0xA, buffer.GetLevel(2, 1));
        Assert.Equal(0xB, buffer.GetLevel(3, 1));
        Assert.Equal(0xC, buffer.GetLevel(2, 2));
        Assert.Equal(0xD, buffer.GetLevel(3, 2));
        Assert.Equal(1, buffer.GetLevel(1, 1));
        Assert.Equal(1, buffer.GetLevel(4, 1));
        Assert.Equal(1, buffer.GetLevel(2, 0));
    }

    [Fact]
    public void An_area_of_odd_width_has_its_rows_padded_to_whole_bytes()
    {
        using var receiver = new DisplayMirrorReceiver();
        var buffer = new GrayscaleFrameBuffer(4, 2);
        receiver.Register(0, DisplayMirrorTargets.For(buffer));

        // 3 x 2 at (1, 0): rows of two bytes, the last nibble of each row padding.
        var reason = receiver.ProcessMessage(Area(0, 1, 0, 3, 2, [0xF8, 0x1F, 0x0A, 0x5F]));

        Assert.Equal(DisplayMirrorRejectReason.None, reason);
        Assert.Equal(0, buffer.GetLevel(0, 0));
        Assert.Equal(15, buffer.GetLevel(1, 0));
        Assert.Equal(8, buffer.GetLevel(2, 0));
        Assert.Equal(1, buffer.GetLevel(3, 0));
        Assert.Equal(0, buffer.GetLevel(1, 1));
        Assert.Equal(10, buffer.GetLevel(2, 1));
        Assert.Equal(5, buffer.GetLevel(3, 1));
    }

    [Theory]
    [InlineData(3, 0, 2, 1)]
    [InlineData(0, 2, 1, 2)]
    [InlineData(4, 0, 1, 1)]
    [InlineData(0, 65_535, 1, 1)]
    [InlineData(65_535, 65_535, 1, 1)]
    public void An_area_outside_the_target_is_a_size_mismatch_and_changes_nothing(
        int x,
        int y,
        int width,
        int height)
    {
        using var receiver = new DisplayMirrorReceiver();
        var buffer = new GrayscaleFrameBuffer(4, 3);
        receiver.Register(0, DisplayMirrorTargets.For(buffer));
        var changes = 0;
        buffer.Changed += (_, _) => changes++;
        var levels = Enumerable.Repeat((byte)0xFF, ((width + 1) / 2) * height).ToArray();

        var reason = receiver.ProcessMessage(Area(0, x, y, width, height, levels));

        Assert.Equal(DisplayMirrorRejectReason.SizeMismatch, reason);
        Assert.Equal(0, changes);
        Assert.All(buffer.GetFrame(), b => Assert.Equal(0, b));
        Assert.Equal(1, receiver.GetStatistics(0).Rejected);
    }

    [Fact]
    public void An_area_whose_data_does_not_match_its_size_is_malformed()
    {
        using var receiver = new DisplayMirrorReceiver();
        var buffer = new GrayscaleFrameBuffer(4, 3);
        receiver.Register(0, DisplayMirrorTargets.For(buffer));

        // 3 x 2 pixels need 4 bytes after the 8 bytes of x, y, width and height; 3 are given.
        byte[] payload = [0x00, 0x00, 0x00, 0x00, 0x03, 0x00, 0x02, 0x00, 0xF8, 0x10, 0x0A];
        byte[] tooShort = [0x00, 0x00, 0x00, 0x00, 0x01, 0x00];

        Assert.Equal(
            DisplayMirrorRejectReason.Malformed,
            receiver.ProcessMessage(DisplayMirrorProtocol.Encode(0, DisplayMirrorMessageType.GrayArea, payload)));
        Assert.Equal(
            DisplayMirrorRejectReason.Malformed,
            receiver.ProcessMessage(DisplayMirrorProtocol.Encode(0, DisplayMirrorMessageType.GrayArea, tooShort)));
    }

    [Fact]
    public void An_area_larger_than_the_traffic_cap_arrives_through_a_stream()
    {
        using var receiver = new DisplayMirrorReceiver();
        var buffer = new GrayscaleFrameBuffer(256, 128);
        receiver.Register(0, DisplayMirrorTargets.For(buffer));
        var rejects = new List<DisplayMirrorRejectReason>();
        receiver.PacketRejected += (_, e) => rejects.Add(e.Reason);

        // 600 x 300 pixels are 90,008 bytes of payload: over the 64 KiB cap of the traffic messages, under the frame cap, so the
        // packet arrives whole and is judged by the target (too large for its 256 x 128 pixels) rather than skipped as noise.
        var packet = Area(0, 0, 0, 600, 300, new byte[300 * 300]);
        for (var offset = 0; offset < packet.Length; offset += 4096)
        {
            receiver.Feed(packet.AsSpan(offset, System.Math.Min(4096, packet.Length - offset)));
        }

        Assert.Equal([DisplayMirrorRejectReason.SizeMismatch], rejects);

        // A whole 256 x 128 frame after it still lands.
        var frame = Area(0, 0, 0, 256, 128, Enumerable.Repeat((byte)0x77, 128 * 128).ToArray());
        for (var offset = 0; offset < frame.Length; offset += 4096)
        {
            receiver.Feed(frame.AsSpan(offset, System.Math.Min(4096, frame.Length - offset)));
        }

        Assert.Equal(7, buffer.GetLevel(255, 127));
    }

    [Fact]
    public void A_false_area_header_with_an_inconsistent_length_is_noise_without_waiting()
    {
        using var receiver = new DisplayMirrorReceiver();
        var buffer = new GrayscaleFrameBuffer(4, 3);
        receiver.Register(0, DisplayMirrorTargets.For(buffer));
        var rejects = new List<DisplayMirrorRejectReason>();
        receiver.PacketRejected += (_, e) => rejects.Add(e.Reason);
        var good1 = Area(0, 0, 0, 1, 1, [0xF0]);
        var good2 = Area(0, 1, 0, 1, 1, [0x80]);

        // Declares 1,000 bytes for 10 x 10 pixels at (0, 0), which need 8 + 50 bytes.
        byte[] falseArea = [0xA7, 0xC0, 0x01, 0x00, 0x14, 0x00, 0xE8, 0x03, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x0A, 0x00, 0x0A, 0x00];

        // An area with no width.
        byte[] emptyArea = [0xA7, 0xC0, 0x01, 0x00, 0x14, 0x00, 0x08, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x01, 0x00];

        receiver.Feed([.. falseArea, .. good1, .. emptyArea, .. good2]);

        // Applied at once, with no time advance and no more bytes.
        Assert.Equal(15, buffer.GetLevel(0, 0));
        Assert.Equal(8, buffer.GetLevel(1, 0));
        Assert.Equal([DisplayMirrorRejectReason.Malformed, DisplayMirrorRejectReason.Malformed], rejects);
    }

    [Fact]
    public void An_area_for_a_target_without_grey_levels_is_unsupported()
    {
        using var receiver = new DisplayMirrorReceiver();
        receiver.Register(0, DisplayMirrorTargets.For(new ColorFrameBuffer(8, 8)));
        receiver.Register(1, DisplayMirrorTargets.For(new MonochromeFrameBuffer(8, 8)));

        Assert.Equal(DisplayMirrorRejectReason.Unsupported, receiver.ProcessMessage(Area(0, 0, 0, 1, 1, [0xF0])));
        Assert.Equal(DisplayMirrorRejectReason.Unsupported, receiver.ProcessMessage(Area(1, 0, 0, 1, 1, [0xF0])));
    }

    [Fact]
    public void A_grey_target_takes_no_other_frames()
    {
        using var receiver = new DisplayMirrorReceiver();
        var buffer = new GrayscaleFrameBuffer(8, 8);
        receiver.Register(0, DisplayMirrorTargets.For(buffer));

        var mono = DisplayMirrorProtocol.Encode(
            0,
            DisplayMirrorMessageType.MonoFrame,
            DisplayMirrorProtocol.CreateMonoFramePayload(8, 8, new byte[8]));

        Assert.Equal(DisplayMirrorRejectReason.Unsupported, receiver.ProcessMessage(mono));
    }

    [Fact]
    public void A_grey_chip_emulator_is_fed_by_the_traffic_messages()
    {
        using var receiver = new DisplayMirrorReceiver();
        var buffer = new GrayscaleFrameBuffer(128, 128);
        using var controller = new Ssd1327Controller(buffer);
        receiver.Register(0, DisplayMirrorTargets.For(controller));

        receiver.ProcessMessage(DisplayMirrorProtocol.Encode(0, DisplayMirrorMessageType.Commands, [0xA0, 0x51, 0xA5, 0xAF]));

        Assert.True(buffer.IsDisplayOn);
        Assert.Equal(15, buffer.GetLevel(64, 64));
    }

    private static byte[] Area(
        byte displayId,
        int x,
        int y,
        int width,
        int height,
        byte[] levels)
        => DisplayMirrorProtocol.Encode(
            displayId,
            DisplayMirrorMessageType.GrayArea,
            DisplayMirrorProtocol.CreateGrayAreaPayload(x, y, width, height, levels));
}