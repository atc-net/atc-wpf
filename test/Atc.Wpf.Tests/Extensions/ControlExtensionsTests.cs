namespace Atc.Wpf.Tests.Extensions;

public sealed class ControlExtensionsTests
{
    [StaFact]
    public void BeginSpin_WithoutName_SpinsTheRotateTransform()
    {
        // Arrange
        var element = new SpinElement();

        // Act
        element.BeginSpin();

        // Assert
        var rotateTransform = GetTransform<RotateTransform>(element);
        Assert.True(rotateTransform.HasAnimatedProperties);
    }

    [StaFact]
    public void StopSpin_WithoutName_StopsTheSpin()
    {
        // Arrange
        var element = new SpinElement();
        element.BeginSpin();

        // Act
        element.StopSpin();

        // Assert
        var rotateTransform = GetTransform<RotateTransform>(element);
        Assert.False(rotateTransform.HasAnimatedProperties);
    }

    [StaFact]
    public void StopSpin_NeverSpun_DoesNothing()
    {
        // Arrange
        var element = new SpinElement();

        // Act
        var exception = Record.Exception(element.StopSpin);

        // Assert
        Assert.Null(exception);
    }

    [StaFact]
    public void BeginSpin_AfterFlip_SpinsTheRotateTransformAndNotTheScaleTransform()
    {
        // Arrange
        var element = new SpinElement
        {
            Name = "Icon",
            FlipOrientation = FlipOrientationType.Horizontal,
        };
        element.SetFlipOrientation();

        // Act
        element.BeginSpin();

        // Assert
        var rotateTransform = GetTransform<RotateTransform>(element);
        var scaleTransform = GetTransform<ScaleTransform>(element);
        Assert.True(rotateTransform.HasAnimatedProperties);
        Assert.False(scaleTransform.HasAnimatedProperties);
        Assert.Equal(-1, scaleTransform.ScaleX);
    }

    [StaFact]
    public void BeginSpin_Twice_KeepsOneSpinThatStops()
    {
        // Arrange
        var element = new SpinElement();
        element.BeginSpin();

        // Act
        element.BeginSpin();
        element.StopSpin();

        // Assert
        var rotateTransform = GetTransform<RotateTransform>(element);
        Assert.False(rotateTransform.HasAnimatedProperties);
    }

    private static T GetTransform<T>(UIElement element)
        where T : Transform
    {
        var transformGroup = Assert.IsType<TransformGroup>(element.RenderTransform);
        return transformGroup.Children.OfType<T>().Single();
    }

    private sealed class SpinElement : FrameworkElement, ISpinable, IRotatable, IFlippable
    {
        public bool Spin { get; set; }

        public double SpinDuration { get; set; } = 1;

        public double Rotation { get; set; }

        public FlipOrientationType FlipOrientation { get; set; }
    }
}