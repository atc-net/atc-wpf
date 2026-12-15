namespace Atc.Wpf.Tests.Diagnostics;

/// <summary>
/// The data binding trace is the same for the whole process: these tests run one at a time, apart from all others.
/// </summary>
[Collection(nameof(TraceTestGroup))]
public sealed class BindingErrorTraceTests : IDisposable
{
    private readonly string folder = Path.Combine(Path.GetTempPath(), "atc-wpf-binding-trace-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        BindingErrorTrace.Disable();

        if (Directory.Exists(folder))
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [StaFact]
    public void A_binding_error_is_written_to_the_file_at_once()
    {
        // Arrange
        var file = Path.Combine(folder, "logs", "binding.log");

        // Act
        var enabled = BindingErrorTrace.Enable(file);
        BreakABinding("MissingWrittenToTheFile");

        // Assert
        Assert.True(enabled);
        Assert.Equal(Path.GetFullPath(file), BindingErrorTrace.FilePath);
        var text = ReadShared(file);
        Assert.Contains("System.Windows.Data Error: 40", text, StringComparison.Ordinal);
        Assert.Contains("MissingWrittenToTheFile", text, StringComparison.Ordinal);
    }

    [StaFact]
    public void Enabling_the_same_file_twice_writes_each_error_once()
    {
        // Arrange
        var file = Path.Combine(folder, "binding.log");

        // Act
        Assert.True(BindingErrorTrace.Enable(file));
        Assert.True(BindingErrorTrace.Enable(file));
        BreakABinding("MissingWrittenOnce");

        // Assert
        Assert.Equal(1, Occurrences(ReadShared(file), "Path=MissingWrittenOnce;"));
    }

    [StaFact]
    public void Enabling_another_file_moves_to_it()
    {
        // Arrange
        var first = Path.Combine(folder, "first.log");
        var second = Path.Combine(folder, "second.log");

        // Act
        BindingErrorTrace.Enable(first);
        BindingErrorTrace.Enable(second);
        BreakABinding("MissingAfterTheMove");

        // Assert
        Assert.DoesNotContain("MissingAfterTheMove", ReadShared(first), StringComparison.Ordinal);
        Assert.Contains("MissingAfterTheMove", ReadShared(second), StringComparison.Ordinal);
    }

    [StaFact]
    public void Disable_stops_writing_and_puts_the_trace_level_back()
    {
        // Arrange
        var file = Path.Combine(folder, "binding.log");
        var level = PresentationTraceSources.DataBindingSource.Switch.Level;
        BindingErrorTrace.Enable(file);

        // Act
        BindingErrorTrace.Disable();
        BreakABinding("MissingAfterDisable");

        // Assert
        Assert.Null(BindingErrorTrace.FilePath);
        Assert.Equal(level, PresentationTraceSources.DataBindingSource.Switch.Level);
        Assert.DoesNotContain("MissingAfterDisable", ReadShared(file), StringComparison.Ordinal);
    }

    [Fact]
    public void An_environment_variable_that_is_not_set_enables_nothing()
    {
        // Act
        var enabled = BindingErrorTrace.EnableFromEnvironment("ATC_WPF_TESTS_NOT_SET_" + Guid.NewGuid().ToString("N"));

        // Assert
        Assert.False(enabled);
        Assert.Null(BindingErrorTrace.FilePath);
    }

    [Fact]
    public void An_environment_variable_names_the_file()
    {
        // Arrange
        var variable = "ATC_WPF_TESTS_BINDING_TRACE_" + Guid.NewGuid().ToString("N");
        var file = Path.Combine(folder, "from-variable.log");
        Environment.SetEnvironmentVariable(variable, file);

        try
        {
            // Act
            var enabled = BindingErrorTrace.EnableFromEnvironment(variable);

            // Assert
            Assert.True(enabled);
            Assert.Equal(Path.GetFullPath(file), BindingErrorTrace.FilePath);
        }
        finally
        {
            Environment.SetEnvironmentVariable(variable, value: null);
        }
    }

    [Fact]
    public void A_file_that_cannot_be_opened_leaves_the_app_without_it()
    {
        // Arrange
        Directory.CreateDirectory(folder);

        // Act
        var enabled = BindingErrorTrace.Enable(folder);

        // Assert
        Assert.False(enabled);
        Assert.Null(BindingErrorTrace.FilePath);
    }

    private static void BreakABinding(string path)
    {
        var view = new TextBlock { DataContext = new object() };
        view.SetBinding(TextBlock.TextProperty, new Binding(path));
        var window = new Window
        {
            Content = view,
            Left = -20000,
            Top = -20000,
            Width = 100,
            Height = 50,
            ShowInTaskbar = false,
            ShowActivated = false,
            WindowStyle = WindowStyle.None,
        };

        window.Show();
        Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ContextIdle);
        window.Close();
        Dispatcher.CurrentDispatcher.InvokeShutdown();
    }

    private static string ReadShared(string file)
    {
        using var stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    private static int Occurrences(
        string text,
        string value)
        => (text.Length - text.Replace(value, string.Empty, StringComparison.Ordinal).Length) / value.Length;
}