namespace Atc.Wpf.Controls.Tests.ColorEditing;

public sealed class HueSliderTests
{
    [StaFact]
    public void Hue_SetBeforeTheSliderIsShown_IsWhereTheArrowsStart()
    {
        // Arrange
        var sut = new HueSlider { Hue = 240 };

        // Act
        using var host = Show(sut);

        // Assert
        Assert.Equal(2 / 3.0, Arrows(sut).VerticalPercent, 3);
        Assert.Equal(Colors.Blue, Arrows(sut).Color);
    }

    [StaFact]
    public void Hue_SetFromCode_MovesTheArrowsToItsPlaceAndColour()
    {
        // Arrange
        var sut = new HueSlider();
        using var host = Show(sut);

        // Act
        sut.Hue = 120;
        host.Settle();

        // Assert
        Assert.Equal(1 / 3.0, Arrows(sut).VerticalPercent, 3);
        Assert.Equal(Color.FromRgb(0, 255, 0), Arrows(sut).Color);
    }

    [StaTheory]
    [InlineData(0.333, 120)]
    [InlineData(0.5, 180)]
    [InlineData(0.667, 240)]
    public void Dragging_ToAPlace_SetsTheHueOfTheColourThere(
        double verticalPercent,
        double expectedHue)
    {
        // Arrange
        var sut = new HueSlider();
        using var host = Show(sut);

        // Act
        Drag(sut, verticalPercent);
        host.Settle();

        // Assert
        Assert.Equal(expectedHue, sut.Hue, 0.5);
        Assert.Equal(verticalPercent, Arrows(sut).VerticalPercent, 2);
    }

    [StaFact]
    public void Dragging_WritesTheHueBackThroughATwoWayBinding()
    {
        // Arrange
        var source = new HueSource();
        var sut = new HueSlider { DataContext = source };
        sut.SetBinding(HueSlider.HueProperty, new Binding(nameof(HueSource.Hue)) { Mode = BindingMode.TwoWay });
        using var host = Show(sut);

        // Act
        Drag(sut, 0.5);

        // Assert
        Assert.Equal(180, source.Hue, 0.5);
    }

    [StaFact]
    public void AfterAResize_TheArrowsAreDrawnOnTheNewHeight()
    {
        // Arrange
        var sut = new HueSlider { Hue = 180 };
        using var host = Show(sut);

        // Act
        host.Window.Height = 400;
        host.Settle();

        // Assert
        Assert.Equal(400, sut.ActualHeight);
        Assert.Equal(sut.ActualHeight, Arrows(sut).ElementSize.Height);
        Assert.Equal(sut.ActualWidth, Arrows(sut).ElementSize.Width);
    }

    [StaFact]
    public void ShownAgain_AfterItLeftTheWindow_HasOnePairOfArrows()
    {
        // Arrange
        var sut = new HueSlider { Hue = 180 };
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
        Assert.Equal(0.5, Arrows(sut).VerticalPercent, 3);
    }

    // What SliderBase does when the user drags the arrows to that fraction of the slider's height.
    private static void Drag(
        HueSlider slider,
        double verticalPercent)
        => typeof(HueSlider)
            .GetMethod("OnAdornerPositionChanged", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(slider, [verticalPercent]);

    private static SliderPickerAdorner Arrows(UIElement slider)
        => Assert.Single(AdornerLayer.GetAdornerLayer(slider)!.GetAdorners(slider)!.OfType<SliderPickerAdorner>());

    private static OffScreenHost Show(FrameworkElement view)
        => OffScreenHost.Show(view, new OffScreenHostOptions { Width = 50, Height = 300 });

    private sealed class HueSource : INotifyPropertyChanged
    {
        private double hue;

        public event PropertyChangedEventHandler? PropertyChanged;

        public double Hue
        {
            get => hue;
            set
            {
                hue = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Hue)));
            }
        }
    }
}