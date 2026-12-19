namespace Atc.Wpf.Forms.Tests.Writers;

/// <summary>
/// A field that carries its model path writes back to that property whatever its label says.
/// </summary>
public sealed class LabelControlsFormModelPathKeyTests
{
    [StaFact]
    public void AFieldWithAModelPath_WritesThere_WhateverItsLabel()
    {
        // Arrange
        var field = new LabelTextBox
        {
            GroupIdentifier = "Person",
            ModelPropertyPath = nameof(Person.FirstName),
            LabelText = "Fornavn",
            Text = "Ann",
        };

        // Act
        var keyValues = CreateForm(field).GetKeyValues();
        var actual = LabelControlsFormToModelWriter.Update(new Person(), keyValues);

        // Assert
        Assert.Equal("Person.FirstName", Assert.Single(keyValues.Keys));
        Assert.Equal("Ann", actual.FirstName);
    }

    [StaFact]
    public void ANestedPath_KeepsItsRootGroup()
    {
        // Arrange
        var field = new LabelTextBox
        {
            GroupIdentifier = "Person.Contact",
            ModelPropertyPath = "Address.StreetName",
            LabelText = "Gade",
            Text = "Main Street",
        };

        // Act
        var keyValues = CreateForm(field).GetKeyValues();
        var actual = LabelControlsFormToModelWriter.Update(new Person(), keyValues);

        // Assert
        Assert.Equal("Person.Address.StreetName", Assert.Single(keyValues.Keys));
        Assert.Equal("Main Street", actual.Address?.StreetName);
    }

    [StaFact]
    public void WithoutAGroup_ADottedPath_StillWritesToTheNestedProperty()
    {
        // Arrange
        var field = new LabelTextBox
        {
            ModelPropertyPath = "Address.StreetName",
            LabelText = "Gade",
            Text = "Main Street",
        };

        // Act
        var keyValues = CreateForm(field).GetKeyValues();
        var actual = LabelControlsFormToModelWriter.Update(new Person(), keyValues);

        // Assert
        Assert.Equal(".Address.StreetName", Assert.Single(keyValues.Keys));
        Assert.Equal("Main Street", actual.Address?.StreetName);
    }

    [StaFact]
    public void WithoutAGroup_ASinglePath_IsTheKey()
    {
        // Arrange
        var field = new LabelTextBox
        {
            ModelPropertyPath = nameof(Person.FirstName),
            LabelText = "Fornavn",
            Text = "Ann",
        };

        // Act
        var keyValues = CreateForm(field).GetKeyValues();

        // Assert
        Assert.Equal("FirstName", Assert.Single(keyValues.Keys));
    }

    [StaFact]
    public void AComboBoxAndACheckBoxWithAModelPath_WriteThere()
    {
        // Arrange
        var comboBox = new LabelComboBox
        {
            GroupIdentifier = "Account",
            ModelPropertyPath = nameof(Account.FirstDayOfWeek),
            LabelText = "Første ugedag",
            Items = Enum.GetValues<DayOfWeek>().ToDictionary(x => x.ToString(), x => x.ToString(), StringComparer.Ordinal),
            SelectedKey = nameof(DayOfWeek.Friday),
        };
        var checkBox = new LabelCheckBox
        {
            GroupIdentifier = "Account",
            ModelPropertyPath = "Flag",
            LabelText = "Flag på dansk",
            IsChecked = true,
        };

        // Act
        var keyValues = CreateForm(comboBox, checkBox).GetKeyValues();

        // Assert
        Assert.Contains("Account.FirstDayOfWeek", keyValues.Keys, StringComparer.Ordinal);
        Assert.Contains("Account.Flag", keyValues.Keys, StringComparer.Ordinal);
    }

    [StaFact]
    public void WithoutAModelPath_TheKeyIsAsBefore()
    {
        // Arrange
        var field = new LabelTextBox
        {
            GroupIdentifier = "Person",
            LabelText = "First name",
            Text = "Ann",
        };

        // Act
        var keyValues = CreateForm(field).GetKeyValues();

        // Assert
        Assert.Equal("Person.FirstName", Assert.Single(keyValues.Keys));
    }

    private static LabelControlsForm CreateForm(
        params ILabelControlBase[] fields)
    {
        var form = new LabelControlsForm();
        form.AddColumn(fields.ToList());
        return form;
    }
}