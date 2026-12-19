namespace Atc.Wpf.Sample.SamplesWpfControls.Buttons;

public partial class IconButtonView
{
    private int deleted;
    private int count;
    private int tryClicks;

    public IconButtonView()
    {
        InitializeComponent();

        // The "Try it" settings.
        KindBox.ItemsSource = Enum.GetValues<IconButtonKind>();
        KindBox.SelectedItem = IconButtonKind.Save;
        AppearanceBox.ItemsSource = Enum.GetValues<IconButtonAppearance>();
        AppearanceBox.SelectedIndex = 0;
        ShapeBox.ItemsSource = Enum.GetValues<IconButtonShape>();
        ShapeBox.SelectedIndex = 0;
        PlacementBox.ItemsSource = Enum.GetValues<IconLabelPlacement>();
        PlacementBox.SelectedIndex = 0;
        BadgeCheck.Checked += (_, _) => UpdateTryBadge();
        BadgeCheck.Unchecked += (_, _) => UpdateTryBadge();
        BadgeText.TextChanged += (_, _) => UpdateTryBadge();

        // The button is busy while its async command runs.
        AsyncButton.Command = new RelayCommandAsync(() => Task.Delay(TimeSpan.FromSeconds(2)));

        // Every built-in kind: its button, then its name.
        foreach (var kind in Enum.GetValues<IconButtonKind>().Where(x => x != IconButtonKind.Custom))
        {
            var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 16, 4) };
            row.Children.Add(new IconButton { Kind = kind, ShowLabel = false });
            row.Children.Add(new TextBlock
            {
                Text = kind.ToString(),
                Margin = new Thickness(4, 0, 0, 0),
                VerticalAlignment = VerticalAlignment.Center,
            });
            AllKinds.Children.Add(row);
        }
    }

    private void OnDeleteClick(
        object sender,
        RoutedEventArgs e)
    {
        deleted++;
        DeleteText.Text = $"Deleted {deleted} times";
    }

    private void OnLessClick(
        object sender,
        RoutedEventArgs e)
        => CountText.Text = (--count).ToString(CultureInfo.CurrentCulture);

    private void OnMoreClick(
        object sender,
        RoutedEventArgs e)
        => CountText.Text = (++count).ToString(CultureInfo.CurrentCulture);

    /// <summary>
    /// No badge unless ticked; an empty text is a dot.
    /// </summary>
    private void UpdateTryBadge()
        => TryButton.Badge = BadgeCheck.IsChecked == true ? BadgeText.Text : null;

    private void OnTryButtonClick(
        object sender,
        RoutedEventArgs e)
        => TryClicksText.Text = $"Clicked {++tryClicks} times";
}