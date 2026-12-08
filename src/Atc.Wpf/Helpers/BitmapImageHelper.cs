namespace Atc.Wpf.Helpers;

/// <summary>Provides helper methods for converting <see cref="BitmapImage"/> instances to and from Base64.</summary>
public static class BitmapImageHelper
{
    /// <summary>
    /// Creates a frozen <see cref="BitmapImage"/> from a Base64 string (an optional data URI prefix ending with
    /// <c>base64,</c> is ignored), or returns <see langword="null"/> if the value is empty, is not Base64 or the image
    /// cannot be decoded. The pixel format of the picture is kept. <see cref="BitmapImageFactory.TryCreateFromBase64(string?, int?, int?)"/> can also decode at the
    /// size the picture is shown.
    /// </summary>
    public static BitmapImage? ConvertFromBase64(string base64Value)
        => BitmapImageFactory.TryCreateFromBase64(
            base64Value,
            decodePixelWidth: null,
            decodePixelHeight: null,
            BitmapCreateOptions.PreservePixelFormat);

    /// <summary>Converts the image to a Base64 data image string in the specified format.</summary>
    public static string ConvertToBase64DataImage(
        BitmapImage image,
        ImageFormatType imageFormatType)
        => image.ToBase64DataImage(imageFormatType);
}