namespace Atc.Wpf.Controls.Navigation;

/// <summary>How the pane of a <see cref="NavigationView"/> is shown now; see
/// <see cref="NavigationView.DisplayMode"/>.</summary>
public enum NavigationViewDisplayMode
{
    /// <summary>Beside the content, open or compact.</summary>
    Expanded,

    /// <summary>Compact beside the content, opening over it.</summary>
    Compact,

    /// <summary>Hidden, opening over the content.</summary>
    Minimal,
}