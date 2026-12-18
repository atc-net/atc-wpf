namespace Atc.Wpf.Components.Tests.Dialogs;

/// <summary>
/// The OK and Cancel buttons of <see cref="BasicApplicationSettingsDialogBox"/>: in the Fluent look they are Fluent's
/// buttons (Fluent's height, OK in the accent, sharing the footer's width), in the Classic look they keep the size and
/// brushes they always had. The app's look is in its <see cref="Application"/>, so each check runs in a process of its
/// own.
/// </summary>
public sealed class BasicApplicationSettingsDialogBoxLookTests
{
    [Fact]
    public Task In_a_fluent_app_the_buttons_are_fluents()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_a_fluent_app_the_buttons_are_fluents));

    [Fact]
    public Task In_a_classic_app_the_buttons_keep_their_size_and_brushes()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_a_classic_app_the_buttons_keep_their_size_and_brushes));

    [Fact]
    public void Inside_a_fluent_app_the_buttons_are_fluents()
        => ProcessOfItsOwn.RunInApplication(application =>
        {
            UseLook(application, AtcLook.Fluent);
            using var capture = BindingTraceCapture.Start();

            Show(application, dialog =>
            {
                var (ok, cancel) = Buttons(dialog);

                foreach (var button in new[] { ok, cancel })
                {
                    Assert.Equal(DependencyProperty.UnsetValue, button.ReadLocalValue(FrameworkElement.WidthProperty));
                    Assert.Equal(DependencyProperty.UnsetValue, button.ReadLocalValue(FrameworkElement.HeightProperty));
                    Assert.Equal(DependencyProperty.UnsetValue, button.ReadLocalValue(Control.BackgroundProperty));
                    Assert.Equal(DependencyProperty.UnsetValue, button.ReadLocalValue(Control.ForegroundProperty));
                    Assert.Equal((double)application.FindResource("AtcApps.Fluent.Height.Control"), button.ActualHeight, 1);
                }

                Assert.True(ok.IsDefault);
                Assert.Equal(((SolidColorBrush)application.FindResource("AtcApps.Brushes.AccentBase")).Color, (ok.Background as SolidColorBrush)?.Color);
                Assert.Equal(ok.ActualWidth, cancel.ActualWidth, 1);
                Save(dialog, "BasicApplicationSettingsDialogBox.Light");
            });

            Assert.True(capture.Events.Count == 0, string.Join(Environment.NewLine, capture.Events.Select(e => e.Message)));
        });

    [Fact]
    public void Inside_a_classic_app_the_buttons_keep_their_size_and_brushes()
        => ProcessOfItsOwn.RunInApplication(application =>
        {
            UseLook(application, AtcLook.Classic);

            Show(application, dialog =>
            {
                var (ok, cancel) = Buttons(dialog);

                foreach (var button in new[] { ok, cancel })
                {
                    Assert.Equal(100d, button.ReadLocalValue(FrameworkElement.WidthProperty));
                    Assert.Equal(30d, button.ReadLocalValue(FrameworkElement.HeightProperty));
                    Assert.Equal(100, button.ActualWidth, 1);
                    Assert.Equal(30, button.ActualHeight, 1);
                    Assert.Equal(((SolidColorBrush)application.FindResource("AtcApps.Brushes.ThemeBackground")).Color, (button.Background as SolidColorBrush)?.Color);
                    Assert.Equal(((SolidColorBrush)application.FindResource("AtcApps.Brushes.Text")).Color, (button.Foreground as SolidColorBrush)?.Color);
                }
            });
        });

    private static void UseLook(
        Application application,
        AtcLook look)
    {
        foreach (var source in AtcLooks.GetStyleDictionaries(look))
        {
            application.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = source });
        }

        Atc.Wpf.Theming.Helpers.ThemeManagerHelper.SetThemeAndAccent(application, "Light.Blue");
    }

    private static void Show(
        Application application,
        Action<BasicApplicationSettingsDialogBox> check)
    {
        _ = application;
        using var viewModel = new BasicApplicationSettingsDialogBoxViewModel(new Atc.Wpf.Components.Settings.BasicApplicationSettingsViewModel());
        var dialog = new BasicApplicationSettingsDialogBox
        {
            DataContext = viewModel,
            WindowStartupLocation = WindowStartupLocation.Manual,
            Left = -20000,
            Top = -20000,
            ShowActivated = false,
            ShowInTaskbar = false,
        };

        try
        {
            dialog.Show();
            dialog.UpdateLayout();
            dialog.Dispatcher.Invoke(static () => { }, DispatcherPriority.ApplicationIdle);

            check(dialog);
        }
        finally
        {
            dialog.Close();
        }
    }

    private static (Button Ok, Button Cancel) Buttons(
        BasicApplicationSettingsDialogBox dialog)
    {
        var footer = Assert.IsType<Atc.Wpf.Theming.Controls.DialogFooter>(dialog.FindName("ContentButton"));
        var buttons = footer.Items.OfType<Button>().ToList();
        Assert.Equal(2, buttons.Count);
        return (buttons.Single(button => button.IsDefault), buttons.Single(button => button.IsCancel));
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
}