namespace Atc.Wpf.Sample.SamplesWpfControls.Inputs;

public partial class DecimalSizeBoxDemoViewModel : ViewModelBase
{
    [PropertyDisplay("Width", "Value", 1)]
    [PropertyRange(0, 1000, 0.1)]
    [ObservableProperty]
    private decimal valueWidth = 3m;

    [PropertyDisplay("Height", "Value", 2)]
    [PropertyRange(0, 1000, 0.1)]
    [ObservableProperty]
    private decimal valueHeight = 5m;

    [PropertyDisplay("Minimum", "Range", 1)]
    [PropertyRange(0, 1000, 0.1)]
    [ObservableProperty]
    private decimal minimum;

    [PropertyDisplay("Maximum", "Range", 2)]
    [PropertyRange(1, 1000, 1)]
    [ObservableProperty]
    private decimal maximum = 100m;

    [PropertyDisplay("Decimal Places", "Appearance", 1)]
    [PropertyRange(0, 15, 1)]
    [PropertyEditorHint(EditorHint.Slider)]
    [ObservableProperty]
    private int decimalPlaces = 2;

    [PropertyDisplay("Hide Up/Down Buttons", "Appearance", 2)]
    [ObservableProperty]
    private bool hideUpDownButtons;

    [PropertyDisplay("Suffix Text", "Text", 1)]
    [ObservableProperty]
    private string suffixText = "m";

    [PropertyDisplay("Separator", "Text", 2)]
    [ObservableProperty]
    private string separator = "×";

    [PropertyDisplay("Prefix Text Width", "Text", 3)]
    [ObservableProperty]
    private string prefixTextWidth = string.Empty;

    [PropertyDisplay("Prefix Text Height", "Text", 4)]
    [ObservableProperty]
    private string prefixTextHeight = string.Empty;
}