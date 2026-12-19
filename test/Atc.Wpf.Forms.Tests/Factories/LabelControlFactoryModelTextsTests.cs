namespace Atc.Wpf.Forms.Tests.Factories;

/// <summary>
/// A field made from a model property takes its texts from the property's attributes, in the app's language, follows a
/// switch of the language, and carries the path it writes back to.
/// </summary>
[Collection(nameof(FormatCultureTestGroup))]
public sealed class LabelControlFactoryModelTextsTests : IDisposable
{
    private static readonly CultureInfo EnUs = CultureInfo.GetCultureInfo("en-US");
    private static readonly CultureInfo DaDk = CultureInfo.GetCultureInfo("da-DK");
    private static readonly CultureInfo DeDe = CultureInfo.GetCultureInfo("de-DE");

    private readonly CultureInfo originalUiCulture = CultureManager.UiCulture;

    public void Dispose()
    {
        CultureManager.UiCulture = originalUiCulture;
        Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();
    }

    [StaFact]
    public void AFieldFromAProperty_HasItsLabelAndWatermarkInTheAppsLanguage()
    {
        // Arrange
        CultureManager.UiCulture = DaDk;

        // Act
        var sut = CreateFirstNameField("Customer");

        // Assert
        Assert.Equal("Fornavn", sut.LabelText);
        Assert.Equal("Din e-mail", sut.WatermarkText);
    }

    [StaFact]
    public void AFieldFromAProperty_CarriesItsPath()
    {
        // Act
        var root = CreateFirstNameField("Customer");
        var nested = CreateFirstNameField("Customer.Address");
        var deeper = CreateFirstNameField("Account.PrimaryContactPerson.Address");

        // Assert
        Assert.Equal("FirstName", root.ModelPropertyPath);
        Assert.Equal("Address.FirstName", nested.ModelPropertyPath);
        Assert.Equal("PrimaryContactPerson.Address.FirstName", deeper.ModelPropertyPath);
    }

    [StaFact]
    public void AttributeTexts_AreNotNormalized()
    {
        // Arrange
        CultureManager.UiCulture = DaDk;

        // Act
        var sut = LabelControlFactory.CreateLabelTextBox(Property(nameof(Customer.Ip)), "Customer", isReadOnly: false, string.Empty);

        // Assert
        Assert.Equal("IP-adresse", sut.LabelText);
        Assert.Equal("IP-adresse", sut.WatermarkText);
    }

    [StaFact]
    public void AFieldWithoutAttributes_LooksAsBefore()
    {
        // Act
        var sut = LabelControlFactory.CreateLabelTextBox(Property(nameof(Customer.LastName)), "Customer", isReadOnly: false, string.Empty);

        // Assert
        Assert.Equal("Last name", sut.LabelText);
        Assert.Equal("Last name", sut.WatermarkText);
    }

    [StaFact]
    public void ASwitch_UpdatesTheLabelAndWatermark()
    {
        // Arrange
        CultureManager.UiCulture = EnUs;
        var sut = CreateFirstNameField("Customer");

        // Act
        CultureManager.UiCulture = DeDe;
        DispatcherPump.Idle();

        // Assert
        Assert.Equal("Vorname", sut.LabelText);
        Assert.Equal("Ihre E-Mail", sut.WatermarkText);
    }

    [StaFact]
    public void ASwitchOnAWorkerThread_UpdatesTheField()
    {
        // Arrange
        CultureManager.UiCulture = EnUs;
        var sut = CreateFirstNameField("Customer");

        // Act
        var worker = new Thread(() => CultureManager.UiCulture = DaDk);
        worker.Start();
        worker.Join();

        // Assert
        Assert.True(DispatcherPump.Until(() => sut.LabelText == "Fornavn"));
        Assert.Equal("Din e-mail", sut.WatermarkText);
    }

    [StaFact]
    public void AnAppsOwnLabel_IsKeptOnASwitch()
    {
        // Arrange
        CultureManager.UiCulture = EnUs;
        var sut = CreateFirstNameField("Customer");
        sut.LabelText = "Mine";

        // Act
        CultureManager.UiCulture = DaDk;
        DispatcherPump.Idle();

        // Assert
        Assert.Equal("Mine", sut.LabelText);
        Assert.Equal("Din e-mail", sut.WatermarkText);
    }

    [StaFact]
    public void AFieldOfEveryKind_FollowsASwitch()
    {
        // Arrange
        CultureManager.UiCulture = EnUs;
        var property = Property(nameof(Customer.FirstName));
        var fields = new LabelControlBase[]
        {
            LabelControlFactory.CreateLabelCheckBox(property, "Customer", isReadOnly: false, value: null),
            LabelControlFactory.CreateLabelDecimalBox(property, "Customer", isReadOnly: false, typeof(decimal), value: 1m),
            LabelControlFactory.CreateLabelIntegerBox(property, "Customer", isReadOnly: false, typeof(int), value: 1),
            LabelControlFactory.CreateLabelDatePicker(property, "Customer", isReadOnly: false, value: null),
            LabelControlFactory.CreateLabelDateTimePicker(property, "Customer", isReadOnly: false, value: null),
            LabelControlFactory.CreateLabelTimePicker(property, "Customer", isReadOnly: false, value: null),
            LabelControlFactory.CreateLabelDirectoryPicker(property, "Customer", isReadOnly: false, value: null),
            LabelControlFactory.CreateLabelFilePicker(property, "Customer", isReadOnly: false, value: null),
        };

        // Act
        CultureManager.UiCulture = DaDk;
        DispatcherPump.Idle();

        // Assert
        Assert.All(fields, x => Assert.Equal("Fornavn", x.LabelText));
        Assert.All(fields, x => Assert.Equal("FirstName", x.ModelPropertyPath));
    }

    [StaFact]
    public void AGeneratedField_IsCollected()
    {
        // Act
        var reference = ControlLeakProbe.Create(() => CreateFirstNameField("Customer"));

        // Assert
        Assert.True(ControlLeakProbe.IsCollected(reference));
    }

    [StaFact]
    public void EveryFieldOfAGeneratedForm_HasItsPath()
    {
        // Act
        var primitives = ModelToLabelControlExtractor.Extract(new PrimitiveTypesModel());
        var account = ModelToLabelControlExtractor.Extract(new Account());

        // Assert
        Assert.All(primitives.Concat(account), x => Assert.False(string.IsNullOrEmpty(((LabelControlBase)x).ModelPropertyPath)));
        Assert.Contains(
            account,
            x => string.Equals(((LabelControlBase)x).ModelPropertyPath, "PrimaryContactPerson.Address.Country", StringComparison.Ordinal));
    }

    private static LabelTextBox CreateFirstNameField(string groupIdentifier)
        => LabelControlFactory.CreateLabelTextBox(Property(nameof(Customer.FirstName)), groupIdentifier, isReadOnly: false, string.Empty);

    private static PropertyInfo Property(string name)
        => typeof(Customer).GetProperty(name)!;

    private sealed class Customer
    {
        [Display(Name = "FirstName", Prompt = "EmailPrompt", ResourceType = typeof(FakeTexts))]
        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        [Display(Name = "IpText", ResourceType = typeof(FakeTexts))]
        public string Ip { get; set; } = string.Empty;
    }
}