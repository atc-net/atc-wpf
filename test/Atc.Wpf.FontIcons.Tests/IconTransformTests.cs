namespace Atc.Wpf.FontIcons.Tests;

/// <summary>
/// Spin, Rotation and FlipOrientation on the font and image icons. (Spin without an x:Name, and Flip before Spin, are
/// handled by ControlExtensions in Atc.Wpf and tested there.)
/// </summary>
public sealed class IconTransformTests
{
    public static TheoryData<Type> IconTypes => new()
    {
        typeof(FontAwesomeSolid),
        typeof(FontAwesomeRegular),
        typeof(FontAwesomeBrand),
        typeof(FontAwesomeSolid7),
        typeof(FontAwesomeRegular7),
        typeof(FontAwesomeBrand7),
        typeof(FontBootstrap),
        typeof(FontMaterialDesign),
        typeof(FontWeather),
        typeof(IcoFont),
        typeof(ImageAwesomeSolid),
        typeof(ImageAwesomeRegular),
        typeof(ImageAwesomeBrand),
        typeof(ImageAwesomeSolid7),
        typeof(ImageAwesomeRegular7),
        typeof(ImageAwesomeBrand7),
        typeof(ImageBootstrap),
        typeof(ImageMaterialDesign),
        typeof(ImageWeather),
        typeof(ImageIcoFont),
    };

    [StaTheory]
    [MemberData(nameof(IconTypes))]
    public void Spin_WithoutAName_StartsAndStopsTheAnimation(Type iconType)
    {
        ArgumentNullException.ThrowIfNull(iconType);

        var icon = (FrameworkElement)Activator.CreateInstance(iconType)!;
        var spinable = (ISpinable)icon;

        spinable.Spin = true;

        var transformGroup = Assert.IsType<TransformGroup>(icon.RenderTransform);
        var rotateTransform = Assert.Single(transformGroup.Children.OfType<RotateTransform>());
        Assert.True(rotateTransform.HasAnimatedProperties);

        spinable.Spin = false;

        Assert.False(rotateTransform.HasAnimatedProperties);
    }

    [StaTheory]
    [MemberData(nameof(IconTypes))]
    public void FlipOrientation_Horizontal_MirrorsTheIcon(Type iconType)
    {
        ArgumentNullException.ThrowIfNull(iconType);

        var icon = (FrameworkElement)Activator.CreateInstance(iconType)!;

        ((IFlippable)icon).FlipOrientation = FlipOrientationType.Horizontal;

        var transformGroup = Assert.IsType<TransformGroup>(icon.RenderTransform);
        var scale = Assert.Single(transformGroup.Children.OfType<ScaleTransform>());
        Assert.Equal(-1d, scale.ScaleX);
        Assert.Equal(1d, scale.ScaleY);
        Assert.Equal(new Point(0.5, 0.5), icon.RenderTransformOrigin);
    }

    [StaTheory]
    [MemberData(nameof(IconTypes))]
    public void FlipOrientation_BackToNormal_UndoesTheMirror(Type iconType)
    {
        ArgumentNullException.ThrowIfNull(iconType);

        var icon = (FrameworkElement)Activator.CreateInstance(iconType)!;
        var flippable = (IFlippable)icon;
        flippable.FlipOrientation = FlipOrientationType.Vertical;

        flippable.FlipOrientation = FlipOrientationType.Normal;

        var transformGroup = Assert.IsType<TransformGroup>(icon.RenderTransform);
        var scale = Assert.Single(transformGroup.Children.OfType<ScaleTransform>());
        Assert.Equal(1d, scale.ScaleX);
        Assert.Equal(1d, scale.ScaleY);
    }

    [StaTheory]
    [MemberData(nameof(IconTypes))]
    public void Rotation_TurnsTheIcon(Type iconType)
    {
        ArgumentNullException.ThrowIfNull(iconType);

        var icon = (FrameworkElement)Activator.CreateInstance(iconType)!;

        ((IRotatable)icon).Rotation = 45;

        var transformGroup = Assert.IsType<TransformGroup>(icon.RenderTransform);
        var rotate = Assert.Single(transformGroup.Children.OfType<RotateTransform>());
        Assert.Equal(45d, rotate.Angle);
    }

    /// <summary>
    /// Every icon has the same transform properties, with the same defaults and limits.
    /// </summary>
    [StaTheory]
    [MemberData(nameof(IconTypes))]
    public void TransformProperties_HaveTheSameDefaultsAndLimits(Type iconType)
    {
        ArgumentNullException.ThrowIfNull(iconType);

        var icon = (FrameworkElement)Activator.CreateInstance(iconType)!;
        var spinable = (ISpinable)icon;
        var rotatable = (IRotatable)icon;

        Assert.Equal(1d, spinable.SpinDuration);
        Assert.Equal(0d, rotatable.Rotation);

        spinable.SpinDuration = -1;
        rotatable.Rotation = 400;
        Assert.Equal(0d, spinable.SpinDuration);
        Assert.Equal(360d, rotatable.Rotation);

        rotatable.Rotation = -5;
        Assert.Equal(0d, rotatable.Rotation);
    }
}