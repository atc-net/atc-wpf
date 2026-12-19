namespace Atc.Wpf.Forms.Tests.TestSupport;

/// <summary>
/// A view model on Atc.XamlToolkit's <see cref="Atc.XamlToolkit.Mvvm.ObservableValidator"/>: its data annotation rules are
/// checked as a property changes, and <see cref="RequireFutureStart"/> adds an error of its own.
/// </summary>
internal sealed class PersonViewModel : Atc.XamlToolkit.Mvvm.ObservableValidator
{
    private string? name;
    private int count = 1;
    private int age;
    private string? countryKey;
    private bool acceptTerms;
    private DateTime? startDate;

    public PersonViewModel()
        => InitializeValidation(validateOnPropertyChanged: true, validateAllPropertiesOnInit: false);

    [Required(ErrorMessage = "Name is required")]
    [MinLength(3, ErrorMessage = "At least 3 letters")]
    public string? Name
    {
        get => name;
        set
        {
            name = value;
            RaisePropertyChanged(nameof(Name));
        }
    }

    [Range(1, 10, ErrorMessage = "1 to 10")]
    public int Count
    {
        get => count;
        set
        {
            count = value;
            RaisePropertyChanged(nameof(Count));
        }
    }

    public int Age
    {
        get => age;
        set
        {
            age = value;
            RaisePropertyChanged(nameof(Age));
        }
    }

    [Required(ErrorMessage = "Pick a country")]
    public string? CountryKey
    {
        get => countryKey;
        set
        {
            countryKey = value;
            RaisePropertyChanged(nameof(CountryKey));
        }
    }

    [Range(typeof(bool), "true", "true", ErrorMessage = "Accept the terms")]
    public bool AcceptTerms
    {
        get => acceptTerms;
        set
        {
            acceptTerms = value;
            RaisePropertyChanged(nameof(AcceptTerms));
        }
    }

    public DateTime? StartDate
    {
        get => startDate;
        set
        {
            startDate = value;
            RaisePropertyChanged(nameof(StartDate));
        }
    }

    public void ClearAll()
        => ClearAllErrors();

    public bool ValidateAll()
        => ValidateAllProperties();

    public void RequireFutureStart(string message)
        => AddError(nameof(StartDate), message);
}