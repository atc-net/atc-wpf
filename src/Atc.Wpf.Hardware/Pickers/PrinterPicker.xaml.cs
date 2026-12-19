// ReSharper disable UnusedParameter.Local
namespace Atc.Wpf.Hardware.Pickers;

[SuppressMessage("Naming", "CA1721:Property names should not match get methods", Justification = "OK.")]
[SuppressMessage("Major Code Smell", "S1172:Unused method parameters should be removed", Justification = "OK.")]
public partial class PrinterPicker
{
    private readonly IPrinterService service;

    /// <summary>
    /// Gets or sets how often the printer list is polled. <see langword="null"/> (default) keeps the service's own setting;
    /// a value is pushed to the service immediately.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnPollingIntervalChanged))]
    private TimeSpan? pollingInterval;

    /// <summary>
    /// Initializes a new instance of the <see cref="PrinterPicker"/> class.
    /// </summary>
    public PrinterPicker()
        : this(new PrinterService())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PrinterPicker"/> class on an existing service,
    /// e.g. to share one device watcher between several pickers or to supply a test double.
    /// The picker does not dispose the service.
    /// </summary>
    public PrinterPicker(IPrinterService service)
    {
        this.service = service ?? throw new ArgumentNullException(nameof(service));

        Attach(
            service.Printers,
            service.StartWatching,
            service.StopWatching,
            service.RefreshAsync);

        InitializeComponent();

        Printers = service.Printers;
        ApplyResolvedItemTemplate();
    }

    /// <summary>
    /// Gets the installed printers known to the picker's service.
    /// </summary>
    public ObservableCollection<PrinterInfo> Printers { get; }

    /// <summary>
    /// Gets the service that enumerates and monitors the installed printers.
    /// </summary>
    public IPrinterService Service => service;

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new PrinterPickerAutomationPeer(this);

    private static void OnPollingIntervalChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is TimeSpan value)
        {
            ((PrinterPicker)d).service.PollingInterval = value;
        }
    }
}