namespace Atc.Wpf.Sample.SamplesWpfControls.Buttons;

public partial class IconToggleButtonView
{
    public IconToggleButtonView()
    {
        InitializeComponent();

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

        ColoredBox.IsChecked = true;
    }

    // The tick switches every toggle on the page between colour and black and white.
    private void OnColoredChanged(
        object sender,
        RoutedEventArgs e)
    {
        var mode = ColoredBox.IsChecked == true ? IconToggleColorMode.Colored : IconToggleColorMode.Monochrome;
        foreach (var toggle in UsageArea.FindChildren<IconToggleButton>())
        {
            toggle.ColorMode = mode;
        }
    }
}