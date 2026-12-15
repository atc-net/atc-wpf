namespace Atc.Wpf.Controls.Tests.Pickers;

/// <summary>
/// Bindings need a public type, so the page view model used by the picker tests lives in its own file.
/// </summary>
public sealed class PickerPageViewModel
{
    public const string WatermarkValue = "From the page";

    public string Watermark => WatermarkValue;
}