namespace Atc.Wpf.Components.Tests.Progressing;

/// <summary>
/// Shared helpers for the splash tests: show a view off the screen, find parts of its look, load a theme or a look.
/// </summary>
internal static class SplashTestKit
{
    public const string ThemeBackground = "AtcApps.Brushes.ThemeBackground";
    public const string Accent = "AtcApps.Brushes.AccentBase";

    private const string LooksSource = "pack://application:,,,/Atc.Wpf.Components;component/Progressing/SplashView.xaml";
    private const string FluentLooksSource = "pack://application:,,,/Atc.Wpf.Components;component/Styles/Fluent/SplashView.xaml";

    public static Window ShowOffScreen(
        SplashView view,
        ResourceDictionary? resources = null)
    {
        var window = new Window
        {
            WindowStyle = WindowStyle.None,
            ShowInTaskbar = false,
            ShowActivated = false,
            SizeToContent = SizeToContent.WidthAndHeight,
            WindowStartupLocation = WindowStartupLocation.Manual,
            Left = -20000,
            Top = -20000,
            Content = view,
        };

        if (resources is not null)
        {
            window.Resources.MergedDictionaries.Add(resources);
        }

        window.Show();
        window.UpdateLayout();
        return window;
    }

    public static SplashWindow ShowOffScreen(SplashOptions options)
    {
        var splash = new SplashWindow(options)
        {
            WindowStartupLocation = WindowStartupLocation.Manual,
            Left = -20000,
            Top = -20000,
            ShowActivated = false,
        };

        splash.Show();
        splash.UpdateLayout();
        return splash;
    }

    /// <summary>
    /// A hidden splash closes without a fade.
    /// </summary>
    public static void CloseNow(SplashWindow splash)
    {
        splash.Hide();
        splash.Close();
    }

    public static Uri WriteLook(string xaml)
    {
        var folder = Path.Combine(Path.GetTempPath(), "atc-splash-tests");
        Directory.CreateDirectory(folder);
        var path = Path.Combine(folder, $"{Guid.NewGuid():N}.xaml");
        File.WriteAllText(path, xaml);
        return new Uri(path, UriKind.Absolute);
    }

    public static void DeleteLook(Uri look)
    {
        // WPF keeps a file it failed to load open until it is collected: the delete is best-effort.
        try
        {
            if (look.IsFile)
            {
                File.Delete(look.LocalPath);
            }
        }
        catch (IOException)
        {
            // Left in the temporary folder.
        }
    }

    public static string LookDictionary(string content)
        => $"""
            <ResourceDictionary
                xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                xmlns:progressing="clr-namespace:Atc.Wpf.Components.Progressing;assembly=Atc.Wpf.Components">
            {content}
            </ResourceDictionary>
            """;

    public static T Part<T>(
        Control control,
        string name)
        where T : class
    {
        control.ApplyTemplate();
        return Assert.IsType<T>(control.Template.FindName(name, control), exactMatch: false);
    }

    public static FrameworkElement? FindByAutomationId(
        DependencyObject root,
        string automationId)
    {
        if (root is FrameworkElement element &&
            string.Equals(AutomationProperties.GetAutomationId(element), automationId, StringComparison.Ordinal))
        {
            return element;
        }

        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            if (FindByAutomationId(VisualTreeHelper.GetChild(root, i), automationId) is { } found)
            {
                return found;
            }
        }

        return null;
    }

    public static Style LoadLook(SplashLook look)
        => LoadLook(look, AtcLook.Classic);

    public static Style LoadLook(
        SplashLook look,
        AtcLook atcLook)
    {
        PreparePackUris();
        var source = atcLook == AtcLook.Fluent ? FluentLooksSource : LooksSource;
        var looks = new ResourceDictionary { Source = new Uri(source, UriKind.Absolute) };
        return Assert.IsType<Style>(looks[$"AtcApps.Styles.SplashView.{look}"]);
    }

    public static ResourceDictionary LoadTheme(string theme)
    {
        PreparePackUris();

        var resources = new ResourceDictionary();
        resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri("pack://application:,,,/Atc.Wpf.Theming;component/Styles/Bootstrap.xaml", UriKind.Absolute) });
        resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri($"pack://application:,,,/Atc.Wpf.Theming;component/Styles/Themes/{theme}.xaml", UriKind.Absolute) });
        return resources;
    }

    private static void PreparePackUris()
    {
        // The theme dictionaries use the StaticResource markup type from Atc.Wpf, and pack://application
        // URIs need the Application type initialized (not an instance).
        _ = typeof(Atc.Wpf.MarkupExtensions.StaticResourceExtension).Assembly;
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
    }
}