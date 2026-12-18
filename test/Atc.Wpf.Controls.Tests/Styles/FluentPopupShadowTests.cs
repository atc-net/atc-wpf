namespace Atc.Wpf.Controls.Tests.Styles;

/// <summary>
/// The drop-down of a split button and the flyout of a popover in the Fluent look draw their own soft shadow, as the
/// standard pop-ups of the look do: the pop-up's child leaves room around the surface for a layer behind it with a drop
/// shadow in the theme's <c>AtcApps.Colors.Fluent.FlyoutShadow</c>. The surfaces stay where they were: the split button's
/// drop-down at its bottom edge, and a popover where its placement puts it, flipped and right to left too.
/// </summary>
public sealed class FluentPopupShadowTests
{
    [StaFact]
    public void A_fluent_split_button_drop_down_draws_its_own_shadow()
    {
        var sut = new SplitButton { Content = "Save", DropdownContent = new TextBlock { Text = "More" } };
        using var host = FluentHost.Show(sut);
        sut.IsDropdownOpen = true;
        host.Settle();

        try
        {
            var popup = FluentHost.Part<Popup>(sut, "PART_Popup");
            Assert.True(popup.IsOpen);
            AssertShadow(host, sut, (FrameworkElement)popup.Child, FluentHost.Part<ClipBorder>(sut, "PopupBorder"));
            Assert.Equal(PopupCornerPreference.Default, Atc.Wpf.Theming.Helpers.PopupCornerHelper.GetPreference(popup));
        }
        finally
        {
            sut.IsDropdownOpen = false;
            host.Settle();
        }
    }

    [StaFact]
    public void A_fluent_popover_draws_its_own_shadow()
    {
        var sut = new Popover { Anchor = new Button { Content = "Open" }, PopoverContent = new TextBlock { Text = "Content" } };
        using var host = FluentHost.Show(sut);
        sut.IsOpen = true;
        host.Settle();

        try
        {
            var popup = FluentHost.Part<Popup>(sut, "PART_Popup");
            Assert.True(popup.IsOpen);
            AssertShadow(host, sut, (FrameworkElement)popup.Child, FluentHost.Part<ClipBorder>(sut, "PopoverBorder"));
            Assert.Equal(PopupCornerPreference.Default, Atc.Wpf.Theming.Helpers.PopupCornerHelper.GetPreference(popup));
        }
        finally
        {
            sut.IsOpen = false;
            host.Settle();
        }
    }

    [StaTheory]
    [InlineData(FlowDirection.LeftToRight)]
    [InlineData(FlowDirection.RightToLeft)]
    public void A_fluent_split_button_drop_down_starts_at_the_bottom_edge_of_the_button(
        FlowDirection flowDirection)
    {
        var sut = new SplitButton { Content = "Save", DropdownContent = new TextBlock { Text = "More" } };
        using var host = FluentHost.Show(sut, flowDirection: flowDirection);
        PutOnTheScreen(host, nearTheTop: true);
        sut.IsDropdownOpen = true;
        WaitForTheOpeningAnimation(host);

        try
        {
            var button = FluentHost.Part<ClipBorder>(sut, "OuterBorder");
            var surface = FluentHost.Part<ClipBorder>(sut, "PopupBorder");

            Assert.Equal(button.PointToScreen(default).X, surface.PointToScreen(default).X, tolerance: 1);
            Assert.Equal(button.PointToScreen(new Point(0, button.ActualHeight)).Y, surface.PointToScreen(default).Y, tolerance: 1);
        }
        finally
        {
            sut.IsDropdownOpen = false;
            host.Settle();
        }
    }

    [StaTheory]
    [InlineData(PopoverPlacement.BottomStart, FlowDirection.LeftToRight, false)]
    [InlineData(PopoverPlacement.BottomStart, FlowDirection.RightToLeft, false)]
    [InlineData(PopoverPlacement.Bottom, FlowDirection.LeftToRight, false)]
    [InlineData(PopoverPlacement.Top, FlowDirection.LeftToRight, false)]
    [InlineData(PopoverPlacement.Top, FlowDirection.LeftToRight, true)]
    [InlineData(PopoverPlacement.RightEnd, FlowDirection.LeftToRight, false)]
    public void A_fluent_popover_opens_where_its_placement_puts_it(
        PopoverPlacement placement,
        FlowDirection flowDirection,
        bool flips)
    {
        var anchor = new Button { Content = "Open", Width = 80 };
        var sut = new Popover
        {
            Anchor = anchor,
            Placement = placement,
            PopoverContent = new TextBlock { Text = "Content of the popover" },
            Margin = new Thickness(80, 200, 0, 0),
        };
        using var host = FluentHost.Show(sut, flowDirection: flowDirection);
        PutOnTheScreen(host, nearTheTop: true);

        if (flips)
        {
            // Too near the top of the screen for a popover above the anchor: it flips below.
            host.Window.Top = SystemParameters.WorkArea.Top - 190;
            host.Settle();
        }

        sut.IsOpen = true;
        WaitForTheOpeningAnimation(host);

        try
        {
            var surface = FluentHost.Part<ClipBorder>(sut, "PopoverBorder");

            // The placement is worked out in device pixels from the anchor's origin (its right edge right to left)
            // with a gap of 4, and puts the surface's left edge there.
            var origin = anchor.PointToScreen(default);
            var anchorSize = DeviceSize(anchor);
            var surfaceSize = DeviceSize(surface);
            var surfaceLeft = System.Math.Min(surface.PointToScreen(default).X, surface.PointToScreen(new Point(surface.ActualWidth, 0)).X);
            var surfaceTop = surface.PointToScreen(default).Y;
            const double gap = 4;

            var (x, y) = placement switch
            {
                PopoverPlacement.BottomStart => (0d, anchorSize.Height + gap),
                PopoverPlacement.Bottom => ((anchorSize.Width - surfaceSize.Width) / 2, anchorSize.Height + gap),
                PopoverPlacement.Top when flips => ((anchorSize.Width - surfaceSize.Width) / 2, anchorSize.Height + gap),
                PopoverPlacement.Top => ((anchorSize.Width - surfaceSize.Width) / 2, -surfaceSize.Height - gap),
                _ => (anchorSize.Width + gap, anchorSize.Height - surfaceSize.Height),
            };

            Assert.Equal(origin.X + x, surfaceLeft, tolerance: 1);
            Assert.Equal(origin.Y + y, surfaceTop, tolerance: 1);
        }
        finally
        {
            sut.IsOpen = false;
            host.Settle();
        }
    }

    [StaTheory]
    [InlineData("SplitButton")]
    [InlineData("Popover")]
    public void A_classic_drop_down_has_no_shadow_layer(string kind)
    {
        FrameworkElement sut = kind == "SplitButton"
            ? new SplitButton { Content = "Save", DropdownContent = new TextBlock { Text = "More" } }
            : new Popover { Anchor = new Button { Content = "Open" }, PopoverContent = new TextBlock { Text = "Content" } };
        using var host = FluentHost.Show(sut, AtcLook.Classic);

        var control = (Control)sut;
        control.ApplyTemplate();
        Assert.Null(control.Template.FindName("FlyoutShadow", control));
    }

    [StaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    [InlineData("HighContrast")]
    public void The_open_fluent_drop_downs_are_drawn_with_their_shadow(
        string theme)
    {
        var split = new SplitButton { Content = "Save", DropdownContent = new StackPanel { Children = { new TextBlock { Text = "Save as", Margin = new Thickness(12, 6, 12, 6) }, new TextBlock { Text = "Save all", Margin = new Thickness(12, 6, 12, 6) } } } };
        var popover = new Popover { Anchor = new Button { Content = "Open" }, PopoverContent = new TextBlock { Text = "The content of a popover" } };

        foreach (var (name, control) in new (string, Control)[] { ("SplitButton", split), ("Popover", popover) })
        {
            using var host = FluentHost.Show(control, baseColor: theme == "Dark" ? "Dark" : "Light");

            if (theme == "HighContrast")
            {
                FluentHost.UseHighContrast(host);
            }

            SetOpen(control, isOpen: true);
            WaitForTheOpeningAnimation(host);

            try
            {
                var popup = FluentHost.Part<Popup>(control, "PART_Popup");
                var path = SavePicture(host, (FrameworkElement)popup.Child, $"Popups.Fluent.{theme}.{name}");
                Assert.True(System.IO.File.Exists(path));

                if (theme == "HighContrast")
                {
                    Assert.Equal(0, FluentHost.BrushColor(FluentHost.Part<Border>(control, "FlyoutShadow").Background).A);
                }
            }
            finally
            {
                SetOpen(control, isOpen: false);
                host.Settle();
                ((Border)host.View).Child = null;
            }
        }
    }

    private static void SetOpen(
        Control control,
        bool isOpen)
    {
        if (control is SplitButton splitButton)
        {
            splitButton.IsDropdownOpen = isOpen;
        }
        else
        {
            ((Popover)control).IsOpen = isOpen;
        }
    }

    private static void AssertShadow(
        OffScreenHost host,
        Control owner,
        FrameworkElement shadowHost,
        FrameworkElement surface)
    {
        var margin = Assert.IsType<Thickness>(host.Window.TryFindResource("AtcApps.Fluent.Margin.FlyoutShadow"));
        Assert.Equal(margin, shadowHost.Margin);

        var shadow = FluentHost.Part<Border>(owner, "FlyoutShadow");
        var effect = Assert.IsType<System.Windows.Media.Effects.DropShadowEffect>(shadow.Effect);
        Assert.Equal(16, effect.BlurRadius);
        Assert.Equal(4, effect.ShadowDepth);
        Assert.Equal(270, effect.Direction);
        Assert.Equal(1, effect.Opacity);

        var shadowColor = FluentHost.Color(host, "AtcApps.Colors.Fluent.FlyoutShadow");
        Assert.True(FluentHost.SameColor(shadowColor, effect.Color), $"The effect's color {effect.Color}, the theme's {shadowColor}");
        Assert.Equal(shadowColor, FluentHost.BrushColor(shadow.Background));
        Assert.False(shadow.IsHitTestVisible);

        // Under the surface's opaque inside, within its see-through frame.
        var frame = Assert.IsType<Thickness>(host.Window.TryFindResource("AtcApps.Fluent.Thickness.Border"));
        var inside = Bounds(surface, shadowHost);
        inside = new Rect(inside.X + frame.Left, inside.Y + frame.Top, inside.Width - frame.Left - frame.Right, inside.Height - frame.Top - frame.Bottom);
        Assert.Equal(inside, Bounds(shadow, shadowHost));
        Assert.Null(surface.Effect);
    }

    /// <summary>
    /// Waits until a pop-up's opening animation (a fade) has ended, so the surface is where it stays.
    /// </summary>
    private static void WaitForTheOpeningAnimation(OffScreenHost host)
    {
        DispatcherPump.For(TimeSpan.FromMilliseconds(500));
        host.Settle();
    }

    private static void PutOnTheScreen(
        OffScreenHost host,
        bool nearTheTop)
    {
        var work = SystemParameters.WorkArea;
        host.Window.Left = work.Left + 100;
        host.Window.Top = nearTheTop ? work.Top + 100 : work.Bottom - 200;
        host.Settle();
    }

    private static Size DeviceSize(FrameworkElement element)
    {
        var dpi = VisualTreeHelper.GetDpi(element);
        return new Size(element.ActualWidth * dpi.DpiScaleX, element.ActualHeight * dpi.DpiScaleY);
    }

    private static Rect Bounds(
        FrameworkElement element,
        Visual ancestor)
        => element.TransformToAncestor(ancestor).TransformBounds(new Rect(element.RenderSize));

    /// <summary>
    /// Saves the pop-up's whole window (the room for the shadow too) on the window's background, as it shows on the
    /// screen, as <c>FluentLook/{name}.png</c> beside the test assembly.
    /// </summary>
    private static string SavePicture(
        OffScreenHost host,
        FrameworkElement child,
        string name)
    {
        Visual root = child;

        while (VisualTreeHelper.GetParent(root) is Visual parent)
        {
            root = parent;
        }

        var element = (FrameworkElement)root;
        var dpi = VisualTreeHelper.GetDpi(element);
        var width = (int)System.Math.Ceiling(element.ActualWidth * dpi.DpiScaleX);
        var height = (int)System.Math.Ceiling(element.ActualHeight * dpi.DpiScaleY);

        var popupPicture = new RenderTargetBitmap(width, height, dpi.PixelsPerInchX, dpi.PixelsPerInchY, PixelFormats.Pbgra32);
        popupPicture.Render(element);

        var drawing = new DrawingVisual();
        using (var context = drawing.RenderOpen())
        {
            var bounds = new Rect(0, 0, element.ActualWidth, element.ActualHeight);
            var backgroundBounds = new Rect(0, 0, width / dpi.DpiScaleX, height / dpi.DpiScaleY);
            context.DrawRectangle((Brush)host.Window.FindResource("AtcApps.Brushes.ThemeBackground"), null, backgroundBounds);
            context.DrawImage(popupPicture, bounds);
        }

        var picture = new RenderTargetBitmap(width, height, dpi.PixelsPerInchX, dpi.PixelsPerInchY, PixelFormats.Pbgra32);
        picture.Render(drawing);

        var path = System.IO.Path.Combine(AppContext.BaseDirectory, "FluentLook", name + ".png");
        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path)!);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(picture));
        using var stream = System.IO.File.Create(path);
        encoder.Save(stream);
        return path;
    }
}