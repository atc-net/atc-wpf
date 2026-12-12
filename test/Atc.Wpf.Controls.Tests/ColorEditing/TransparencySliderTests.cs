namespace Atc.Wpf.Controls.Tests.ColorEditing;

public sealed class TransparencySliderTests
{
    [StaTheory]
    [InlineData(0, 0)]
    [InlineData(51, 0.2)]
    [InlineData(255, 1)]
    public void Alpha_SetFromCode_MovesTheArrowsToItsPlace(
        byte alpha,
        double expectedVerticalPercent)
    {
        // Arrange
        var sut = new TransparencySlider();
        using var host = Show(sut);

        // Act
        sut.Alpha = alpha;
        host.Settle();

        // Assert
        Assert.Equal(expectedVerticalPercent, Arrows(sut).VerticalPercent, 3);
    }

    [StaTheory]
    [InlineData(0, 0)]
    [InlineData(0.5, 127)]
    [InlineData(1, 255)]
    public void Dragging_ToAPlace_SetsTheAlphaThere(
        double verticalPercent,
        byte expectedAlpha)
    {
        // Arrange
        var sut = new TransparencySlider { Alpha = 10 };
        using var host = Show(sut);

        // Act
        Drag(sut, verticalPercent);

        // Assert
        Assert.Equal(expectedAlpha, sut.Alpha);
    }

    // The readme's own use: Color bound to the view model's colour, while the slider's data context is that view
    // model, which has no Color of its own.
    [StaFact]
    public void TheGradient_EndsInTheSlidersOwnColour_WhateverItsDataContext()
    {
        // Arrange
        var sut = new TransparencySlider { DataContext = new ColorSource { Color = Colors.Green }, Color = Colors.Blue };

        // Act
        using var host = Show(sut);

        // Assert
        Assert.Equal(Colors.Blue, OpaqueEnd(sut));
    }

    [StaFact]
    public void TheGradient_FollowsAColourChange_AsAnOpaqueColour()
    {
        // Arrange
        var sut = new TransparencySlider { Color = Colors.Blue };
        using var host = Show(sut);

        // Act
        sut.Color = Color.FromArgb(0x40, 0xFF, 0x00, 0x00);
        host.Settle();

        // Assert
        Assert.Equal(Colors.Red, OpaqueEnd(sut));
    }

    [StaFact]
    public void AfterAResize_TheArrowsAreDrawnOnTheNewHeight()
    {
        // Arrange
        var sut = new TransparencySlider { Alpha = 128 };
        using var host = Show(sut);

        // Act
        host.Window.Height = 400;
        host.Settle();

        // Assert
        Assert.Equal(sut.ActualHeight, Arrows(sut).ElementSize.Height);
    }

    // What SliderBase does when the user drags the arrows to that fraction of the slider's height.
    private static void Drag(
        TransparencySlider slider,
        double verticalPercent)
        => typeof(TransparencySlider)
            .GetMethod("OnAdornerPositionChanged", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(slider, [verticalPercent]);

    private static Color OpaqueEnd(TransparencySlider slider)
    {
        var rectangle = Assert.Single(slider.FindChildren<System.Windows.Shapes.Rectangle>());
        var gradient = Assert.IsType<LinearGradientBrush>(rectangle.Fill);
        return gradient.GradientStops.MaxBy(s => s.Offset)!.Color;
    }

    private static SliderPickerAdorner Arrows(UIElement slider)
        => Assert.Single(AdornerLayer.GetAdornerLayer(slider)!.GetAdorners(slider)!.OfType<SliderPickerAdorner>());

    private static OffScreenHost Show(FrameworkElement view)
        => OffScreenHost.Show(view, new OffScreenHostOptions { Width = 50, Height = 300 });

    private sealed class ColorSource
    {
        public Color Color { get; init; }
    }
}