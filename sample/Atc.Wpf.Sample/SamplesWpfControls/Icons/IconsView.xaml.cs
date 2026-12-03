namespace Atc.Wpf.Sample.SamplesWpfControls.Icons;

public partial class IconsView
{
    // Each category with a colour of its own, made up for this page: an icon has no colour of its own.
    // Mid tones, so they read on both the light and the dark theme.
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
    ];

    public IconsView()
    {
        InitializeComponent();

        // Every icon of every category: the icon, then its name; in colour mode, in its category's colour.
        foreach (var (type, brush) in Categories)
        {
            var icons = new WrapPanel();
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
                icons.Children.Add(row);
            }

            CategoryGroups.Children.Add(new GroupBox
            {
                Header = $"{type.Name} ({icons.Children.Count})",
                Content = icons,
                Margin = new Thickness(0, 0, 0, 8),
            });
        }
    }
}