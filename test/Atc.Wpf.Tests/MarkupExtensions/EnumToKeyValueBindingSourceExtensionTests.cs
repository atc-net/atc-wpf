namespace Atc.Wpf.Tests.MarkupExtensions;

public sealed class EnumToKeyValueBindingSourceExtensionTests
{
    [Fact]
    public void ProvideValue_PositionalSyntax_UsesTheDescriptions()
    {
        // Arrange
        var sut = new EnumToKeyValueBindingSourceExtension(typeof(DescribedValue));

        // Act
        var actual = (System.Collections.IDictionary)sut.ProvideValue(serviceProvider: null!);

        // Assert
        Assert.Contains("First value", actual.Values.Cast<string>(), StringComparer.Ordinal);
    }

    [Fact]
    public void ProvideValue_PropertySyntax_UsesTheDescriptionsLikeThePositionalSyntax()
    {
        // Arrange
        var positional = new EnumToKeyValueBindingSourceExtension(typeof(DescribedValue));
        var property = new EnumToKeyValueBindingSourceExtension
        {
            EnumType = typeof(DescribedValue),
        };

        // Act
        var expected = (System.Collections.IDictionary)positional.ProvideValue(serviceProvider: null!);
        var actual = (System.Collections.IDictionary)property.ProvideValue(serviceProvider: null!);

        // Assert
        Assert.True(property.UseDescriptionAttribute);
        Assert.Equal(expected.Values.Cast<string>(), actual.Values.Cast<string>(), StringComparer.Ordinal);
    }

    [Fact]
    public void ProvideValue_UseDescriptionAttributeFalse_UsesTheNames()
    {
        // Arrange
        var sut = new EnumToKeyValueBindingSourceExtension
        {
            EnumType = typeof(DescribedValue),
            UseDescriptionAttribute = false,
        };

        // Act
        var actual = (System.Collections.IDictionary)sut.ProvideValue(serviceProvider: null!);

        // Assert
        Assert.Contains(nameof(DescribedValue.First), actual.Values.Cast<string>(), StringComparer.Ordinal);
        Assert.DoesNotContain("First value", actual.Values.Cast<string>(), StringComparer.Ordinal);
    }

    [Fact]
    public void ProvideValue_KeyAsString_UsesTheNamesAsKeys()
    {
        // Arrange
        var sut = new EnumToKeyValueBindingSourceExtension(typeof(DescribedValue))
        {
            KeyAsString = true,
        };

        // Act
        var actual = (System.Collections.IDictionary)sut.ProvideValue(serviceProvider: null!);

        // Assert
        Assert.Contains(nameof(DescribedValue.Second), actual.Keys.Cast<string>(), StringComparer.Ordinal);
    }

    [Fact]
    public void ProvideValue_WithoutEnumType_Throws()
    {
        // Arrange
        var sut = new EnumToKeyValueBindingSourceExtension();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => sut.ProvideValue(serviceProvider: null!));
    }

    [Fact]
    public void EnumType_NotAnEnum_Throws()
    {
        // Arrange
        var sut = new EnumToKeyValueBindingSourceExtension();

        // Act
        var exception = Record.Exception(() => sut.EnumType = typeof(string));

        // Assert
        Assert.NotNull(exception);
    }

    [Fact]
    public void EnumToArrayBindingSource_PropertySyntax_UsesTheDescriptionsLikeThePositionalSyntax()
    {
        // Arrange
        var positional = new EnumToArrayBindingSourceExtension(typeof(DescribedValue));
        var property = new EnumToArrayBindingSourceExtension
        {
            EnumType = typeof(DescribedValue),
        };

        // Act
        var expected = (Array)positional.ProvideValue(serviceProvider: null!);
        var actual = (Array)property.ProvideValue(serviceProvider: null!);

        // Assert
        Assert.True(property.UseDescriptionAttribute);
        Assert.Equal(expected.Cast<object>(), actual.Cast<object>());
    }

    private enum DescribedValue
    {
        [Description("First value")]
        First = 1,

        [Description("Second value")]
        Second = 2,
    }
}