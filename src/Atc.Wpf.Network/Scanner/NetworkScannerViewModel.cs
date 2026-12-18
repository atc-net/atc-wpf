// ReSharper disable InvertIf
namespace Atc.Wpf.Network.Scanner;

/// <summary>
/// ViewModel for the network scanner control, providing IP range scanning functionality.
/// </summary>
public partial class NetworkScannerViewModel : ViewModelBase, IDisposable
{
    /// <summary>
    /// The default of <see cref="MaxAddressCount"/>: 65,536 addresses, a /16.
    /// </summary>
    public const int DefaultMaxAddressCount = 65_536;

    private const string ColumnPropertyPrefix = "Show";

    private static readonly PropertyInfo[] ColumnVisibilityProperties = typeof(NetworkScannerColumnsViewModel)
        .GetProperties(BindingFlags.Public | BindingFlags.Instance)
        .Where(x => x.PropertyType == typeof(bool) &&
                    x.CanWrite &&
                    x.Name.StartsWith(ColumnPropertyPrefix, StringComparison.Ordinal))
        .ToArray();

    private readonly ICollectionView view;
    private readonly Dispatcher dispatcher;
    private readonly ConcurrentQueue<PendingProgress> pendingProgress = new();
    private readonly Dictionary<IPAddress, NetworkHostViewModel> entriesByIp = [];
    private readonly Dictionary<IPAddress, NetworkKnownHost> knownHosts = [];
    private string? lastSortBy;
    private ListSortDirection lastDirection = ListSortDirection.Ascending;
    private DispatcherTimer? elapsedTimer;
    private Stopwatch? stopwatch;
    private int totalIpCount;
    private int progressDrainScheduled;
    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "Owned and disposed by the running Scan; Dispose only cancels it.")]
    private CancellationTokenSource? scanCancellation;
    private bool disposed;
    private Func<NetworkHostViewModel, bool>? hostFilter;
    private string? rangeCidr;
    private List<(IPAddress Start, IPAddress End)> cidrRanges = [];
    private bool defaultToFirstLocalNetwork;
    private IReadOnlyList<(IPAddress Start, IPAddress End)> scannedRanges = [];
    private bool isApplyingPendingProgress;
    private string? selectedLocalNetworkKey;

    /// <summary>
    /// Gets or sets the currently selected network host entry.
    /// </summary>
    [ObservableProperty(AfterChangedCallback = $"{nameof(EntrySelected)}?.Invoke(this, new {nameof(NetworkHostSelectedEventArgs)}({nameof(selectedEntry)}));")]
    private NetworkHostViewModel? selectedEntry;

    /// <summary>
    /// Gets or sets the column visibility settings.
    /// </summary>
    [ObservableProperty]
    private NetworkScannerColumnsViewModel columns;

    private NetworkScannerFilterViewModel filter;

    /// <summary>
    /// Gets or sets what the scanner checks on each address, and how long it waits.
    /// </summary>
    [ObservableProperty]
    private NetworkScannerOptionsViewModel options = new();

    /// <summary>
    /// Gets or sets the maximum value for the busy indicator progress bar.
    /// </summary>
    [ObservableProperty]
    private int busyIndicatorMaximumValue;

    /// <summary>
    /// Gets or sets the current value for the busy indicator progress bar.
    /// </summary>
    [ObservableProperty]
    private int busyIndicatorCurrentValue;

    /// <summary>
    /// Gets or sets the percentage value text for the busy indicator.
    /// </summary>
    [ObservableProperty]
    private string busyIndicatorPercentageValue = string.Empty;

    /// <summary>
    /// Gets or sets the completion time display string.
    /// </summary>
    [ObservableProperty]
    private string? completionTime;

    /// <summary>
    /// Gets or sets the starting IP address for the scan range.
    /// </summary>
    [ObservableProperty]
    private string? startIpAddress;

    /// <summary>
    /// Gets or sets the ending IP address for the scan range.
    /// </summary>
    [ObservableProperty]
    private string? endIpAddress;

    /// <summary>
    /// Gets or sets the list of port numbers to scan.
    /// </summary>
    [ObservableProperty(DependentPropertyNames = [nameof(PortsNumbersText)])]
    private List<ushort> portsNumbers = [];

    /// <summary>
    /// Gets or sets the selected port preset; selecting one sets <see cref="PortsNumbers"/>.
    /// </summary>
    [ObservableProperty(
        DependentPropertyNames = [nameof(SelectedPortPresetKey)],
        AfterChangedCallback = nameof(ApplySelectedPortPreset))]
    private NetworkPortPreset? selectedPortPreset;

    /// <summary>
    /// Gets or sets the entry count information display string.
    /// </summary>
    [ObservableProperty]
    private string entryCountInfo = "0 / 0";

    /// <summary>
    /// Gets or sets the error message from the last scan operation.
    /// </summary>
    /// <value>The error message, or <c>null</c> if no error occurred.</value>
    [ObservableProperty(DependentPropertyNames = [nameof(HasError)])]
    private string? errorMessage;

    /// <summary>
    /// Gets a value indicating whether there is an error message to display.
    /// </summary>
    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    /// <summary>
    /// Initializes a new instance of the <see cref="NetworkScannerViewModel"/> class.
    /// </summary>
    public NetworkScannerViewModel()
    {
        dispatcher = Application.Current?.Dispatcher ?? Dispatcher.CurrentDispatcher;
        Entries = [];
        columns = new NetworkScannerColumnsViewModel();
        filter = new NetworkScannerFilterViewModel();
        ScannerFactory = CreateDefaultScanner;
        PortPresets.CollectionChanged += (_, _) => RaisePropertyChanged(nameof(PortPresetItems));
        LocalNetworks.CollectionChanged += (_, _) => RaisePropertyChanged(nameof(LocalNetworkItems));

        foreach (var localNetwork in GetLocalNetworksOrEmpty())
        {
            LocalNetworks.Add(localNetwork);
        }

        filter.PropertyChanged += OnFilterPropertyChanged;
        view = CollectionViewSource.GetDefaultView(Entries);
        view.Filter = IsEntryVisible;

        // Re-evaluate the filter for a single entry when the properties it depends on change,
        // instead of resetting the whole view on every scanner progress report.
        if (view is ICollectionViewLiveShaping { CanChangeLiveFiltering: true } liveShaping)
        {
            liveShaping.LiveFilteringProperties.Add(nameof(NetworkHostViewModel.PingStatus));
            liveShaping.LiveFilteringProperties.Add(nameof(NetworkHostViewModel.OpenPortNumbers));
            liveShaping.LiveFilteringProperties.Add(nameof(NetworkHostViewModel.HasConnection));
            liveShaping.LiveFilteringProperties.Add(nameof(NetworkHostViewModel.DeviceName));
            liveShaping.LiveFilteringProperties.Add(nameof(NetworkHostViewModel.Model));
            liveShaping.LiveFilteringProperties.Add(nameof(NetworkHostViewModel.Services));
            liveShaping.LiveFilteringProperties.Add(nameof(NetworkHostViewModel.IsOnvifDevice));
            liveShaping.IsLiveFiltering = true;
        }

        // Live filtering applies its changes asynchronously; keep the visible count in step with the view.
        ((INotifyCollectionChanged)view).CollectionChanged += (_, _) =>
        {
            // While a batch of reports is applied, the count is updated once at the end instead.
            if (!isApplyingPendingProgress)
            {
                UpdateEntryCountInfo();
            }
        };

        if (XamlToolkit.Helpers.DesignModeHelper.IsInDesignMode)
        {
            Entries.AddRange(DesignModeHelper.CreateNetworkHostInfoList());
        }
    }

    /// <summary>
    /// Occurs when a network host entry is selected.
    /// </summary>
    public event EventHandler<NetworkHostSelectedEventArgs>? EntrySelected;

    /// <summary>
    /// Gets or sets a callback that adjusts the scanner configuration after <see cref="Options"/> is applied,
    /// for settings the options don't cover.
    /// </summary>
    public Action<IPScannerConfig>? ConfigureScanner { get; set; }

    /// <summary>
    /// Gets or sets the factory that creates the scanner for each scan.
    /// </summary>
    /// <remarks>
    /// By default an <see cref="IPScanner"/> with <see cref="Logger"/> and <see cref="MacAddressVendorLookup"/>.
    /// The scanner is disposed after the scan when it implements <see cref="IDisposable"/>.
    /// </remarks>
    public Func<IPScannerConfig, IIPScanner> ScannerFactory { get; set; }

    /// <summary>
    /// Gets or sets the logger the default scanner writes to.
    /// </summary>
    public ILogger? Logger { get; set; }

    /// <summary>
    /// Gets or sets the MAC address vendor lookup the default scanner uses, such as
    /// <see cref="IeeeOuiMacAddressVendorLookup"/> to look up vendors offline.
    /// </summary>
    /// <remarks>
    /// When <c>null</c>, vendors are looked up online at macvendors.com.
    /// </remarks>
    public IMacAddressVendorLookup? MacAddressVendorLookup { get; set; }

    /// <summary>
    /// Occurs when the first report for an address arrives and its row is added.
    /// </summary>
    public event EventHandler<NetworkHostEventArgs>? HostFound;

    /// <summary>
    /// Occurs when a later report for an address arrives and its row is updated.
    /// </summary>
    public event EventHandler<NetworkHostEventArgs>? HostUpdated;

    /// <summary>
    /// Occurs when the scanner is done with an address.
    /// </summary>
    public event EventHandler<NetworkHostEventArgs>? HostCompleted;

    /// <summary>
    /// Occurs when a scan starts.
    /// </summary>
    public event EventHandler? ScanStarted;

    /// <summary>
    /// Occurs when a scan ends, whether it completed, was cancelled or failed.
    /// </summary>
    public event EventHandler<NetworkScanCompletedEventArgs>? ScanCompleted;

    /// <summary>
    /// Occurs when the user asks to connect to the selected host with VNC; the app opens the viewer.
    /// </summary>
    public event EventHandler<NetworkHostConnectEventArgs>? VncRequested;

    /// <summary>
    /// Occurs when the user asks to trace the route to the selected host; the app opens a <c>TracerouteView</c>.
    /// </summary>
    public event EventHandler<NetworkHostSelectedEventArgs>? TracerouteRequested;

    /// <summary>
    /// Gets or sets a value indicating whether the Remote Desktop action is offered for hosts with port 3389 open.
    /// </summary>
    public bool AllowRemoteDesktop { get; set; }

    /// <summary>
    /// Gets or sets how Remote Desktop is started for an address; by default <c>mstsc /v:address</c>.
    /// </summary>
    public Action<IPAddress> RemoteDesktopLauncher { get; set; } = StartRemoteDesktop;

    /// <summary>
    /// Gets the hosts earlier scans found with a MAC address that stopped answering in a later scan of their range,
    /// so they can be woken with Wake-on-LAN.
    /// </summary>
    public ObservableCollection<NetworkKnownHost> OfflineHosts { get; } = [];

    /// <summary>
    /// Gets or sets how a web interface is opened; by default in the default browser.
    /// </summary>
    public Action<Uri> OpenUrl { get; set; } = OpenInDefaultBrowser;

    /// <summary>
    /// Gets or sets how a Wake-on-LAN packet is sent to a MAC address; by default as a broadcast on port 9.
    /// </summary>
    public Func<string, CancellationToken, Task> WakeOnLanSender { get; set; } = (macAddress, cancellationToken)
        => WakeOnLanHelper.SendMagicPacket(macAddress, cancellationToken: cancellationToken);

    /// <summary>
    /// Gets or sets the most addresses one scan covers without asking, all its ranges together. A scan of more asks
    /// first (No is the default), through <see cref="DialogService"/> or else a dialog box owned by the app's window,
    /// and scans nothing when the answer is No. With no window to ask in, it ends at once with
    /// <see cref="ErrorMessage"/>. The default is <see cref="DefaultMaxAddressCount"/> (a /16);
    /// <see cref="int.MaxValue"/> never asks.
    /// </summary>
    public int MaxAddressCount { get; set; } = DefaultMaxAddressCount;

    /// <summary>
    /// Gets or sets the dialog service that asks before a scan of more than <see cref="MaxAddressCount"/> addresses
    /// and shows the error when the Export command cannot write its file, such as an
    /// <see cref="InWindowDialogService"/> the app already has. Without one, a dialog box owned by the app's window
    /// asks or shows the error; with no window either, a failed export shows nothing.
    /// </summary>
    public Atc.Wpf.Dialogs.IDialogService? DialogService { get; set; }

    /// <summary>
    /// Gets or sets an extra filter for the rows: hosts it returns <c>false</c> for are hidden.
    /// </summary>
    public Func<NetworkHostViewModel, bool>? HostFilter
    {
        get => hostFilter;
        set
        {
            hostFilter = value;
            FilterChange();
        }
    }

    /// <summary>
    /// Gets or sets the filter settings. A new filter applies at once, and its check boxes filter the rows as
    /// the first one's do.
    /// </summary>
    /// <exception cref="ArgumentNullException">The value is <see langword="null"/>.</exception>
    public NetworkScannerFilterViewModel Filter
    {
        get => filter;
        set
        {
            ArgumentNullException.ThrowIfNull(value);

            if (ReferenceEquals(filter, value))
            {
                return;
            }

            filter.PropertyChanged -= OnFilterPropertyChanged;
            filter = value;

            if (!disposed)
            {
                filter.PropertyChanged += OnFilterPropertyChanged;
            }

            RaisePropertyChanged();
            FilterChange();
        }
    }

    /// <summary>
    /// Gets the collection of discovered network host entries.
    /// </summary>
    public ObservableCollectionEx<NetworkHostViewModel> Entries { get; }

    [RelayCommand]
    private void FilterChange()
    {
        view.Refresh();
        UpdateEntryCountInfo();
    }

    private bool IsEntryVisible(object item)
    {
        if (item is not NetworkHostViewModel entry)
        {
            return true;
        }

        if (filter.ShowOnlySuccess &&
            entry.PingStatus?.Status != IPStatus.Success)
        {
            return false;
        }

        if (filter.ShowOnlyWithOpenPorts &&
            !entry.OpenPortNumbers.Any())
        {
            return false;
        }

        if (filter.ShowOnlyReachable &&
            !entry.HasConnection)
        {
            return false;
        }

        return hostFilter?.Invoke(entry) ?? true;
    }

    [RelayCommand]
    private void Clear()
    {
        SelectedEntry = null;
        Entries.Clear();
        entriesByIp.Clear();
        totalIpCount = 0;
        UpdateEntryCountInfo();
    }

    private void OnFilterPropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
        => FilterChange();

    private void UpdateEntryCountInfo()
    {
        var filteredCount = view is CollectionView collectionView
            ? collectionView.Count
            : view.Cast<object>().Count();

        EntryCountInfo = $"{filteredCount} / {totalIpCount}";
    }

    /// <summary>
    /// Releases all resources used by this instance.
    /// </summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Releases the unmanaged resources and optionally releases the managed resources.
    /// </summary>
    /// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (disposed)
        {
            return;
        }

        disposed = true;

        if (disposing)
        {
            filter.PropertyChanged -= OnFilterPropertyChanged;
            scanCancellation?.Cancel();
            StopElapsedTimer();
            pendingProgress.Clear();
        }
    }

    private sealed record PendingProgress(
        IPScanResult LatestUpdate,
        int TasksToProcess,
        int TasksProcessed,
        double PercentageCompleted);
}