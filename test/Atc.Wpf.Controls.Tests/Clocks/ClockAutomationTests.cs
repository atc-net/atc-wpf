namespace Atc.Wpf.Controls.Tests.Clocks;

[Collection(nameof(PackResourceTestGroup))]
public sealed class ClockAutomationTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void DigitalClock_TellsAScreenReaderTheTimeItShows()
    {
        var sut = new DigitalClock { FollowCurrentTime = false, ShowSeconds = false };
        sut.SetTime(new TimeSpan(13, 5, 9));

        var peer = UIElementAutomationPeer.CreatePeerForElement(sut);

        Assert.Equal(AutomationControlType.Text, peer.GetAutomationControlType());
        Assert.Equal(nameof(DigitalClock), peer.GetClassName());
        Assert.Equal(Text(13, 5, 9, "HH:mm"), peer.GetName());

        // The segments are drawing, not something to read one by one.
        Assert.Empty(peer.GetChildren() ?? []);

        sut.ShowSeconds = true;
        Assert.Equal(Text(13, 5, 9, "HH:mm:ss"), peer.GetName());

        sut.ShowAmPm = true;
        Assert.Equal(Text(13, 5, 9, "h:mm:ss tt"), peer.GetName());
    }

    [StaFact]
    public void AnalogClock_TellsAScreenReaderTheTime()
    {
        var sut = new AnalogClock { FollowCurrentTime = false, ShowSeconds = false, ShowAmPm = false };
        sut.SetTime(new TimeSpan(21, 45, 30));

        var peer = UIElementAutomationPeer.CreatePeerForElement(sut);

        Assert.Equal(AutomationControlType.Text, peer.GetAutomationControlType());
        Assert.Equal(nameof(AnalogClock), peer.GetClassName());
        Assert.Equal(Text(21, 45, 30, "HH:mm"), peer.GetName());
        Assert.Empty(peer.GetChildren() ?? []);

        sut.ShowAmPm = true;
        Assert.Equal(Text(21, 45, 30, "h:mm tt"), peer.GetName());
    }

    [StaFact]
    public void ANameTheAppGives_Wins()
    {
        var sut = new DigitalClock { FollowCurrentTime = false };
        AutomationProperties.SetName(sut, "Departure time");

        var peer = UIElementAutomationPeer.CreatePeerForElement(sut);

        Assert.Equal("Departure time", peer.GetName());
    }

    private static string Text(
        int hours,
        int minutes,
        int seconds,
        string pattern)
        => new DateTime(2000, 1, 1, hours, minutes, seconds, DateTimeKind.Unspecified)
            .ToString(pattern, Atc.Wpf.Translation.CultureManager.FormatCulture);
}