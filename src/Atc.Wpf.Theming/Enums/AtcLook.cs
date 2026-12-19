// ReSharper disable CheckNamespace
namespace Atc.Wpf.Theming;

/// <summary>
/// The look of Atc's controls: the shapes, sizes and fonts their styles give them. The colors come from the theme
/// (Light or Dark with an accent) in either look.
/// </summary>
public enum AtcLook
{
    /// <summary>
    /// Atc's own look; the default.
    /// </summary>
    Classic,

    /// <summary>
    /// The Fluent look of Windows 11: rounded corners, Segoe UI Variable, quiet borders with an accent line on the
    /// control that has the focus.
    /// </summary>
    Fluent,
}