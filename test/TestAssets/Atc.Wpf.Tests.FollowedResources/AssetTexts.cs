[assembly: Atc.Wpf.Translation.FollowResources(typeof(Atc.Wpf.Tests.FollowedResources.AssetTexts))]

namespace Atc.Wpf.Tests.FollowedResources;

/// <summary>
/// Stands in for a resource class made from a resx file: a static <c>Culture</c> that the app's language is given to.
/// </summary>
public static class AssetTexts
{
    /// <summary>
    /// Gets or sets the culture the texts are read in.
    /// </summary>
    public static System.Globalization.CultureInfo? Culture { get; set; }
}