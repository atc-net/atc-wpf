namespace Atc.Wpf.Theming.Tests.Styles;

/// <summary>
/// A dialog box derived from <see cref="NiceDialogBox"/> (an app's own, or Atc's InfoDialogBox, QuestionDialogBox and
/// the others) takes the Fluent dialog style by itself in the Fluent look, as a plain one takes it as its implicit
/// style; an app's own Style or implicit style for its type wins, and the Classic look gives it none.
/// </summary>
public sealed class NiceDialogBoxLookTests
{
    private const string DialogStyleKey = "AtcApps.Styles.NiceDialogBox";

    public NiceDialogBoxLookTests()
    {
        _ = typeof(Atc.Wpf.MarkupExtensions.StaticResourceExtension).Assembly;
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
    }

    [StaFact]
    public void A_derived_dialog_box_takes_the_fluent_dialog_style_in_the_fluent_look()
    {
        var dialog = Build(new OwnDialogBox(), AtcLook.Fluent);

        Assert.Same(dialog.FindResource(DialogStyleKey), dialog.Style);
        Assert.Equal(BaseValueSource.Local, DependencyPropertyHelper.GetValueSource(dialog, FrameworkElement.StyleProperty).BaseValueSource);
        Assert.Equal(ControlzEx.Behaviors.WindowCornerPreference.Round, dialog.CornerPreference);
        Assert.Equal(ThemeColor(dialog, "AtcApps.Colors.Fluent.SolidBackgroundQuarternary"), BrushColor(dialog.Background));

        // NiceWindow's own template, title bar and opacity stay.
        Assert.Equal(BaseValueSource.DefaultStyle, DependencyPropertyHelper.GetValueSource(dialog, Control.TemplateProperty).BaseValueSource);
        Assert.Equal(1d, dialog.Opacity);
    }

    [StaFact]
    public void The_fluent_dialog_style_of_a_derived_dialog_box_follows_its_dictionary()
    {
        // A resource reference: a dictionary that gives the key another style gives the dialog box that one.
        var dialog = Build(new OwnDialogBox(), AtcLook.Fluent);
        var other = new Style(typeof(NiceDialogBox), (Style)dialog.FindResource(DialogStyleKey));

        dialog.Resources[DialogStyleKey] = other;

        Assert.Same(other, dialog.Style);
    }

    [StaFact]
    public void A_derived_dialog_box_has_no_style_in_the_classic_look()
    {
        var dialog = Build(new OwnDialogBox(), AtcLook.Classic);

        Assert.Null(dialog.Style);
        Assert.Equal(DependencyProperty.UnsetValue, dialog.ReadLocalValue(FrameworkElement.StyleProperty));
        Assert.Equal(ThemeColor(dialog, "AtcApps.Colors.ThemeBackground"), BrushColor(dialog.Background));
    }

    [StaFact]
    public void A_derived_dialog_box_with_no_atc_dictionary_has_no_style()
    {
        var dialog = new OwnDialogBox();
        dialog.BeginInit();
        dialog.EndInit();

        Assert.Null(dialog.Style);
    }

    [StaFact]
    public void An_apps_own_style_on_a_derived_dialog_box_wins_in_the_fluent_look()
    {
        var own = new Style(typeof(OwnDialogBox));
        var dialog = Build(new OwnDialogBox { Style = own }, AtcLook.Fluent);

        Assert.Same(own, dialog.Style);
    }

    [StaFact]
    public void An_apps_implicit_style_for_the_dialog_box_type_wins_in_the_fluent_look()
    {
        var implicitStyle = new Style(typeof(OwnDialogBox));
        var dialog = Build(new OwnDialogBox(), AtcLook.Fluent, resources => resources[typeof(OwnDialogBox)] = implicitStyle);

        Assert.Same(implicitStyle, dialog.Style);
        Assert.Equal(DependencyProperty.UnsetValue, dialog.ReadLocalValue(FrameworkElement.StyleProperty));
    }

    [StaFact]
    public void A_plain_dialog_box_keeps_the_implicit_fluent_style()
    {
        var dialog = Build(new NiceDialogBox(), AtcLook.Fluent);

        Assert.Equal(DependencyProperty.UnsetValue, dialog.ReadLocalValue(FrameworkElement.StyleProperty));
        Assert.Equal(ControlzEx.Behaviors.WindowCornerPreference.Round, dialog.CornerPreference);
        Assert.Equal(ThemeColor(dialog, "AtcApps.Colors.Fluent.SolidBackgroundQuarternary"), BrushColor(dialog.Background));
    }

    /// <summary>
    /// Builds a dialog box as a XAML dialog's InitializeComponent does, with the look's dictionary in its own resources
    /// as an app has it in its own: the dialog is initialized once its content and resources are in.
    /// </summary>
    private static T Build<T>(
        T dialog,
        AtcLook look,
        Action<ResourceDictionary>? addResources = null)
        where T : NiceDialogBox
    {
        dialog.BeginInit();
        var resources = new ResourceDictionary { MergedDictionaries = { new ResourceDictionary { Source = AtcLooks.GetThemingDictionary(look) } } };
        addResources?.Invoke(resources);
        dialog.Resources = resources;
        dialog.Content = new TextBlock { Text = "Content" };
        dialog.EndInit();
        return dialog;
    }

    private static Color ThemeColor(
        FrameworkElement element,
        string key)
        => element.FindResource(key) switch
        {
            Color color => color,
            SolidColorBrush brush => brush.Color,
            var other => throw new InvalidOperationException($"{key} is {other}"),
        };

    private static Color BrushColor(Brush? brush)
        => Assert.IsType<SolidColorBrush>(brush, exactMatch: false).Color;

    /// <summary>
    /// An app's own dialog box: a class derived from <see cref="NiceDialogBox"/>.
    /// </summary>
    private sealed class OwnDialogBox : NiceDialogBox;
}