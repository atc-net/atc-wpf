namespace Atc.Wpf.AppVersion.Tests;

public sealed class ThemeResourceTests
{
    [StaFact]
    public void GenericXaml_LoadsAndHoldsTheNoticeStyle()
    {
        // Act
        var dictionary = (ResourceDictionary)Application.LoadComponent(
            new Uri("/Atc.Wpf.AppVersion;component/Themes/Generic.xaml", UriKind.Relative));

        // Assert
        dictionary[typeof(ApplicationUpdateNotice)].Should().BeOfType<Style>();
    }
}