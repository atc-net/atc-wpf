namespace Atc.Wpf.Tests.MarkupExtensions;

/// <summary>
/// <see cref="MultiStyleExtension"/> merges the styles it names, in their order, into the element's style.
/// </summary>
public sealed class MultiStyleExtensionTests
{
    [StaFact]
    public void ProvideValue_TwoStyles_SetsTheSettersOfBoth()
    {
        var button = ParseButton("""Style="{atc:MultiStyle WideStyle BoldStyle}" """);

        Assert.Equal(200d, button.Width);
        Assert.Equal(FontWeights.Bold, button.FontWeight);
    }

    [StaFact]
    public void ProvideValue_TwoStylesSetTheSameProperty_TheLaterWins()
    {
        var first = ParseButton("""Style="{atc:MultiStyle WideStyle NarrowStyle}" """);
        var second = ParseButton("""Style="{atc:MultiStyle NarrowStyle WideStyle}" """);

        Assert.Equal(50d, first.Width);
        Assert.Equal(200d, second.Width);
    }

    [StaFact]
    public void ProvideValue_BasedOnStyle_ComesFirst()
    {
        var button = ParseButton("""Style="{atc:MultiStyle DerivedStyle}" """);

        Assert.Equal(50d, button.Width);
        Assert.Equal(FontWeights.Bold, button.FontWeight);
    }

    [StaFact]
    public void ProvideValue_Dot_IsTheDefaultStyleOfTheElementsType()
    {
        var button = ParseButton("""Style="{atc:MultiStyle . BoldStyle}" """);

        Assert.Equal(Brushes.Red, button.Foreground);
        Assert.Equal(FontWeights.Bold, button.FontWeight);
    }

    [StaFact]
    public void ProvideValue_AResourceThatIsNotAStyle_IsSkipped()
    {
        var button = ParseButton("""Style="{atc:MultiStyle SomeText BoldStyle}" """);

        Assert.Equal(FontWeights.Bold, button.FontWeight);
    }

    private static Button ParseButton(string styleAttribute)
    {
        var panel = (StackPanel)XamlReader.Parse(
            $$"""
              <StackPanel
                  xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                  xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                  xmlns:sys="clr-namespace:System;assembly=System.Runtime"
                  xmlns:atc="https://github.com/atc-net/atc-wpf/tree/main/schemas">
                  <StackPanel.Resources>
                      <Style TargetType="Button">
                          <Setter Property="Foreground" Value="Red" />
                      </Style>
                      <Style x:Key="WideStyle" TargetType="Button">
                          <Setter Property="Width" Value="200" />
                      </Style>
                      <Style x:Key="NarrowStyle" TargetType="Button">
                          <Setter Property="Width" Value="50" />
                      </Style>
                      <Style x:Key="BoldStyle" TargetType="Button">
                          <Setter Property="FontWeight" Value="Bold" />
                      </Style>
                      <Style x:Key="DerivedStyle" TargetType="Button" BasedOn="{StaticResource BoldStyle}">
                          <Setter Property="Width" Value="50" />
                      </Style>
                      <sys:String x:Key="SomeText">Not a style</sys:String>
                  </StackPanel.Resources>
                  <Button {{styleAttribute}}/>
              </StackPanel>
              """);

        return (Button)panel.Children[0];
    }
}