// ReSharper disable UnusedParameter.Local
namespace Atc.Wpf.Hardware.Pickers;

[SuppressMessage("Naming", "CA1721:Property names should not match get methods", Justification = "OK.")]
[SuppressMessage("Major Code Smell", "S1172:Unused method parameters should be removed", Justification = "OK.")]
public partial class ProcessPicker
{
    private readonly IProcessService service;

    /// <summary>
    /// Gets or sets how often the process list is polled. <see langword="null"/> (default) keeps the service's own setting;
    /// a value is pushed to the service immediately.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnPollingIntervalChanged))]
    private TimeSpan? pollingInterval;

    /// <summary>
    /// Gets or sets whether only processes with a main window are listed. <see langword="null"/> (default) keeps the service's own setting;
    /// a value is pushed to the service immediately.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnOnlyWithMainWindowChanged))]
    private bool? onlyWithMainWindow;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProcessPicker"/> class.
    /// </summary>
    public ProcessPicker()
        : this(new ProcessService())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ProcessPicker"/> class on an existing service,
    /// e.g. to share one device watcher between several pickers or to supply a test double.
    /// The picker does not dispose the service.
    /// </summary>
    public ProcessPicker(IProcessService service)
    {
        this.service = service ?? throw new ArgumentNullException(nameof(service));

        Attach(
            service.Processes,
            service.StartWatching,
            service.StopWatching,
            service.RefreshAsync,
            watchOnlyWhileOpen: true);

        InitializeComponent();

        // Listing every process/window is expensive, so the list is polled only while it is open.
        PartComboBox.DropDownOpened += OnDropDownOpened;
        PartComboBox.DropDownClosed += OnDropDownClosed;

        Processes = service.Processes;
        ApplyResolvedItemTemplate();
    }

    /// <summary>
    /// Gets the running processes known to the picker's service.
    /// </summary>
    public ObservableCollection<RunningProcessInfo> Processes { get; }

    /// <summary>
    /// Gets the service that enumerates and monitors the running processes.
    /// </summary>
    public IProcessService Service => service;

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new ProcessPickerAutomationPeer(this);

    private static void OnPollingIntervalChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is TimeSpan value)
        {
            ((ProcessPicker)d).service.PollingInterval = value;
        }
    }

    private static void OnOnlyWithMainWindowChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is bool value)
        {
            ((ProcessPicker)d).service.OnlyWithMainWindow = value;
        }
    }

    private async void OnDropDownOpened(
        object? sender,
        EventArgs e)
        => await Controller.DropDownOpenedAsync();

    private void OnDropDownClosed(
        object? sender,
        EventArgs e)
        => Controller.DropDownClosed();
}