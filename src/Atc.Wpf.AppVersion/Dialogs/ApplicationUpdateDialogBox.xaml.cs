namespace Atc.Wpf.AppVersion.Dialogs;

/// <summary>
/// The Check for updates dialog: checks when it opens and shows the installed and latest versions, the result
/// ("You are using the latest version", "A new version is available" or "Could not check for updates"), the
/// release notes rendered from markdown, and an update button that runs
/// <see cref="IApplicationUpdateService.ApplyUpdate"/>.
/// </summary>
public partial class ApplicationUpdateDialogBox
{
    private readonly ApplicationUpdateDialogViewModel model;

    /// <summary>
    /// Initializes a new instance of the <see cref="ApplicationUpdateDialogBox"/> class.
    /// </summary>
    /// <param name="owningWindow">The owner window; <see langword="null"/> centres the dialog on the screen.</param>
    /// <param name="updateService">The update service.</param>
    /// <param name="aboutSettings">The application name and icon to show; <see langword="null"/> uses the defaults.</param>
    public ApplicationUpdateDialogBox(
        Window? owningWindow,
        IApplicationUpdateService updateService,
        AboutDialogBoxSettings? aboutSettings = null)
    {
        ArgumentNullException.ThrowIfNull(updateService);

        InitializeComponent();

        UpdateService = updateService;
        model = new ApplicationUpdateDialogViewModel(
            updateService,
            aboutSettings,
            owningWindow ?? Application.Current?.MainWindow);
        DataContext = model;

        DialogWindowHelper.ApplyOwner(this, owningWindow);

        Loaded += OnLoaded;
        Closed += OnClosed;
    }

    /// <summary>
    /// Gets the update service the dialog uses.
    /// </summary>
    public IApplicationUpdateService UpdateService { get; }

    /// <summary>
    /// Gets or sets a value indicating whether the dialog checks for updates when it opens. Default <see langword="true"/>.
    /// </summary>
    public bool CheckOnOpen { get; set; } = true;

    internal ApplicationUpdateDialogViewModel Model => model;

    private void OnLoaded(
        object sender,
        RoutedEventArgs e)
    {
        if (CheckOnOpen && model.CheckCommand.CanExecute(parameter: null))
        {
            model.CheckCommand.Execute(parameter: null);
        }
    }

    private void OnClosed(
        object? sender,
        EventArgs e)
        => model.Detach();

    private void OnCloseClicked(
        object sender,
        RoutedEventArgs e)
        => Close();
}