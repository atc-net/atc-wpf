// ReSharper disable once CheckNamespace
#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.Designer;

/// <summary>
/// A part of a selected designer item that a press can grab.
/// </summary>
internal enum DesignerHandle
{
    None,
    Rotate,
    TopLeft,
    Top,
    TopRight,
    Right,
    BottomRight,
    Bottom,
    BottomLeft,
    Left,
}