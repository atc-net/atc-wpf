namespace Atc.Wpf.Theming.Tests.Controls.Windows;

public sealed class JsonFileWindowPlacementSettingsTests : IDisposable
{
    private const uint ShowNormal = 1;
    private const uint ShowMaximized = 3;

    private readonly string folder = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "atc-wpf-tests", Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

        if (!System.IO.Directory.Exists(folder))
        {
            return;
        }

        foreach (var file in System.IO.Directory.GetFiles(folder))
        {
            System.IO.File.SetAttributes(file, System.IO.FileAttributes.Normal);
        }

        System.IO.Directory.Delete(folder, recursive: true);
    }

    [Fact]
    public void Reload_MissingFile_GivesNoPlacement()
    {
        var sut = new JsonFileWindowPlacementSettings(FilePath());

        sut.Reload();

        Assert.Null(sut.Placement);
    }

    [Theory]
    [InlineData(ShowNormal)]
    [InlineData(ShowMaximized)]
    public void SaveAndReload_GivesTheSamePlacement(uint showCmd)
    {
        var path = FilePath();
        var saved = new JsonFileWindowPlacementSettings(path)
        {
            Placement = Placement(showCmd, new Rect(120, 80, 1500, 1000)),
        };

        saved.Save();
        var loaded = new JsonFileWindowPlacementSettings(path);
        loaded.Reload();

        Assert.NotNull(loaded.Placement);
        Assert.Equal(showCmd, loaded.Placement.showCmd);
        Assert.Equal(new Rect(120, 80, 1500, 1000), loaded.Placement.normalPosition);
    }

    [Fact]
    public void Save_CreatesTheFolder_AndWritesOnlyTheShowStateAndTheNormalBounds()
    {
        var path = System.IO.Path.Combine(folder, "sub", "window-placement.json");
        var placement = Placement(ShowMaximized, new Rect(-1800, 100, 800, 600));
        placement.minPosition = new Point(-32000, -32000);
        placement.maxPosition = new Point(-8, -8);

        new JsonFileWindowPlacementSettings(path, key: "Main") { Placement = placement }.Save();

        var root = Assert.IsType<JsonObject>(JsonNode.Parse(System.IO.File.ReadAllText(path)));
        var entry = Assert.IsType<JsonObject>(root["Main"]);
        Assert.Equal(new[] { "showCmd", "normalPosition" }, entry.Select(x => x.Key), StringComparer.Ordinal);
        Assert.Equal(3u, entry["showCmd"]!.GetValue<uint>());
        Assert.Equal(-1800, entry["normalPosition"]!["x"]!.GetValue<double>());
        Assert.Equal(600, entry["normalPosition"]!["height"]!.GetValue<double>());
    }

    [Fact]
    public void TwoWindowsInOneFile_SavingOne_KeepsTheOther()
    {
        var path = FilePath();
        new JsonFileWindowPlacementSettings(path, "Main") { Placement = Placement(ShowMaximized, new Rect(10, 20, 1500, 1000)) }.Save();
        var recordings = new JsonFileWindowPlacementSettings(path, "Recordings") { Placement = Placement(ShowNormal, new Rect(300, 200, 1200, 800)) };
        recordings.Save();

        recordings.Placement = Placement(ShowNormal, new Rect(400, 250, 1000, 700));
        recordings.Save();

        var main = new JsonFileWindowPlacementSettings(path, "Main");
        main.Reload();
        var reloadedRecordings = new JsonFileWindowPlacementSettings(path, "Recordings");
        reloadedRecordings.Reload();

        Assert.Equal(new Rect(10, 20, 1500, 1000), main.Placement!.normalPosition);
        Assert.Equal(ShowMaximized, main.Placement.showCmd);
        Assert.Equal(new Rect(400, 250, 1000, 700), reloadedRecordings.Placement!.normalPosition);
    }

    [Fact]
    public void Save_NoPlacement_RemovesOnlyTheWindowsKey()
    {
        var path = FilePath();
        new JsonFileWindowPlacementSettings(path, "Main") { Placement = Placement(ShowNormal, new Rect(1, 2, 300, 200)) }.Save();
        new JsonFileWindowPlacementSettings(path, "Other") { Placement = Placement(ShowNormal, new Rect(5, 6, 300, 200)) }.Save();

        new JsonFileWindowPlacementSettings(path, "Main") { Placement = null }.Save();

        var root = Assert.IsType<JsonObject>(JsonNode.Parse(System.IO.File.ReadAllText(path)));
        Assert.False(root.ContainsKey("Main"));
        Assert.True(root.ContainsKey("Other"));
    }

    [Theory]
    [InlineData("{ not json")]
    [InlineData("[1, 2, 3]")]
    [InlineData("")]
    [InlineData("{ \"Main\": 42 }")]
    [InlineData("{ \"Main\": { \"showCmd\": \"x\", \"normalPosition\": { \"x\": 1, \"y\": 2, \"width\": 3, \"height\": 4 } } }")]
    [InlineData("{ \"Main\": { \"showCmd\": 1, \"normalPosition\": { \"x\": 1, \"y\": 2, \"width\": 0, \"height\": 4 } } }")]
    [InlineData("{ \"Main\": 1, \"Main\": 2 }")]
    public void DamagedFile_GivesNoPlacement_AndTheNextSaveWritesAGoodFile(
        string content)
    {
        var path = FilePath();
        System.IO.Directory.CreateDirectory(folder);
        System.IO.File.WriteAllText(path, content);
        var sut = new JsonFileWindowPlacementSettings(path);

        var exception = Record.Exception(sut.Reload);

        Assert.Null(exception);
        Assert.Null(sut.Placement);

        sut.Placement = Placement(ShowNormal, new Rect(50, 60, 700, 500));
        sut.Save();
        var reloaded = new JsonFileWindowPlacementSettings(path);
        reloaded.Reload();

        Assert.Equal(new Rect(50, 60, 700, 500), reloaded.Placement!.normalPosition);
    }

    /// <summary>
    /// A file that can't be read (an antivirus or a backup holding it) is not an empty file: the save leaves it, and
    /// the other windows' placements in it, as they are.
    /// </summary>
    [Fact]
    public void Save_FileThatCantBeRead_LeavesItAndTheOtherWindows()
    {
        var path = FilePath();
        new JsonFileWindowPlacementSettings(path, "Other") { Placement = Placement(ShowNormal, new Rect(5, 6, 300, 200)) }.Save();
        var before = System.IO.File.ReadAllText(path);

        var file = new System.IO.FileInfo(path);
        var denyRead = new System.Security.AccessControl.FileSystemAccessRule(
            System.Security.Principal.WindowsIdentity.GetCurrent().User!,
            System.Security.AccessControl.FileSystemRights.ReadData,
            System.Security.AccessControl.AccessControlType.Deny);
        var security = file.GetAccessControl();
        security.AddAccessRule(denyRead);
        file.SetAccessControl(security);

        var sut = new JsonFileWindowPlacementSettings(path, "Main") { Placement = Placement(ShowNormal, new Rect(1, 2, 300, 200)) };
        Exception? exception;

        try
        {
            exception = Record.Exception(sut.Save);
        }
        finally
        {
            security.RemoveAccessRule(denyRead);
            file.SetAccessControl(security);
        }

        Assert.IsAssignableFrom<System.IO.IOException>(exception);
        Assert.Equal(before, System.IO.File.ReadAllText(path));
        Assert.Equal(new[] { path }, System.IO.Directory.GetFiles(folder), StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// A file held only for a moment is read when it is free again, and saved with every window in it.
    /// </summary>
    [Fact]
    public async Task Save_FileHeldForAMoment_KeepsTheOtherWindows()
    {
        var path = FilePath();
        new JsonFileWindowPlacementSettings(path, "Other") { Placement = Placement(ShowNormal, new Rect(5, 6, 300, 200)) }.Save();
        await using var held = new System.IO.FileStream(path, System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.Delete);

        // Let go of by a thread of its own: on a build server the thread pool can be busy for longer than Save tries.
        using var moment = new ManualResetEventSlim();
        var release = new Thread(() =>
        {
            _ = moment.Wait(TimeSpan.FromMilliseconds(30));
            held.Dispose();
        })
        {
            IsBackground = true,
        };
        release.Start();

        new JsonFileWindowPlacementSettings(path, "Main") { Placement = Placement(ShowNormal, new Rect(1, 2, 300, 200)) }.Save();
        release.Join();

        var root = Assert.IsType<JsonObject>(JsonNode.Parse(await System.IO.File.ReadAllTextAsync(path, TestContext.Current.CancellationToken)));
        Assert.True(root.ContainsKey("Main"));
        Assert.True(root.ContainsKey("Other"));
    }

    [Fact]
    public void Save_FailedWrite_LeavesTheOldFile_AndNoTemporaryFile()
    {
        var path = FilePath();
        new JsonFileWindowPlacementSettings(path) { Placement = Placement(ShowNormal, new Rect(1, 2, 300, 200)) }.Save();
        var before = System.IO.File.ReadAllText(path);
        System.IO.File.SetAttributes(path, System.IO.FileAttributes.ReadOnly);

        var sut = new JsonFileWindowPlacementSettings(path) { Placement = Placement(ShowMaximized, new Rect(9, 9, 900, 900)) };
        var exception = Record.Exception(sut.Save);

        Assert.True(exception is System.IO.IOException or UnauthorizedAccessException, exception?.ToString());
        Assert.Equal(before, System.IO.File.ReadAllText(path));
        Assert.Equal(new[] { path }, System.IO.Directory.GetFiles(folder), StringComparer.OrdinalIgnoreCase);
    }

    [Fact]
    public void UpgradeSettings_IsAlwaysFalse_AndUpgradeChangesNothing()
    {
        var sut = new JsonFileWindowPlacementSettings(FilePath()) { UpgradeSettings = true };

        sut.Upgrade();

        Assert.False(sut.UpgradeSettings);
        Assert.False(System.IO.File.Exists(sut.FilePath));
    }

    [Theory]
    [InlineData("", "Main")]
    [InlineData(" ", "Main")]
    [InlineData("placement.json", "")]
    public void Constructor_NoPathOrKey_Throws(
        string path,
        string key)
        => Assert.ThrowsAny<ArgumentException>(() => new JsonFileWindowPlacementSettings(path, key));

    /// <summary>
    /// The whole way through NiceWindow: restored from the file when shown, written back when closed.
    /// </summary>
    [StaFact]
    public void NiceWindow_WithSaveWindowPosition_IsRestoredFromTheFile_AndSavedToItOnClose()
    {
        var path = FilePath();
        var bounds = new Rect(40, 60, 420, 300);
        new JsonFileWindowPlacementSettings(path, "Main") { Placement = Placement(ShowNormal, bounds) }.Save();

        var window = NiceWindowFactory.Create(x =>
        {
            x.SaveWindowPosition = true;
            x.WindowPlacementSettings = new JsonFileWindowPlacementSettings(path, "Main");
        });
        window.Show();

        try
        {
            var scale = VisualTreeHelper.GetDpi(window).DpiScaleX;
            Assert.Equal(WindowState.Normal, window.WindowState);
            Assert.Equal(bounds.Width, window.ActualWidth * scale, precision: 0);
            Assert.Equal(bounds.Height, window.ActualHeight * scale, precision: 0);

            window.WindowState = WindowState.Maximized;
        }
        finally
        {
            window.Close();
        }

        var saved = new JsonFileWindowPlacementSettings(path, "Main");
        saved.Reload();

        Assert.NotNull(saved.Placement);
        Assert.Equal(ShowMaximized, saved.Placement.showCmd);
        Assert.Equal(bounds.Width, saved.Placement.normalPosition.Width, precision: 0);
        Assert.Equal(bounds.Height, saved.Placement.normalPosition.Height, precision: 0);
    }

    private static WindowPlacementSetting Placement(
        uint showCmd,
        Rect normalPosition)
        => new()
        {
            showCmd = showCmd,
            normalPosition = normalPosition,
        };

    private string FilePath()
        => System.IO.Path.Combine(folder, "window-placement.json");
}