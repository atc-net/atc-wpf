namespace Atc.Wpf.Theming.Tests.TestSupport;

/// <summary>
/// A view with every standard control the Atc styles style, in its states, to draw in each look and theme.
/// </summary>
internal static class FluentGallery
{
    /// <summary>
    /// Makes the gallery view.
    /// </summary>
    public static FrameworkElement Create()
    {
        var panel = new WrapPanel { Width = 1280, Margin = new Thickness(12) };

        panel.Children.Add(Section(
            "Buttons",
            new Button { Content = "Button" },
            new Button { Content = "Default", IsDefault = true },
            new Button { Content = "Disabled", IsEnabled = false },
            new Button { Content = "Default off", IsDefault = true, IsEnabled = false },
            new ToggleButton { Content = "Toggle on", IsChecked = true },
            new ToggleButton { Content = "Toggle off" },
            new RepeatButton { Content = "Repeat" }));

        panel.Children.Add(Section(
            "Choices",
            new CheckBox { Content = "Checked", IsChecked = true },
            new CheckBox { Content = "Unchecked", IsChecked = false },
            new CheckBox { Content = "Indeterminate", IsThreeState = true, IsChecked = null },
            new CheckBox { Content = "Disabled", IsChecked = true, IsEnabled = false },
            new CheckBox { Content = "Disabled off", IsChecked = false, IsEnabled = false },
            new CheckBox { Content = "Disabled indeterminate", IsThreeState = true, IsChecked = null, IsEnabled = false },
            new RadioButton { Content = "Radio on", IsChecked = true, GroupName = "g" },
            new RadioButton { Content = "Radio off", GroupName = "g" },
            new RadioButton { Content = "Disabled", IsEnabled = false, GroupName = "h" },
            new RadioButton { Content = "Disabled on", IsChecked = true, IsEnabled = false, GroupName = "i" }));

        panel.Children.Add(Section(
            "Text",
            new TextBox { Text = "Text" },
            Focused(new TextBox { Text = "Focused" }),
            Watermarked(new TextBox()),
            ClearButton(new TextBox { Text = "Clear me" }),
            new TextBox { Text = "Disabled", IsEnabled = false },
            Watermarked(new TextBox { IsEnabled = false }),
            Invalid(new TextBox { Text = "Invalid" }),
            new PasswordBox { Password = "secret" },
            Watermarked(new PasswordBox()),
            WithStyle(new PasswordBox { Password = "secret" }, "AtcApps.Styles.PasswordBox.Revealed"),
            new PasswordBox { Password = "secret", IsEnabled = false }));

        panel.Children.Add(Section(
            "Drop-downs",
            ComboBox(isEditable: false),
            ComboBox(isEditable: true),
            Watermarked(new ComboBox { Items = { "One", "Two" } }),
            new ComboBox { Items = { "Disabled" }, SelectedIndex = 0, IsEnabled = false },
            ClearButton(ComboBox(isEditable: false)),
            new DatePicker { SelectedDate = new DateTime(2026, 12, 16, 0, 0, 0, DateTimeKind.Local) },
            new DatePicker { SelectedDate = new DateTime(2026, 12, 16, 0, 0, 0, DateTimeKind.Local), IsEnabled = false }));

        panel.Children.Add(Section(
            "Ranges",
            new Slider { Minimum = 0, Maximum = 10, Value = 4, Width = 200 },
            new Slider { Minimum = 0, Maximum = 10, Value = 4, Width = 200, IsEnabled = false },
            new Slider { Minimum = 0, Maximum = 10, Value = 4, Width = 200, TickPlacement = TickPlacement.BottomRight },
            new ProgressBar { Minimum = 0, Maximum = 100, Value = 60, Height = 6, Width = 200 },
            new ProgressBar { Minimum = 0, Maximum = 100, Value = 60, Width = 200, IsIndeterminate = false },
            new ProgressBar { Width = 200 },
            new ScrollBar { Orientation = Orientation.Horizontal, Width = 200, Maximum = 10, ViewportSize = 3 },
            new Border { Child = new ScrollBar { Height = 80, Maximum = 10, ViewportSize = 3 }, HorizontalAlignment = HorizontalAlignment.Left },
            new ScrollViewer
            {
                Width = 200,
                Height = 80,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                Content = new TextBlock { Text = "Content larger than the view", Width = 400, Height = 200 },
            }));

        panel.Children.Add(Section("Calendar", new System.Windows.Controls.Calendar { DisplayDate = new DateTime(2026, 12, 16, 0, 0, 0, DateTimeKind.Local) }));

        panel.Children.Add(Section(
            "Lists",
            List(),
            ListView(),
            Tree()));

        panel.Children.Add(Section("Data grid", Grid()));

        panel.Children.Add(Section(
            "Tabs and menus",
            new TabControl
            {
                Width = 300,
                Height = 90,
                Items =
                {
                    new TabItem { Header = "First", Content = new TextBlock { Text = "Content" } },
                    new TabItem { Header = "Second" },
                    new TabItem { Header = "Disabled", IsEnabled = false },
                },
            },
            new Menu
            {
                Items =
                {
                    new MenuItem { Header = "File", Items = { new MenuItem { Header = "Open" } } },
                    Highlighted(new MenuItem { Header = "Edit" }),
                    new MenuItem { Header = "Disabled", IsEnabled = false },
                },
            },
            MenuFlyout(),
            new ToolBarTray
            {
                ToolBars =
                {
                    new ToolBar
                    {
                        Items =
                        {
                            new Button { Content = "Tool" },
                            new Separator(),
                            new CheckBox { Content = "Option", IsChecked = true },
                            new Button { Content = "Disabled", IsEnabled = false },
                            new TextBox { Text = "Find", Width = 60 },
                        },
                    },
                },
            },
            new StatusBar
            {
                Width = 300,
                Items =
                {
                    new StatusBarItem { Content = "Ready" },
                    new Separator(),
                    new StatusBarItem { Content = "Disabled", IsEnabled = false },
                },
            }));

        panel.Children.Add(Section(
            "Containers and text",
            new Expander { Header = "Expanded", IsExpanded = true, Content = new TextBlock { Text = "Content" } },
            new Expander { Header = "Collapsed" },
            new Expander { Header = "Disabled", IsEnabled = false },
            new Expander { Header = "Right", ExpandDirection = ExpandDirection.Right, IsExpanded = true, Content = new TextBlock { Text = "Content" } },
            new GroupBox { Header = "Group", Content = new TextBlock { Text = "Content" }, Width = 200 },
            new Label { Content = "Label" },
            new Label { Content = "Disabled label", IsEnabled = false },
            Styled("Heading", "AtcApps.Styles.TextBlock.Heading"),
            Styled("Subheading", "AtcApps.Styles.TextBlock.Subheading"),
            Styled("Caption", "AtcApps.Styles.TextBlock.Caption"),
            Styled("Watermark", "AtcApps.Styles.TextBlock.Watermark"),
            new TextBlock { Inlines = { new Hyperlink(new Run("Hyperlink")) } },
            new GridSplitter { Height = 6, Width = 200, HorizontalAlignment = HorizontalAlignment.Left },
            new GridSplitter { Height = 40, Width = 6, ResizeDirection = GridResizeDirection.Columns, HorizontalAlignment = HorizontalAlignment.Left },
            new GridSplitter { Height = 6, Width = 200, HorizontalAlignment = HorizontalAlignment.Left, IsEnabled = false }));

        // Its own adorner layer, so a picture of the view has the validation error templates in it; and the theme's
        // text color, which an app's NiceWindow gives its content.
        var root = new AdornerDecorator { Child = panel };
        root.SetResourceReference(TextElement.ForegroundProperty, "AtcApps.Brushes.ThemeForeground");
        return root;
    }

    /// <summary>
    /// Makes the page of the dialog parts: headers, footers with one, two and three buttons (one the default) with and
    /// without button icons, and a dialog box's body (header, content and footer) on the background the dialog box has
    /// in <paramref name="look"/>.
    /// </summary>
    public static FrameworkElement CreateDialogs(AtcLook look)
    {
        var panel = new WrapPanel { Width = 1180, Margin = new Thickness(12) };

        panel.Children.Add(DialogSection(
            "Headers",
            new DialogHeader { Title = "Log Viewer", Subtitle = "Check for updates", IconGeometry = DialogButtonIcons.Save },
            new DialogHeader { Title = "A title alone" },
            new DialogHeader { Title = "A long title that is trimmed at the end of the header", Subtitle = "A subtitle that wraps onto a second line when it is longer than the header is wide" },
            new DialogHeader { IconGeometry = DialogButtonIcons.Apply, Content = new TextBlock { Text = "Own content", FontStyle = FontStyles.Italic } }));

        panel.Children.Add(DialogSection(
            "Footers",
            ButtonFooter(showButtonIcons: false, ("Close", DialogButtonIcons.Close, true)),
            ButtonFooter(showButtonIcons: false, ("OK", DialogButtonIcons.Ok, true), ("Cancel", DialogButtonIcons.Cancel, false)),
            ButtonFooter(showButtonIcons: false, ("Save", DialogButtonIcons.Save, true), ("Don't save", DialogButtonIcons.No, false), ("Cancel", DialogButtonIcons.Cancel, false))));

        panel.Children.Add(DialogSection(
            "Footers with icons",
            ButtonFooter(showButtonIcons: true, ("Close", DialogButtonIcons.Close, true)),
            ButtonFooter(showButtonIcons: true, ("OK", DialogButtonIcons.Ok, true), ("Cancel", DialogButtonIcons.Cancel, false)),
            ButtonFooter(showButtonIcons: true, ("Retry", DialogButtonIcons.Retry, false), ("Delete", DialogButtonIcons.Delete, true), ("Cancel", DialogButtonIcons.Cancel, false)),
            DisabledDefault()));

        panel.Children.Add(DialogSection("Dialog box", DialogBody(look)));

        var root = new AdornerDecorator { Child = panel };
        root.SetResourceReference(TextElement.ForegroundProperty, "AtcApps.Brushes.ThemeForeground");
        return root;
    }

    /// <summary>
    /// Saves a picture of a shown window as <c>FluentLook/{name}.png</c> beside the test assembly: a window of an app's
    /// own, which an <see cref="OffScreenHost"/> does not draw.
    /// </summary>
    public static string SaveWindow(
        Window window,
        string name)
    {
        ArgumentNullException.ThrowIfNull(window);

        var dpi = VisualTreeHelper.GetDpi(window);
        var bitmap = new RenderTargetBitmap(
            (int)System.Math.Ceiling(window.ActualWidth * dpi.DpiScaleX),
            (int)System.Math.Ceiling(window.ActualHeight * dpi.DpiScaleY),
            dpi.PixelsPerInchX,
            dpi.PixelsPerInchY,
            PixelFormats.Pbgra32);
        bitmap.Render(window);

        var path = System.IO.Path.Combine(AppContext.BaseDirectory, "FluentLook", name + ".png");
        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path)!);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var stream = System.IO.File.Create(path);
        encoder.Save(stream);
        return path;
    }

    /// <summary>
    /// A dialog box's body as the library's dialog boxes lay it out: the header on top, the footer at the bottom and the
    /// content between them, on the background the dialog box has in <paramref name="look"/>.
    /// </summary>
    public static FrameworkElement DialogBody(AtcLook look)
    {
        var header = new DialogHeader { Title = "Delete the file?", Subtitle = "Report.docx", IconGeometry = DialogButtonIcons.Delete };
        DockPanel.SetDock(header, Dock.Top);

        var footer = ButtonFooter(showButtonIcons: false, ("Delete", DialogButtonIcons.Delete, true), ("Cancel", DialogButtonIcons.Cancel, false));
        footer.Width = double.NaN;
        footer.Margin = default;
        DockPanel.SetDock(footer, Dock.Bottom);

        var content = new TextBlock
        {
            Text = "The file is deleted for good: it does not go to the recycle bin.",
            TextWrapping = TextWrapping.Wrap,
            Margin = look == AtcLook.Fluent ? new Thickness(24, 12, 24, 24) : new Thickness(30),
        };

        var body = new DockPanel { Width = 400, LastChildFill = true, Children = { header, footer, content } };
        var frame = new Border { Child = body, BorderThickness = new Thickness(1), HorizontalAlignment = HorizontalAlignment.Left };
        frame.SetResourceReference(Border.BackgroundProperty, look == AtcLook.Fluent ? "AtcApps.Brushes.Fluent.SolidBackgroundQuarternary" : "AtcApps.Brushes.ThemeBackground");
        frame.SetResourceReference(Border.BorderBrushProperty, look == AtcLook.Fluent ? "AtcApps.Brushes.Fluent.SurfaceStrokeFlyout" : "AtcApps.Brushes.Accent");
        frame.SetResourceReference(TextElement.ForegroundProperty, look == AtcLook.Fluent ? "AtcApps.Brushes.Fluent.TextPrimary" : "AtcApps.Brushes.ThemeForeground");

        // The text size a NiceWindow gives its content.
        frame.SetResourceReference(TextElement.FontSizeProperty, "AtcApps.Font.Size.Content");
        return frame;
    }

    /// <summary>
    /// Saves a picture of the gallery as <c>FluentLook/{name}.png</c> beside the test assembly.
    /// </summary>
    public static string Save(
        OffScreenHost host,
        string name)
    {
        ArgumentNullException.ThrowIfNull(host);

        var path = System.IO.Path.Combine(AppContext.BaseDirectory, "FluentLook", name + ".png");
        host.SavePicture(path);
        return path;
    }

    /// <summary>
    /// Changes the theme of the host's window, as ControlzEx changes an app's theme: the window's theme dictionary
    /// is replaced, and the styles' dynamic resources follow.
    /// </summary>
    public static void UseTheme(
        OffScreenHost host,
        string baseColor,
        string accent = "Blue")
    {
        ArgumentNullException.ThrowIfNull(host);

        var dictionaries = host.Window.Resources.MergedDictionaries;
        var index = dictionaries
            .Select((dictionary, i) => (dictionary, i))
            .Single(x => x.dictionary.Source?.OriginalString.Contains("/Styles/Themes/", StringComparison.Ordinal) == true)
            .i;
        dictionaries[index] = new ResourceDictionary
        {
            Source = new Uri($"pack://application:,,,/Atc.Wpf.Theming;component/Styles/Themes/{baseColor}.{accent}.xaml", UriKind.Absolute),
        };
        host.Settle();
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

                if (element is Control { Width: double.NaN } and not (TabControl or Menu or System.Windows.Controls.Calendar or ListBox or TreeView or DataGrid))
                {
                    element.Width = 200;
                    element.HorizontalAlignment = HorizontalAlignment.Left;
                }
            }

            stack.Children.Add(child);
        }

        return new GroupBox { Header = title, Content = stack, Margin = new Thickness(6), MinWidth = 220 };
    }

    private static GroupBox DialogSection(
        string title,
        params FrameworkElement[] children)
    {
        var stack = new StackPanel();

        foreach (var child in children)
        {
            child.Margin = new Thickness(0, 0, 0, 8);

            if (child is DialogHeader or DialogFooter)
            {
                child.Width = 360;
                child.HorizontalAlignment = HorizontalAlignment.Left;
            }

            stack.Children.Add(child);
        }

        return new GroupBox { Header = title, Content = stack, Margin = new Thickness(6) };
    }

    private static DialogFooter ButtonFooter(
        bool showButtonIcons,
        params (string Text, Geometry Icon, bool IsDefault)[] buttons)
    {
        var footer = new DialogFooter { ShowButtonIcons = showButtonIcons };

        foreach (var (text, icon, isDefault) in buttons)
        {
            var button = new Button { Content = text, IsDefault = isDefault };
            Atc.Wpf.Theming.Controls.DialogFooter.SetButtonIcon(button, icon);
            footer.Items.Add(button);
        }

        return footer;
    }

    private static DialogFooter DisabledDefault()
    {
        var footer = ButtonFooter(showButtonIcons: true, ("Apply", DialogButtonIcons.Apply, true), ("Close", DialogButtonIcons.Close, false));
        ((UIElement)footer.Items[0]).IsEnabled = false;
        return footer;
    }

    private static T Watermarked<T>(T control)
        where T : Control
    {
        TextBoxHelper.SetWatermark(control, "Watermark");
        return control;
    }

    private static T ClearButton<T>(T control)
        where T : Control
    {
        TextBoxHelper.SetClearTextButton(control, value: true);
        return control;
    }

    private static TextBox Focused(TextBox textBox)
    {
        // Focused once loaded, the one focused control of the gallery: Fluent shows it by the accent underline.
        textBox.Loaded += (_, _) => textBox.Focus();
        return textBox;
    }

    private static T WithStyle<T>(
        T element,
        string styleKey)
        where T : FrameworkElement
    {
        element.SetResourceReference(FrameworkElement.StyleProperty, styleKey);
        return element;
    }

    private static TextBox Invalid(TextBox textBox)
    {
        // The error template draws its message under the field, outside the layout: the field keeps room for it.
        textBox.Margin = new Thickness(0, 0, 0, 22);
        var source = new Holder { Value = textBox.Text };
        BindingOperations.SetBinding(textBox, TextBox.TextProperty, new Binding(nameof(Holder.Value)) { Source = source });

        // Marked once loaded, as a binding's own validation would: the error template needs the window's adorner layer.
        textBox.Loaded += (_, _) =>
        {
            var expression = textBox.GetBindingExpression(TextBox.TextProperty)!;
            Validation.MarkInvalid(expression, new ValidationError(new ExceptionValidationRule(), expression, "Not valid", exception: null));
        };

        return textBox;
    }

    private static ComboBox ComboBox(bool isEditable)
        => new()
        {
            IsEditable = isEditable,
            Items = { "One", "Two", "Three" },
            SelectedIndex = 1,
        };

    private static ListBox List()
        => new()
        {
            // Lower than its items, so the list shows its scroll bar.
            Width = 200,
            Height = 120,
            Items = { "One", "Two (selected)", new ListBoxItem { Content = "Disabled", IsEnabled = false }, "Four" },
            SelectedIndex = 1,
        };

    private static ListView ListView()
    {
        var view = new GridView();
        view.Columns.Add(new GridViewColumn { Header = "Name", DisplayMemberBinding = new Binding(nameof(Holder.Value)), Width = 120 });
        return new ListView
        {
            Width = 200,
            Height = 110,
            View = view,
            ItemsSource = new[] { new Holder { Value = "One" }, new Holder { Value = "Two" } },
            SelectedIndex = 0,
        };
    }

    private static TreeView Tree()
        => new()
        {
            Width = 200,
            Items =
            {
                new TreeViewItem
                {
                    Header = "Parent",
                    IsExpanded = true,
                    Items = { new TreeViewItem { Header = "Child", IsSelected = true }, new TreeViewItem { Header = "Child" } },
                },
                new TreeViewItem { Header = "Closed", Items = { new TreeViewItem { Header = "Hidden" } } },
                new TreeViewItem { Header = "Disabled", IsEnabled = false },
            },
        };

    private static DataGrid Grid()
        => new()
        {
            Width = 300,
            Height = 120,
            AutoGenerateColumns = false,
            Columns =
            {
                new DataGridTextColumn { Header = "Name", Binding = new Binding(nameof(Holder.Value)), SortDirection = System.ComponentModel.ListSortDirection.Ascending },
                new DataGridCheckBoxColumn { Header = "On", Binding = new Binding(nameof(Holder.IsOn)) },
            },
            ItemsSource = new[] { new Holder { Value = "One", IsOn = true }, new Holder { Value = "Two" } },
            SelectedIndex = 0,
        };

    /// <summary>
    /// The rows of a menu's flyout in a frame like it: a pop-up is a window of its own, which the gallery's picture
    /// does not show. A row with a gesture, a highlighted row, a checked row, a row with a submenu, a separator and a
    /// disabled row share their columns as in a flyout.
    /// </summary>
    private static Border MenuFlyout()
    {
        var separator = new Separator();
        separator.SetResourceReference(FrameworkElement.StyleProperty, MenuItem.SeparatorStyleKey);

        // An items control, as a flyout is: WPF's own menu item style looks for one above the row.
        var rows = new ItemsControl
        {
            Margin = new Thickness(0, 3, 0, 3),
            Focusable = false,
            Items =
            {
                new MenuItem { Header = "Open", InputGestureText = "Ctrl+O" },
                Highlighted(new MenuItem { Header = "Highlighted" }),
                new MenuItem { Header = "Checked", IsCheckable = true, IsChecked = true },
                new MenuItem { Header = "More", Items = { new MenuItem { Header = "Child" } } },
                separator,
                new MenuItem { Header = "Disabled", InputGestureText = "Del", IsEnabled = false },
            },
        };
        System.Windows.Controls.Grid.SetIsSharedSizeScope(rows, value: true);

        var frame = new Border
        {
            HorizontalAlignment = HorizontalAlignment.Left,
            BorderThickness = new Thickness(1),
            Child = rows,
        };
        frame.SetResourceReference(Border.BackgroundProperty, "AtcApps.Brushes.Fluent.FlyoutBackground");
        frame.SetResourceReference(Border.BorderBrushProperty, "AtcApps.Brushes.Fluent.SurfaceStrokeFlyout");
        frame.SetResourceReference(Border.CornerRadiusProperty, "AtcApps.Fluent.CornerRadius.Overlay");
        frame.SetResourceReference(TextElement.ForegroundProperty, "AtcApps.Brushes.Fluent.TextPrimary");
        frame.SetResourceReference(TextElement.FontFamilyProperty, "AtcApps.Fonts.Family.Control");
        frame.SetResourceReference(TextElement.FontSizeProperty, "AtcApps.Font.Size.Content");
        return frame;
    }

    /// <summary>
    /// Highlights a menu item as the mouse or the keyboard does; the setter is protected.
    /// </summary>
    private static MenuItem Highlighted(MenuItem item)
    {
        typeof(MenuItem)
            .GetProperty(nameof(MenuItem.IsHighlighted))!
            .SetValue(item, value: true);
        return item;
    }

    private static TextBlock Styled(
        string text,
        string styleKey)
    {
        var textBlock = new TextBlock { Text = text };
        textBlock.SetResourceReference(FrameworkElement.StyleProperty, styleKey);
        return textBlock;
    }

    /// <summary>
    /// A row or binding source.
    /// </summary>
    public sealed class Holder
    {
        public string Value { get; set; } = string.Empty;

        public bool IsOn { get; set; }
    }
}