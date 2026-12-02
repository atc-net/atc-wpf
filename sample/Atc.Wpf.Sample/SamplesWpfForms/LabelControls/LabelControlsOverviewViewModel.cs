namespace Atc.Wpf.Sample.SamplesWpfForms.LabelControls;

public partial class LabelControlsOverviewViewModel : ViewModelBase
{
    [PropertyDisplay("Hide Areas", "Layout", 1)]
    [ObservableProperty]
    private LabelControlHideAreasType hideAreas = LabelControlHideAreasType.None;

    [PropertyDisplay("Is Mandatory", "Validation", 1)]
    [ObservableProperty]
    private bool isMandatory;

    [PropertyDisplay("Show Asterisk On Mandatory", "Validation", 2)]
    [ObservableProperty]
    private bool showAsteriskOnMandatory = true;

    [PropertyDisplay("Show Clear Text Button (text, drop-downs, pickers, selectors, numbers)", "Behavior", 1)]
    [ObservableProperty]
    private bool showClearTextButton = true;

    [PropertyDisplay("Show Clear Button (CheckListBox, MultiSelectComboBox, TokenBox)", "Behavior", 2)]
    [ObservableProperty]
    private bool showClearButton = true;
}