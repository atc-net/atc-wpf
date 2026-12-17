namespace Atc.Wpf.Components.Tests.TestSupport;

/// <summary>
/// A view with the surfaces of Atc.Wpf.Components (flyouts, toasts, the dual list selector and the splash looks), to
/// draw in each look and theme.
/// </summary>
internal static class FluentSurfacesGallery
{
    /// <summary>
    /// Makes the gallery view. Its flyouts are opened by <see cref="OpenFlyouts"/> once it is shown.
    /// </summary>
    /// <param name="look">The look the window has: the Classic dual list selector gets its shipped style the way
    /// an app's resources give it (a window's own resources can't).</param>
    public static Gallery Create(AtcLook look)
    {
        var rightHost = new FlyoutHost();
        var centerHost = new FlyoutHost();

        var flyouts = Row(
            FlyoutArea(rightHost),
            FlyoutArea(centerHost));

        var toasts = new StackPanel { Width = 370 };

        foreach (var toast in Toasts())
        {
            toasts.Children.Add(toast);
        }

        var lists = Row(
            DualList(DualListItemSelectionStyle.Highlight, look),
            DualList(DualListItemSelectionStyle.CheckBox, look));

        var splashes = new WrapPanel { Width = 1200 };

        foreach (var name in new[] { "Card", "Side", "Hero", "Minimal" })
        {
            splashes.Children.Add(Splash(name));
        }

        var panel = new StackPanel { Margin = new Thickness(12) };
        panel.Children.Add(Section("Flyouts and toasts", Row(flyouts, toasts)));
        panel.Children.Add(Section("Dual list selector", lists));
        panel.Children.Add(Section("Splash looks", splashes));

        // The theme's background and text color, which an app's NiceWindow gives its content.
        var root = new Border { Child = new AdornerDecorator { Child = panel } };
        root.SetResourceReference(Border.BackgroundProperty, "AtcApps.Brushes.ThemeBackground");
        root.SetResourceReference(TextElement.ForegroundProperty, "AtcApps.Brushes.ThemeForeground");
        return new Gallery(root, rightHost, centerHost);
    }

    /// <summary>
    /// Opens a right-docked flyout and a centred one, without their opening animation.
    /// </summary>
    public static void OpenFlyouts(
        OffScreenHost host,
        Gallery gallery)
    {
        ArgumentNullException.ThrowIfNull(host);
        ArgumentNullException.ThrowIfNull(gallery);

        _ = new FlyoutService(gallery.RightHost).ShowAsync(
            "Settings",
            FlyoutContent(),
            new FlyoutOptions { Width = 260, AnimationDuration = 0 });

        var center = FlyoutOptions.Center;
        center.Width = 300;
        center.Height = 200;
        center.AnimationDuration = 0;
        _ = new FlyoutService(gallery.CenterHost).ShowAsync("Rename layer", FlyoutContent(), center);

        host.Settle();
    }

    /// <summary>
    /// Saves a picture of the gallery as <c>FluentLook/Components.Surfaces.{name}.png</c> beside the test assembly.
    /// </summary>
    /// <param name="host">The host that shows the gallery.</param>
    /// <param name="name">The look and the variant.</param>
    /// <param name="isRightToLeft">The window flows right to left: the host's picture of such a view comes out
    /// mirrored (its brush draws the view without the window's mirroring), so it is turned back to read as shown.</param>
    public static string Save(
        OffScreenHost host,
        string name,
        bool isRightToLeft = false)
    {
        ArgumentNullException.ThrowIfNull(host);

        var path = System.IO.Path.Combine(AppContext.BaseDirectory, "FluentLook", "Components.Surfaces." + name + ".png");

        if (!isRightToLeft)
        {
            host.SavePicture(path);
            return path;
        }

        var picture = new System.Windows.Media.Imaging.TransformedBitmap(host.Picture(), new ScaleTransform(-1, 1));
        var encoder = new System.Windows.Media.Imaging.PngBitmapEncoder();
        encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(picture));
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path)!);

        using var stream = File.Create(path);
        encoder.Save(stream);
        return path;
    }

    private static Grid FlyoutArea(FlyoutHost flyouts)
    {
        var page = new StackPanel { Margin = new Thickness(16) };

        foreach (var line in new[] { "The page under the flyout.", "A second line of the page.", "A third line of the page." })
        {
            page.Children.Add(new TextBlock { Text = line, Margin = new Thickness(0, 0, 0, 8) });
        }

        return new Grid
        {
            Width = 440,
            Height = 300,
            Margin = new Thickness(0, 0, 12, 0),
            ClipToBounds = true,
            Children = { page, flyouts },
        };
    }

    private static StackPanel FlyoutContent()
    {
        var content = new StackPanel();
        content.Children.Add(new TextBlock { Text = "Flyout content", Margin = new Thickness(0, 0, 0, 8) });
        content.Children.Add(new CheckBox { Content = "An option", IsChecked = true });
        return content;
    }

    private static IEnumerable<ToastNotification> Toasts()
    {
        yield return Toast(new ToastNotificationContent(ToastNotificationType.Information, "Information", "The layout is saved."));
        yield return Toast(new ToastNotificationContent(ToastNotificationType.Success, "Success", "3 files are uploaded."));

        var merged = Toast(new ToastNotificationContent(ToastNotificationType.Warning, "Warning", "The connection is lost."));
        merged.AddDuplicate();
        merged.AddDuplicate();
        yield return merged;

        yield return Toast(new ToastNotificationContent(ToastNotificationType.Error, "Error", "The file can't be read."));
        yield return Toast(new ToastNotificationContent(ToastNotificationType.Information, "Deleted", "3 layers are deleted.")
        {
            Actions =
            [
                new ToastNotificationAction("Undo", () => { }),
                new ToastNotificationAction("Details", () => { }),
            ],
        });
    }

    private static ToastNotification Toast(ToastNotificationContent content)
        => new() { Content = content, Width = 350, Margin = new Thickness(0, 0, 0, 8) };

    private static DualListSelector DualList(
        DualListItemSelectionStyle style,
        AtcLook look)
    {
        var available = Selectors.DualListSelectorTestHost.CreateItems("Column", 5);
        available[1].IsEnabled = false;

        var selector = new DualListSelector
        {
            Width = 560,
            ListMaxHeight = 200,
            ItemSelectionStyle = style,
            ShowItemCount = true,
            AvailableHeader = "Available",
            SelectedHeader = "Shown",
            AvailableItems = available,
            SelectedItems =
            [
                new DualListSelectorItem { Identifier = "id", Name = "Id", Description = "Always shown", IsLocked = true },
                new DualListSelectorItem { Identifier = "name", Name = "Name" },
                new DualListSelectorItem { Identifier = "date", Name = "Date" },
            ],
            Margin = new Thickness(0, 0, 12, 0),
        };

        if (look == AtcLook.Classic)
        {
            var styles = Selectors.DualListSelectorThemedTests.LoadDualListSelectorStylesWithTheme();
            selector.Resources.MergedDictionaries.Add(styles);
            selector.Style = (Style)styles["AtcApps.Styles.DualListSelector"];
        }

        selector.Loaded += static (sender, _) =>
        {
            // A picked row in each list, to show the selection.
            if (sender is DualListSelector { Template: { } template } loaded &&
                template.FindName("PART_SelectedListBox", loaded) is ListBox list &&
                list.Items.Count > 2)
            {
                list.SelectedIndex = 2;
            }
        };

        return selector;
    }

    private static SplashView Splash(string look)
    {
        var picture = new DrawingImage(new GeometryDrawing(
            new LinearGradientBrush(Color.FromRgb(0x1F, 0x4E, 0x79), Color.FromRgb(0x6B, 0xA5, 0x4A), 45),
            pen: null,
            new RectangleGeometry(new Rect(0, 0, 16, 9))));
        picture.Freeze();

        var view = new SplashView
        {
            Overline = "ATC",
            Title = "Atc app",
            Tagline = "Plan the layout",
            VersionText = "Version 1.0",
            Message = "Loading the modules",
            Percent = 40,
            Badge = look == "Minimal" ? null : "BETA",
            Footer = look == "Minimal" ? null : "Footer",
            Picture = picture,
            Margin = new Thickness(0, 0, 12, 12),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
        };
        view.SetResourceReference(FrameworkElement.StyleProperty, "AtcApps.Styles.SplashView." + look);
        return view;
    }

    private static StackPanel Row(params UIElement[] children)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal };

        foreach (var child in children)
        {
            if (child is FrameworkElement element)
            {
                element.VerticalAlignment = VerticalAlignment.Top;
            }

            row.Children.Add(child);
        }

        return row;
    }

    private static StackPanel Section(
        string title,
        UIElement content)
    {
        var section = new StackPanel { Margin = new Thickness(0, 0, 0, 16) };
        section.Children.Add(new TextBlock { Text = title, FontWeight = FontWeights.SemiBold, FontSize = 16, Margin = new Thickness(0, 0, 0, 8) });
        section.Children.Add(content);
        return section;
    }

    /// <summary>
    /// The gallery view and its two flyout hosts.
    /// </summary>
    /// <param name="View">The view to show.</param>
    /// <param name="RightHost">The host of the right-docked flyout.</param>
    /// <param name="CenterHost">The host of the centred flyout.</param>
    internal sealed record Gallery(
        FrameworkElement View,
        FlyoutHost RightHost,
        FlyoutHost CenterHost);
}