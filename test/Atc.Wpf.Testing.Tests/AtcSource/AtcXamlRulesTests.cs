namespace Atc.Wpf.Testing.Tests.AtcSource;

/// <summary>
/// Atc's own XAML follows the rules the kit offers apps: every text a person reads is translated, every key a view
/// names exists, no group box holds a group box, and no dialog is larger than a small laptop screen.
/// </summary>
public sealed class AtcXamlRulesTests
{
    /// <summary>
    /// The sample shell (Atc.Wpf.Controls.Sample) is English by design and is not translated.
    /// </summary>
    private static readonly string[] TranslatedLibraries =
    [
        "src/Atc.Wpf",
        "src/Atc.Wpf.AppVersion",
        "src/Atc.Wpf.Components",
        "src/Atc.Wpf.Controls",
        "src/Atc.Wpf.Displays",
        "src/Atc.Wpf.FontIcons",
        "src/Atc.Wpf.Forms",
        "src/Atc.Wpf.Hardware",
        "src/Atc.Wpf.Network",
        "src/Atc.Wpf.Theming",
        "src/Atc.Wpf.UndoRedo",
    ];

    private static IEnumerable<string> Folders(params string[] relativePaths)
        => relativePaths.Select(RepositoryRoot.Combine);

    [Fact]
    public void Every_text_a_person_reads_is_translated()
        => AssertNone(XamlRules.FindLiteralTexts(
            Folders(TranslatedLibraries),
            XamlAllowList.Load(System.IO.Path.Combine("AtcSource", "atc-literal-text-allowed.txt"))));

    [Fact]
    public void Every_key_a_view_names_exists()
        => AssertNone(XamlRules.FindMissingResxKeys(
            Folders([.. TranslatedLibraries, "src/Atc.Wpf.Controls.Sample"]),
            ResxResourceManagers.From(
                typeof(Atc.Wpf.Translation.ResxExtension).Assembly,
                typeof(Atc.Wpf.AppVersion.IAssemblyMarkerAtcWpfAppVersion).Assembly,
                typeof(Atc.Wpf.Components.Dialogs.InfoDialogBox).Assembly,
                typeof(Atc.Wpf.Controls.IAssemblyMarkerAtcWpfControls).Assembly,
                typeof(Atc.Wpf.Forms.IAssemblyMarkerAtcWpfForms).Assembly,
                typeof(Atc.Wpf.Network.IAssemblyMarkerAtcWpfNetwork).Assembly,
                typeof(Atc.Wpf.Theming.IAssemblyMarkerAtcWpfTheming).Assembly,
                typeof(Atc.Wpf.UndoRedo.IAssemblyMarkerAtcWpfUndoRedo).Assembly)));

    [Fact]
    public void A_group_box_holds_no_group_box()
        => AssertNone(XamlRules.FindNestedGroupBoxes(Folders([.. TranslatedLibraries, "src/Atc.Wpf.Controls.Sample"])));

    [Fact]
    public void A_dialog_fits_a_small_laptop_screen()
        => AssertNone(XamlRules.FindOversizedDialogs(Folders(TranslatedLibraries), maxWidth: 1280, maxHeight: 720));

    private static void AssertNone(IReadOnlyList<XamlFinding> findings)
        => Assert.True(
            findings.Count == 0,
            $"{findings.Count.ToString(CultureInfo.InvariantCulture)} findings:{Environment.NewLine}{string.Join(Environment.NewLine, findings)}");
}