namespace Atc.Wpf.Sample.SamplesWpfControls.Selectors;

public class CultureSelectorDemoViewModel : SelectorDemoViewModel
{
    private bool switchesUiCulture;

    public CultureSelectorDemoViewModel(bool switchesUiCulture)
        => this.switchesUiCulture = switchesUiCulture;

    [PropertyDisplay("Update UI Culture On Change", "Behavior", 2)]
    public bool SwitchesUiCulture
    {
        get => switchesUiCulture;
        set => Set(ref switchesUiCulture, value);
    }
}