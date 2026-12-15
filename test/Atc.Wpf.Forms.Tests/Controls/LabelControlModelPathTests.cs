namespace Atc.Wpf.Forms.Tests.Controls;

/// <summary>
/// A field that carries the path of the model property it writes keeps its identifier whatever its label says.
/// </summary>
public sealed class LabelControlModelPathTests
{
    [StaFact]
    public void Identifier_IsTheLastSegmentOfTheModelPath_WhateverTheLabel()
    {
        // Arrange
        var sut = new LabelTextBox
        {
            LabelText = "Fornavn",
            ModelPropertyPath = "Address.Street",
        };

        // Act & Assert
        Assert.Equal("Street", sut.Identifier);
    }

    [StaFact]
    public void Identifier_NameAndTagStillWin()
    {
        // Arrange
        var named = new LabelTextBox
        {
            Name = "TbStreet",
            ModelPropertyPath = "Address.Street",
        };
        var tagged = new LabelTextBox
        {
            Tag = "T",
            ModelPropertyPath = "Address.Street",
        };

        // Act & Assert
        Assert.Equal("TbStreet", named.Identifier);
        Assert.Equal("T", tagged.Identifier);
    }

    [StaFact]
    public void Identifier_WithoutAModelPath_IsAsBefore()
    {
        // Arrange
        var sut = new LabelTextBox { LabelText = "First name" };

        // Act & Assert
        Assert.Equal("FirstName", sut.Identifier);
        Assert.Equal(string.Empty, sut.ModelPropertyPath);
        Assert.Equal(string.Empty, sut.GroupHeader);
    }

    [StaFact]
    public void GetFullIdentifier_UsesTheNewIdentifier()
    {
        // Arrange
        var sut = new LabelTextBox
        {
            GroupIdentifier = "Person",
            LabelText = "Gade",
            ModelPropertyPath = "Street",
        };

        // Act & Assert
        Assert.Equal("Person.Street", sut.GetFullIdentifier());
    }
}