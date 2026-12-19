// ReSharper disable once CheckNamespace
namespace System.Windows;

/// <summary>
/// Extension methods for Control.
/// </summary>
public static class ControlExtensions
{
    /// <summary>
    /// Start the spinning animation.
    /// </summary>
    /// <remarks>
    /// The animation runs on the control's <see cref="RotateTransform"/> in its <see cref="TransformGroup"/>, wherever
    /// it is in the group, so a flip (a <see cref="ScaleTransform"/>) set before keeps working. The control needs no
    /// name; starting again replaces the running spin.
    /// </remarks>
    /// <typeparam name="T">FrameworkElement and ISpinable.</typeparam>
    /// <param name="control">Control to apply the rotation.</param>
    public static void BeginSpin<T>(this T control)
        where T : FrameworkElement, ISpinable
    {
        ArgumentNullException.ThrowIfNull(control);

        var transformGroup = GetOrAddTransformGroup(control);

        var rotateTransform = transformGroup.Children
            .OfType<RotateTransform>()
            .FirstOrDefault();

        if (rotateTransform is null)
        {
            rotateTransform = new RotateTransform(0.0);
            transformGroup.Children.Add(rotateTransform);
            control.SetCurrentValue(UIElement.RenderTransformOriginProperty, new Point(0.5, 0.5));
        }
        else
        {
            rotateTransform.Angle = 0;
        }

        var animation = new DoubleAnimation
        {
            From = 0,
            To = 360,
            AutoReverse = false,
            RepeatBehavior = RepeatBehavior.Forever,
            Duration = new Duration(TimeSpan.FromSeconds(control.SpinDuration)),
        };

        rotateTransform.BeginAnimation(RotateTransform.AngleProperty, animation);
    }

    /// <summary>
    /// Stop the spinning animation.
    /// </summary>
    /// <remarks>
    /// The control needs no name; a control that doesn't spin is left as it is.
    /// </remarks>
    /// <typeparam name="T">FrameworkElement and ISpinable.</typeparam>
    /// <param name="control">Control to stop the rotation.</param>
    public static void StopSpin<T>(this T control)
        where T : FrameworkElement?, ISpinable?
    {
        ArgumentNullException.ThrowIfNull(control);

        if (control.RenderTransform is not TransformGroup transformGroup)
        {
            return;
        }

        foreach (var rotateTransform in transformGroup.Children.OfType<RotateTransform>())
        {
            if (!rotateTransform.IsFrozen && rotateTransform.HasAnimatedProperties)
            {
                rotateTransform.BeginAnimation(RotateTransform.AngleProperty, animation: null);
            }
        }
    }

    /// <summary>
    /// Sets the rotation for the control.
    /// </summary>
    /// <typeparam name="T">FrameworkElement and IRotatable.</typeparam>
    /// <param name="control">Control to apply the rotation.</param>
    public static void SetRotation<T>(this T control)
        where T : FrameworkElement, IRotatable
    {
        ArgumentNullException.ThrowIfNull(control);

        var transformGroup = GetOrAddTransformGroup(control);

        var rotateTransform = transformGroup.Children
            .OfType<RotateTransform>()
            .FirstOrDefault();
        if (rotateTransform is null)
        {
            transformGroup.Children.Add(new RotateTransform(control.Rotation));
            control.SetCurrentValue(UIElement.RenderTransformOriginProperty, new Point(0.5, 0.5));
        }
        else
        {
            rotateTransform.Angle = control.Rotation;
        }
    }

    /// <summary>
    /// Sets the flip orientation for the control.
    /// </summary>
    /// <typeparam name="T">FrameworkElement and IRotatable.</typeparam>
    /// <param name="control">Control to apply the rotation.</param>
    public static void SetFlipOrientation<T>(this T control)
        where T : FrameworkElement, IFlippable
    {
        ArgumentNullException.ThrowIfNull(control);

        var transformGroup = GetOrAddTransformGroup(control);

        var scaleX = control.FlipOrientation is FlipOrientationType.Normal or FlipOrientationType.Vertical ? 1 : -1;
        var scaleY = control.FlipOrientation is FlipOrientationType.Normal or FlipOrientationType.Horizontal ? 1 : -1;

        var scaleTransform = transformGroup.Children
            .OfType<ScaleTransform>()
            .FirstOrDefault();
        if (scaleTransform is null)
        {
            transformGroup.Children.Add(new ScaleTransform(scaleX, scaleY));
            control.SetCurrentValue(UIElement.RenderTransformOriginProperty, new Point(0.5, 0.5));
        }
        else
        {
            scaleTransform.ScaleX = scaleX;
            scaleTransform.ScaleY = scaleY;
        }
    }

    /// <summary>
    /// Gets the control's <see cref="TransformGroup"/> to change: a new one when the control has none, and a
    /// copy when the one it has is frozen (from a style or a resource), so its transforms can be changed and animated.
    /// </summary>
    private static TransformGroup GetOrAddTransformGroup(UIElement control)
    {
        switch (control.RenderTransform)
        {
            case TransformGroup { IsFrozen: false } transformGroup:
                return transformGroup;
            case TransformGroup frozenGroup:
            {
                var copy = frozenGroup.Clone();
                control.SetCurrentValue(UIElement.RenderTransformProperty, copy);
                return copy;
            }

            default:
            {
                var transformGroup = new TransformGroup();
                control.SetCurrentValue(UIElement.RenderTransformProperty, transformGroup);
                return transformGroup;
            }
        }
    }
}