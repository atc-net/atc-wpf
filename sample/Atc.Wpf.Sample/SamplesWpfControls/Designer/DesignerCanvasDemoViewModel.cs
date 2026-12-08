namespace Atc.Wpf.Sample.SamplesWpfControls.Designer;

public partial class DesignerCanvasDemoViewModel : ViewModelBase
{
    [ObservableProperty]
    private bool isEditingMode = true;

    [ObservableProperty]
    private bool allowSelection = true;

    [ObservableProperty]
    private bool clampToBounds = true;

    [ObservableProperty]
    private bool showMeasurements = true;

    [ObservableProperty]
    private double gridSnapSize = 10;

    [ObservableProperty]
    private double rotationSnapAngle = 15;

    [ObservableProperty]
    private string pointerText = "-";

    [ObservableProperty]
    private string selectionText = "-";

    public IReadOnlyList<double> GridSnapSizes { get; } = [0, 5, 10, 20, 40];

    public IReadOnlyList<double> RotationSnapAngles { get; } = [5, 15, 45, 90];

    public ObservableCollection<string> Changes { get; } = [];
}