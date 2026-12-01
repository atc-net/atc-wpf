namespace Atc.Wpf.Components.Monitoring;

/// <summary>
/// The line icon and the colour of each <see cref="LogCategoryType"/>, as used by <see cref="ApplicationMonitorView"/>
/// (its log-level filters and the icon on every entry). Every icon and brush is created once and frozen, so a list
/// of any length shares the same ten of each.
/// </summary>
public static class LogCategoryIcons
{
    /// <summary>Gets the colour of <see cref="LogCategoryType.Critical"/>.</summary>
    public static Brush CriticalBrush { get; } = IconToggleIcons.CreateBrush(0x99, 0x1B, 0x1B);

    /// <summary>Gets the colour of <see cref="LogCategoryType.Error"/>.</summary>
    public static Brush ErrorBrush { get; } = IconToggleIcons.BadBrush;

    /// <summary>Gets the colour of <see cref="LogCategoryType.Warning"/>.</summary>
    public static Brush WarningBrush { get; } = IconToggleIcons.CreateBrush(0xD9, 0x77, 0x06);

    /// <summary>Gets the colour of <see cref="LogCategoryType.Security"/>.</summary>
    public static Brush SecurityBrush { get; } = IconToggleIcons.CreateBrush(0x7C, 0x3A, 0xED);

    /// <summary>Gets the colour of <see cref="LogCategoryType.Audit"/>.</summary>
    public static Brush AuditBrush { get; } = IconToggleIcons.CreateBrush(0x0D, 0x94, 0x88);

    /// <summary>Gets the colour of <see cref="LogCategoryType.Service"/>.</summary>
    public static Brush ServiceBrush { get; } = IconToggleIcons.CreateBrush(0x47, 0x55, 0x69);

    /// <summary>Gets the colour of <see cref="LogCategoryType.UI"/>.</summary>
    public static Brush UiBrush { get; } = IconToggleIcons.CreateBrush(0x4F, 0x46, 0xE5);

    /// <summary>Gets the colour of <see cref="LogCategoryType.Information"/>.</summary>
    public static Brush InformationBrush { get; } = IconToggleIcons.OnBrush;

    /// <summary>Gets the colour of <see cref="LogCategoryType.Debug"/>.</summary>
    public static Brush DebugBrush { get; } = IconToggleIcons.CreateBrush(0x6B, 0x72, 0x80);

    /// <summary>Gets the colour of <see cref="LogCategoryType.Trace"/>.</summary>
    public static Brush TraceBrush { get; } = IconToggleIcons.OffBrush;

    /// <summary>Gets the line icon (24 × 24, stroked) of a log category.</summary>
    /// <param name="logCategoryType">The log category.</param>
    /// <returns>The shared, frozen icon.</returns>
    public static Geometry GetIcon(LogCategoryType logCategoryType)
        => logCategoryType switch
        {
            LogCategoryType.Critical => IconToggleIcons.Critical,
            LogCategoryType.Error => IconToggleIcons.Error,
            LogCategoryType.Warning => IconToggleIcons.Warning,
            LogCategoryType.Security => IconToggleIcons.Shield,
            LogCategoryType.Audit => IconToggleIcons.ClipboardCheck,
            LogCategoryType.Service => IconToggleIcons.Server,
            LogCategoryType.UI => IconToggleIcons.Window,
            LogCategoryType.Information => IconToggleIcons.Information,
            LogCategoryType.Debug => IconToggleIcons.Bug,
            LogCategoryType.Trace => IconToggleIcons.Route,
            _ => throw new SwitchCaseDefaultException(logCategoryType),
        };

    /// <summary>Gets the colour of a log category.</summary>
    /// <param name="logCategoryType">The log category.</param>
    /// <returns>The shared, frozen brush.</returns>
    public static Brush GetBrush(LogCategoryType logCategoryType)
        => logCategoryType switch
        {
            LogCategoryType.Critical => CriticalBrush,
            LogCategoryType.Error => ErrorBrush,
            LogCategoryType.Warning => WarningBrush,
            LogCategoryType.Security => SecurityBrush,
            LogCategoryType.Audit => AuditBrush,
            LogCategoryType.Service => ServiceBrush,
            LogCategoryType.UI => UiBrush,
            LogCategoryType.Information => InformationBrush,
            LogCategoryType.Debug => DebugBrush,
            LogCategoryType.Trace => TraceBrush,
            _ => throw new SwitchCaseDefaultException(logCategoryType),
        };
}