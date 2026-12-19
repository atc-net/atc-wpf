namespace Atc.Wpf.Controls.Tests.TestSupport;

/// <summary>
/// Tells the listeners of <see cref="SystemParameters.StaticPropertyChanged"/> that Windows' "Show animations" setting
/// (<see cref="SystemParameters.ClientAreaAnimation"/>) changed, as WPF does when the user switches it: the test
/// replaces the control's reading of the setting and raises this.
/// </summary>
internal static class WindowsAnimationSetting
{
    public static void RaiseChanged()
    {
        var field = typeof(SystemParameters).GetField(
            nameof(SystemParameters.StaticPropertyChanged),
            BindingFlags.NonPublic | BindingFlags.Static)
            ?? throw new InvalidOperationException("WPF keeps the listeners of SystemParameters.StaticPropertyChanged elsewhere now.");

        var listeners = (PropertyChangedEventHandler?)field.GetValue(obj: null);
        listeners?.Invoke(sender: null, new PropertyChangedEventArgs(nameof(SystemParameters.ClientAreaAnimation)));
    }
}