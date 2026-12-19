namespace Atc.Wpf.Controls.Tests.Styles;

/// <summary>
/// Atc's own controls with a Fluent look, in their states, shown in each look and theme without binding errors; each
/// is saved as a picture (<c>FluentLook/Controls.{Look}.{Variant}.png</c> beside the test assembly) to look at.
/// </summary>
public sealed class FluentControlsGalleryTests
{
    [StaTheory]
    [InlineData(AtcLook.Classic, "Light")]
    [InlineData(AtcLook.Classic, "Dark")]
    [InlineData(AtcLook.Fluent, "Light")]
    [InlineData(AtcLook.Fluent, "Dark")]
    [InlineData(AtcLook.Fluent, "HighContrast")]
    public void The_controls_gallery_shows_without_binding_errors(
        AtcLook look,
        string variant)
    {
        using var capture = BindingTraceCapture.Start();
        var isHighContrast = variant == "HighContrast";

        using var host = OffScreenHost.Show(
            FluentControlsGallery.Create(),
            new OffScreenHostOptions { Look = look, ThemeBaseColor = isHighContrast ? "Light" : variant });

        if (isHighContrast)
        {
            FluentHost.UseHighContrast(host);
        }

        FluentControlsGallery.Save(host, $"{look}.{variant}");

        Assert.True(capture.Events.Count == 0, string.Join(Environment.NewLine, capture.Events.Select(e => e.Message)));
    }

    [StaTheory]
    [InlineData(AtcLook.Classic, "Light")]
    [InlineData(AtcLook.Classic, "Dark")]
    [InlineData(AtcLook.Fluent, "Light")]
    [InlineData(AtcLook.Fluent, "Dark")]
    [InlineData(AtcLook.Fluent, "HighContrast")]
    public void The_data_display_gallery_shows_without_binding_errors(
        AtcLook look,
        string variant)
    {
        using var capture = BindingTraceCapture.Start();
        var isHighContrast = variant == "HighContrast";

        using var host = OffScreenHost.Show(
            FluentControlsGallery.CreateDataDisplay(),
            new OffScreenHostOptions { Look = look, ThemeBaseColor = isHighContrast ? "Light" : variant });

        if (isHighContrast)
        {
            FluentHost.UseHighContrast(host);
        }

        FluentControlsGallery.Save(host, $"DataDisplay.{look}.{variant}");

        Assert.True(capture.Events.Count == 0, string.Join(Environment.NewLine, capture.Events.Select(e => e.Message)));
    }

    [StaTheory]
    [InlineData(AtcLook.Classic, "Light")]
    [InlineData(AtcLook.Classic, "Dark")]
    [InlineData(AtcLook.Fluent, "Light")]
    [InlineData(AtcLook.Fluent, "Dark")]
    [InlineData(AtcLook.Fluent, "HighContrast")]
    public void The_navigation_and_progress_gallery_shows_without_binding_errors(
        AtcLook look,
        string variant)
    {
        using var capture = BindingTraceCapture.Start();
        var isHighContrast = variant == "HighContrast";

        using var host = OffScreenHost.Show(
            FluentControlsGallery.CreateNavigationAndProgress(),
            new OffScreenHostOptions { Look = look, ThemeBaseColor = isHighContrast ? "Light" : variant });

        if (isHighContrast)
        {
            FluentHost.UseHighContrast(host);
        }

        FluentControlsGallery.Save(host, $"NavigationAndProgress.{look}.{variant}");

        Assert.True(capture.Events.Count == 0, string.Join(Environment.NewLine, capture.Events.Select(e => e.Message)));
    }

    [StaFact]
    public void The_fluent_navigation_and_progress_gallery_shows_right_to_left_without_binding_errors()
    {
        using var capture = BindingTraceCapture.Start();

        using var host = OffScreenHost.Show(
            FluentControlsGallery.CreateNavigationAndProgress(),
            new OffScreenHostOptions { Look = AtcLook.Fluent, FlowDirection = FlowDirection.RightToLeft });

        FluentControlsGallery.Save(host, "NavigationAndProgress.Fluent.Light.RightToLeft");

        Assert.True(capture.Events.Count == 0, string.Join(Environment.NewLine, capture.Events.Select(e => e.Message)));
    }

    [StaFact]
    public void The_fluent_data_display_gallery_shows_right_to_left_without_binding_errors()
    {
        using var capture = BindingTraceCapture.Start();

        using var host = OffScreenHost.Show(
            FluentControlsGallery.CreateDataDisplay(),
            new OffScreenHostOptions { Look = AtcLook.Fluent, FlowDirection = FlowDirection.RightToLeft });

        FluentControlsGallery.Save(host, "DataDisplay.Fluent.Light.RightToLeft");

        Assert.True(capture.Events.Count == 0, string.Join(Environment.NewLine, capture.Events.Select(e => e.Message)));
    }

    [StaFact]
    public void The_fluent_controls_gallery_shows_right_to_left_without_binding_errors()
    {
        using var capture = BindingTraceCapture.Start();

        using var host = OffScreenHost.Show(
            FluentControlsGallery.Create(),
            new OffScreenHostOptions { Look = AtcLook.Fluent, FlowDirection = FlowDirection.RightToLeft });

        FluentControlsGallery.Save(host, "Fluent.Light.RightToLeft");

        Assert.True(capture.Events.Count == 0, string.Join(Environment.NewLine, capture.Events.Select(e => e.Message)));
    }
}