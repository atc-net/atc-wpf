namespace Atc.Wpf.Sample.SamplesWpfComponents.Notifications;

public sealed partial class ToastNotificationHistoryViewModel : ViewModelBase
{
    private const string AreaName = "HistoryArea";
    private static readonly string[] Cameras = ["Porch", "Garden", "Garage", "Driveway", "Hallway", "Back yard", "Shed", "Gate", "Office", "Attic"];
    private readonly ToastNotificationService toasts = new();

    [PropertyDisplay("Limit bursts", "Burst limit", 1)]
    [ObservableProperty(AfterChangedCallback = nameof(ApplyBurstLimit))]
    private bool isBurstLimited = true;

    [PropertyDisplay("Max toasts", "Burst limit", 2)]
    [PropertyRange(1, 10, 1)]
    [PropertyEditorHint(EditorHint.Slider)]
    [ObservableProperty(AfterChangedCallback = nameof(ApplyBurstLimit))]
    private int maxToasts = 3;

    [PropertyDisplay("Window (seconds)", "Burst limit", 3)]
    [PropertyRange(1, 60, 1)]
    [PropertyEditorHint(EditorHint.Slider)]
    [ObservableProperty(AfterChangedCallback = nameof(ApplyBurstLimit))]
    private int windowSeconds = 10;

    [PropertyDisplay("Ask before Clear", "History", 1)]
    [ObservableProperty]
    private bool confirmClear = true;

    public ToastNotificationHistoryViewModel()
        => ApplyBurstLimit();

    public IToastNotificationHistory History => toasts.History;

    [RelayCommand]
    private void ShowInformation()
        => toasts.ShowInformation("Recording started", "Porch records on motion.", AreaName);

    [RelayCommand]
    private void ShowSuccess()
        => toasts.ShowSuccess("Backup finished", "1,204 recordings were copied.", AreaName);

    [RelayCommand]
    private void ShowWarning()
        => toasts.ShowWarning("Garden", "Connection lost.", AreaName);

    [RelayCommand]
    private void ShowError()
        => toasts.ShowError("Storage", "The disk is full.", AreaName);

    [RelayCommand]
    private void ShowBurst()
    {
        // Ten cameras reconnect at once: with the limit, only the first few become toasts.
        foreach (var camera in Cameras)
        {
            toasts.ShowWarning(camera, "Connection lost.", AreaName);
        }
    }

    [RelayCommand("ShowFromWorkerThread")]
    private Task ShowFromWorkerThreadAsync()
        => Task.Run(() => toasts.ShowInformation("From a worker thread", "The service can be called from any thread.", AreaName));

    private void ApplyBurstLimit()
        => toasts.BurstLimit = IsBurstLimited
            ? new ToastBurstLimit(MaxToasts, TimeSpan.FromSeconds(WindowSeconds))
            : null;
}