namespace Atc.Wpf.Forms.Tests.Internal;

/// <summary>
/// The texts, order and groups a generated form and the PropertyGrid take from a model's attributes, in the app's language.
/// </summary>
[Collection(nameof(FormatCultureTestGroup))]
public sealed class ModelDisplayTests : IDisposable
{
    private readonly CultureInfo originalUiCulture = CultureManager.UiCulture;

    public void Dispose()
        => CultureManager.UiCulture = originalUiCulture;

    [Theory]
    [InlineData("en-US", "First name")]
    [InlineData("da-DK", "Fornavn")]
    [InlineData("de-DE", "Vorname")]
    public void GetLabel_UsesDisplayName_ResolvedInTheAppsLanguage(
        string cultureName,
        string expected)
    {
        // Arrange
        CultureManager.UiCulture = CultureInfo.GetCultureInfo(cultureName);

        // Act
        var actual = ModelDisplay.GetLabel(Property<Annotated>(nameof(Annotated.FirstName)));

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void GetLabel_UsesDisplayNameAttribute_ThenTheReadableName()
    {
        // Act
        var named = ModelDisplay.GetLabel(Property<Annotated>(nameof(Annotated.Customer)));
        var plain = ModelDisplay.GetLabel(Property<Annotated>(nameof(Annotated.IPAddressText)));

        // Assert
        Assert.Equal("Kunde", named);
        Assert.Equal("IPAddressText".NormalizePascalCase(), plain);
    }

    [Fact]
    public void GetLabel_TakesTheAttributeTextAsWritten()
    {
        // Arrange
        CultureManager.UiCulture = CultureInfo.GetCultureInfo("da-DK");

        // Act
        var resolved = ModelDisplay.GetLabel(Property<Annotated>(nameof(Annotated.Ip)));
        var plain = ModelDisplay.GetLabel(Property<Annotated>(nameof(Annotated.Mail)));

        // Assert
        Assert.Equal("IP-adresse", resolved);
        Assert.Equal("E-mail", plain);
    }

    [Fact]
    public void GetLabel_ReadsTheBaseClassAttributeOfAnOverriddenProperty()
    {
        // Act
        var actual = ModelDisplay.GetLabel(Property<Derived>(nameof(Derived.Value)));

        // Assert
        Assert.Equal("Base name", actual);
    }

    [Fact]
    public void HasDisplayName_IsTrueOnlyForANameAttribute()
    {
        // Act & Assert
        Assert.True(ModelDisplay.HasDisplayName(Property<Annotated>(nameof(Annotated.FirstName))));
        Assert.True(ModelDisplay.HasDisplayName(Property<Annotated>(nameof(Annotated.Customer))));
        Assert.False(ModelDisplay.HasDisplayName(Property<Annotated>(nameof(Annotated.IPAddressText))));
        Assert.False(ModelDisplay.HasDisplayName(Property<Annotated>(nameof(Annotated.Email))));
    }

    [Fact]
    public void Resolve_UsesAStaticStringProperty_WhenThereIsNoResourceManager()
    {
        // Act
        var actual = ModelDisplay.Resolve("Greeting", typeof(PropertyTexts));

        // Assert
        Assert.Equal("Hej", actual);
    }

    [Fact]
    public void Resolve_WithoutAResourceType_GivesTheTextAsWritten()
    {
        // Act
        var actual = ModelDisplay.Resolve("Some text", resourceType: null);

        // Assert
        Assert.Equal("Some text", actual);
    }

    [Fact]
    public void Resolve_AMissingKey_GivesTheKey_AndIsTracedOnce()
    {
        // Arrange
        var key = "Nope" + Guid.NewGuid().ToString("N");
        using var trace = TraceCapture.Start();

        // Act
        var first = ModelDisplay.Resolve(key, typeof(FakeTexts));
        var second = ModelDisplay.Resolve(key, typeof(FakeTexts));

        // Assert
        Assert.Equal(key, first);
        Assert.Equal(key, second);
        Assert.Single(trace.Messages, m => m.Contains(key, StringComparison.Ordinal));
    }

    [Fact]
    public void GetWatermark_PrefersPrompt_ThenTheDescriptionChain_ThenTheLabel()
    {
        // Arrange
        CultureManager.UiCulture = CultureInfo.GetCultureInfo("da-DK");

        // Act
        var prompt = ModelDisplay.GetWatermark(Property<Annotated>(nameof(Annotated.Email)));
        var description = ModelDisplay.GetWatermark(Property<Annotated>(nameof(Annotated.Hinted)));
        CultureManager.UiCulture = CultureInfo.GetCultureInfo("de-DE");
        var label = ModelDisplay.GetWatermark(Property<Annotated>(nameof(Annotated.FirstName)));

        // Assert
        Assert.Equal("Din e-mail", prompt);
        Assert.Equal("Hint", description);
        Assert.Equal("Vorname", label);
    }

    [Fact]
    public void GetDescription_ReadsDisplayDescription_ThenDescription()
    {
        // Act
        var display = ModelDisplay.GetDescription(Property<Annotated>(nameof(Annotated.Described)));
        var plain = ModelDisplay.GetDescription(Property<Annotated>(nameof(Annotated.Hinted)));
        var none = ModelDisplay.GetDescription(Property<Annotated>(nameof(Annotated.IPAddressText)));

        // Assert
        Assert.Equal("Shown in the grid", display);
        Assert.Equal("Hint", plain);
        Assert.Equal(string.Empty, none);
    }

    [Fact]
    public void GetGroupName_GivesTheKeyAndTheText()
    {
        // Arrange
        CultureManager.UiCulture = CultureInfo.GetCultureInfo("da-DK");

        // Act
        var grouped = ModelDisplay.GetGroupName(Property<Annotated>(nameof(Annotated.Email)));
        var ungrouped = ModelDisplay.GetGroupName(Property<Annotated>(nameof(Annotated.FirstName)));

        // Assert
        Assert.Equal(("Contact", "Kontakt"), grouped);
        Assert.Null(ungrouped);
    }

    [Fact]
    public void GetOrder_UnsetIs10000()
    {
        // Act & Assert
        Assert.Equal(10000, ModelDisplay.GetOrder(Property<Annotated>(nameof(Annotated.FirstName))));
        Assert.Equal(3, ModelDisplay.GetOrder(Property<Annotated>(nameof(Annotated.Ordered))));
        Assert.Equal(10000, ModelDisplay.GetOrder(Property<Annotated>(nameof(Annotated.IPAddressText))));
    }

    [Fact]
    public void IsHidden_IsTrueForAutoGenerateFieldFalse()
    {
        // Act & Assert
        Assert.True(ModelDisplay.IsHidden(Property<Annotated>(nameof(Annotated.Hidden))));
        Assert.False(ModelDisplay.IsHidden(Property<Annotated>(nameof(Annotated.FirstName))));
    }

    [Fact]
    public void GetTypeLabel_ReadsTheClassDisplayName()
    {
        // Act & Assert
        Assert.Equal("Kunde", ModelDisplay.GetTypeLabel(typeof(NamedType)));
        Assert.Equal(string.Empty, ModelDisplay.GetTypeLabel(typeof(Annotated)));
    }

    private static PropertyInfo Property<T>(string name)
        => typeof(T).GetProperty(name)!;

    private sealed class Annotated
    {
        [Display(Name = "FirstName", ResourceType = typeof(FakeTexts))]
        public string FirstName { get; set; } = string.Empty;

        [DisplayName("Kunde")]
        public string Customer { get; set; } = string.Empty;

        public string IPAddressText { get; set; } = string.Empty;

        [Display(Name = "IpText", ResourceType = typeof(FakeTexts))]
        public string Ip { get; set; } = string.Empty;

        [Display(Name = "E-mail")]
        public string Mail { get; set; } = string.Empty;

        [Display(Prompt = "EmailPrompt", GroupName = "Contact", ResourceType = typeof(FakeTexts))]
        public string Email { get; set; } = string.Empty;

        [Description("Hint")]
        public string Hinted { get; set; } = string.Empty;

        [Display(Description = "Shown in the grid")]
        public string Described { get; set; } = string.Empty;

        [Display(Order = 3)]
        public int Ordered { get; set; }

        [Display(AutoGenerateField = false)]
        public int Hidden { get; set; }
    }

    private class Base
    {
        [Display(Name = "Base name")]
        public virtual string Value { get; set; } = string.Empty;
    }

    private sealed class Derived : Base
    {
        public override string Value { get; set; } = string.Empty;
    }

    [DisplayName("Kunde")]
    private sealed class NamedType
    {
        public int Id { get; set; }
    }
}