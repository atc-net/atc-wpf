namespace Atc.Wpf.Controls.Sample;

/// <content>
/// The "Fluent look" check box: it shows the application's look when the explorer loads, and switches the application
/// between the Classic and the Fluent look while it runs (<see cref="AtcLooks.Apply"/>).
/// </content>
public partial class SampleExplorer
{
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
    /// then gives the sample trees the tree styles of the new look.
    /// </summary>
    private void FluentLookOnToggled(
        object sender,
        RoutedEventArgs e)
    {
        if (isShowingLook || LookApplication is not { } application)
        {
            return;
        }

        AtcLooks.Apply(
            application,
            FluentLookCheckBox.IsChecked == true ? AtcLook.Fluent : AtcLook.Classic);

        ApplyTreeStyles();
    }
}