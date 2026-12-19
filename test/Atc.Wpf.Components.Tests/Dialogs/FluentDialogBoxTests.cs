namespace Atc.Wpf.Components.Tests.Dialogs;

/// <summary>
/// Atc's dialog boxes in an app with the Fluent look: each takes the Fluent dialog style by itself, and its buttons are
/// Fluent's (the default button in the accent, a destructive action in the danger color), sharing the footer's width.
/// The app's look is in its <see cref="Application"/>, which there is one of per process, so each check runs in a
/// process of its own.
/// </summary>
public sealed class FluentDialogBoxTests
{
    private const string DialogStyleKey = "AtcApps.Styles.NiceDialogBox";

    [Fact]
    public Task In_a_classic_app_atc_dialog_boxes_have_no_style_of_their_own()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_a_classic_app_an_info_dialog_box_has_no_style));

    [Fact]
    public Task In_a_fluent_app_atc_dialog_boxes_take_the_fluent_dialog_style()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_a_fluent_app_info_and_question_dialog_boxes_take_the_fluent_dialog_style));

    [Fact]
    public Task In_a_fluent_app_atc_dialog_boxes_draw_without_binding_errors_in_light_and_dark()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_a_fluent_app_the_dialog_boxes_draw_in_light_and_dark_without_binding_errors));

    [Fact]
    public void Inside_a_classic_app_an_info_dialog_box_has_no_style()
        => ProcessOfItsOwn.RunInApplication(application =>
        {
            UseLook(application, AtcLook.Classic, "Light.Blue");

            var dialog = new InfoDialogBox(owningWindow: null, "Saved", "The layout is saved.");

            Assert.Null(dialog.Style);
            Assert.Equal(DependencyProperty.UnsetValue, dialog.ReadLocalValue(FrameworkElement.StyleProperty));
        });

    [Fact]
    public void Inside_a_fluent_app_info_and_question_dialog_boxes_take_the_fluent_dialog_style()
        => ProcessOfItsOwn.RunInApplication(application =>
        {
            UseLook(application, AtcLook.Fluent, "Light.Blue");
            var style = application.FindResource(DialogStyleKey);

            var info = new InfoDialogBox(owningWindow: null, "Saved", "The layout is saved.");
            var question = new QuestionDialogBox(owningWindow: null, DialogBoxSettings.Create(DialogBoxType.YesNoCancel), "Save the changes?");

            Assert.Same(style, info.Style);
            Assert.Same(style, question.Style);
            Assert.Equal(ControlzEx.Behaviors.WindowCornerPreference.Round, info.CornerPreference);
            Assert.Equal(FluentColor(application, "AtcApps.Colors.Fluent.SolidBackgroundQuarternary"), (info.Background as SolidColorBrush)?.Color);
        });

    [Fact]
    public void Inside_a_fluent_app_the_dialog_boxes_draw_in_light_and_dark_without_binding_errors()
        => ProcessOfItsOwn.RunInApplication(application =>
        {
            UseLook(application, AtcLook.Fluent, "Light.Blue");
            using var capture = BindingTraceCapture.Start();

            foreach (var theme in new[] { "Light.Blue", "Dark.Blue" })
            {
                Atc.Wpf.Theming.Helpers.ThemeManagerHelper.SetThemeAndAccent(application, theme);
                var baseColor = theme[..theme.IndexOf('.', StringComparison.Ordinal)];

                var info = new InfoDialogBox(owningWindow: null, "Saved", "The layout is saved.");
                ShowAndSave(info, $"InfoDialogBox.{baseColor}", dialog =>
                {
                    var ok = OwnBar(dialog).GetButton(DialogBoxButton.Affirmative)!;
                    Assert.Equal(DependencyProperty.UnsetValue, ok.ReadLocalValue(Control.BackgroundProperty));
                });

                var question = new QuestionDialogBox(owningWindow: null, new DialogBoxSettings(DialogBoxType.YesNoCancel) { TitleBarText = "Unsaved changes" }, "Save the changes to the layout before it closes?");
                ShowAndSave(question, $"QuestionDialogBox.YesNoCancel.{baseColor}", dialog =>
                {
                    var buttons = new[] { DialogBoxButton.Affirmative, DialogBoxButton.Negative, DialogBoxButton.Cancel }
                        .Select(OwnBar(dialog).GetButton)
                        .Select(button => button!.ActualWidth)
                        .ToList();
                    Assert.All(buttons, width => Assert.Equal(buttons[0], width, 1));
                });

                // The question ConfirmAction asks.
                var destructive = new QuestionDialogBox(owningWindow: null, DialogService.CreateDestructiveSettings("Remove the layer", "Remove"), "The layer and its 12 shapes are removed.");
                ShowAndSave(destructive, $"QuestionDialogBox.Destructive.{baseColor}", dialog =>
                {
                    var bar = OwnBar(dialog);
                    var remove = bar.GetButton(DialogBoxButton.Affirmative)!;
                    Assert.Equal(((SolidColorBrush)application.FindResource("AtcApps.Brushes.Danger")).Color, (remove.Background as SolidColorBrush)?.Color);
                    Assert.True(bar.GetButton(DialogBoxButton.Negative)!.IsDefault);
                });
            }

            Assert.True(capture.Events.Count == 0, string.Join(Environment.NewLine, capture.Events.Select(e => e.Message)));
        });

    private static void UseLook(
        Application application,
        AtcLook look,
        string theme)
    {
        foreach (var source in AtcLooks.GetStyleDictionaries(look))
        {
            application.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = source });
        }

        Atc.Wpf.Theming.Helpers.ThemeManagerHelper.SetThemeAndAccent(application, theme);
    }

    private static void ShowAndSave(
        Window dialog,
        string name,
        Action<Window> check)
    {
        Assert.Same(Application.Current.FindResource(DialogStyleKey), dialog.Style);

        dialog.WindowStartupLocation = WindowStartupLocation.Manual;
        dialog.Left = -20000;
        dialog.Top = -20000;
        dialog.ShowActivated = false;
        dialog.ShowInTaskbar = false;

        try
        {
            dialog.Show();
            dialog.UpdateLayout();
            dialog.Dispatcher.Invoke(static () => { }, DispatcherPriority.ApplicationIdle);

            check(dialog);
            Save(dialog, name);
        }
        finally
        {
            dialog.Close();
        }
    }

    private static DialogBoxButtonBar OwnBar(Window dialog)
        => FindDescendant<DialogBoxButtonBar>(dialog)
           ?? throw new InvalidOperationException($"{dialog.GetType().Name} has no button bar.");

    private static T? FindDescendant<T>(DependencyObject parent)
        where T : DependencyObject
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is T found)
            {
                return found;
            }

            if (FindDescendant<T>(child) is { } nested)
            {
                return nested;
            }
        }

        return null;
    }

    /// <summary>
    /// Saves a picture of the dialog box as <c>FluentLook/Components.Dialogs.{name}.png</c> beside the test assembly.
    /// </summary>
    private static void Save(
        Window window,
        string name)
    {
        var dpi = VisualTreeHelper.GetDpi(window);
        var bitmap = new System.Windows.Media.Imaging.RenderTargetBitmap(
            (int)System.Math.Ceiling(window.ActualWidth * dpi.DpiScaleX),
            (int)System.Math.Ceiling(window.ActualHeight * dpi.DpiScaleY),
            dpi.PixelsPerInchX,
            dpi.PixelsPerInchY,
            PixelFormats.Pbgra32);
        bitmap.Render(window);

        var path = System.IO.Path.Combine(AppContext.BaseDirectory, "FluentLook", "Components.Dialogs." + name + ".png");
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path)!);
        var encoder = new System.Windows.Media.Imaging.PngBitmapEncoder();
        encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bitmap));
        using var stream = File.Create(path);
        encoder.Save(stream);
    }

    private static Color FluentColor(
        Application application,
        string key)
        => application.FindResource(key) switch
        {
            Color color => color,
            SolidColorBrush brush => brush.Color,
            var other => throw new InvalidOperationException($"{key} is {other}"),
        };
}