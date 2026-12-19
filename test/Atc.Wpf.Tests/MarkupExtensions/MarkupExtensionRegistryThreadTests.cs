namespace Atc.Wpf.Tests.MarkupExtensions;

/// <summary>
/// The translation markup registries are used by several threads at once: each UI thread parses its own XAML (a
/// window per thread, a splash on a thread of its own while the main window loads) and registers its extensions and
/// targets, while a culture change updates them from the thread that sets the culture. These tests use plain threads,
/// not WPF test bodies, so they run at the same time instead of one at a time.
/// </summary>
public sealed class MarkupExtensionRegistryThreadTests
{
    private const int ThreadCount = 4;
    private const int PerThread = 5_000;

    [Fact]
    public void RegisterExtension_FromSeveralThreadsWhileUpdatingAndCleaningUp_KeepsEveryExtension()
    {
        // Arrange
        var manager = new MarkupExtensionManager(cleanupInterval: 0);
        var extensions = new ConcurrentBag<ThreadTestExtension>();
        var failures = new ConcurrentQueue<Exception>();
        using var stop = new CancellationTokenSource();

        var updater = StartThread(
            () =>
            {
                while (!stop.IsCancellationRequested)
                {
                    manager.UpdateAllTargets();
                    manager.CleanupInactiveExtensions();
                }
            },
            failures);

        // Act
        var registrars = Enumerable
            .Range(0, ThreadCount)
            .Select(_ => StartThread(
                () =>
                {
                    for (var i = 0; i < PerThread; i++)
                    {
                        extensions.Add(new ThreadTestExtension(manager));
                    }
                },
                failures))
            .ToList();

        foreach (var registrar in registrars)
        {
            registrar.Join();
        }

        stop.Cancel();
        updater.Join();

        // Assert
        Assert.Empty(failures);
        Assert.Equal(ThreadCount * PerThread, manager.ActiveExtensions.Count);
        Assert.Equal(extensions.Count, manager.ActiveExtensions.Distinct().Count());
    }

    [Fact]
    public void ProvideValue_FromSeveralThreadsWhileUpdating_KeepsEveryTarget()
    {
        // Arrange
        var manager = new MarkupExtensionManager(cleanupInterval: 1000);
        var extension = new ThreadTestExtension(manager);
        var property = typeof(ThreadTestTarget).GetProperty(nameof(ThreadTestTarget.Text))!;
        var targets = new ConcurrentBag<ThreadTestTarget>();
        var failures = new ConcurrentQueue<Exception>();
        using var stop = new CancellationTokenSource();

        var updater = StartThread(
            () =>
            {
                while (!stop.IsCancellationRequested)
                {
                    extension.UpdateTarget();
                    _ = extension.IsTargetAlive;
                }
            },
            failures);

        // Act
        var parsers = Enumerable
            .Range(0, ThreadCount)
            .Select(_ => StartThread(
                () =>
                {
                    for (var i = 0; i < PerThread; i++)
                    {
                        var target = new ThreadTestTarget();
                        targets.Add(target);
                        extension.ProvideValue(new ThreadTestServiceProvider(target, property));
                    }
                },
                failures))
            .ToList();

        foreach (var parser in parsers)
        {
            parser.Join();
        }

        stop.Cancel();
        updater.Join();

        // Assert
        Assert.Empty(failures);
        Assert.Equal(ThreadCount * PerThread, extension.TargetReferenceCount);
        GC.KeepAlive(targets);
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Every failure of the thread is handed to the test.")]
    private static Thread StartThread(
        Action work,
        ConcurrentQueue<Exception> failures)
    {
        var thread = new Thread(
            () =>
            {
                try
                {
                    work();
                }
                catch (Exception ex)
                {
                    failures.Enqueue(ex);
                }
            })
        {
            IsBackground = true,
        };

        thread.Start();
        return thread;
    }

    private sealed class ThreadTestExtension : ManagedMarkupExtension
    {
        public ThreadTestExtension(MarkupExtensionManager manager)
            : base(manager)
        {
        }

        protected override object GetValue()
            => "text";
    }

    private sealed class ThreadTestTarget
    {
        public string? Text { get; set; }
    }

    private sealed class ThreadTestServiceProvider(
        object targetObject,
        object targetProperty)
        : IServiceProvider, IProvideValueTarget
    {
        public object TargetObject { get; } = targetObject;

        public object TargetProperty { get; } = targetProperty;

        public object? GetService(Type serviceType)
            => serviceType == typeof(IProvideValueTarget)
                ? this
                : null;
    }
}