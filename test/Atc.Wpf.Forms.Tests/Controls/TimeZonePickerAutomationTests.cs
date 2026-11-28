namespace Atc.Wpf.Forms.Tests.Controls;

public sealed class TimeZonePickerAutomationTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void ValuePattern_SetValue_SelectsTheTimeZoneWithThatId()
    {
        // Arrange
        var sut = new TimeZonePicker();
        var timeZone = sut.TimeZones.First();

        // Act
        GetValuePattern(sut).SetValue(timeZone.Id);

        // Assert
        Assert.Equal(timeZone, sut.Value);
    }

    [StaFact]
    public void ValuePattern_SetValue_UnknownTimeZone_ThrowsAndKeepsTheValue()
    {
        // Arrange
        var sut = new TimeZonePicker();
        var timeZone = sut.TimeZones.First();
        sut.Value = timeZone;
        var valuePattern = GetValuePattern(sut);

        // Act
        var exception = Record.Exception(() => valuePattern.SetValue("No/Such_Zone"));

        // Assert
        Assert.False(valuePattern.IsReadOnly);
        Assert.IsType<ArgumentException>(exception);
        Assert.Equal(timeZone, sut.Value);
    }

    private static IValueProvider GetValuePattern(TimeZonePicker picker)
        => (IValueProvider)UIElementAutomationPeer
            .CreatePeerForElement(picker)
            .GetPattern(PatternInterface.Value);
}