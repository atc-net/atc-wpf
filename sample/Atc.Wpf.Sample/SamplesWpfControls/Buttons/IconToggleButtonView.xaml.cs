namespace Atc.Wpf.Sample.SamplesWpfControls.Buttons;

public partial class IconToggleButtonView
{
    public IconToggleButtonView()
    {
        InitializeComponent();

        // The "Try it" settings.
        KindBox.ItemsSource = Enum.GetValues<IconToggleKind>();
        KindBox.SelectedItem = IconToggleKind.Lock;
        AppearanceBox.ItemsSource = Enum.GetValues<IconButtonAppearance>();
        AppearanceBox.SelectedIndex = 0;
        ShapeBox.ItemsSource = Enum.GetValues<IconButtonShape>();
        ShapeBox.SelectedIndex = 0;
        PlacementBox.ItemsSource = Enum.GetValues<IconLabelPlacement>();
        PlacementBox.SelectedIndex = 0;
        ConfirmBox.ItemsSource = Enum.GetValues<IconToggleConfirm>();
        ConfirmBox.SelectedIndex = 0;
        BadgeCheck.Checked += (_, _) => UpdateTryBadge();
        BadgeCheck.Unchecked += (_, _) => UpdateTryBadge();
        BadgeText.TextChanged += (_, _) => UpdateTryBadge();

        // Every built-in pair: its name, then the toggle on and off.
        foreach (var kind in Enum.GetValues<IconToggleKind>().Where(x => x != IconToggleKind.Custom))
        {
            AllKinds.Children.Add(new TextBlock
            {
                Text = kind.ToString(),
                Margin = new Thickness(0, 0, 16, 4),
                VerticalAlignment = VerticalAlignment.Center,
                FontWeight = FontWeights.SemiBold,
            });
            AllKinds.Children.Add(new IconToggleButton { Kind = kind, IsOn = true, Margin = new Thickness(0, 0, 8, 4) });
            AllKinds.Children.Add(new IconToggleButton { Kind = kind, IsOn = false, Margin = new Thickness(0, 0, 8, 4) });
        }
    }

    /// <summary>
    /// No badge unless ticked; an empty text is a dot.
    /// </summary>
    private void UpdateTryBadge()
        => TryToggle.Badge = BadgeCheck.IsChecked == true ? BadgeText.Text : null;
}