namespace Atc.Wpf.Sample.SamplesWpfForms.LabelControls;

/// <summary>
/// A view model that keeps its own rules (data annotations) and reports their errors through
/// <see cref="INotifyDataErrorInfo"/>, as every Atc.XamlToolkit <see cref="ViewModelBase"/> can. The Label fields bound
/// to it show the errors in their message row.
/// </summary>
public sealed class LabelViewModelValidationViewModel : ViewModelBase
{
    private string name = string.Empty;
    private string email = string.Empty;
    private int age;
    private string countryKey = string.Empty;
    private bool acceptTerms;
    private string summary = string.Empty;

    public LabelViewModelValidationViewModel()
    {
        InitializeValidation(validateOnPropertyChanged: true, validateAllPropertiesOnInit: false);
        ValidateAllCommand = new RelayCommand(ValidateAll);
        ClearCommand = new RelayCommand(Clear);
    }

    public IRelayCommand ValidateAllCommand { get; }

    public IRelayCommand ClearCommand { get; }

    /// <summary>
    /// A Dictionary underneath, which is what LabelComboBox.Items takes.
    /// </summary>
    public IDictionary<string, string> Countries { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["DK"] = "Denmark",
        ["DE"] = "Germany",
        ["SE"] = "Sweden",
    };

    [Required(ErrorMessage = "The view model needs a name.")]
    [MinLength(3, ErrorMessage = "The view model wants at least 3 letters.")]
    public string Name
    {
        get => name;
        set
        {
            name = value;
            RaisePropertyChanged();
        }
    }

    [EmailAddress(ErrorMessage = "The view model wants an e-mail address.")]
    public string Email
    {
        get => email;
        set
        {
            email = value;
            RaisePropertyChanged();
        }
    }

    [Range(18, 120, ErrorMessage = "The view model wants an age from 18 to 120.")]
    public int Age
    {
        get => age;
        set
        {
            age = value;
            RaisePropertyChanged();
        }
    }

    [Required(ErrorMessage = "The view model needs a country.")]
    public string CountryKey
    {
        get => countryKey;
        set
        {
            countryKey = value;
            RaisePropertyChanged();
        }
    }

    [Range(typeof(bool), "true", "true", ErrorMessage = "The view model needs the terms accepted.")]
    public bool AcceptTerms
    {
        get => acceptTerms;
        set
        {
            acceptTerms = value;
            RaisePropertyChanged();
        }
    }

    public string Summary
    {
        get => summary;
        private set
        {
            summary = value;
            RaisePropertyChanged();
        }
    }

    private void ValidateAll()
        => Summary = ValidateAllProperties()
            ? "The view model has no errors."
            : "The view model has errors: each field shows its own.";

    private void Clear()
    {
        ClearAllErrors();
        Summary = string.Empty;
    }
}