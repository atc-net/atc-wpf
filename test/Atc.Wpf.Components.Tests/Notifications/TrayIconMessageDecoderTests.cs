namespace Atc.Wpf.Components.Tests.Notifications;

public sealed class TrayIconMessageDecoderTests
{
    [Theory]
    [InlineData(0x0400, "Click")]
    [InlineData(0x0401, "KeyClick")]
    [InlineData(0x0405, "BalloonClick")]
    [InlineData(0x0404, "BalloonClosed")]
    [InlineData(0x0403, "BalloonClosed")]
    [InlineData(0x0402, "None")]
    [InlineData(0x0406, "PopupOpen")]
    [InlineData(0x0407, "PopupClose")]
    [InlineData(0x0203, "DoubleClick")]
    [InlineData(0x007B, "ContextMenu")]
    [InlineData(0x0200, "None")]
    [InlineData(0x0202, "None")]
    [InlineData(0x0205, "None")]
    public void Decode_MapsTheNotificationToAnAction(
        int notification,
        string expected)
        => Assert.Equal(expected, TrayIconMessageDecoder.Decode(notification).ToString());

    [Fact]
    public void Decode_IgnoresTheIconIdInTheHighWord()
        => Assert.Equal(TrayIconAction.Click, TrayIconMessageDecoder.Decode((7 << 16) | 0x0400));

    [Fact]
    public void TruncateToolTip_KeepsAShortText()
        => Assert.Equal("Status: OK", TrayIconMessageDecoder.TruncateToolTip("Status: OK"));

    [Fact]
    public void TruncateToolTip_CutsALongTextToTheShellLimit()
    {
        var result = TrayIconMessageDecoder.TruncateToolTip(new string('x', 200));

        Assert.Equal(127, result.Length);
    }

    /// <summary>
    /// An emoji is two UTF-16 characters: cut between them, the tooltip would end in half a character.
    /// </summary>
    [Fact]
    public void TruncateToolTip_NeverSplitsACharacterMadeOfTwo()
    {
        var text = new string('x', 126) + "\uD83D\uDE00" + "tail";

        var result = TrayIconMessageDecoder.TruncateToolTip(text);

        Assert.Equal(126, result.Length);
        Assert.False(char.IsHighSurrogate(result[^1]));
    }

    /// <summary>
    /// With <c>NOTIFYICON_VERSION_4</c>, <c>wParam</c> holds the anchor point: x in the low word and y in the high word,
    /// both signed, so a monitor left of or above the primary one gives negative coordinates.
    /// </summary>
    [Theory]
    [InlineData(0x0410_0780L, 1920, 1040)]
    [InlineData(0x0032_FF9CL, -100, 50)]
    [InlineData(0xFFF6_0005L, 5, -10)]
    [InlineData(0L, 0, 0)]
    public void DecodeAnchor_ReadsSignedCoordinates(
        long wParam,
        int expectedX,
        int expectedY)
        => Assert.Equal((expectedX, expectedY), TrayIconMessageDecoder.DecodeAnchor(wParam));

    [Fact]
    public void DecodeAnchor_IgnoresTheHighDoubleWordOnA64BitParameter()
        => Assert.Equal((10, 20), TrayIconMessageDecoder.DecodeAnchor(unchecked((long)0xFFFF_FFFF_0014_000AUL)));

    [Theory]
    [InlineData(1920, 1040, 96u, 1920.0, 1040.0)]
    [InlineData(1920, 1040, 144u, 1280.0, 693.333)]
    [InlineData(-300, 60, 192u, -150.0, 30.0)]
    [InlineData(500, 200, 0u, 500.0, 200.0)]
    public void ToDeviceIndependent_ScalesByTheDpiOfThePoint(
        int x,
        int y,
        uint dpi,
        double expectedX,
        double expectedY)
    {
        var point = TrayIconMessageDecoder.ToDeviceIndependent(x, y, dpi);

        Assert.Equal(expectedX, point.X, precision: 3);
        Assert.Equal(expectedY, point.Y, precision: 3);
    }

    [Fact]
    public void Truncate_CutsABalloonTextToTheShellLimits()
    {
        Assert.Equal(255, TrayIconMessageDecoder.Truncate(new string('x', 300), TrayIconMessageDecoder.MaxBalloonTextLength).Length);
        Assert.Equal(63, TrayIconMessageDecoder.Truncate(new string('x', 100), TrayIconMessageDecoder.MaxBalloonTitleLength).Length);
        Assert.Equal("Short", TrayIconMessageDecoder.Truncate("Short", TrayIconMessageDecoder.MaxBalloonTitleLength));
    }

    [Fact]
    public void Truncate_NeverSplitsACharacterMadeOfTwo()
    {
        var text = new string('x', 62) + "😀";

        var result = TrayIconMessageDecoder.Truncate(text, TrayIconMessageDecoder.MaxBalloonTitleLength);

        Assert.Equal(62, result.Length);
    }

    /// <summary>
    /// The balloon's icon flag, without sound when asked, and always respecting a new user's quiet time as Microsoft
    /// recommends for every notification that is not a direct answer to something the user did.
    /// </summary>
    [Theory]
    [InlineData(TrayIconBalloonIcon.None, true, 0x80u)]
    [InlineData(TrayIconBalloonIcon.Information, true, 0x81u)]
    [InlineData(TrayIconBalloonIcon.Warning, true, 0x82u)]
    [InlineData(TrayIconBalloonIcon.Error, true, 0x83u)]
    [InlineData(TrayIconBalloonIcon.Information, false, 0x91u)]
    public void GetBalloonFlags_CombinesTheIconSoundAndQuietTime(
        TrayIconBalloonIcon icon,
        bool playSound,
        uint expected)
        => Assert.Equal(expected, TrayIconMessageDecoder.GetBalloonFlags(icon, playSound));
}