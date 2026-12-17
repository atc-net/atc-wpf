namespace Atc.Wpf.Components.Tests.Styles;

/// <summary>
/// The surfaces of Atc.Wpf.Components (flyouts, toasts, the dual list selector and the splash looks) shown in each
/// look and theme without binding errors; each is saved as a picture
/// (<c>FluentLook/Components.Surfaces.{Look}.{Variant}.png</c> beside the test assembly) to look at.
/// </summary>
[Collection(nameof(PackResourceTestGroup))]
public sealed class FluentSurfacesGalleryTests
{
    [StaTheory]
    [InlineData(AtcLook.Classic, "Light")]
    [InlineData(AtcLook.Classic, "Dark")]
    [InlineData(AtcLook.Fluent, "Light")]
    [InlineData(AtcLook.Fluent, "Dark")]
    [InlineData(AtcLook.Fluent, "HighContrast")]
    [InlineData(AtcLook.Fluent, "LightRtl")]
    public void The_surfaces_gallery_shows_without_binding_errors(
        AtcLook look,
        string variant)
    {
        using var capture = BindingTraceCapture.Start();
        var isHighContrast = variant == "HighContrast";
        var isRightToLeft = variant == "LightRtl";
        var gallery = FluentSurfacesGallery.Create(look);

        using var host = OffScreenHost.Show(
            gallery.View,
            new OffScreenHostOptions
            {
                Look = look,
                ThemeBaseColor = isHighContrast || isRightToLeft ? "Light" : variant,
                FlowDirection = isRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight,
            });

        if (isHighContrast)
        {
            FluentHost.UseHighContrast(host);
        }

        FluentSurfacesGallery.OpenFlyouts(host, gallery);

        // The toasts fade and grow in when they are loaded.
        DispatcherPump.For(TimeSpan.FromMilliseconds(700));
        host.Settle();

        FluentSurfacesGallery.Save(host, $"{look}.{variant}", isRightToLeft);

        Assert.True(capture.Events.Count == 0, string.Join(Environment.NewLine, capture.Events.Select(e => e.Message)));
    }
}