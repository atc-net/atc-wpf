namespace Atc.Wpf.Displays.Tests;

public sealed class DisplayMirrorColorRectangleTests
{
    private static readonly Color Black = Color.FromRgb(0x00, 0x00, 0x00);
    private static readonly Color Red = Color.FromRgb(0xFF, 0x00, 0x00);
    private static readonly Color Green = Color.FromRgb(0x00, 0xFF, 0x00);

    [Fact]
    public void A_rectangle_changes_only_its_own_pixels()
    {
        using var receiver = new DisplayMirrorReceiver();
        var buffer = new ColorFrameBuffer(4, 3);
        receiver.Register(1, DisplayMirrorTargets.For(buffer));
        var changes = 0;
        buffer.Changed += (_, _) => changes++;

        // Red and green at (1, 2) and (2, 2).
        var reason = receiver.ProcessMessage(
            DisplayMirrorProtocol.Encode(
                1,
                DisplayMirrorMessageType.ColorRectangle,
                DisplayMirrorProtocol.CreateColorRectanglePayload(1, 2, 2, 1, [0xF8, 0x00, 0x07, 0xE0])));

        Assert.Equal(DisplayMirrorRejectReason.None, reason);
        Assert.Equal(Red, buffer.GetPixel(1, 2));
        Assert.Equal(Green, buffer.GetPixel(2, 2));
        Assert.Equal(Black, buffer.GetPixel(0, 2));
        Assert.Equal(Black, buffer.GetPixel(3, 2));
        Assert.Equal(Black, buffer.GetPixel(1, 1));
        Assert.Equal(1, changes);
    }

    [Fact]
    public void Rectangles_build_up_a_frame_in_the_order_they_arrive()
    {
        using var receiver = new DisplayMirrorReceiver();
        var buffer = new ColorFrameBuffer(2, 2);
        receiver.Register(0, DisplayMirrorTargets.For(buffer));

        receiver.Feed(
        [
            .. Rectangle(0, 0, 0, 2, 1, [0xF8, 0x00, 0xF8, 0x00]),
            .. Rectangle(0, 0, 1, 2, 1, [0x07, 0xE0, 0x07, 0xE0]),
            .. Rectangle(0, 1, 0, 1, 2, [0x00, 0x00, 0x00, 0x00]),
        ]);

        Assert.Equal(Red, buffer.GetPixel(0, 0));
        Assert.Equal(Black, buffer.GetPixel(1, 0));
        Assert.Equal(Green, buffer.GetPixel(0, 1));
        Assert.Equal(Black, buffer.GetPixel(1, 1));
        Assert.Equal(3, receiver.GetStatistics(0).Packets);
    }

    [Theory]
    [InlineData(3, 0, 2, 1)]
    [InlineData(0, 2, 1, 2)]
    [InlineData(4, 0, 1, 1)]
    [InlineData(0, 65_535, 1, 1)]
    [InlineData(65_535, 65_535, 1, 1)]
    public void A_rectangle_outside_the_target_is_a_size_mismatch_and_changes_nothing(
        int x,
        int y,
        int width,
        int height)
    {
        using var receiver = new DisplayMirrorReceiver();
        var buffer = new ColorFrameBuffer(4, 3);
        receiver.Register(0, DisplayMirrorTargets.For(buffer));
        var changes = 0;
        buffer.Changed += (_, _) => changes++;
        var pixels = Enumerable.Repeat((byte)0xFF, width * height * 2).ToArray();

        var reason = receiver.ProcessMessage(Rectangle(0, x, y, width, height, pixels));

        Assert.Equal(DisplayMirrorRejectReason.SizeMismatch, reason);
        Assert.Equal(0, changes);
        Assert.Equal(1, receiver.GetStatistics(0).Rejected);
    }

    [Fact]
    public void A_rectangle_whose_data_does_not_match_its_size_is_malformed()
    {
        using var receiver = new DisplayMirrorReceiver();
        var buffer = new ColorFrameBuffer(4, 3);
        receiver.Register(0, DisplayMirrorTargets.For(buffer));

        // 2 x 1 pixels need 4 bytes after the 8 bytes of x, y, width and height; 3 are given.
        byte[] payload = [0x00, 0x00, 0x00, 0x00, 0x02, 0x00, 0x01, 0x00, 0xF8, 0x00, 0x07];
        byte[] tooShort = [0x00, 0x00, 0x00, 0x00, 0x01, 0x00];

        Assert.Equal(
            DisplayMirrorRejectReason.Malformed,
            receiver.ProcessMessage(DisplayMirrorProtocol.Encode(0, DisplayMirrorMessageType.ColorRectangle, payload)));
        Assert.Equal(
            DisplayMirrorRejectReason.Malformed,
            receiver.ProcessMessage(DisplayMirrorProtocol.Encode(0, DisplayMirrorMessageType.ColorRectangle, tooShort)));
    }

    [Fact]
    public void A_rectangle_larger_than_the_traffic_cap_arrives_through_a_stream()
    {
        using var receiver = new DisplayMirrorReceiver();
        var buffer = new ColorFrameBuffer(240, 240);
        receiver.Register(0, DisplayMirrorTargets.For(buffer));

        // 200 x 200 pixels are 80,008 bytes of payload: over the 64 KiB cap of the traffic messages, under the frame cap.
        var pixels = new byte[200 * 200 * 2];
        for (var i = 0; i < pixels.Length; i += 2)
        {
            pixels[i] = 0xF8;
        }

        var packet = Rectangle(0, 20, 30, 200, 200, pixels);
        for (var offset = 0; offset < packet.Length; offset += 4096)
        {
            receiver.Feed(packet.AsSpan(offset, System.Math.Min(4096, packet.Length - offset)));
        }

        Assert.Equal(Red, buffer.GetPixel(20, 30));
        Assert.Equal(Red, buffer.GetPixel(219, 229));
        Assert.Equal(Black, buffer.GetPixel(19, 30));
        Assert.Equal(Black, buffer.GetPixel(220, 229));
        Assert.Equal(0, receiver.GetStreamStatistics().Rejected);
    }

    [Fact]
    public void A_false_rectangle_header_with_an_inconsistent_length_is_noise_without_waiting()
    {
        using var receiver = new DisplayMirrorReceiver();
        var buffer = new ColorFrameBuffer(4, 3);
        receiver.Register(0, DisplayMirrorTargets.For(buffer));
        var rejects = new List<DisplayMirrorRejectReason>();
        receiver.PacketRejected += (_, e) => rejects.Add(e.Reason);
        var good1 = Rectangle(0, 0, 0, 1, 1, [0xF8, 0x00]);
        var good2 = Rectangle(0, 1, 0, 1, 1, [0x07, 0xE0]);

        // Declares 1,000 bytes for 10 x 10 pixels at (0, 0), which need 8 + 200 bytes.
        byte[] falseRectangle = [0xA7, 0xC0, 0x01, 0x00, 0x13, 0x00, 0xE8, 0x03, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x0A, 0x00, 0x0A, 0x00];

        // A rectangle with no width.
        byte[] emptyRectangle = [0xA7, 0xC0, 0x01, 0x00, 0x13, 0x00, 0x08, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x01, 0x00];

        receiver.Feed([.. falseRectangle, .. good1, .. emptyRectangle, .. good2]);

        // Applied at once, with no time advance and no more bytes.
        Assert.Equal(Red, buffer.GetPixel(0, 0));
        Assert.Equal(Green, buffer.GetPixel(1, 0));
        Assert.Equal([DisplayMirrorRejectReason.Malformed, DisplayMirrorRejectReason.Malformed], rejects);
    }

    [Fact]
    public void A_rectangle_for_a_target_without_colour_pixels_is_unsupported()
    {
        using var receiver = new DisplayMirrorReceiver();
        receiver.Register(0, DisplayMirrorTargets.For(new MonochromeFrameBuffer(8, 8)));

        Assert.Equal(
            DisplayMirrorRejectReason.Unsupported,
            receiver.ProcessMessage(Rectangle(0, 0, 0, 1, 1, [0xF8, 0x00])));
    }

    [Fact]
    public void The_buffer_loads_a_rectangle_in_either_byte_order()
    {
        var buffer = new ColorFrameBuffer(3, 2);

        buffer.LoadRectangleRgb565(1, 1, 2, 1, [0x00, 0xF8, 0xE0, 0x07], Rgb565ByteOrder.LittleEndian);

        Assert.Equal(Red, buffer.GetPixel(1, 1));
        Assert.Equal(Green, buffer.GetPixel(2, 1));
        Assert.Equal(Black, buffer.GetPixel(0, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => buffer.LoadRectangleRgb565(2, 0, 2, 1, new byte[4]));
        Assert.Throws<ArgumentOutOfRangeException>(() => buffer.LoadRectangleRgb565(0, -1, 1, 1, new byte[2]));
        Assert.Throws<ArgumentOutOfRangeException>(() => buffer.LoadRectangleRgb565(0, 0, 0, 1, []));
        Assert.Throws<ArgumentException>(() => buffer.LoadRectangleRgb565(0, 0, 2, 1, new byte[3]));
    }

    private static byte[] Rectangle(
        byte displayId,
        int x,
        int y,
        int width,
        int height,
        byte[] pixels)
        => DisplayMirrorProtocol.Encode(
            displayId,
            DisplayMirrorMessageType.ColorRectangle,
            DisplayMirrorProtocol.CreateColorRectanglePayload(x, y, width, height, pixels));
}