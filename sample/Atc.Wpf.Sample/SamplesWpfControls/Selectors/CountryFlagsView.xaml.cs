namespace Atc.Wpf.Sample.SamplesWpfControls.Selectors;

public partial class CountryFlagsView
{
    public CountryFlagsView()
    {
        InitializeComponent();

        FlatFlags.ItemsSource = CountryFlags.CountryCodes(RenderFlagIndicatorType.Flat16);
        ShinyFlags.ItemsSource = CountryFlags.CountryCodes(RenderFlagIndicatorType.Shiny16);
    }
}