namespace Atc.Wpf.Controls.Tests.TestSupport;

/// <summary>
/// A view with Atc's own controls that have a Fluent look, in their states, to draw in each look and theme.
/// </summary>
internal static class FluentControlsGallery
{
    /// <summary>
    /// Makes the gallery view.
    /// </summary>
    public static FrameworkElement Create()
    {
        var panel = new WrapPanel { Width = 1280, Margin = new Thickness(12) };

        panel.Children.Add(Section(
            "Number boxes",
            new NumericBox { Value = 12.5 },
            Focused(new NumericBox { Value = 7 }),
            new IntegerBox { Value = 42, Minimum = 0, Maximum = 42 },
            new DecimalBox { Value = 3.14 },
            new CurrencyBox { Value = 99.95 },
            new NumericBox { Value = 5, PrefixText = "≈", SuffixText = "mm" },
            ClearButton(new NumericBox { Value = 8 }),
            new NumericBox { Value = 5, IsReadOnly = true },
            new NumericBox { Value = 5, IsEnabled = false },
            new NumericBox { Value = 5, ButtonsAlignment = ButtonsAlignmentType.Left },
            Invalid(new NumericBox())));

        panel.Children.Add(Section(
            "Toggle switches",
            new ToggleSwitch { OffContent = "Off", OnContent = "On" },
            new ToggleSwitch { OffContent = "Off", OnContent = "On", IsOn = true },
            Pressed(new ToggleSwitch { OffContent = "Pressed", OnContent = "Pressed" }),
            new ToggleSwitch { OffContent = "Disabled", OnContent = "Disabled", IsEnabled = false },
            new ToggleSwitch { OffContent = "Disabled", OnContent = "Disabled on", IsOn = true, IsEnabled = false },
            new ToggleSwitch { Header = "Header", OffContent = "Content first", OnContent = "Content first", ContentDirection = FlowDirection.LeftToRight }));

        panel.Children.Add(Section(
            "Range sliders",
            new RangeSlider { Width = 200, RangeStart = 25, RangeEnd = 75 },
            new RangeSlider { Width = 200, RangeStart = 25, RangeEnd = 75, TickPlacement = TickPlacement.BottomRight, TickFrequency = 10 },
            new RangeSlider { Width = 200, RangeStart = 25, RangeEnd = 75, IsEnabled = false },
            new RangeSlider { Height = 120, RangeStart = 25, RangeEnd = 75, Orientation = Orientation.Vertical, HorizontalAlignment = HorizontalAlignment.Left },
            new Rating { Value = 3 },
            new Rating { Value = 3, IsEnabled = false }));

        panel.Children.Add(Section(
            "Icon buttons",
            Row(
                new IconButton { Kind = IconButtonKind.Save },
                new IconButton { Kind = IconButtonKind.Save, ShowLabel = false },
                new IconButton { Kind = IconButtonKind.Delete, Appearance = IconButtonAppearance.Subtle, ShowLabel = false },
                new IconButton { Kind = IconButtonKind.Delete, Appearance = IconButtonAppearance.Subtle, ShowLabel = false, Shape = IconButtonShape.Circle }),
            Row(
                new IconButton { Kind = IconButtonKind.Open, Appearance = IconButtonAppearance.Outlined },
                new IconButton { Kind = IconButtonKind.Add, Appearance = IconButtonAppearance.Filled },
                new IconButton { Kind = IconButtonKind.Edit, Appearance = IconButtonAppearance.Outlined, IsEnabled = false },
                new IconButton { Kind = IconButtonKind.Add, Appearance = IconButtonAppearance.Filled, IsEnabled = false, ShowLabel = false }),
            Row(
                new IconButton { Kind = IconButtonKind.Delete, ColorMode = IconColorMode.Colored, Appearance = IconButtonAppearance.Outlined },
                new IconButton { Kind = IconButtonKind.Delete, ColorMode = IconColorMode.Colored, IsEnabled = false, ShowLabel = false },
                new IconButton { Kind = IconButtonKind.Save, Badge = 3, ShowLabel = false },
                new IconButton { Kind = IconButtonKind.Save, IsBusy = true, ShowLabel = false },
                new IconButton { Kind = IconButtonKind.Open, LabelPlacement = IconLabelPlacement.Bottom })));

        panel.Children.Add(Section(
            "Icon toggle buttons",
            Row(
                new IconToggleButton { Kind = IconToggleKind.Lock },
                new IconToggleButton { Kind = IconToggleKind.Lock, IsChecked = true },
                new IconToggleButton { Kind = IconToggleKind.Visibility, HighlightWhenOn = true, IsChecked = true },
                new IconToggleButton { Kind = IconToggleKind.Visibility, HighlightWhenOn = true }),
            Row(
                new IconToggleButton { Kind = IconToggleKind.Lock, ColorMode = IconColorMode.Colored, IsChecked = true },
                new IconToggleButton { Kind = IconToggleKind.Visibility, ColorMode = IconColorMode.Colored, HighlightWhenOn = true, IsChecked = true },
                new IconToggleButton { Kind = IconToggleKind.Lock, HighlightWhenOn = true, IsChecked = true, IsEnabled = false },
                new IconToggleButton { Kind = IconToggleKind.Lock, Appearance = IconButtonAppearance.Outlined, IsEnabled = false })));

        panel.Children.Add(Section(
            "Split and image buttons",
            new SplitButton { Content = "Split button", DropdownContent = new TextBlock { Text = "More" } },
            new SplitButton { Content = "Disabled", IsEnabled = false },
            new ImageButton { Content = "Image button" },
            new ImageButton { Content = "Default", IsDefault = true },
            new ImageButton { Content = "Disabled", IsEnabled = false },
            WithStyle(new ImageButton { Content = "Small" }, "AtcApps.Styles.ImageButton.Small"),
            WithStyle(new ImageButton { Content = "Large" }, "AtcApps.Styles.ImageButton.Large"),
            WithStyle(new ImageButton { Content = "Primary" }, "ImageButtonPrimary"),
            WithStyle(new ImageButton { Content = "Danger outline" }, "ImageButtonDanger.Outline"),
            WithStyle(new ImageButton { Content = "Chromeless" }, "AtcApps.Styles.ImageButton.Chromeless")));

        // Its own adorner layer, so a picture of the view has the validation error templates in it; and the theme's
        // text color, which an app's NiceWindow gives its content.
        var root = new AdornerDecorator { Child = panel };
        root.SetResourceReference(TextElement.ForegroundProperty, "AtcApps.Brushes.ThemeForeground");
        return root;
    }

    /// <summary>
    /// Makes the second page of the gallery: the data display controls (alerts, chips, segmented rows, steppers, cards,
    /// the carousel, breadcrumbs, badges, dividers, timelines and the empty state message).
    /// </summary>
    /// <remarks>
    /// An open <see cref="Popover"/> is a window of its own, so it is not in the picture of the view.
    /// </remarks>
    public static FrameworkElement CreateDataDisplay()
    {
        var panel = new WrapPanel { Width = 1280, Margin = new Thickness(12) };

        panel.Children.Add(Section(
            "Alerts",
            Sized(new Alert { Severity = AlertSeverity.Info, Content = "Info: the update is ready." }),
            Sized(new Alert { Severity = AlertSeverity.Success, Content = "Success: the file was saved.", IsDismissible = true }),
            Sized(new Alert { Severity = AlertSeverity.Warning, Content = "Warning: the disk is almost full." }),
            Sized(new Alert { Severity = AlertSeverity.Error, Content = "Error: the camera is not connected.", IsDismissible = true }),
            Sized(new Alert { Severity = AlertSeverity.Info, Variant = AlertVariant.Outlined, Content = "Outlined" }),
            Sized(new Alert { Severity = AlertSeverity.Error, Variant = AlertVariant.Text, Content = "Text" }),
            Sized(new Alert { Severity = AlertSeverity.Success, IsDense = true, Content = "Dense" }),
            Sized(new Alert { Severity = AlertSeverity.Warning, Content = "Disabled", IsEnabled = false })));

        panel.Children.Add(Section(
            "Chips",
            Row(
                new Chip { Content = "Chip" },
                new Chip { Content = "Selected", Variant = ChipVariant.Filter, IsSelected = true },
                new Chip { Content = "Removable", Variant = ChipVariant.Input }),
            Row(
                new Chip { Content = "Small", Size = ChipSize.Small },
                new Chip { Content = "Large", Size = ChipSize.Large, IsSelected = true },
                new Chip { Content = "Disabled", IsEnabled = false })));

        panel.Children.Add(Section(
            "Segmented rows",
            Segments(new Segmented(), 1),
            Segments(new Segmented { IsJoined = false }, 0),
            Segments(new Segmented { Size = SegmentedSize.Small, EqualSegmentWidth = false }, 2),
            Segments(new Segmented { IsEnabled = false }, 1),
            Segments(new Segmented { Orientation = Orientation.Vertical, Width = 120 }, 1)));

        panel.Children.Add(Section(
            "Steppers",
            Steps(new Stepper { ActiveStepIndex = 1, Width = 360 }, errorAt: -1),
            Steps(new Stepper { ActiveStepIndex = 1, Width = 360 }, errorAt: 2),
            Steps(new Stepper { ActiveStepIndex = 1, Width = 360, IsEnabled = false }, errorAt: -1),
            Steps(new Stepper { ActiveStepIndex = 2, Orientation = Orientation.Vertical, Width = 200 }, errorAt: -1)));

        panel.Children.Add(Section(
            "Cards",
            new Card { Header = "Expanded card", Content = "The content of the card.", Footer = "Footer", IsExpandable = true, Width = 240 },
            new Card { Header = "Folded card", Content = "Hidden", IsExpandable = true, IsExpanded = false, ExpanderButtonLocation = ExpanderButtonLocation.Right, Width = 240 },
            new Card { Header = "Flat card", Content = "Elevation 0", Elevation = 0, Width = 240 },
            new Card { Content = "A card without a header", Width = 240 },
            new Card { Header = "Disabled card", Content = "Disabled", IsEnabled = false, Width = 240 }));

        panel.Children.Add(Section(
            "Carousel, breadcrumbs and badges",
            Slides(new Carousel { Width = 320, Height = 140 }),
            Slides(new Carousel { Width = 320, Height = 140, AutoPlay = true, IndicatorPosition = IndicatorPosition.Top }),
            Crumbs(new Breadcrumb(), "Home", "Products", "Laptops"),
            Crumbs(new Breadcrumb { OverflowMode = BreadcrumbOverflowMode.Collapsed, MaxVisibleItems = 2 }, "Root", "A", "B", "C", "D"),
            Crumbs(new Breadcrumb { Separator = "|" }, "Own", "Separator"),
            Row(
                new Badge { Content = Box(), BadgeContent = 5, Margin = new Thickness(0, 0, 12, 0) },
                new Badge { Content = Box(), BadgeContent = 120, BadgeMaxValue = 99 },
                new Badge { Content = Box(), IsDot = true })));

        panel.Children.Add(Section(
            "Dividers, timelines and empty states",
            new Divider { Content = "Section", Width = 300 },
            new Divider { Width = 300 },
            Events(new Timeline { Width = 300 }),
            new EmptyStateMessage
            {
                Icon = Geometry.Parse("M4,7 L9,7 L11,5 L20,5 L20,19 L4,19 Z M9,12 L15,12"),
                Title = "No cameras yet",
                Description = "Add a camera to see it here.",
                CommandText = "Add camera",
                Command = ApplicationCommands.New,
            }));

        // The theme's text color, which an app's NiceWindow gives its content.
        var root = new AdornerDecorator { Child = panel };
        root.SetResourceReference(TextElement.ForegroundProperty, "AtcApps.Brushes.ThemeForeground");

        // The empty state's button is enabled, as in an app that handles its command.
        root.CommandBindings.Add(new CommandBinding(ApplicationCommands.New, (_, _) => { }, (_, e) => e.CanExecute = true));
        return root;
    }

    /// <summary>
    /// Makes the third page of the gallery: the navigation, layout, selector and progress controls (a navigation view
    /// with a selected, a disabled and an open parent item, group box expanders, a card selector, a dock panel with two
    /// tab groups, a busy overlay, skeletons and an overlay).
    /// </summary>
    public static FrameworkElement CreateNavigationAndProgress()
    {
        var panel = new WrapPanel { Width = 1280, Margin = new Thickness(12) };

        panel.Children.Add(Section("Navigation view", Navigation()));

        panel.Children.Add(Section(
            "Group box expanders",
            new GroupBoxExpander { Header = "Open", Content = "The content of the group.", Width = 240 },
            new GroupBoxExpander { Header = "Folded", Content = "Hidden", IsExpanded = false, Width = 240 },
            new GroupBoxExpander { Header = "Chevron on the right", Content = "Content", ExpanderButtonLocation = ExpanderButtonLocation.Right, Width = 240 },
            new GroupBoxExpander { Header = "Disabled", Content = "Content", IsEnabled = false, Width = 240 }));

        panel.Children.Add(Section(
            "Card selectors",
            Cards(new CardSelector(), "pro"),
            Cards(new CardSelector { SelectionMode = CardSelectionMode.Single }, "standard"),
            Cards(new CardSelector { IsEnabled = false }, "basic")));

        panel.Children.Add(Section("Dock panel", Docked()));

        panel.Children.Add(Section(
            "Busy overlay and overlay",
            new BusyOverlay
            {
                IsBusy = true,
                DisplayAfter = TimeSpan.Zero,
                Content = new TextBlock { Text = "The content under the busy overlay.", Margin = new Thickness(8) },
                Width = 280,
                Height = 170,
            },
            new Overlay
            {
                IsActive = true,
                FadeInDuration = TimeSpan.Zero,
                Content = new TextBlock { Text = "The content under the overlay.", Margin = new Thickness(8) },
                OverlayContent = new TextBlock { Text = "Over the content" },
                Width = 280,
                Height = 120,
            }));

        panel.Children.Add(Section(
            "Skeletons",
            new SkeletonElement { AnimationType = SkeletonAnimationType.None, Shape = SkeletonShape.Rounded, Width = 220 },
            new SkeletonElement { AnimationType = SkeletonAnimationType.None, Width = 160 },
            new SkeletonElement { AnimationType = SkeletonAnimationType.None, Shape = SkeletonShape.Circle, Height = 40 },
            new SkeletonElement { AnimationType = SkeletonAnimationType.Shimmer, Shape = SkeletonShape.Rounded, Width = 220 },
            new Skeleton
            {
                IsLoading = true,
                Content = new TextBlock { Text = "Loaded" },
                LoadingContent = new SkeletonElement { AnimationType = SkeletonAnimationType.Pulse, Shape = SkeletonShape.Rounded, Width = 220, Height = 32 },
            }));

        // The theme's text color, which an app's NiceWindow gives its content.
        var root = new AdornerDecorator { Child = panel };
        root.SetResourceReference(TextElement.ForegroundProperty, "AtcApps.Brushes.ThemeForeground");
        return root;
    }

    /// <summary>
    /// Saves a picture of the gallery as <c>FluentLook/Controls.{name}.png</c> beside the test assembly.
    /// </summary>
    public static string Save(
        OffScreenHost host,
        string name)
    {
        ArgumentNullException.ThrowIfNull(host);

        var path = System.IO.Path.Combine(AppContext.BaseDirectory, "FluentLook", "Controls." + name + ".png");
        host.SavePicture(path);
        return path;
    }

    private static GroupBox Section(
        string title,
        params UIElement[] children)
    {
        var stack = new StackPanel();

        foreach (var child in children)
        {
            if (child is FrameworkElement element)
            {
                // A field with room of its own below it (for its validation message) keeps it.
                element.Margin = new Thickness(0, 0, 0, System.Math.Max(6, element.Margin.Bottom));

                if (element is NumericBox { Width: double.NaN } or SplitButton { Width: double.NaN })
                {
                    element.Width = 200;
                    element.HorizontalAlignment = HorizontalAlignment.Left;
                }
                else if (element is Control)
                {
                    element.HorizontalAlignment = HorizontalAlignment.Left;
                }
            }

            stack.Children.Add(child);
        }

        return new GroupBox { Header = title, Content = stack, Margin = new Thickness(6), MinWidth = 220 };
    }

    private static StackPanel Row(params UIElement[] children)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal };

        foreach (var child in children)
        {
            if (child is FrameworkElement element)
            {
                element.Margin = new Thickness(0, 0, 6, 0);
            }

            row.Children.Add(child);
        }

        return row;
    }

    private static Alert Sized(Alert alert)
    {
        alert.Width = 320;
        return alert;
    }

    private static Segmented Segments(
        Segmented segmented,
        int selectedIndex)
    {
        foreach (var (key, text) in new[] { ("a", "Alpha"), ("b", "Beta"), ("c", "Gamma") })
        {
            segmented.Items.Add(new SegmentedItem { Key = key, Content = text });
        }

        segmented.SelectedIndex = selectedIndex;
        return segmented;
    }

    private static Stepper Steps(
        Stepper stepper,
        int errorAt)
    {
        foreach (var title in new[] { "Account", "Profile", "Review" })
        {
            stepper.Items.Add(new StepperItem { Title = title, Subtitle = "Step" });
        }

        if (errorAt >= 0)
        {
            stepper.Items[errorAt].Status = StepperStepStatus.Error;
        }

        return stepper;
    }

    private static Carousel Slides(Carousel carousel)
    {
        foreach (var text in new[] { "First slide", "Second slide", "Third slide" })
        {
            carousel.Items.Add(new TextBlock { Text = text, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center });
        }

        carousel.IsInfiniteLoop = true;
        return carousel;
    }

    private static Breadcrumb Crumbs(
        Breadcrumb breadcrumb,
        params string[] items)
    {
        foreach (var item in items)
        {
            breadcrumb.Items.Add(new BreadcrumbItem { Content = item });
        }

        return breadcrumb;
    }

    private static Border Box()
    {
        var box = new Border { Width = 32, Height = 32, BorderThickness = new Thickness(1) };
        box.SetResourceReference(Border.BorderBrushProperty, "AtcApps.Brushes.Gray6");
        return box;
    }

    private static Timeline Events(Timeline timeline)
    {
        foreach (var text in new[] { "Created", "Reviewed", "Shipped" })
        {
            timeline.Items.Add(new TimelineItem { Content = text });
        }

        return timeline;
    }

    private static NavigationView Navigation()
    {
        var home = new NavigationViewItem { Content = "Home", Icon = Glyph("M2,8 L8,2 L14,8 M4,7 L4,14 L12,14 L12,7") };
        var devices = new NavigationViewItem { Content = "Devices", Icon = Glyph("M2,3 L14,3 L14,11 L2,11 Z M5,14 L11,14"), IsExpanded = true };
        devices.MenuItems.Add(new NavigationViewItem { Content = "Cameras" });
        devices.MenuItems.Add(new NavigationViewItem { Content = "Sensors" });

        var view = new NavigationView
        {
            Width = 320,
            Height = 400,
            PaneTitle = "Navigation",
            Header = "Home",
            ShowSearchBox = true,
            OpenPaneLength = 220,
            Content = new TextBlock { Text = "Content", Margin = new Thickness(16, 0, 0, 0) },
        };
        view.MenuItems.Add(home);
        view.MenuItems.Add(devices);
        view.MenuItems.Add(new NavigationViewItem { Content = "Reports", Icon = Glyph("M3,14 L3,8 M8,14 L8,3 M13,14 L13,10") });
        view.MenuItems.Add(new NavigationViewItem { Content = "Disabled", Icon = Glyph("M3,3 L13,13 M13,3 L3,13"), IsEnabled = false });
        view.FooterMenuItems.Add(new NavigationViewItem { Content = "Settings", Icon = Glyph("M8,2 A6,6 0 1 1 8,14 A6,6 0 1 1 8,2 Z") });
        view.SelectedItem = home;
        return view;
    }

    private static System.Windows.Shapes.Path Glyph(string data)
    {
        var glyph = new System.Windows.Shapes.Path
        {
            Data = Geometry.Parse(data),
            Width = 16,
            Height = 16,
            Stretch = Stretch.Uniform,
            StrokeThickness = 1.5,
        };
        glyph.SetResourceReference(System.Windows.Shapes.Shape.StrokeProperty, "AtcApps.Brushes.ThemeForeground");
        return glyph;
    }

    private static CardSelector Cards(
        CardSelector selector,
        string selectedKey)
    {
        selector.KeyMemberPath = nameof(Atc.Wpf.Controls.Tests.Selectors.CardSelectorTests.Plan.Id);

        // The card templates take no DisplayMemberPath, so a template shows the title.
        var title = new FrameworkElementFactory(typeof(TextBlock));
        title.SetBinding(TextBlock.TextProperty, new Binding(nameof(Atc.Wpf.Controls.Tests.Selectors.CardSelectorTests.Plan.Title)));
        selector.ItemTemplate = new DataTemplate { VisualTree = title };
        selector.ItemsSource = Atc.Wpf.Controls.Tests.Selectors.CardSelectorTests.Plans();
        selector.CardWidth = 110;
        selector.CardHeight = 64;
        selector.Width = 520;
        selector.SelectedKeys = [selectedKey];
        return selector;
    }

    private static DockPanelPro Docked()
    {
        var (panel, _, _) = Atc.Wpf.Controls.Tests.Layouts.DockPanelProPaneTests.CreatePanel();
        panel.Width = 560;
        panel.Height = 340;
        return panel;
    }

    private static NumericBox ClearButton(NumericBox control)
    {
        Atc.Wpf.Helpers.TextBoxHelper.SetClearTextButton(control, value: true);
        return control;
    }

    private static NumericBox Focused(NumericBox numericBox)
    {
        // Focused once loaded, the one focused control of the gallery: Fluent shows it by the accent underline.
        numericBox.Loaded += (_, _) => numericBox.Focus();
        return numericBox;
    }

    private static ToggleSwitch Pressed(ToggleSwitch toggleSwitch)
    {
        toggleSwitch.IsPressed = true;
        return toggleSwitch;
    }

    private static T WithStyle<T>(
        T element,
        string styleKey)
        where T : FrameworkElement
    {
        element.SetResourceReference(FrameworkElement.StyleProperty, styleKey);
        return element;
    }

    private static NumericBox Invalid(NumericBox numericBox)
    {
        // The error template draws its message under the field, outside the layout: the field keeps room for it.
        numericBox.Margin = new Thickness(0, 0, 0, 22);
        var source = new Holder();
        BindingOperations.SetBinding(numericBox, NumericBox.ValueProperty, new Binding(nameof(Holder.Value)) { Source = source });

        // Marked once loaded, as a binding's own validation would: the error template needs the window's adorner layer.
        numericBox.Loaded += (_, _) =>
        {
            var expression = numericBox.GetBindingExpression(NumericBox.ValueProperty)!;
            Validation.MarkInvalid(expression, new ValidationError(new ExceptionValidationRule(), expression, "Not valid", exception: null));
        };

        return numericBox;
    }

    /// <summary>
    /// A source for the gallery's bindings.
    /// </summary>
    public sealed class Holder
    {
        public double? Value { get; set; } = 3;
    }
}