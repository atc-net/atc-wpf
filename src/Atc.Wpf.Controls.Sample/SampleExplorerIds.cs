namespace Atc.Wpf.Controls.Sample;

/// <summary>
/// The automation IDs of a <see cref="SampleExplorer"/>, for UI tests that drive a sample app.
/// </summary>
public static class SampleExplorerIds
{
    /// <summary>
    /// The automation ID of the filter text box.
    /// </summary>
    public const string FilterTextBox = "TbSampleFilter";

    /// <summary>
    /// The automation ID of the tab control that holds the category tabs.
    /// </summary>
    public const string TabControl = "SamplesTabControl";

    /// <summary>
    /// The automation ID of the check box that shows the sample right to left.
    /// </summary>
    public const string RightToLeftCheckBox = "SampleRightToLeft";

    /// <summary>
    /// The automation ID of the check box that switches the app between the Classic and the Fluent look.
    /// </summary>
    public const string FluentLookCheckBox = "SampleFluentLook";

    /// <summary>
    /// The automation ID of the theme and accent selectors; the theme's combo box is the first combo box in them.
    /// </summary>
    public const string ThemeSelectors = "SampleThemeSelectors";

    /// <summary>
    /// The automation ID of the toggle that expands or collapses every sample tree.
    /// </summary>
    public const string ExpandAllToggle = "SampleExpandAll";

    /// <summary>
    /// The automation ID of the toggle that collapses the sample list (beside the filter).
    /// </summary>
    public const string NavigationToggle = "SampleNavigationToggle";

    /// <summary>
    /// The automation ID of the sample list (filter, category tabs and trees).
    /// </summary>
    public const string NavigationPanel = "SampleNavigationPanel";

    /// <summary>
    /// The automation ID of the splitter between the sample list and the sample.
    /// </summary>
    public const string NavigationSplitter = "SampleNavigationSplitter";

    /// <summary>
    /// The automation ID of the rail shown when the sample list is collapsed.
    /// </summary>
    public const string NavigationRail = "SampleNavigationRail";

    /// <summary>
    /// The automation ID of the toggle on the rail that expands the sample list.
    /// </summary>
    public const string RailToggle = "SampleRailToggle";

    /// <summary>
    /// The automation ID of the filter button on the rail.
    /// </summary>
    public const string RailFilterButton = "SampleRailFilter";

    /// <summary>
    /// Gets the automation ID of a category's button on the rail: <c>Rail{Key}</c>.
    /// </summary>
    /// <param name="key">The category key.</param>
    /// <returns>The automation ID.</returns>
    public static string RailCategory(string key)
        => "Rail" + key;

    /// <summary>
    /// Gets the automation ID of a category's tab: <c>Tab{Key}</c>.
    /// </summary>
    /// <param name="key">The category key.</param>
    /// <returns>The automation ID.</returns>
    public static string Tab(string key)
        => "Tab" + key;

    /// <summary>
    /// Gets the automation ID of a category's sample tree: <c>StvSamples{Key}</c>.
    /// </summary>
    /// <param name="key">The category key.</param>
    /// <returns>The automation ID.</returns>
    public static string Tree(string key)
        => "StvSamples" + key;
}