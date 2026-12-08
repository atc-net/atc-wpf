namespace Atc.Wpf.Helpers;

/// <summary>
/// The reasons Windows does not start the app again for (<see cref="ApplicationRestart.Register"/>).
/// </summary>
[Flags]
public enum ApplicationRestartExclusions
{
    /// <summary>Start it again after a crash, a hang, an update and a reboot.</summary>
    None = 0,

    /// <summary>Not after a crash.</summary>
    Crash = 1,

    /// <summary>Not after a hang.</summary>
    Hang = 2,

    /// <summary>Not after an update has closed it.</summary>
    Update = 4,

    /// <summary>Not after Windows was restarted for an update.</summary>
    Reboot = 8,
}