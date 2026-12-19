namespace Atc.Wpf.Theming.Themes.Dialogs;

/// <summary>
/// A <see cref="NiceWindow"/> preconfigured as a dialog: centered on screen, hidden from the taskbar,
/// without minimize, maximize/restore and close buttons, and 350 x 200 in size.
/// </summary>
/// <remarks>
/// In the Fluent look the style <c>AtcApps.Styles.NiceDialogBox</c> puts its content on the background of a Windows 11
/// content dialog and rounds its corners. A plain <see cref="NiceDialogBox"/> takes it as its implicit style. A class
/// derived from it (Atc's dialog boxes, or an app's own) takes it by itself once it is initialized, after its
/// <c>InitializeComponent</c>: when the look found from it (its own resources, then the application's) is Fluent, it
/// has no Style of its own and there is no implicit style for its type, it refers to that key as a dynamic resource. A
/// Style the app gives the dialog box, or an implicit style for its type, wins. In the Classic look the dialog box gets
/// no style and keeps the look of a <see cref="NiceWindow"/>.
/// </remarks>
public class NiceDialogBox : NiceWindow
{
    private const string FluentStyleKey = "AtcApps.Styles.NiceDialogBox";

    /// <summary>
    /// Initializes a new instance of the <see cref="NiceDialogBox"/> class.
    /// </summary>
    public NiceDialogBox()
    {
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        ShowInTaskbar = false;
        ShowMinButton = false;
        ShowMaxRestoreButton = false;
        ShowCloseButton = false;
        Width = 350;
        Height = 200;
    }

    /// <inheritdoc />
    protected override void OnInitialized(EventArgs e)
    {
        UseFluentDialogStyle();

        base.OnInitialized(e);
    }

    /// <summary>
    /// In the Fluent look, gives a derived dialog box the Fluent dialog style, which implicit styles (matching the exact
    /// type) do not give it; a Style of its own or an implicit style for its type wins.
    /// </summary>
    private void UseFluentDialogStyle()
    {
        if (ReadLocalValue(StyleProperty) != DependencyProperty.UnsetValue ||
            TryFindResource(GetType()) is Style ||
            Atc.Wpf.Theming.Theming.AtcLooks.FindLook(this) != AtcLook.Fluent)
        {
            return;
        }

        SetResourceReference(StyleProperty, FluentStyleKey);
    }
}