namespace Atc.Wpf.Sample.SamplesWpfForms.LabelControls;

/// <summary>
/// The address inside <see cref="GeneratedFormCustomer"/>: a nested model gets a group box of its own, headed by the
/// display name of the property that holds it.
/// </summary>
public sealed class GeneratedFormAddress
{
    [Display(Name = "Street", ResourceType = typeof(GeneratedFormTexts))]
    public string Street { get; set; } = "Strandvejen 1";

    [Display(Name = "PostalCode", ResourceType = typeof(GeneratedFormTexts))]
    public string PostalCode { get; set; } = "2900";

    [Display(Name = "City", ResourceType = typeof(GeneratedFormTexts))]
    public string City { get; set; } = "Hellerup";
}