namespace Atc.Wpf.Controls.Sample;

/// <content>
/// The "Fluent look" check box: it shows the application's look when the explorer loads and whenever the look is
/// switched, also in code, and switches the application between the Classic and the Fluent look while it runs
/// (<see cref="AtcLooks.Apply"/>).
/// </content>
public partial class SampleExplorer
{
    /// <summary>
    /// The resource only the Fluent look's dictionaries hold (<c>Styles/Fluent/Sizes.xaml</c> of Atc.Wpf.Theming), as
    /// <see cref="AtcLooks.FindLook"/> reads it.
    /// </summary>
    private const string LookMarkerKey = "AtcApps.Look";

    /// <summary>
    /// The look marker as a dynamic resource of the explorer: it changes when the look in force where the explorer is
    /// changes, by the check box or by code, so the check box and the sample trees follow.
    /// </summary>
    private static readonly DependencyProperty LookMarkerProperty = DependencyProperty.Register(
        "LookMarker",
        typeof(object),
        typeof(SampleExplorer),
        new PropertyMetadata(defaultValue: null, OnLookMarkerChanged));

    private bool isShowingLook;

    /// <summary>
    /// Gets the application whose look the check box switches: <see cref="Application.Current"/> when this is its
    /// thread, otherwise <see langword="null"/>, as the look can only be switched on the application's thread.
    /// </summary>
    private static Application? LookApplication
        => Application.Current is { } application && application.CheckAccess()
            ? application
            : null;

    /// <summary>
    /// Follows the look marker, so a look switched while the explorer is shown reaches the check box and the trees.
    /// </summary>
    private void FollowLookMarker()
        => SetResourceReference(LookMarkerProperty, LookMarkerKey);

    /// <summary>
    /// The look in force changed: the check box shows the application's look, and the sample trees take the tree
    /// styles of the new look.
    /// </summary>
    private static void OnLookMarkerChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var explorer = (SampleExplorer)d;
        explorer.ShowApplicationLook();

        if (explorer.isBuilt)
        {
            explorer.ApplyTreeStyles();
        }
    }

    /// <summary>
    /// Shows the application's look on the check box; without an application on this thread there is no look to
    /// switch, and the check box is disabled.
    /// </summary>
    private void ShowApplicationLook()
    {
        if (LookApplication is not { } application)
        {
            FluentLookCheckBox.IsEnabled = false;
            return;
        }

        FluentLookCheckBox.IsEnabled = true;
        isShowingLook = true;

        try
        {
            FluentLookCheckBox.IsChecked = AtcLooks.GetLook(application.Resources) == AtcLook.Fluent;
        }
        finally
        {
            isShowingLook = false;
        }
    }

    /// <summary>
    /// Checked and Unchecked, which a click and UI Automation's Toggle both raise: switches the application's look,
    /// then gives the sample trees the tree styles of the new look, unless the look marker has done so already (an
    /// explorer outside a window of the application does not hear of the switch).
    /// </summary>
    private void FluentLookOnToggled(
        object sender,
        RoutedEventArgs e)
    {
        if (isShowingLook || LookApplication is not { } application)
        {
            return;
        }

        var marker = GetValue(LookMarkerProperty);

        AtcLooks.Apply(
            application,
            FluentLookCheckBox.IsChecked == true ? AtcLook.Fluent : AtcLook.Classic);

        if (Equals(marker, GetValue(LookMarkerProperty)))
        {
            ApplyTreeStyles();
        }
    }
}