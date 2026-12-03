namespace Atc.Wpf.Sample.SamplesWpfControls.Buttons;

public partial class IconButtonView
{
    public IconButtonView()
    {
        InitializeComponent();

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
}