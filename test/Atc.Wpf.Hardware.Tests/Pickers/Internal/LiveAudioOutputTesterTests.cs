namespace Atc.Wpf.Hardware.Tests.Pickers.Internal;

/// <summary>
/// The output tester reads the device and writes its tone before it plays: a stop in the meantime (the picker
/// unloaded, the device changed) must win, so no tone starts after it.
/// </summary>
public sealed class LiveAudioOutputTesterTests
{
    [WpfFact]
    public async Task StoppedWhileTheDeviceIsRead_DoesNotPlay()
    {
        var outputs = await Windows.Devices.Enumeration.DeviceInformation
            .FindAllAsync(Windows.Devices.Enumeration.DeviceClass.AudioRender);
        Assert.SkipWhen(outputs.Count == 0, "This machine has no audio output.");

        var tester = new LiveAudioOutputTester();
        var device = new TaskCompletionSource<Windows.Devices.Enumeration.DeviceInformation>();
        tester.ResolveDeviceAsync = _ => device.Task;

        try
        {
            var start = tester.StartInternalAsync(outputs[0].Id);
            tester.RaiseEvent(new RoutedEventArgs(FrameworkElement.UnloadedEvent));
            device.SetResult(outputs[0]);
            await start;

            Assert.False(tester.IsPlaying);
        }
        finally
        {
            await tester.DisposeAsync();
        }
    }

    [WpfFact]
    public async Task StoppedWhileTheDeviceIsRead_AndTheReadFails_ShowsNoError()
    {
        var tester = new LiveAudioOutputTester();
        var device = new TaskCompletionSource<Windows.Devices.Enumeration.DeviceInformation>();
        tester.ResolveDeviceAsync = _ => device.Task;

        try
        {
            var start = tester.StartInternalAsync("gone");
            tester.RaiseEvent(new RoutedEventArgs(FrameworkElement.UnloadedEvent));
            device.SetException(new InvalidOperationException("The device went away."));
            await start;

            Assert.False(tester.IsPlaying);
            Assert.Equal(Visibility.Collapsed, tester.PartError.Visibility);
        }
        finally
        {
            await tester.DisposeAsync();
        }
    }
}