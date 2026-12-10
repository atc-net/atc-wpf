namespace Atc.Wpf.Tests.Collections;

public sealed class RecentItemsStoreTests : IDisposable
{
    private readonly string folder = Path.Combine(Path.GetTempPath(), "atc-wpf-tests", Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(folder))
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public void Add_PutsTheItemFirst_MovesADuplicate_AndKeepsTheCapacity()
    {
        var sut = new RecentItemsStore(FilePath(), capacity: 3);

        sut.Add(@"C:\One");
        sut.Add(@"C:\Two");
        sut.Add(@"C:\Three");
        sut.Add(@"c:\one");
        sut.Add(@"C:\Four");

        Assert.Equal([@"C:\Four", @"c:\one", @"C:\Three"], sut.Items);
    }

    [Fact]
    public void Add_KeepsTheSeparatorOfARoot()
    {
        var sut = new RecentItemsStore(FilePath());

        sut.Add(@"D:\");
        sut.Add(@"  \server\share\  ");

        Assert.Equal([@"\server\share", @"D:\"], sut.Items);
    }

    [Fact]
    public void Items_AreSaved_AsAJsonArray_ThatANewStoreReads()
    {
        var path = FilePath();
        var sut = new RecentItemsStore(path);

        sut.Add(@"C:\One");
        sut.Add(@"C:\Two");

        Assert.Equal([@"C:\Two", @"C:\One"], JsonSerializer.Deserialize<string[]>(File.ReadAllText(path)));
        Assert.Equal([@"C:\Two", @"C:\One"], new RecentItemsStore(path).Items);
    }

    [Fact]
    public void Remove_AndClear_DropItems_AndSave()
    {
        var path = FilePath();
        var sut = new RecentItemsStore(path);
        sut.Add(@"C:\One");
        sut.Add(@"C:\Two");

        Assert.True(sut.Remove(@"c:\TWO"));
        Assert.False(sut.Remove(@"C:\Missing"));
        Assert.Equal([@"C:\One"], new RecentItemsStore(path).Items);

        sut.Clear();

        Assert.Empty(sut.Items);
        Assert.Empty(new RecentItemsStore(path).Items);
    }

    [Fact]
    public void TwoStoresOnOneFile_DoNotUndoEachOthersChanges()
    {
        var path = FilePath();
        var first = new RecentItemsStore(path);
        var second = new RecentItemsStore(path);
        Assert.Empty(first.Items);
        Assert.Empty(second.Items);

        first.Add(@"C:\One");
        second.Add(@"C:\Two");

        Assert.Equal([@"C:\Two", @"C:\One"], second.Items);
        Assert.Equal([@"C:\One"], first.Items);

        first.Reload();

        Assert.Equal([@"C:\Two", @"C:\One"], first.Items);
    }

    [Fact]
    public void AFileWrittenByHand_IsRead_WithBlankAndExtraEntriesLeftOut()
    {
        var path = FilePath();
        Directory.CreateDirectory(folder);
        File.WriteAllText(path, """["C:\\One", "", null, "c:\\one", "C:\\Two", "C:\\Three"]""");

        var sut = new RecentItemsStore(path, capacity: 2);

        Assert.Equal([@"C:\One", @"C:\Two"], sut.Items);
    }

    [Fact]
    public void ADamagedFile_IsAnEmptyList_AndTheNextAddReplacesIt()
    {
        var path = FilePath();
        Directory.CreateDirectory(folder);
        File.WriteAllText(path, "{ not json");

        var sut = new RecentItemsStore(path);
        Assert.Empty(sut.Items);

        sut.Add(@"C:\One");

        Assert.Equal([@"C:\One"], new RecentItemsStore(path).Items);
    }

    [Fact]
    public void AMissingFile_IsAnEmptyList_AndItsFolderIsMadeOnSave()
    {
        var path = Path.Combine(folder, "sub", "recent.json");
        var sut = new RecentItemsStore(path);

        Assert.Empty(sut.Items);

        sut.Add(@"C:\One");

        Assert.True(File.Exists(path));
    }

    [Fact]
    public void AFileThatCannotBeWritten_StillChangesTheList()
    {
        Directory.CreateDirectory(folder);
        var blocker = Path.Combine(folder, "not-a-folder");
        File.WriteAllText(blocker, "a file where the folder should be");

        var sut = new RecentItemsStore(Path.Combine(blocker, "recent.json"));
        sut.Add(@"C:\One");

        Assert.Equal([@"C:\One"], sut.Items);
    }

    [Fact]
    public void AFileHeldOpen_IsReadAsEmpty_AndStillChangesTheList()
    {
        var path = FilePath();
        Directory.CreateDirectory(folder);
        File.WriteAllText(path, """["C:\\One"]""");

        using (new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
        {
            var sut = new RecentItemsStore(path);
            Assert.Empty(sut.Items);

            sut.Add(@"C:\Two");
            Assert.Equal([@"C:\Two"], sut.Items);
        }

        Assert.Equal([@"C:\One"], new RecentItemsStore(path).Items);
        Assert.Single(Directory.GetFiles(folder));
    }

    [Fact]
    public void AFileThatCantBeReadOrSaved_IsChangedFromTheItemsInMemory_AndSavedWithTheNextChange()
    {
        var path = FilePath();
        var sut = new RecentItemsStore(path);
        sut.Add(@"C:\One");

        using (new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
        {
            sut.Add(@"C:\Two");
            Assert.Equal([@"C:\Two", @"C:\One"], sut.Items);

            sut.Reload();
            Assert.Equal([@"C:\Two", @"C:\One"], sut.Items);
        }

        // The file still has only One; the next change starts from the items in memory and saves them.
        sut.Add(@"C:\Three");

        Assert.Equal([@"C:\Three", @"C:\Two", @"C:\One"], sut.Items);
        Assert.Equal([@"C:\Three", @"C:\Two", @"C:\One"], new RecentItemsStore(path).Items);
    }

    [Fact]
    public void AFileHeldForAMoment_IsReadAndSavedWhenItIsFree()
    {
        var path = FilePath();
        var sut = new RecentItemsStore(path);
        sut.Add(@"C:\One");

        using var held = new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None);

        // Let go of by a thread of its own: on a build server the thread pool can be busy for longer than Add tries.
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

        new RecentItemsStore(path).Add(@"C:\Two");
        release.Join();

        Assert.Equal([@"C:\Two", @"C:\One"], new RecentItemsStore(path).Items);
    }

    [Fact]
    public void PropertyChanged_IsRaisedForItems_OnlyWhenTheyChange()
    {
        var sut = new RecentItemsStore(FilePath());
        _ = sut.Items;
        var changes = new List<string?>();
        sut.PropertyChanged += (_, e) => changes.Add(e.PropertyName);

        sut.Add(@"C:\One");
        sut.Reload();
        sut.Add(@"C:\One");
        sut.Remove(@"C:\One");

        Assert.Equal([nameof(RecentItemsStore.Items), nameof(RecentItemsStore.Items)], changes);
    }

    [Fact]
    public void Constructor_ChecksItsArguments()
    {
        Assert.Throws<ArgumentException>(() => new RecentItemsStore(" "));
        Assert.Throws<ArgumentOutOfRangeException>(() => new RecentItemsStore(FilePath(), capacity: 0));
        Assert.Throws<ArgumentException>(() => new RecentItemsStore(FilePath()).Add(" "));
    }

    private string FilePath()
        => Path.Combine(folder, "recent.json");
}