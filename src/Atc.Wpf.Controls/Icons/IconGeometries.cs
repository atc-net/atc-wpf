namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Creates icons and brushes in the style of the built-in icons (<see cref="ActionIcons"/>,
/// <see cref="NavigationIcons"/>, <see cref="MediaIcons"/>, <see cref="StatusIcons"/>, <see cref="ObjectIcons"/>,
/// <see cref="ViewIcons"/>, <see cref="TextIcons"/>, <see cref="ConnectivityIcons"/>, <see cref="WeatherIcons"/>,
/// <see cref="FileIcons"/>, <see cref="CommunicationIcons"/>, <see cref="PeopleIcons"/>, <see cref="DataIcons"/>,
/// <see cref="TransportIcons"/>),
/// which <see cref="Atc.Wpf.Controls.Buttons.IconButton"/> and <see cref="Atc.Wpf.Controls.Buttons.IconToggleButton"/> show.
/// </summary>
public static class IconGeometries
{
    /// <summary>Creates a frozen icon from path data in a 24 × 24 box (drawn with a 2-unit round stroke), optionally turned.</summary>
    /// <param name="pathData">The path data, e.g. <c>M4,12 H20</c>.</param>
    /// <param name="angleDeg">How far to turn it about the middle of the box, clockwise, in degrees.</param>
    /// <returns>The icon.</returns>
    public static Geometry Create(
        string pathData,
        double angleDeg = 0)
    {
        var geometry = Geometry.Parse(pathData);

        if (angleDeg != 0)
        {
            geometry = geometry.Clone();
            geometry.Transform = new RotateTransform(angleDeg, 12, 12);
        }

        geometry.Freeze();
        return geometry;
    }

    /// <summary>Creates a frozen brush of a colour.</summary>
    /// <param name="red">The red part.</param>
    /// <param name="green">The green part.</param>
    /// <param name="blue">The blue part.</param>
    /// <returns>The brush.</returns>
    public static Brush CreateBrush(
        byte red,
        byte green,
        byte blue)
    {
        var brush = new SolidColorBrush(Color.FromRgb(red, green, blue));
        brush.Freeze();
        return brush;
    }
}