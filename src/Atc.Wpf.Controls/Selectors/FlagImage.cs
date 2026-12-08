namespace Atc.Wpf.Controls.Selectors;

/// <summary>
/// An image of a country's flag, from the flags embedded in Atc.Wpf.Controls (see <see cref="CountryFlags"/>):
/// <c>&lt;atc:FlagImage CountryCode="DE" /&gt;</c>. It shows nothing for a code without a flag.
/// </summary>
public sealed partial class FlagImage : Image
{
    /// <summary>
    /// The ISO 3166 two-letter country code, such as "DE" (case is ignored).
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnFlagChanged))]
    private string? countryCode;

    /// <summary>
    /// The look of the flag. The default is <see cref="RenderFlagIndicatorType.Flat16"/>.
    /// </summary>
    [DependencyProperty(DefaultValue = RenderFlagIndicatorType.Flat16, PropertyChangedCallback = nameof(OnFlagChanged))]
    private RenderFlagIndicatorType flagType;

    /// <summary>
    /// Initializes a new instance of the <see cref="FlagImage"/> class.
    /// </summary>
    public FlagImage()
    {
        Stretch = Stretch.None;
        SnapsToDevicePixels = true;
    }

    private static void OnFlagChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var image = (FlagImage)d;
        image.SetCurrentValue(SourceProperty, CountryFlags.Get(image.CountryCode, image.FlagType));
    }
}