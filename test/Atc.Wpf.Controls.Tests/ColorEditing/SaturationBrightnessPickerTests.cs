namespace Atc.Wpf.Controls.Tests.ColorEditing;

public sealed class SaturationBrightnessPickerTests
{
    [StaFact]
    public void SaturationAndBrightness_SetBeforeThePickerIsShown_AreWhereThePointStarts()
    {
        // Arrange
        var sut = new SaturationBrightnessPicker { Saturation = 0.25, Brightness = 0.75 };

        // Act
        using var host = Show(sut);

        // Assert
        Assert.Equal(new Point(50, 75), Point(sut));
    }

    [StaFact]
    public void SaturationAndBrightness_SetFromCode_MoveThePoint()
    {
        // Arrange
        var sut = new SaturationBrightnessPicker();
        using var host = Show(sut);

        // Act
        sut.Saturation = 0.5;
        sut.Brightness = 0.25;
        host.Settle();

        // Assert
        Assert.Equal(new Point(100, 225), Point(sut));
    }

    // The readme: ColorValue and BrushValue are computed from the HSB values, so they follow a value set by a binding,
    // such as the hue from a HueSlider, and not only a click in the area.
    [StaFact]
    public void HueSaturationAndBrightness_SetFromCode_GiveTheColour()
    {
        // Arrange
        var sut = new SaturationBrightnessPicker();
        using var host = Show(sut);

        // Act
        sut.Hue = 120;
        sut.Saturation = 1;
        sut.Brightness = 1;
        host.Settle();

        // Assert
        Assert.Equal(Color.FromRgb(0, 255, 0), sut.ColorValue);
        Assert.Equal(Color.FromRgb(0, 255, 0), Assert.IsType<SolidColorBrush>(sut.BrushValue).Color);
    }

    [StaFact]
    public void AHueChange_ChangesTheColourAndKeepsSaturationAndBrightness()
    {
        // Arrange
        var sut = new SaturationBrightnessPicker { Hue = 0, Saturation = 1, Brightness = 0.5 };
        using var host = Show(sut);

        // Act
        sut.Hue = 240;
        host.Settle();

        // Assert
        Assert.Equal(Color.FromRgb(0, 0, 128), sut.ColorValue);
        Assert.Equal(1, sut.Saturation);
        Assert.Equal(0.5, sut.Brightness);
    }

    [StaFact]
    public void AfterAResize_ThePointStaysAtTheSaturationAndBrightness()
    {
        // Arrange
        var sut = new SaturationBrightnessPicker { Saturation = 0.5, Brightness = 0.5 };
        using var host = Show(sut);

        // Act
        host.Window.Width = 400;
        host.Window.Height = 200;
        host.Settle();

        // Assert
        Assert.Equal(new Point(sut.ActualWidth * 0.5, sut.ActualHeight * 0.5), Point(sut));
    }

    [StaFact]
    public void ShownAgain_AfterItLeftTheWindow_HasOnePoint()
    {
        // Arrange
        var sut = new SaturationBrightnessPicker { Saturation = 0.5, Brightness = 0.5 };
        var panel = new Grid();
        panel.Children.Add(sut);
        using var host = Show(panel);

        // Act
        panel.Children.Remove(sut);
        host.Settle();
        panel.Children.Add(sut);
        host.Settle();

        // Assert
        Assert.Single(AdornerLayer.GetAdornerLayer(sut)!.GetAdorners(sut)!);
        Assert.Equal(new Point(100, 150), Point(sut));
    }

    private static Point Point(UIElement picker)
        => Assert.Single(AdornerLayer.GetAdornerLayer(picker)!.GetAdorners(picker)!.OfType<PointPickerAdorner>()).Position;

    private static OffScreenHost Show(FrameworkElement view)
        => OffScreenHost.Show(view, new OffScreenHostOptions { Width = 200, Height = 300 });
}