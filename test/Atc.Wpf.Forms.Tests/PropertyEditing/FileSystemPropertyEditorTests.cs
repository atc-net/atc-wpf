namespace Atc.Wpf.Forms.Tests.PropertyEditing;

public sealed class FileSystemPropertyEditorTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void FileInfoEditor_PickerValueChangedWithoutFocus_UpdatesTheProperty()
    {
        // Arrange
        var model = new Paths();
        var item = CreateItem(model, nameof(Paths.File));
        var sut = new FileInfoPropertyEditor();
        var picker = (FilePicker)sut.CreateEditor(item);
        sut.BindToProperty(picker, item);
        var file = new FileInfo(@"C:\temp\settings.json");

        // Act
        picker.Value = file;

        // Assert
        Assert.Same(file, item.Value);
        Assert.Same(file, model.File);
    }

    [StaFact]
    public void DirectoryInfoEditor_PickerValueChangedWithoutFocus_UpdatesTheProperty()
    {
        // Arrange
        var model = new Paths();
        var item = CreateItem(model, nameof(Paths.Folder));
        var sut = new DirectoryInfoPropertyEditor();
        var picker = (DirectoryPicker)sut.CreateEditor(item);
        sut.BindToProperty(picker, item);
        var folder = new DirectoryInfo(@"C:\temp");

        // Act
        picker.Value = folder;

        // Assert
        Assert.Same(folder, item.Value);
        Assert.Same(folder, model.Folder);
    }

    [StaFact]
    public void FileInfoEditor_PropertyResetToNull_ClearsThePicker()
    {
        // Arrange
        var model = new Paths { File = new FileInfo(@"C:\temp\settings.json") };
        var item = CreateItem(model, nameof(Paths.File));
        var sut = new FileInfoPropertyEditor();
        var picker = (FilePicker)sut.CreateEditor(item);
        sut.BindToProperty(picker, item);

        // Act
        item.Value = null;

        // Assert
        Assert.Null(picker.Value);
        Assert.Null(model.File);
    }

    [StaFact]
    public void DirectoryInfoEditor_PropertyResetToNull_ClearsThePicker()
    {
        // Arrange
        var model = new Paths { Folder = new DirectoryInfo(@"C:\temp") };
        var item = CreateItem(model, nameof(Paths.Folder));
        var sut = new DirectoryInfoPropertyEditor();
        var picker = (DirectoryPicker)sut.CreateEditor(item);
        sut.BindToProperty(picker, item);

        // Act
        item.Value = null;

        // Assert
        Assert.Null(picker.Value);
        Assert.Null(model.Folder);
    }

    [StaFact]
    public void UnloadedEditor_NoLongerFollowsTheItem_AndCatchesUpWhenLoadedAgain()
    {
        // Arrange
        var model = new Paths();
        var item = CreateItem(model, nameof(Paths.File));
        var sut = new FileInfoPropertyEditor();
        var picker = (FilePicker)sut.CreateEditor(item);
        sut.BindToProperty(picker, item);
        var file = new FileInfo(@"C:\temp\settings.json");

        // Act
        picker.RaiseEvent(new RoutedEventArgs(FrameworkElement.UnloadedEvent));
        item.Value = file;
        var valueWhileUnloaded = picker.Value;
        picker.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent));

        // Assert
        Assert.Null(valueWhileUnloaded);
        Assert.Same(file, picker.Value);
    }

    private static PropertyGridItem CreateItem(
        Paths model,
        string propertyName)
        => new(
            typeof(Paths).GetProperty(propertyName)!,
            model,
            []);

    private sealed class Paths
    {
        public FileInfo? File { get; set; }

        public DirectoryInfo? Folder { get; set; }
    }
}