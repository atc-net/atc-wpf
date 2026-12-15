namespace Atc.Wpf.Controls.Navigation;

/// <summary>How the pane of a <see cref="NavigationView"/> is shown.</summary>
public enum NavigationViewPaneDisplayMode
{
    /// <summary>Beside the content, open or compact as <see cref="NavigationView.IsPaneOpen"/> says.</summary>
    Left,

    /// <summary>Compact beside the content; it opens over the content and closes again when an item is picked.</summary>
    LeftCompact,

    /// <summary>Hidden, with its button in the header row; it opens over the content and closes again when an item is
    /// picked.</summary>
    LeftMinimal,

    /// <summary>
    /// Follows the width of the view: <see cref="LeftMinimal"/> below
    /// <see cref="NavigationView.CompactModeThresholdWidth"/>, <see cref="LeftCompact"/> below
    /// <see cref="NavigationView.ExpandedModeThresholdWidth"/>, and <see cref="Left"/> from there.
    /// </summary>
    Auto,
}