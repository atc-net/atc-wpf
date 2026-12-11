namespace Atc.Wpf.Tests.Helpers;

/// <summary>
/// ApplicationAutoStart writes, reads and removes the app's value under the user's Run key; the tests use a key of
/// their own, never the real Run key.
/// </summary>
public sealed class ApplicationAutoStartTests : IDisposable
{
    private static readonly byte[] TurnedOffInTaskManager = [0x03, 0, 0, 0, 0x10, 0x20, 0x30, 0x40, 0x50, 0x60, 0x70, 0x01];
    private static readonly byte[] TurnedOnInTaskManager = [0x02, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0];

    private readonly string keyPath = @"Software\Atc.Wpf.Tests\AutoStart-" + Guid.NewGuid().ToString("N");
    private readonly string approvedKeyPath = @"Software\Atc.Wpf.Tests\AutoStartApproved-" + Guid.NewGuid().ToString("N");

    public void Dispose()
    {
        Microsoft.Win32.Registry.CurrentUser.DeleteSubKeyTree(keyPath, throwOnMissingSubKey: false);
        Microsoft.Win32.Registry.CurrentUser.DeleteSubKeyTree(approvedKeyPath, throwOnMissingSubKey: false);
    }

    [Fact]
    public void Turned_off_in_Task_Manager_is_not_enabled_and_Enable_turns_it_on_again()
    {
        // Arrange: Windows keeps the Run value and marks it off under StartupApproved\Run
        ApplicationAutoStart.Enable(keyPath, "Wall", "--minimized", approvedKeyPath);
        SetApproved("Wall", TurnedOffInTaskManager);

        // Act
        var isEnabledWhileOff = ApplicationAutoStart.IsEnabled(keyPath, "Wall", approvedKeyPath);
        var enabled = ApplicationAutoStart.Enable(keyPath, "Wall", "--minimized", approvedKeyPath);

        // Assert
        Assert.False(isEnabledWhileOff);
        Assert.NotNull(ApplicationAutoStart.GetCommand(keyPath, "Wall"));
        Assert.True(enabled);
        Assert.True(ApplicationAutoStart.IsEnabled(keyPath, "Wall", approvedKeyPath));
        Assert.Null(GetApproved("Wall"));
    }

    [Fact]
    public void Turned_on_in_Task_Manager_is_enabled()
    {
        // Arrange
        ApplicationAutoStart.Enable(keyPath, "Wall", arguments: null, approvedKeyPath);
        SetApproved("Wall", TurnedOnInTaskManager);

        // Act & Assert
        Assert.True(ApplicationAutoStart.IsEnabled(keyPath, "Wall", approvedKeyPath));
    }

    [Fact]
    public void Disable_also_removes_the_Task_Manager_mark()
    {
        // Arrange
        ApplicationAutoStart.Enable(keyPath, "Wall", arguments: null, approvedKeyPath);
        SetApproved("Wall", TurnedOffInTaskManager);

        // Act
        var disabled = ApplicationAutoStart.Disable(keyPath, "Wall", approvedKeyPath);

        // Assert
        Assert.True(disabled);
        Assert.False(ApplicationAutoStart.IsEnabled(keyPath, "Wall", approvedKeyPath));
        Assert.Null(GetApproved("Wall"));
    }

    [Fact]
    public void A_Task_Manager_mark_without_a_Run_value_is_not_enabled()
    {
        // Arrange
        SetApproved("Wall", TurnedOnInTaskManager);

        // Act & Assert
        Assert.False(ApplicationAutoStart.IsEnabled(keyPath, "Wall", approvedKeyPath));
    }

    [Fact]
    public void Enable_writes_this_program_with_the_arguments_and_Disable_takes_it_away()
    {
        // Act
        var enabled = ApplicationAutoStart.Enable(keyPath, "Wall", "--minimized");
        var isEnabled = ApplicationAutoStart.IsEnabled(keyPath, "Wall");
        var command = ApplicationAutoStart.GetCommand(keyPath, "Wall");
        var disabled = ApplicationAutoStart.Disable(keyPath, "Wall");

        // Assert
        Assert.True(enabled);
        Assert.True(isEnabled);
        Assert.StartsWith("\"" + Environment.ProcessPath + "\"", command, StringComparison.Ordinal);
        Assert.EndsWith(" --minimized", command, StringComparison.Ordinal);
        Assert.True(disabled);
        Assert.False(ApplicationAutoStart.IsEnabled(keyPath, "Wall"));
    }

    [Fact]
    public void Enable_again_replaces_the_command()
    {
        // Act
        ApplicationAutoStart.Enable(keyPath, "Wall", "--old");
        ApplicationAutoStart.Enable(keyPath, "Wall", arguments: null);

        // Assert
        Assert.Equal("\"" + Environment.ProcessPath + "\"", ApplicationAutoStart.GetCommand(keyPath, "Wall")?.Split(" \"")[0]);
        Assert.DoesNotContain("--old", ApplicationAutoStart.GetCommand(keyPath, "Wall"), StringComparison.Ordinal);
    }

    [Fact]
    public void Nothing_there_is_not_enabled_and_Disable_is_done_already()
    {
        // Act & Assert
        Assert.False(ApplicationAutoStart.IsEnabled(keyPath, "Wall"));
        Assert.Null(ApplicationAutoStart.GetCommand(keyPath, "Wall"));
        Assert.True(ApplicationAutoStart.Disable(keyPath, "Wall"));
    }

    [Fact]
    public void An_app_started_as_dotnet_app_dll_is_started_the_same_way()
    {
        // Act
        var command = ApplicationAutoStart.CreateCommand(@"C:\Program Files\dotnet\dotnet.exe", [@"C:\Apps\Wall.dll"], "--minimized");
        var plain = ApplicationAutoStart.CreateCommand(@"C:\Apps\Wall.exe", [@"C:\Apps\Wall.dll"], arguments: null);

        // Assert
        Assert.Equal("\"C:\\Program Files\\dotnet\\dotnet.exe\" \"C:\\Apps\\Wall.dll\" --minimized", command);
        Assert.Equal("\"C:\\Apps\\Wall.exe\"", plain);
    }

    [Fact]
    public void An_empty_name_is_refused()
        => Assert.Throws<ArgumentException>(() => ApplicationAutoStart.IsEnabled(" "));

    private void SetApproved(
        string name,
        byte[] value)
    {
        using var key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(approvedKeyPath, writable: true);
        key.SetValue(name, value, Microsoft.Win32.RegistryValueKind.Binary);
    }

    private object? GetApproved(string name)
    {
        using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(approvedKeyPath, writable: false);
        return key?.GetValue(name);
    }
}