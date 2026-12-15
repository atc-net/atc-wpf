namespace Atc.Wpf.Forms.Tests.Extractors;

/// <summary>
/// A form generated from a model leaves out what [Display] hides, orders fields by [Display(Order)], gives
/// [Display(GroupName)] fields a group of their own, and heads groups with the model's display names.
/// </summary>
[Collection(nameof(FormatCultureTestGroup))]
public sealed class ModelToLabelControlExtractorDisplayTests : IDisposable
{
    private static readonly CultureInfo EnUs = CultureInfo.GetCultureInfo("en-US");
    private static readonly CultureInfo DaDk = CultureInfo.GetCultureInfo("da-DK");

    private readonly CultureInfo originalUiCulture = CultureManager.UiCulture;

    public void Dispose()
    {
        CultureManager.UiCulture = originalUiCulture;
        Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();
    }

    [StaFact]
    public void AHiddenProperty_IsLeftOut()
    {
        // Act
        var fields = ModelToLabelControlExtractor.Extract(new OrderedModel());

        // Assert
        Assert.DoesNotContain(fields, x => string.Equals(Path(x), nameof(OrderedModel.Id), StringComparison.Ordinal));
    }

    [StaFact]
    public void Order_SortsTheFields_TheRestKeepTheirPlace()
    {
        // Act
        var fields = ModelToLabelControlExtractor.Extract(new OrderedModel());

        // Assert
        Assert.Equal("B|A|C", string.Join("|", fields.Select(Path)));
    }

    [StaFact]
    public void ANestedPropertysOrder_PlacesItsGroup()
    {
        // Act
        var fields = ModelToLabelControlExtractor.Extract(new NestedOrderModel());

        // Assert
        Assert.Equal("Home.Street|First", string.Join("|", fields.Select(Path)));
    }

    [StaFact]
    public void GroupName_PutsTheFieldInItsOwnGroup_AndItStillWritesBack()
    {
        // Arrange
        CultureManager.UiCulture = DaDk;

        // Act
        var fields = ModelToLabelControlExtractor.Extract(new ContactModel());
        var email = (LabelTextBox)Single(fields, nameof(ContactModel.Email));
        email.Text = "ann@example.com";
        var form = new LabelControlsForm();
        form.AddColumn(fields);
        var keyValues = form.GetKeyValues();
        var actual = LabelControlsFormToModelWriter.Update(new ContactModel(), keyValues);

        // Assert
        Assert.Equal("ContactModel.Contact", email.GroupIdentifier);
        Assert.Equal("Kontakt", email.GroupHeader);
        Assert.Equal("ContactModel", Single(fields, nameof(ContactModel.Name)).GroupIdentifier);
        Assert.Contains("ContactModel.Email", keyValues.Keys, StringComparer.Ordinal);
        Assert.Equal("ann@example.com", actual.Email);
    }

    [StaFact]
    public void TwoGroupNamesWithTheSameText_StayApart()
    {
        // Arrange
        CultureManager.UiCulture = DaDk;

        // Act
        var fields = ModelToLabelControlExtractor.Extract(new ContactModel());
        var email = (LabelControlBase)Single(fields, nameof(ContactModel.Email));
        var phone = (LabelControlBase)Single(fields, nameof(ContactModel.Phone));

        // Assert
        Assert.Equal(email.GroupHeader, phone.GroupHeader);
        Assert.False(string.Equals(email.GroupIdentifier, phone.GroupIdentifier, StringComparison.Ordinal));
    }

    [StaFact]
    public void ANamedGroupsHeader_FollowsASwitch()
    {
        // Arrange
        CultureManager.UiCulture = EnUs;
        var fields = ModelToLabelControlExtractor.Extract(new ContactModel());
        var email = (LabelControlBase)Single(fields, nameof(ContactModel.Email));

        // Act
        CultureManager.UiCulture = DaDk;
        DispatcherPump.Idle();

        // Assert
        Assert.Equal("Kontakt", email.GroupHeader);
    }

    [StaFact]
    public void ANestedTypesHeader_IsTheNestedPropertysName()
    {
        // Arrange
        CultureManager.UiCulture = DaDk;

        // Act
        var fields = ModelToLabelControlExtractor.Extract(new HomeModel());

        // Assert
        var homeFields = fields.Where(x => Path(x).StartsWith("Home.", StringComparison.Ordinal)).Cast<LabelControlBase>().ToList();
        Assert.Equal(2, homeFields.Count);
        Assert.All(homeFields, x => Assert.Equal("Hjemadresse", x.GroupHeader));
        Assert.All(homeFields, x => Assert.Equal("HomeModel.Home", x.GroupIdentifier));
        Assert.Equal(string.Empty, ((LabelControlBase)Single(fields, nameof(HomeModel.Name))).GroupHeader);
    }

    [StaFact]
    public void ANestedTypesHeader_FallsBackToItsClassDisplayName()
    {
        // Act
        var fields = ModelToLabelControlExtractor.Extract(new HomeModel());

        // Assert
        var workFields = fields.Where(x => Path(x).StartsWith("Work.", StringComparison.Ordinal)).Cast<LabelControlBase>().ToList();
        Assert.NotEmpty(workFields);
        Assert.All(workFields, x => Assert.Equal("Adresse", x.GroupHeader));
    }

    [StaFact]
    public void TheRootTypesHeader_IsItsClassDisplayName()
    {
        // Act
        var named = ModelToLabelControlExtractor.Extract(new NamedModel());
        var plain = ModelToLabelControlExtractor.Extract(new OrderedModel());

        // Assert
        Assert.All(named, x => Assert.Equal("Kunde", ((LabelControlBase)x).GroupHeader));
        Assert.All(plain, x => Assert.Equal(string.Empty, ((LabelControlBase)x).GroupHeader));
    }

    [StaFact]
    public void AModelWithoutTheNewAttributes_IsExtractedAsBefore()
    {
        // Act
        var fields = ModelToLabelControlExtractor.Extract(new Account());
        var form = new LabelControlsForm();
        form.AddColumn(fields);

        // Assert
        Assert.Equal(
            "Account/Account.Id|Account/Account.AccountNumber|Account/Account.CreatedDate|" +
            "Account.PrimaryContactPerson/Account.PrimaryContactPerson.FirstName|" +
            "Account.PrimaryContactPerson/Account.PrimaryContactPerson.LastName|" +
            "Account.PrimaryContactPerson/Account.PrimaryContactPerson.Age|" +
            "Account.PrimaryContactPerson.Address/Account.PrimaryContactPerson.Address.StreetName|" +
            "Account.PrimaryContactPerson.Address/Account.PrimaryContactPerson.Address.CityName|" +
            "Account.PrimaryContactPerson.Address/Account.PrimaryContactPerson.Address.PostalCode|" +
            "Account.PrimaryContactPerson.Address/Account.PrimaryContactPerson.Address.Country|" +
            "Account/Account.FirstDayOfWeek",
            string.Join("|", fields.Select(x => $"{x.GroupIdentifier}/{x.GetFullIdentifier()}")));
        Assert.Equal(
            "Account.Id|Account.CreatedDate|Account.FirstDayOfWeek|Account.PrimaryContactPerson.Age",
            string.Join("|", form.GetKeyValues().Keys));
        Assert.All(fields, x => Assert.Equal(string.Empty, ((LabelControlBase)x).GroupHeader));
    }

    private static string Path(ILabelControlBase field)
        => ((LabelControlBase)field).ModelPropertyPath;

    private static ILabelControlBase Single(
        IList<ILabelControlBase> fields,
        string path)
        => Assert.Single(fields, x => string.Equals(Path(x), path, StringComparison.Ordinal));

    internal sealed class OrderedModel
    {
        [Display(AutoGenerateField = false)]
        public Guid Id { get; set; }

        public string A { get; set; } = string.Empty;

        [Display(Order = 1)]
        public string B { get; set; } = string.Empty;

        [Display(Order = 20000)]
        public string C { get; set; } = string.Empty;
    }

    internal sealed class NestedOrderModel
    {
        public string First { get; set; } = string.Empty;

        [Display(Order = 1)]
        public StreetModel Home { get; set; } = new();
    }

    internal sealed class StreetModel
    {
        public string Street { get; set; } = string.Empty;
    }

    internal sealed class ContactModel
    {
        public string Name { get; set; } = string.Empty;

        [Display(GroupName = "Contact", ResourceType = typeof(FakeTexts))]
        public string Email { get; set; } = string.Empty;

        [Display(GroupName = "Kontakt", ResourceType = typeof(FakeTexts))]
        public string Phone { get; set; } = string.Empty;
    }

    internal sealed class HomeModel
    {
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Address", ResourceType = typeof(FakeTexts))]
        public PlainAddress Home { get; set; } = new();

        public LabeledAddress Work { get; set; } = new();
    }

    internal sealed class PlainAddress
    {
        public string Street { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;
    }

    [DisplayName("Adresse")]
    internal sealed class LabeledAddress
    {
        public string Street { get; set; } = string.Empty;
    }

    [DisplayName("Kunde")]
    internal sealed class NamedModel
    {
        public string Name { get; set; } = string.Empty;
    }
}