namespace Atc.Wpf.Forms.Tests.PropertyEditing;

/// <summary>
/// The PropertyGrid reads [Display] as generated forms do: names, descriptions, groups and order in the app's language,
/// properties it hides left out, and the grid made again after a switch of the language.
/// </summary>
[Collection(nameof(FormatCultureTestGroup))]
public sealed class PropertyGridDisplayAttributeTests : IDisposable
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
    public void DisplayName_Description_AndGroupName_AreRead_InTheAppsLanguage()
    {
        // Arrange
        CultureManager.UiCulture = DaDk;

        // Act
        var sut = new PropertyGrid { SelectedObject = new Customer() };

        // Assert
        var category = Assert.Single(sut.Categories, x => string.Equals(x.Name, "Contact", StringComparison.Ordinal));
        Assert.Equal("Kontakt", category.DisplayName);
        var item = Assert.Single(category.Properties, x => string.Equals(x.PropertyName, nameof(Customer.FirstName), StringComparison.Ordinal));
        Assert.Equal("Fornavn", item.DisplayName);
        Assert.Equal("Hint", item.Description);
    }

    [StaFact]
    public void AutoGenerateFieldFalse_IsLeftOut()
    {
        // Act
        var sut = new PropertyGrid { SelectedObject = new Customer() };

        // Assert
        Assert.DoesNotContain(
            sut.Categories.SelectMany(x => x.Properties),
            x => string.Equals(x.PropertyName, nameof(Customer.Id), StringComparison.Ordinal));
    }

    [StaFact]
    public void Order_SortsWithinACategory()
    {
        // Arrange
        CultureManager.UiCulture = EnUs;

        // Act
        var sut = new PropertyGrid { SelectedObject = new Customer() };

        // Assert
        var misc = Assert.Single(sut.Categories, x => string.Equals(x.Name, "Misc", StringComparison.Ordinal));
        Assert.Equal("Zip|Age|City", string.Join("|", misc.Properties.Select(x => x.PropertyName)));
    }

    [StaFact]
    public void TwoGroupNamesWithTheSameText_AreTwoCategories()
    {
        // Arrange
        CultureManager.UiCulture = DaDk;

        // Act
        var sut = new PropertyGrid { SelectedObject = new Customer() };

        // Assert
        Assert.Equal(2, sut.Categories.Count(x => string.Equals(x.DisplayName, "Kontakt", StringComparison.Ordinal)));
    }

    [StaFact]
    public void ASwitch_RebuildsTheGrid_KeepingTheFilter()
    {
        // Arrange
        CultureManager.UiCulture = EnUs;
        var sut = new PropertyGrid { SelectedObject = new Customer(), FilterText = "First" };

        // Act
        CultureManager.UiCulture = DeDe;
        DispatcherPump.Idle();

        // Assert
        Assert.Equal("First", sut.FilterText);
        Assert.Contains(
            sut.Categories.SelectMany(x => x.Properties),
            x => string.Equals(x.DisplayName, "Vorname", StringComparison.Ordinal));
    }

    [StaFact]
    public void ASwitch_DoesNotRebuildInsideTheSwitchingCall()
    {
        // Arrange
        CultureManager.UiCulture = EnUs;
        var sut = new PropertyGrid { SelectedObject = new Customer() };
        var before = sut.Categories[0];

        // Act
        CultureManager.UiCulture = DaDk;
        var rightAfter = sut.Categories[0];
        DispatcherPump.Idle();

        // Assert
        Assert.Same(before, rightAfter);
        Assert.NotSame(before, sut.Categories[0]);
    }

    [StaFact]
    public void ASwitch_KeepsWhatTheUserFoldedAndOpened()
    {
        // Arrange
        CultureManager.UiCulture = EnUs;
        var sut = new PropertyGrid { SelectedObject = new Folded() };
        Category(sut, "Contact").IsExpanded = false;
        var home = Item(sut, nameof(Folded.Home));
        Assert.True(home.HasChildren);
        home.IsExpanded = true;

        // Act
        CultureManager.UiCulture = DaDk;
        DispatcherPump.Idle();

        // Assert
        Assert.NotSame(home, Item(sut, nameof(Folded.Home)));
        Assert.False(Category(sut, "Contact").IsExpanded);
        Assert.True(Category(sut, "Misc").IsExpanded);
        Assert.True(Item(sut, nameof(Folded.Home)).IsExpanded);
    }

    [StaFact]
    public void APropertyGrid_IsCollected()
    {
        // Act
        var reference = ControlLeakProbe.Create(() => new PropertyGrid { SelectedObject = new Customer() });

        // Assert
        Assert.True(ControlLeakProbe.IsCollected(reference));
    }

    private static PropertyGridCategory Category(
        PropertyGrid grid,
        string name)
        => Assert.Single(grid.Categories, x => string.Equals(x.Name, name, StringComparison.Ordinal));

    private static PropertyGridItem Item(
        PropertyGrid grid,
        string propertyName)
        => Assert.Single(
            grid.Categories.SelectMany(x => x.Properties),
            x => string.Equals(x.PropertyName, propertyName, StringComparison.Ordinal));

    private sealed class Folded
    {
        [Category("Contact")]
        public string Email { get; set; } = string.Empty;

        public FoldedAddress Home { get; set; } = new();
    }

    private sealed class FoldedAddress
    {
        public string Street { get; set; } = string.Empty;
    }

    private sealed class Customer
    {
        [Display(AutoGenerateField = false)]
        public Guid Id { get; set; }

        [Display(Name = "FirstName", GroupName = "Contact", ResourceType = typeof(FakeTexts), Description = "Hint")]
        public string FirstName { get; set; } = string.Empty;

        [Display(GroupName = "Kontakt", ResourceType = typeof(FakeTexts))]
        public string Phone { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        [Display(Order = 2)]
        public int Age { get; set; }

        [Display(Order = 1)]
        public string Zip { get; set; } = string.Empty;
    }
}