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

    /// <summary>
    /// What SliderBase does when the user drags the arrows to that fraction of the slider's height.
    /// </summary>
    [StaFact]
    public void Slider_IsATabStopThatCanTakeTheFocus()
    {
        // Arrange & Act
        var sut = new HueSlider();

        // Assert
        Assert.True(sut.Focusable);
        Assert.True(sut.IsTabStop);
    }

    [StaTheory]
    [InlineData(Key.Down, 101)]
    [InlineData(Key.Up, 99)]
    [InlineData(Key.PageDown, 110)]
    [InlineData(Key.PageUp, 90)]
    [InlineData(Key.Home, 0)]
    [InlineData(Key.End, 360)]
    public void Keys_MoveTheHue(
        Key key,
        double expectedHue)
    {
        // Arrange
        var sut = new HueSlider { Hue = 100 };
        using var host = Show(sut);

        // Act
        var handled = KeyPress.Send(sut, key);
        host.Settle();

        // Assert
        Assert.True(handled);
        Assert.Equal(expectedHue, sut.Hue, 0.5);
        Assert.Equal(expectedHue / 360, Arrows(sut).VerticalPercent, 2);
    }

    [StaFact]
    public void Keys_StopAtTheEnds()
    {
        // Arrange
        var sut = new HueSlider { Hue = 0 };
        using var host = Show(sut);

        // Act
        KeyPress.Send(sut, Key.Up);

        // Assert
        Assert.Equal(0, sut.Hue, 0.5);
    }

    [StaFact]
    public void Peer_IsAVerticalSliderWithTheHueAsItsRange()
    {
        // Arrange
        var sut = new HueSlider { Hue = 120 };
        using var host = Show(sut);

        // Act
        var peer = UIElementAutomationPeer.CreatePeerForElement(sut);
        var range = (IRangeValueProvider)peer.GetPattern(PatternInterface.RangeValue);

        // Assert
        Assert.Equal(AutomationControlType.Slider, peer.GetAutomationControlType());
        Assert.Equal(Atc.Wpf.Controls.Resources.Miscellaneous.Hue, peer.GetName());
        Assert.Equal(AutomationOrientation.Vertical, peer.GetOrientation());
        Assert.Equal(0, range.Minimum);
        Assert.Equal(360, range.Maximum);
        Assert.Equal(120, range.Value);
        Assert.False(range.IsReadOnly);
    }

    [StaFact]
    public void Peer_SetValue_MovesTheHue()
    {
        // Arrange
        var sut = new HueSlider();
        using var host = Show(sut);
        var range = (IRangeValueProvider)UIElementAutomationPeer.CreatePeerForElement(sut).GetPattern(PatternInterface.RangeValue);

        // Act
        range.SetValue(240);
        host.Settle();

        // Assert
        Assert.Equal(240, sut.Hue, 0.5);
    }

    [StaFact]
    public void Peer_NameFromTheApp_Wins()
    {
        // Arrange
        var sut = new HueSlider();
        AutomationProperties.SetName(sut, "Pick a colour");

        // Act
        var name = UIElementAutomationPeer.CreatePeerForElement(sut).GetName();

        // Assert
        Assert.Equal("Pick a colour", name);
    }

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