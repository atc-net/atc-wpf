namespace Atc.Wpf.Tests.Helpers;

/// <summary>
/// ApplicationRestart registers the app with Windows to be started again, and refuses arguments Windows can't keep.
/// </summary>
public sealed class ApplicationRestartTests
{
    [Fact]
    public void Register_and_Unregister_go_through_Windows()
    {
        try
        {
            Assert.True(ApplicationRestart.Register("--restarted", ApplicationRestartExclusions.Update | ApplicationRestartExclusions.Reboot));
        }
        finally
        {
            Assert.True(ApplicationRestart.Unregister());
        }
    }

    [Fact]
    public void Register_refuses_arguments_longer_than_Windows_keeps()
        => Assert.Throws<ArgumentException>(() => ApplicationRestart.Register(new string('x', 1024)));
}