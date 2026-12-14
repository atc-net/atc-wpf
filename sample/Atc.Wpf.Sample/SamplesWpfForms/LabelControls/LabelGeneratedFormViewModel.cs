namespace Atc.Wpf.Sample.SamplesWpfForms.LabelControls;

/// <summary>
/// Shows a form generated from <see cref="GeneratedFormCustomer"/>: its texts follow the app's language, and what the
/// user types is written back to the model by each property's path, whatever its label says.
/// </summary>
public sealed partial class LabelGeneratedFormViewModel : ViewModelBase
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    private readonly LabelInputFormPanelSettings formPanelSettings = new()
    {
        UseGroupBox = true,
    };

    private GeneratedFormCustomer customer = new();
    private LabelControlsForm form;

    [ObservableProperty]
    private LabelInputFormPanel formPanel;

    [ObservableProperty]
    private string json;

    public LabelGeneratedFormViewModel()
    {
        form = CreateForm(customer);
        formPanel = new LabelInputFormPanel(formPanelSettings, form);
        json = JsonSerializer.Serialize(customer, JsonOptions);
    }

    private static LabelControlsForm CreateForm(GeneratedFormCustomer model)
    {
        var labelControlsForm = new LabelControlsForm();
        labelControlsForm.AddColumn(ModelToLabelControlExtractor.Extract(model));
        return labelControlsForm;
    }

    [RelayCommand]
    private void WriteBack()
    {
        customer = LabelControlsFormToModelWriter.Update(customer, form);
        Json = JsonSerializer.Serialize(customer, JsonOptions);
    }

    [RelayCommand]
    private void OpenInDialog()
    {
        var dialogBox = new InputFormDialogBox(
            Application.Current.MainWindow!,
            CreateForm(customer));

        if (dialogBox.ShowDialog() != true)
        {
            return;
        }

        customer = LabelControlsFormToModelWriter.Update(customer, dialogBox.Data);
        Json = JsonSerializer.Serialize(customer, JsonOptions);

        form = CreateForm(customer);
        FormPanel = new LabelInputFormPanel(formPanelSettings, form);
    }
}