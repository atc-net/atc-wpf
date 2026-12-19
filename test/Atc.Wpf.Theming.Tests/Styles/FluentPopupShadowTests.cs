namespace Atc.Wpf.Theming.Tests.Styles;

/// <summary>
/// The pop-ups of the Fluent look draw their own soft shadow: a WPF pop-up that can show a shadow is a layered window,
/// which Windows neither rounds nor shades. The pop-up's child leaves room around the surface
/// (<c>AtcApps.Fluent.Margin.FlyoutShadow</c>) for a layer behind it with a drop shadow in the theme's
/// <c>AtcApps.Colors.Fluent.FlyoutShadow</c>; WPF places the child's inner edge, so the surface lines up with its target
/// as before, flipped and right to left too. In high contrast the shadow is gone and the opaque frame stays.
/// </summary>
public sealed class FluentPopupShadowTests
{
    public static TheoryData<string> PopupKinds => new()
    {
        "ComboBox",
        "DatePicker",
        "MenuBar",
        "Submenu",
        "ToolBarOverflow",
        "ContextMenu",
        "ToolTip",
    };

    [StaTheory]
    [MemberData(nameof(PopupKinds))]
    public void An_open_fluent_popup_draws_its_own_shadow_around_its_surface(
        string kind)
    {
        using var capture = BindingTraceCapture.Start();
        using var opened = OpenedPopup.Open(kind, AtcLook.Fluent, "Light");
        var host = opened.Host;

        var margin = Assert.IsType<Thickness>(host.Window.TryFindResource("AtcApps.Fluent.Margin.FlyoutShadow"));
        Assert.True(margin.Left > 0 && margin.Top > 0 && margin.Right > 0 && margin.Bottom > 0, $"The room for the shadow: {margin}");
        Assert.Equal(margin, opened.ShadowHost.Margin);

        var shadow = opened.Shadow;
        Assert.NotNull(shadow);
        var effect = Assert.IsType<System.Windows.Media.Effects.DropShadowEffect>(shadow.Effect);
        Assert.Equal(16, effect.BlurRadius);
        Assert.Equal(4, effect.ShadowDepth);
        Assert.Equal(270, effect.Direction);
        Assert.Equal(1, effect.Opacity);

        // DropShadowEffect leaves out the alpha of its color: the strength is the layer's fill, from the theme.
        var shadowColor = Assert.IsType<Color>(host.Window.TryFindResource("AtcApps.Colors.Fluent.FlyoutShadow"));
        Assert.Equal(Color.FromRgb(shadowColor.R, shadowColor.G, shadowColor.B), Color.FromRgb(effect.Color.R, effect.Color.G, effect.Color.B));
        Assert.Equal(shadowColor, BrushColor(shadow.Background));
        Assert.False(shadow.IsHitTestVisible);

        // The layer lies under the surface's opaque inside, within its see-through frame, so the frame is not darkened
        // by the layer's own fill; the surface keeps its text out of the effect.
        var frame = Assert.IsType<Thickness>(host.Window.TryFindResource("AtcApps.Fluent.Thickness.Border"));
        Assert.Equal(Inside(Bounds(opened.Surface, opened.ShadowHost), frame), Bounds(shadow, opened.ShadowHost));
        Assert.Null(opened.Surface.Effect);
        Assert.Equal(PopupCornerPreference.Default, PopupCornerHelper.GetPreference(opened.CornerOwner));

        capture.ThrowIfAny();
    }

    [StaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void The_shadow_follows_the_theme(string baseColor)
    {
        using var opened = OpenedPopup.Open("ContextMenu", AtcLook.Fluent, "Light");

        if (baseColor == "Dark")
        {
            FluentGallery.UseTheme(opened.Host, "Dark");
        }

        var shadowColor = (Color)opened.Host.Window.FindResource("AtcApps.Colors.Fluent.FlyoutShadow");
        Assert.Equal(shadowColor, BrushColor(opened.Shadow!.Background));
    }

    [StaTheory]
    [MemberData(nameof(PopupKinds))]
    public void In_high_contrast_a_fluent_popup_has_no_shadow_and_keeps_its_opaque_frame(
        string kind)
    {
        using var opened = OpenedPopup.Open(kind, AtcLook.Fluent, "HighContrast");

        Assert.Equal(0, BrushColor(opened.Shadow!.Background).A);

        var frame = opened.Frame;
        Assert.Equal(255, frame.A);
        Assert.False(SameColor(frame, (Color)opened.Host.Window.FindResource("AtcApps.Colors.ThemeBackground")), "The frame shows on the window color");
    }

    [StaTheory]
    [InlineData("ComboBox")]
    [InlineData("DatePicker")]
    [InlineData("MenuBar")]
    [InlineData("Submenu")]
    [InlineData("ContextMenu")]
    [InlineData("ToolTip")]
    public void A_classic_popup_has_no_room_for_a_shadow_of_its_own(string kind)
    {
        using var opened = OpenedPopup.Open(kind, AtcLook.Classic, "Light");

        Assert.Equal(default, opened.ShadowHost.Margin);
        Assert.Null(opened.Shadow);
    }

    [StaTheory]
    [InlineData(FlowDirection.LeftToRight, false)]
    [InlineData(FlowDirection.RightToLeft, false)]
    [InlineData(FlowDirection.LeftToRight, true)]
    public void A_fluent_combo_box_drop_down_starts_at_the_combo_box_edge(
        FlowDirection flowDirection,
        bool nearTheScreenBottom)
    {
        using var opened = OpenedPopup.Open("ComboBox", AtcLook.Fluent, "Light", flowDirection, nearTheScreenBottom ? OnScreen.NearTheBottom : OnScreen.NearTheTop);
        var comboBox = (ComboBox)opened.Target;
        var surface = opened.Surface;

        // The start edge (the right one right to left): PointToScreen of a mirrored element's origin.
        Assert.Equal(comboBox.PointToScreen(default).X, surface.PointToScreen(default).X, tolerance: 1);
        Assert.True(surface.ActualWidth >= comboBox.ActualWidth - 0.5, $"The drop-down is {surface.ActualWidth} wide, the combo box {comboBox.ActualWidth}");

        if (nearTheScreenBottom)
        {
            // Flipped above the combo box: the surface ends where the combo box starts.
            Assert.Equal(comboBox.PointToScreen(default).Y, surface.PointToScreen(new Point(0, surface.ActualHeight)).Y, tolerance: 1);
        }
        else
        {
            Assert.Equal(comboBox.PointToScreen(new Point(0, comboBox.ActualHeight)).Y, surface.PointToScreen(default).Y, tolerance: 1);
        }
    }

    [StaTheory]
    [InlineData("ContextMenu", FlowDirection.LeftToRight)]
    [InlineData("ContextMenu", FlowDirection.RightToLeft)]
    [InlineData("ToolTip", FlowDirection.LeftToRight)]
    [InlineData("ToolTip", FlowDirection.RightToLeft)]
    public void A_fluent_context_menu_and_tooltip_open_where_they_did(
        string kind,
        FlowDirection flowDirection)
    {
        // Placed below the target, as by the pointer: WPF lines up the same edge of the menu for both placements.
        using var opened = OpenedPopup.Open(kind, AtcLook.Fluent, "Light", flowDirection, OnScreen.NearTheTop, PlacementMode.Bottom);
        var target = opened.Target;

        var expected = target.PointToScreen(new Point(0, target.ActualHeight));
        var actual = opened.Surface.PointToScreen(default);
        Assert.Equal(expected.X, actual.X, tolerance: 1);
        Assert.Equal(expected.Y, actual.Y, tolerance: 1);
    }

    [StaFact]
    public void A_fluent_menu_bar_drop_down_keeps_its_gap_and_a_submenu_its_place()
    {
        using var bar = OpenedPopup.Open("MenuBar", AtcLook.Fluent, "Light", FlowDirection.LeftToRight, OnScreen.NearTheTop);
        var item = (MenuItem)bar.Target;
        var root = Part<Border>(item, "templateRoot");

        Assert.Equal(root.PointToScreen(default).X, bar.Surface.PointToScreen(default).X, tolerance: 1);
        Assert.Equal(root.PointToScreen(new Point(0, root.ActualHeight)).Y + (4 * Scale(root)), bar.Surface.PointToScreen(default).Y, tolerance: 1);
    }

    [StaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    [InlineData("HighContrast")]
    public void The_open_fluent_popups_are_drawn_with_their_shadow(string theme)
    {
        foreach (var kind in PopupKinds.Select(x => x.Data))
        {
            using var opened = OpenedPopup.Open(kind, AtcLook.Fluent, theme);
            var path = opened.SavePicture($"Popups.Fluent.{theme}.{kind}");
            Assert.True(System.IO.File.Exists(path));
        }
    }

    private static Rect Bounds(
        FrameworkElement element,
        Visual ancestor)
        => element.TransformToAncestor(ancestor).TransformBounds(new Rect(element.RenderSize));

    private static Rect Inside(
        Rect bounds,
        Thickness frame)
        => new(
            bounds.X + frame.Left,
            bounds.Y + frame.Top,
            bounds.Width - frame.Left - frame.Right,
            bounds.Height - frame.Top - frame.Bottom);

    private static double Scale(Visual visual)
        => VisualTreeHelper.GetDpi(visual).DpiScaleY;

    private static T Part<T>(
        Control control,
        string name)
        where T : class
    {
        control.ApplyTemplate();
        return Assert.IsType<T>(control.Template.FindName(name, control), exactMatch: false);
    }

    private static Color BrushColor(Brush? brush)
        => Assert.IsType<SolidColorBrush>(brush, exactMatch: false).Color;

    private static bool SameColor(
        Color color,
        Color other)
        => color.R == other.R && color.G == other.G && color.B == other.B;

    private enum OnScreen
    {
        No,
        NearTheTop,
        NearTheBottom,
    }

    /// <summary>
    /// A pop-up of one kind, open in a host window: the element that leaves room for the shadow (the pop-up's child,
    /// or the context menu or tooltip itself), the surface, the shadow layer and the target.
    /// </summary>
    private sealed class OpenedPopup : IDisposable
    {
        private readonly Action close;

        private OpenedPopup(
            OffScreenHost host,
            FrameworkElement target,
            FrameworkElement shadowHost,
            FrameworkElement surface,
            Border? shadow,
            DependencyObject cornerOwner,
            Brush? frame,
            Action close)
        {
            Host = host;
            Target = target;
            ShadowHost = shadowHost;
            Surface = surface;
            Shadow = shadow;
            CornerOwner = cornerOwner;
            FrameBrush = frame;
            this.close = close;
        }

        public OffScreenHost Host { get; }

        public FrameworkElement Target { get; }

        public FrameworkElement ShadowHost { get; }

        public FrameworkElement Surface { get; }

        public Border? Shadow { get; }

        public DependencyObject CornerOwner { get; }

        public Color Frame => BrushColor(FrameBrush);

        private Brush? FrameBrush { get; }

        public static OpenedPopup Open(
            string kind,
            AtcLook look,
            string theme,
            FlowDirection flowDirection = FlowDirection.LeftToRight,
            OnScreen onScreen = OnScreen.No,
            PlacementMode? placement = null)
        {
            var target = CreateTarget(kind);
            var view = kind is "MenuBar" or "Submenu"
                ? new Menu { Items = { target } }
                : target;

            if (kind == "ToolBarOverflow")
            {
                view = new ToolBarTray { ToolBars = { (ToolBar)target } };
            }

            view.HorizontalAlignment = HorizontalAlignment.Left;
            view.VerticalAlignment = VerticalAlignment.Top;
            view.Margin = new Thickness(40);

            var host = OffScreenHost.Show(
                view,
                new OffScreenHostOptions
                {
                    Look = look,
                    ThemeBaseColor = theme == "Dark" ? "Dark" : "Light",
                    FlowDirection = flowDirection,
                    Width = 400,
                    Height = 300,
                });

            if (theme == "HighContrast")
            {
                var highContrast = RuntimeThemeGenerator.Current.GenerateRuntimeLibraryTheme(
                    "Light",
                    Colors.Orange,
                    isHighContrast: true,
                    new AtcAppsLibraryThemeProvider(registerAtThemeManager: false));
                host.Window.Resources.MergedDictionaries.Add(highContrast!.Resources);
                host.Settle();
            }

            if (onScreen != OnScreen.No)
            {
                var work = SystemParameters.WorkArea;
                host.Window.Left = work.Left + 100;
                host.Window.Top = onScreen == OnScreen.NearTheTop ? work.Top + 100 : work.Bottom - 120;
                host.Settle();
            }

            try
            {
                var opened = OpenIn(kind, host, target, placement);

                if (onScreen != OnScreen.No)
                {
                    opened.WaitForTheOpeningAnimation();
                }

                return opened;
            }
            catch
            {
                host.Dispose();
                throw;
            }
        }

        /// <summary>
        /// Waits until a pop-up's opening animation (a slide or a fade) has ended, so the surface is where it stays.
        /// </summary>
        public void WaitForTheOpeningAnimation()
        {
            DispatcherPump.For(TimeSpan.FromMilliseconds(500));
            Host.Settle();
        }

        public string SavePicture(string name)
        {
            WaitForTheOpeningAnimation();

            // The pop-up's whole window (the room for the shadow too) on the window's background, as it shows on the
            // screen, at the pop-up's own size and DPI.
            var root = (FrameworkElement)Root(ShadowHost);
            var dpi = VisualTreeHelper.GetDpi(root);
            var width = (int)System.Math.Ceiling(root.ActualWidth * dpi.DpiScaleX);
            var height = (int)System.Math.Ceiling(root.ActualHeight * dpi.DpiScaleY);

            var popupPicture = new RenderTargetBitmap(width, height, dpi.PixelsPerInchX, dpi.PixelsPerInchY, PixelFormats.Pbgra32);
            popupPicture.Render(root);

            var drawing = new DrawingVisual();
            using (var context = drawing.RenderOpen())
            {
                var background = (Brush)Host.Window.FindResource("AtcApps.Brushes.ThemeBackground");
                context.DrawRectangle(background, null, new Rect(0, 0, width / dpi.DpiScaleX, height / dpi.DpiScaleY));
                context.DrawImage(popupPicture, new Rect(0, 0, root.ActualWidth, root.ActualHeight));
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

        public void Dispose()
        {
            close();
            Host.Settle();
            Host.Dispose();
        }

        private static FrameworkElement CreateTarget(string kind)
            => kind switch
            {
                "ComboBox" => new ComboBox { Width = 160, ItemsSource = Enumerable.Range(1, 12).Select(i => "Item " + i.ToString(CultureInfo.InvariantCulture)).ToList() },
                "DatePicker" => new DatePicker { Width = 200, SelectedDate = new DateTime(2026, 12, 18, 0, 0, 0, DateTimeKind.Local) },
                "MenuBar" => new MenuItem { Header = "File", Items = { new MenuItem { Header = "Open" }, new MenuItem { Header = "Save" } } },
                "Submenu" => new MenuItem { Header = "File", Items = { new MenuItem { Header = "Recent", Items = { new MenuItem { Header = "One" }, new MenuItem { Header = "Two" } } } } },
                "ToolBarOverflow" => CreateToolBar(),
                _ => new Border { Width = 120, Height = 40, Background = Brushes.Transparent },
            };

        private static ToolBar CreateToolBar()
        {
            var toolBar = new ToolBar { Width = 120 };

            for (var i = 1; i <= 6; i++)
            {
                toolBar.Items.Add(new Button { Content = "Tool " + i.ToString(CultureInfo.InvariantCulture) });
            }

            return toolBar;
        }

        private static OpenedPopup OpenIn(
            string kind,
            OffScreenHost host,
            FrameworkElement target,
            PlacementMode? placement)
        {
            switch (kind)
            {
                case "ComboBox":
                {
                    var comboBox = (ComboBox)target;
                    comboBox.IsDropDownOpen = true;
                    host.Settle();
                    return FromPopup(host, comboBox, comboBox, "PART_Popup", "PopupBorder", () => comboBox.IsDropDownOpen = false);
                }

                case "DatePicker":
                {
                    var datePicker = (DatePicker)target;
                    datePicker.IsDropDownOpen = true;
                    host.Settle();
                    var popup = Part<Popup>(datePicker, "PART_Popup");
                    Assert.True(popup.IsOpen);

                    // The date picker makes the calendar the pop-up's child; its calendar item draws the surface.
                    var calendar = Assert.IsType<System.Windows.Controls.Calendar>(popup.Child);
                    var calendarItem = Part<CalendarItem>(calendar, "PART_CalendarItem");
                    return new OpenedPopup(host, datePicker, calendar, calendarItem, FindShadow(calendar), popup, calendarItem.BorderBrush, () => datePicker.IsDropDownOpen = false);
                }

                case "MenuBar":
                case "Submenu":
                {
                    var file = (MenuItem)target;
                    file.IsSubmenuOpen = true;
                    host.Settle();
                    var header = file;

                    if (kind == "Submenu")
                    {
                        header = (MenuItem)file.Items[0];
                        header.IsSubmenuOpen = true;
                        host.Settle();
                    }

                    var opened = header;
                    return FromPopup(host, header, header, "PART_Popup", "SubMenuBorder", () =>
                    {
                        opened.IsSubmenuOpen = false;
                        file.IsSubmenuOpen = false;
                    });
                }

                case "ToolBarOverflow":
                {
                    var toolBar = (ToolBar)target;
                    Assert.True(toolBar.HasOverflowItems);
                    toolBar.IsOverflowOpen = true;
                    host.Settle();
                    return FromPopup(host, toolBar, toolBar, "OverflowPopup", "OverflowBorder", () => toolBar.IsOverflowOpen = false);
                }

                case "ContextMenu":
                {
                    var contextMenu = new ContextMenu { Items = { new MenuItem { Header = "Cut" }, new MenuItem { Header = "Copy" }, new MenuItem { Header = "Paste" } } };
                    target.ContextMenu = contextMenu;
                    contextMenu.PlacementTarget = target;

                    if (placement is { } mode)
                    {
                        contextMenu.Placement = mode;
                    }

                    contextMenu.IsOpen = true;
                    host.Settle();
                    Assert.True(contextMenu.IsOpen);

                    // A context menu is its pop-up's child.
                    var surface = Find(contextMenu, "Border") ?? contextMenu;
                    return new OpenedPopup(host, target, contextMenu, surface, FindShadow(contextMenu), contextMenu, FrameOf(surface), () => contextMenu.IsOpen = false);
                }

                default:
                {
                    var toolTip = new ToolTip { Content = "A tip with some text" };
                    target.ToolTip = toolTip;
                    toolTip.PlacementTarget = target;

                    if (placement is { } mode)
                    {
                        toolTip.Placement = mode;
                    }

                    toolTip.IsOpen = true;
                    host.Settle();
                    Assert.True(toolTip.IsOpen);

                    // A tooltip is its pop-up's child.
                    var surface = Find(toolTip, "Border") ?? toolTip;
                    return new OpenedPopup(host, target, toolTip, surface, FindShadow(toolTip), toolTip, FrameOf(surface), () => toolTip.IsOpen = false);
                }
            }
        }

        private static OpenedPopup FromPopup(
            OffScreenHost host,
            FrameworkElement target,
            Control owner,
            string popupName,
            string surfaceName,
            Action close)
        {
            var popup = Part<Popup>(owner, popupName);
            Assert.True(popup.IsOpen);
            var shadowHost = (FrameworkElement)popup.Child;
            var surface = Find(owner, surfaceName) ?? shadowHost;
            return new OpenedPopup(host, target, shadowHost, surface, FindShadow(owner), popup, FrameOf(surface), close);
        }

        private static FrameworkElement? Find(
            Control control,
            string name)
        {
            control.ApplyTemplate();
            return control.Template.FindName(name, control) as FrameworkElement;
        }

        private static Brush? FrameOf(FrameworkElement surface)
            => surface switch
            {
                Border border => border.BorderBrush,
                ClipBorder clipBorder => clipBorder.BorderBrush,
                Control control => control.BorderBrush,
                _ => null,
            };

        private static Border? FindShadow(Control control)
        {
            control.ApplyTemplate();
            return control.Template.FindName("FlyoutShadow", control) as Border;
        }

        private static Visual Root(Visual visual)
        {
            var current = visual;

            while (VisualTreeHelper.GetParent(current) is Visual parent)
            {
                current = parent;
            }

            return current;
        }
    }
}