// ReSharper disable CheckNamespace
namespace Atc.Wpf.Components.Notifications;

/// <summary>
/// The icon a <see cref="TrayIcon"/> balloon shows next to its title.
/// </summary>
public enum TrayIconBalloonIcon
{
    /// <summary>No icon.</summary>
    None,

    /// <summary>An information icon.</summary>
    Information,

    /// <summary>A warning icon.</summary>
    Warning,

    /// <summary>An error icon.</summary>
    Error,
}