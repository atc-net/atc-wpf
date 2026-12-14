// ReSharper disable UnusedParameter.Local
namespace Atc.Wpf.Hardware.Pickers;

[SuppressMessage("Naming", "CA1721:Property names should not match get methods", Justification = "OK.")]
[SuppressMessage("Major Code Smell", "S1172:Unused method parameters should be removed", Justification = "OK.")]
public partial class WindowPicker
{
    private readonly IWindowService service;

    /// <summary>
    /// Gets or sets how often the window list is polled. <see langword="null"/> (default) keeps the service's own setting;
    /// a value is pushed to the service immediately.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnPollingIntervalChanged))]
    private TimeSpan? pollingInterval;

    /// <summary>
    /// Gets or sets whether only visible windows with a title are listed. <see langword="null"/> (default) keeps the service's own setting;
    /// a value is pushed to the service immediately.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnOnlyVisibleWithTitleChanged))]
    private bool? onlyVisibleWithTitle;

    /// <summary>
    /// Initializes a new instance of the <see cref="WindowPicker"/> class.
    /// </summary>
    public WindowPicker()
        : this(new WindowService())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WindowPicker"/> class on an existing service,
    /// e.g. to share one device watcher between several pickers or to supply a test double.
    /// The picker does not dispose the service.
    /// </summary>
    public WindowPicker(IWindowService service)
    {
        this.service = service ?? throw new ArgumentNullException(nameof(service));

        Attach(
            service.Windows,
            service.StartWatching,
            service.StopWatching,
            service.RefreshAsync,
            watchOnlyWhileOpen: true);

        InitializeComponent();

        // Listing every process/window is expensive, so the list is polled only while it is open.
        PartComboBox.DropDownOpened += OnDropDownOpened;
        PartComboBox.DropDownClosed += OnDropDownClosed;

        Windows = service.Windows;
        ApplyResolvedItemTemplate();
    }

    /// <summary>
    /// Gets the top-level windows known to the picker's service.
    /// </summary>
    public ObservableCollection<TopLevelWindowInfo> Windows { get; }

    /// <summary>
    /// Gets the service that enumerates and monitors the top-level windows.
    /// </summary>
    public IWindowService Service => service;

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new WindowPickerAutomationPeer(this);

    private static void OnPollingIntervalChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is TimeSpan value)
        {
            ((WindowPicker)d).service.PollingInterval = value;
        }
    }

    private static void OnOnlyVisibleWithTitleChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is bool value)
        {
            ((WindowPicker)d).service.OnlyVisibleWithTitle = value;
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