namespace Atc.Wpf.AppVersion.Controls;

/// <summary>
/// Tells the user that a newer version is available, e.g. <c>Update available: 1.4.0</c>, with a calm pulse.
/// It is collapsed until <see cref="IApplicationUpdateService.IsUpdateAvailable"/> is set.
/// A click runs <see cref="Command"/>, or else opens the Check for updates dialog through
/// <see cref="DialogService"/>, so the user sees the release notes before downloading, or else applies the update.
/// </summary>
/// <remarks>
/// It is a plain control: place it in a WPF <c>StatusBar</c>, a Fluent <c>StatusBar</c>, a toolbar or, with
/// <see cref="Mode"/> <see cref="ApplicationUpdateNoticeMode.Banner"/>, on top of the window content.
/// Its automation id is <see cref="DefaultAutomationId"/> unless the application sets its own.
/// </remarks>
[TemplatePart(Name = PartButton, Type = typeof(ButtonBase))]
public partial class ApplicationUpdateNotice : Control
{
    /// <summary>
    /// The automation id the notice has unless the application sets <see cref="AutomationProperties.AutomationIdProperty"/>.
    /// </summary>
    public const string DefaultAutomationId = "ApplicationUpdateNotice";

    private const string PartButton = "PART_Button";

    private static readonly DependencyPropertyKey IsUpdateAvailablePropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(IsUpdateAvailable),
        typeof(bool),
        typeof(ApplicationUpdateNotice),
        new PropertyMetadata(BooleanBoxes.FalseBox));

    private static readonly DependencyPropertyKey IsPulseActivePropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(IsPulseActive),
        typeof(bool),
        typeof(ApplicationUpdateNotice),
        new PropertyMetadata(BooleanBoxes.FalseBox));

    private static readonly DependencyPropertyKey TextPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(Text),
        typeof(string),
        typeof(ApplicationUpdateNotice),
        new PropertyMetadata(string.Empty));

    /// <summary>
    /// Identifies the <see cref="IsUpdateAvailable"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IsUpdateAvailableProperty = IsUpdateAvailablePropertyKey.DependencyProperty;

    /// <summary>
    /// Identifies the <see cref="IsPulseActive"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IsPulseActiveProperty = IsPulseActivePropertyKey.DependencyProperty;

    /// <summary>
    /// Identifies the <see cref="Text"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty TextProperty = TextPropertyKey.DependencyProperty;

    /// <summary>
    /// Gets or sets the update service whose result the notice shows.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnUpdateServiceChanged))]
    private IApplicationUpdateService? updateService;

    /// <summary>
    /// Gets or sets the dialog service; a click opens its Check for updates dialog unless <see cref="Command"/> is set.
    /// </summary>
    [DependencyProperty]
    private IAppVersionDialogService? dialogService;

    /// <summary>
    /// Gets or sets the command a click runs instead of opening the Check for updates dialog.
    /// </summary>
    [DependencyProperty]
    private ICommand? command;

    /// <summary>
    /// Gets or sets a value indicating whether the notice pulses gently while it is shown. Default <see langword="true"/>.
    /// </summary>
    [DependencyProperty(DefaultValue = true, PropertyChangedCallback = nameof(OnIsPulsingChanged))]
    private bool isPulsing;

    /// <summary>
    /// Gets or sets how the notice looks. Default <see cref="ApplicationUpdateNoticeMode.StatusBar"/>.
    /// </summary>
    [DependencyProperty(DefaultValue = ApplicationUpdateNoticeMode.StatusBar)]
    private ApplicationUpdateNoticeMode mode;

    static ApplicationUpdateNotice()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(ApplicationUpdateNotice),
            new FrameworkPropertyMetadata(typeof(ApplicationUpdateNotice)));
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ApplicationUpdateNotice"/> class.
    /// </summary>
    public ApplicationUpdateNotice()
    {
        ClickCommand = new RelayCommand(OnClick);
        CultureManager.UiCultureChanged += OnUiCultureChanged;
        Loaded += (_, _) => UpdatePulse();
        Unloaded += (_, _) => UpdatePulse();
    }

    /// <summary>
    /// Gets a value indicating whether a newer version is available (the notice is shown).
    /// </summary>
    public bool IsUpdateAvailable
    {
        get => (bool)GetValue(IsUpdateAvailableProperty);
        private set => SetValue(IsUpdateAvailablePropertyKey, BooleanBoxes.Box(value));
    }

    /// <summary>
    /// Gets a value indicating whether the pulse animation runs: an update is available, <see cref="IsPulsing"/> is
    /// set and the notice is loaded. The animation stops when the notice is unloaded.
    /// </summary>
    public bool IsPulseActive
    {
        get => (bool)GetValue(IsPulseActiveProperty);
        private set => SetValue(IsPulseActivePropertyKey, BooleanBoxes.Box(value));
    }

    /// <summary>
    /// Gets the translated text, e.g. <c>Update available: 1.4.0</c>.
    /// </summary>
    public string Text
    {
        get => (string)GetValue(TextProperty);
        private set => SetValue(TextPropertyKey, value);
    }

    /// <summary>
    /// Gets the command the template's button runs.
    /// </summary>
    public ICommand ClickCommand { get; }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new ApplicationUpdateNoticeAutomationPeer(this);

    internal void Invoke()
        => OnClick();

    private static void OnIsPulsingChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((ApplicationUpdateNotice)d).UpdatePulse();

    private static void OnUpdateServiceChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var notice = (ApplicationUpdateNotice)d;

        if (e.OldValue is INotifyPropertyChanged oldService)
        {
            PropertyChangedEventManager.RemoveHandler(oldService, notice.OnUpdateServicePropertyChanged, string.Empty);
        }

        if (e.NewValue is INotifyPropertyChanged newService)
        {
            PropertyChangedEventManager.AddHandler(newService, notice.OnUpdateServicePropertyChanged, string.Empty);
        }

        notice.Refresh();
    }

    private void OnUpdateServicePropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (Dispatcher.CheckAccess())
        {
            Refresh();
        }
        else
        {
            _ = Dispatcher.BeginInvoke(Refresh);
        }
    }

    private void OnUiCultureChanged(
        object? sender,
        UiCultureEventArgs e)
        => Refresh();

    private void Refresh()
    {
        var service = UpdateService;
        var release = service?.LatestRelease;

        IsUpdateAvailable = service?.IsUpdateAvailable == true;
        Text = release is null
            ? string.Empty
            : string.Format(
                CultureInfo.CurrentCulture,
                Translations.UpdateAvailable1,
                release.Version);
        ToolTip = IsUpdateAvailable
            ? Translations.UpdateAvailableMessage
            : null;
        UpdatePulse();
    }

    private void UpdatePulse()
        => IsPulseActive = IsUpdateAvailable && IsPulsing && IsLoaded;

    private void OnClick()
    {
        if (Command is { } custom)
        {
            if (custom.CanExecute(parameter: null))
            {
                custom.Execute(parameter: null);
            }

            return;
        }

        if (DialogService is { } dialogs)
        {
            dialogs.ShowCheckForUpdates(Window.GetWindow(this));
            return;
        }

        UpdateService?.ApplyUpdate();
    }
}