namespace Atc.Wpf.Tests.Helpers;

[Collection(nameof(UiCultureTestGroup))]
public sealed class PasswordBoxHelperCapsLockTests : IDisposable
{
    private readonly CultureInfo originalUiCulture = CultureManager.UiCulture;

    public void Dispose()
        => CultureManager.UiCulture = originalUiCulture;

    [StaFact]
    public void CapsLockWarningToolTip_NotSet_IsInTheAppsLanguageWhenTheBoxGetsFocus()
    {
        // Arrange
        CultureManager.UiCulture = new CultureInfo("en-US");
        var passwordBox = new PasswordBox();
        PasswordBoxHelper.SetCapsLockIcon(passwordBox, new TextBlock());

        // Act
        CultureManager.UiCulture = new CultureInfo("da-DK");
        passwordBox.RaiseEvent(new RoutedEventArgs(UIElement.GotFocusEvent, passwordBox));

        // Assert
        Assert.Equal("Caps Lock er slået til", PasswordBoxHelper.GetCapsLockWarningToolTip(passwordBox));
    }

    [StaFact]
    public void CapsLockWarningToolTip_SetByTheApp_IsKept()
    {
        // Arrange
        var passwordBox = new PasswordBox();
        PasswordBoxHelper.SetCapsLockIcon(passwordBox, new TextBlock());
        PasswordBoxHelper.SetCapsLockWarningToolTip(passwordBox, "Own text");

        // Act
        CultureManager.UiCulture = new CultureInfo("de-DE");
        passwordBox.RaiseEvent(new RoutedEventArgs(UIElement.GotFocusEvent, passwordBox));

        // Assert
        Assert.Equal("Own text", PasswordBoxHelper.GetCapsLockWarningToolTip(passwordBox));
    }
}