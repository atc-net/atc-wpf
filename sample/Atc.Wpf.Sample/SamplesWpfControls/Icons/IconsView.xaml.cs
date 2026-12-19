namespace Atc.Wpf.Sample.SamplesWpfControls.Icons;

public partial class IconsView
{
    /// <summary>
    /// Each category with a colour of its own, made up for this page: an icon has no colour of its own.
    /// Mid tones, so they read on both the light and the dark theme.
    /// </summary>
    private static readonly (Type Type, Brush Brush)[] Categories =
    [
        (typeof(ActionIcons), IconGeometries.CreateBrush(0x1E, 0x88, 0xE5)),
        (typeof(NavigationIcons), IconGeometries.CreateBrush(0x00, 0x96, 0x88)),
        (typeof(MediaIcons), IconGeometries.CreateBrush(0x8E, 0x44, 0xAD)),
        (typeof(StatusIcons), IconGeometries.CreateBrush(0xE5, 0x39, 0x35)),
        (typeof(ObjectIcons), IconGeometries.CreateBrush(0xEF, 0x6C, 0x00)),
        (typeof(ViewIcons), IconGeometries.CreateBrush(0x00, 0xAC, 0xC1)),
        (typeof(TextIcons), IconGeometries.CreateBrush(0x78, 0x90, 0x9C)),
        (typeof(ConnectivityIcons), IconGeometries.CreateBrush(0x43, 0xA0, 0x47)),
        (typeof(WeatherIcons), IconGeometries.CreateBrush(0xF9, 0xA8, 0x25)),
        (typeof(FileIcons), IconGeometries.CreateBrush(0x79, 0x55, 0x48)),
        (typeof(CommunicationIcons), IconGeometries.CreateBrush(0xD8, 0x1B, 0x60)),
        (typeof(PeopleIcons), IconGeometries.CreateBrush(0x5C, 0x6B, 0xC0)),
        (typeof(DataIcons), IconGeometries.CreateBrush(0x3F, 0x51, 0xB5)),
        (typeof(TransportIcons), IconGeometries.CreateBrush(0x6D, 0x4C, 0x41)),
        (typeof(HardwareIcons), IconGeometries.CreateBrush(0x54, 0x6E, 0x7A)),
        (typeof(ModelTrainIcons), IconGeometries.CreateBrush(0xA1, 0x88, 0x7F)),
        (typeof(ScienceIcons), IconGeometries.CreateBrush(0x7B, 0x1F, 0xA2)),
        (typeof(SecurityIcons), IconGeometries.CreateBrush(0xC6, 0x28, 0x28)),
        (typeof(FinanceIcons), IconGeometries.CreateBrush(0x2E, 0x7D, 0x32)),
        (typeof(ToolIcons), IconGeometries.CreateBrush(0x8D, 0x6E, 0x63)),
        (typeof(ShapeIcons), IconGeometries.CreateBrush(0x00, 0x83, 0x8F)),
        (typeof(SymbolIcons), IconGeometries.CreateBrush(0x45, 0x5A, 0x64)),
        (typeof(DevelopmentIcons), IconGeometries.CreateBrush(0x1E, 0x88, 0xE5)),
        (typeof(DesignIcons), IconGeometries.CreateBrush(0xD8, 0x1B, 0x60)),
        (typeof(PhotographyIcons), IconGeometries.CreateBrush(0x5E, 0x35, 0xB1)),
        (typeof(SystemIcons), IconGeometries.CreateBrush(0x60, 0x7D, 0x8B)),
        (typeof(GestureIcons), IconGeometries.CreateBrush(0x00, 0x89, 0x7B)),
        (typeof(ShoppingIcons), IconGeometries.CreateBrush(0xEF, 0x6C, 0x00)),
        (typeof(PlaceIcons), IconGeometries.CreateBrush(0xAD, 0x14, 0x57)),
        (typeof(HomeIcons), IconGeometries.CreateBrush(0xF5, 0x7C, 0x00)),
        (typeof(HealthIcons), IconGeometries.CreateBrush(0xE5, 0x39, 0x35)),
        (typeof(ActivityIcons), IconGeometries.CreateBrush(0x03, 0x9B, 0xE5)),
        (typeof(FoodIcons), IconGeometries.CreateBrush(0xFB, 0x8C, 0x00)),
        (typeof(AnimalIcons), IconGeometries.CreateBrush(0x6D, 0x4C, 0x41)),
        (typeof(NatureIcons), IconGeometries.CreateBrush(0x38, 0x8E, 0x3C)),
    ];

    private readonly List<(string Category, GroupBox Group, List<(string Name, FrameworkElement Row)> Icons)> groups = [];

    public IconsView()
    {
        InitializeComponent();

        // Every icon of every category: the icon, then its name; in colour mode, in its category's colour.
        foreach (var (type, brush) in Categories)
        {
            var panel = new WrapPanel();
            var icons = new List<(string Name, FrameworkElement Row)>();

            foreach (var property in type
                         .GetProperties(BindingFlags.Public | BindingFlags.Static)
                         .Where(x => x.PropertyType == typeof(Geometry)))
            {
                var row = new StackPanel { Orientation = Orientation.Horizontal, Width = 170, Margin = new Thickness(0, 0, 8, 4) };
                row.Children.Add(new IconButton
                {
                    Icon = (Geometry)property.GetValue(obj: null)!,
                    Label = $"{type.Name}.{property.Name}",
                    ShowLabel = false,
                    IconBrush = brush,
                });
                row.Children.Add(new TextBlock
                {
                    Text = property.Name,
                    Margin = new Thickness(4, 0, 0, 0),
                    VerticalAlignment = VerticalAlignment.Center,
                });
                panel.Children.Add(row);
                icons.Add((property.Name, row));
            }

            var group = new GroupBox
            {
                Content = panel,
                Margin = new Thickness(0, 0, 0, 8),
            };
            CategoryGroups.Children.Add(group);
            groups.Add((type.Name, group, icons));
        }

        // The category drop-down: All first, then every category by name, each with its count.
        CategoryBox.Items.Add(new ComboBoxItem { Content = $"All ({groups.Sum(x => x.Icons.Count)})" });

        foreach (var (category, _, icons) in groups.OrderBy(x => x.Category, StringComparer.Ordinal))
        {
            CategoryBox.Items.Add(new ComboBoxItem { Content = $"{category[..^"Icons".Length]} ({icons.Count})", Tag = category });
        }

        CategoryBox.SelectedIndex = 0;
        ApplyFilter();
    }

    private void OnCategorySelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
        => ApplyFilter();

    private void OnFilterTextChanged(
        object sender,
        TextChangedEventArgs e)
        => ApplyFilter();

    /// <summary>
    /// Shows the chosen category (or all), and in it the icons whose name, or whose category's name, contains the
    /// filter text (case ignored); a category without a match is hidden, and each header counts what is shown.
    /// </summary>
    private void ApplyFilter()
    {
        if (CategoryBox is null || FilterBox is null)
        {
            return;
        }

        var chosen = (CategoryBox.SelectedItem as ComboBoxItem)?.Tag as string;
        var filter = FilterBox.Text.Trim();
        var total = 0;

        foreach (var (category, group, icons) in groups)
        {
            if (chosen is not null && !string.Equals(category, chosen, StringComparison.Ordinal))
            {
                group.Visibility = Visibility.Collapsed;
                continue;
            }

            var wholeCategory = filter.Length == 0 ||
                                category.Contains(filter, StringComparison.OrdinalIgnoreCase);
            var shown = 0;

            foreach (var (name, row) in icons)
            {
                var visible = wholeCategory || name.Contains(filter, StringComparison.OrdinalIgnoreCase);
                row.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;

                if (visible)
                {
                    shown++;
                }
            }

            group.Visibility = shown > 0 ? Visibility.Visible : Visibility.Collapsed;
            group.Header = shown == icons.Count
                ? $"{category} ({icons.Count})"
                : $"{category} ({shown} of {icons.Count})";
            total += shown;
        }

        NoMatchText.Visibility = total == 0 ? Visibility.Visible : Visibility.Collapsed;
    }
}