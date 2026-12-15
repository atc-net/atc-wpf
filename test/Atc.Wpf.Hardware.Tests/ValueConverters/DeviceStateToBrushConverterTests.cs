namespace Atc.Wpf.Hardware.Tests.ValueConverters;

/// <summary>
/// Every picker on every UI thread draws its status dots with the shared Instance: the brushes it hands out are frozen,
/// so a thread other than the one that made them can draw them.
/// </summary>
public sealed class DeviceStateToBrushConverterTests
{
    public static TheoryData<object?> Values => new()
    {
        DeviceState.Available,
        DeviceState.JustConnected,
        DeviceState.InUse,
        DeviceState.Disconnected,
        DeviceState.Unknown,
        null,
        "not a state",
    };

    [Theory]
    [MemberData(nameof(Values))]
    public void Instance_hands_out_frozen_brushes(object? value)
    {
        var brush = Convert(DeviceStateToBrushConverter.Instance, value);

        Assert.True(brush.IsFrozen);
    }

    [Fact]
    public void A_brush_from_the_instance_is_read_on_another_thread()
    {
        var brush = (SolidColorBrush)Convert(DeviceStateToBrushConverter.Instance, DeviceState.InUse);
        Color? color = null;
        Exception? failure = null;

        var thread = new Thread(() =>
        {
            try
            {
                color = brush.Color;
            }
            catch (InvalidOperationException ex)
            {
                failure = ex;
            }
        });

        thread.Start();
        thread.Join();

        Assert.Null(failure);
        Assert.Equal(Color.FromRgb(0xE6, 0x9D, 0x17), color);
    }

    [Fact]
    public void A_brush_set_on_an_own_instance_is_used_and_the_others_stay_frozen()
    {
        var sut = new DeviceStateToBrushConverter { AvailableBrush = Brushes.Blue };

        Assert.Same(Brushes.Blue, Convert(sut, DeviceState.Available));
        Assert.True(Convert(sut, DeviceState.InUse).IsFrozen);
    }

    private static Brush Convert(
        DeviceStateToBrushConverter converter,
        object? value)
        => (Brush)converter.Convert(value, typeof(Brush), parameter: null, CultureInfo.InvariantCulture);
}