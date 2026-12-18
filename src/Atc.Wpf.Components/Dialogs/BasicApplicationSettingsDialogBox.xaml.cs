namespace Atc.Wpf.Components.Dialogs;

public partial class BasicApplicationSettingsDialogBox
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BasicApplicationSettingsDialogBox"/> class.
    /// </summary>
    public BasicApplicationSettingsDialogBox()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BasicApplicationSettingsDialogBox"/> class
    /// using the given view model as data context.
    /// </summary>
    public BasicApplicationSettingsDialogBox(
        IBasicApplicationSettingsDialogBoxViewModel viewModel)
    {
        InitializeComponent();

        DataContext = viewModel;
        Closed += (_, _) => (DataContext as IDisposable)?.Dispose();
    }

    /// <inheritdoc />
    protected override void OnInitialized(EventArgs e)
    {
        base.OnInitialized(e);

        UseFluentButtons();
    }

    /// <summary>
    /// Gets the edited application settings serialized as JSON, or <c>"{}"</c> when the data context
    /// is not a <see cref="BasicApplicationSettingsDialogBoxViewModel"/>.
    /// </summary>
    public string GetDataAsJson()
        => DataContext is BasicApplicationSettingsDialogBoxViewModel vm
            ? vm.ToJson()
            : "{}";

    /// <summary>
    /// In the Fluent look, OK and Cancel take the Fluent button style's size and brushes (OK, the default button, in
    /// the accent) and the footer shares its width between them. In the Classic look they keep the size and brushes
    /// they are written with.
    /// </summary>
    private void UseFluentButtons()
    {
        if (Atc.Wpf.Theming.Theming.AtcLooks.FindLook(this) != Atc.Wpf.Theming.AtcLook.Fluent)
        {
            return;
        }

        foreach (var button in new[] { OkButton, CancelButton })
        {
            button.ClearValue(WidthProperty);
            button.ClearValue(HeightProperty);
            button.ClearValue(BackgroundProperty);
            button.ClearValue(ForegroundProperty);
        }
    }
}