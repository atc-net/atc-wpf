namespace Atc.Wpf.Sample.SamplesWpfForms.LabelControls;

/// <summary>
/// A model whose generated form takes everything from its attributes: labels and the e-mail's watermark in the app's
/// language, the customer number first, the contact fields in a group of their own, and no field for the id.
/// </summary>
[GeneratedFormDisplayName("Customer")]
public sealed class GeneratedFormCustomer
{
    [Display(AutoGenerateField = false)]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Display(Name = "FirstName", ResourceType = typeof(GeneratedFormTexts), Order = 2)]
    public string FirstName { get; set; } = "Ann";

    [Display(Name = "LastName", ResourceType = typeof(GeneratedFormTexts), Order = 3)]
    public string LastName { get; set; } = "Jensen";

    [Display(Name = "Email", Prompt = "EmailPrompt", GroupName = "Contact", ResourceType = typeof(GeneratedFormTexts))]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Phone", GroupName = "Contact", ResourceType = typeof(GeneratedFormTexts))]
    public string Phone { get; set; } = string.Empty;

    [Display(Name = "HomeAddress", ResourceType = typeof(GeneratedFormTexts))]
    public GeneratedFormAddress Home { get; set; } = new();

    /// <summary>
    /// Declared last, shown first.
    /// </summary>
    [Display(Name = "CustomerNumber", ResourceType = typeof(GeneratedFormTexts), Order = 1)]
    public int CustomerNumber { get; set; } = 1001;
}