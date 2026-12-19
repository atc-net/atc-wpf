namespace Atc.Wpf.Hardware.Tests.Pickers.Contract;

public sealed class LabelUsbPortPickerContractTests : LabelPickerContractTests<LabelUsbPortPicker, UsbPortPicker, UsbDeviceInfo>
{
    protected override UsbDeviceInfo CreateItem(int id)
        => new UsbDeviceInfo($"usb-{id}", $"Device {id}", vendorId: null, productId: null, pnpClass: null, interfaceEnabled: true);

    protected override void SetState(
        UsbDeviceInfo item,
        DeviceState state)
        => item.State = state;

    /// <summary>
    /// Windows has no general way to tell whether a USB device is in use, so the USB pickers offer no setting that
    /// promises it. The serial port picker has one, with a probe that opens the port.
    /// </summary>
    [Fact]
    public void Offers_no_in_use_setting()
    {
        Assert.Null(typeof(UsbPortPicker).GetProperty("DetectInUseState"));
        Assert.Null(typeof(LabelUsbPortPicker).GetProperty("DetectInUseState"));
        Assert.Null(typeof(Atc.Wpf.Hardware.Abstractions.ILabelUsbPortPicker).GetProperty("DetectInUseState"));
    }
}