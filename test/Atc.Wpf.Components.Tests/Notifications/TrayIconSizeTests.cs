namespace Atc.Wpf.Components.Tests.Notifications;

/// <summary>
/// The tray icon is made at the small icon size for the DPI of the taskbar's notification area, which can differ from
/// the system DPI (a monitor with another scale, or a scale changed after sign-in), and falls back to the system DPI
/// when the notification area's can't be read.
/// </summary>
public sealed class TrayIconSizeTests
{
    [Theory]
    [InlineData(144u, 96u, 144u)]
    [InlineData(96u, 144u, 96u)]
    [InlineData(192u, 120u, 192u)]
    public void ChooseDpi_TakesTheNotificationAreasDpi_OverTheSystemDpi(
        uint notificationAreaDpi,
        uint systemDpi,
        uint expected)
        => Assert.Equal(expected, TrayIconSize.ChooseDpi(notificationAreaDpi, systemDpi));

    [Theory]
    [InlineData(0u, 120u, 120u)]
    [InlineData(0u, 0u, 96u)]
    public void ChooseDpi_FallsBackToTheSystemDpi_ThenTo96(
        uint notificationAreaDpi,
        uint systemDpi,
        uint expected)
        => Assert.Equal(expected, TrayIconSize.ChooseDpi(notificationAreaDpi, systemDpi));

    [Theory]
    [InlineData(96u, 16)]
    [InlineData(120u, 20)]
    [InlineData(144u, 24)]
    [InlineData(168u, 28)]
    [InlineData(192u, 32)]
    public void ForDpi_IsWindowsSmallIconSizeAtThatDpi(
        uint dpi,
        int expected)
    {
        var asked = new List<uint>();

        var size = TrayIconSize.ForDpi(
            dpi,
            x =>
            {
                asked.Add(x);
                return (int)(x * 16 / 96);
            });

        Assert.Equal(expected, size);
        Assert.Equal([dpi], asked);
    }

    [Theory]
    [InlineData(96u, 16)]
    [InlineData(120u, 20)]
    [InlineData(144u, 24)]
    [InlineData(192u, 32)]
    [InlineData(0u, 16)]
    public void ForDpi_WithoutWindowsSize_Scales16PixelsToTheDpi(
        uint dpi,
        int expected)
        => Assert.Equal(expected, TrayIconSize.ForDpi(dpi, _ => 0));

    [Fact]
    public void ForNotificationArea_IsASmallIconSize()
        => Assert.InRange(TrayIconSize.ForNotificationArea(), 16, 256);
}