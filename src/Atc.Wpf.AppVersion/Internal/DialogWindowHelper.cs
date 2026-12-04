namespace Atc.Wpf.AppVersion.Internal;

/// <summary>
/// Owner and placement of the package's dialog boxes.
/// </summary>
internal static class DialogWindowHelper
{
    /// <summary>
    /// Makes <paramref name="owningWindow"/> the owner of <paramref name="dialog"/> and centres the dialog on it
    /// when the owner has been shown; otherwise the dialog is centred on the screen.
    /// </summary>
    public static void ApplyOwner(
        Window dialog,
        Window? owningWindow)
    {
        ArgumentNullException.ThrowIfNull(dialog);

        if (owningWindow is null ||
            ReferenceEquals(owningWindow, dialog) ||
            !owningWindow.IsLoaded ||
            new System.Windows.Interop.WindowInteropHelper(owningWindow).Handle == nint.Zero)
        {
            dialog.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            return;
        }

        dialog.Owner = owningWindow;
        dialog.FlowDirection = owningWindow.FlowDirection;
        dialog.WindowStartupLocation = WindowStartupLocation.CenterOwner;
    }
}