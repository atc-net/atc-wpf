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
            new ToggleButton { Content = "Toggle on", IsChecked = true },
            new ToggleButton { Content = "Toggle off" },
            new RepeatButton { Content = "Repeat" }));

        panel.Children.Add(Section(
            "Choices",
            new CheckBox { Content = "Checked", IsChecked = true },
            new CheckBox { Content = "Unchecked", IsChecked = false },
            new CheckBox { Content = "Indeterminate", IsThreeState = true, IsChecked = null },
            new CheckBox { Content = "Disabled", IsChecked = true, IsEnabled = false },
            new RadioButton { Content = "Radio on", IsChecked = true, GroupName = "g" },
            new RadioButton { Content = "Radio off", GroupName = "g" },
            new RadioButton { Content = "Disabled", IsEnabled = false, GroupName = "h" }));

        panel.Children.Add(Section(
            "Text",
            new TextBox { Text = "Text" },
            Watermarked(new TextBox()),
            ClearButton(new TextBox { Text = "Clear me" }),
            new TextBox { Text = "Disabled", IsEnabled = false },
            Invalid(new TextBox { Text = "Invalid" }),
            new PasswordBox { Password = "secret" },
            Watermarked(new PasswordBox())));

        panel.Children.Add(Section(
            "Drop-downs",
            ComboBox(isEditable: false),
            ComboBox(isEditable: true),
            Watermarked(new ComboBox { Items = { "One", "Two" } }),
            new ComboBox { Items = { "Disabled" }, SelectedIndex = 0, IsEnabled = false },
            new DatePicker { SelectedDate = new DateTime(2026, 12, 16, 0, 0, 0, DateTimeKind.Local) }));

        panel.Children.Add(Section(
            "Ranges",
            new Slider { Minimum = 0, Maximum = 10, Value = 4, Width = 200 },
            new Slider { Minimum = 0, Maximum = 10, Value = 4, Width = 200, IsEnabled = false },
            new ProgressBar { Minimum = 0, Maximum = 100, Value = 60, Height = 6, Width = 200 },
            new ScrollBar { Orientation = Orientation.Horizontal, Width = 200, Maximum = 10, ViewportSize = 3 }));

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
                    new MenuItem { Header = "File" },
                    new MenuItem { Header = "Edit" },
                    new MenuItem { Header = "Disabled", IsEnabled = false },
                },
            },
            new ToolBarTray
            {
                ToolBars =
                {
                    new ToolBar { Items = { new Button { Content = "Tool" }, new Separator(), new CheckBox { Content = "Option" } } },
                },
            },
            new StatusBar { Items = { new StatusBarItem { Content = "Ready" } } }));

        panel.Children.Add(Section(
            "Containers and text",
            new Expander { Header = "Expanded", IsExpanded = true, Content = new TextBlock { Text = "Content" } },
            new Expander { Header = "Collapsed" },
            new GroupBox { Header = "Group", Content = new TextBlock { Text = "Content" }, Width = 200 },
            new Label { Content = "Label" },
            Styled("Heading", "AtcApps.Styles.TextBlock.Heading"),
            Styled("Subheading", "AtcApps.Styles.TextBlock.Subheading"),
            Styled("Caption", "AtcApps.Styles.TextBlock.Caption"),
            new TextBlock { Inlines = { new Hyperlink(new Run("Hyperlink")) } },
            new GridSplitter { Height = 6, Width = 200, HorizontalAlignment = HorizontalAlignment.Left }));

        // Its own adorner layer, so a picture of the view has the validation error templates in it; and the theme's
        // text color, which an app's NiceWindow gives its content.
        var root = new AdornerDecorator { Child = panel };
        root.SetResourceReference(TextElement.ForegroundProperty, "AtcApps.Brushes.ThemeForeground");
        return root;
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

    private static GroupBox Section(
        string title,
        params UIElement[] children)
    {
        var stack = new StackPanel();

        foreach (var child in children)
        {
            if (child is FrameworkElement element)
            {
                element.Margin = new Thickness(0, 0, 0, 6);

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

    private static T Watermarked<T>(T control)
        where T : Control
    {
        TextBoxHelper.SetWatermark(control, "Watermark");
        return control;
    }

    private static TextBox ClearButton(TextBox textBox)
    {
        TextBoxHelper.SetClearTextButton(textBox, value: true);
        return textBox;
    }

    private static TextBox Invalid(TextBox textBox)
    {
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
            Width = 200,
            Items = { "One", "Two (selected)", "Three" },
            SelectedIndex = 1,
        };

    private static ListView ListView()
    {
        var view = new GridView();
        view.Columns.Add(new GridViewColumn { Header = "Name", DisplayMemberBinding = new Binding(nameof(Holder.Value)), Width = 120 });
        return new ListView
        {
            Width = 200,
            Height = 100,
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
                new DataGridTextColumn { Header = "Name", Binding = new Binding(nameof(Holder.Value)) },
                new DataGridCheckBoxColumn { Header = "On", Binding = new Binding(nameof(Holder.IsOn)) },
            },
            ItemsSource = new[] { new Holder { Value = "One", IsOn = true }, new Holder { Value = "Two" } },
            SelectedIndex = 0,
        };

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