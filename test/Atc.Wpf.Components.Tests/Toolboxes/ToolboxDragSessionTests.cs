namespace Atc.Wpf.Components.Tests.Toolboxes;

/// <summary>
/// <see cref="ToolboxDragSession"/> holds the item dragged out of a toolbox until a target takes it or the drag ends,
/// per UI thread, and tells its own thread's listeners without keeping them alive.
/// </summary>
public sealed class ToolboxDragSessionTests
{
    [StaFact]
    public void A_target_takes_only_an_item_it_can_place()
    {
        ToolboxDragSession.Cancel();
        var changes = 0;
        EventHandler handler = (_, _) => changes++;
        ToolboxDragSession.Changed += handler;

        try
        {
            ToolboxDragSession.Start(ToolboxTestItems.Circle);
            Assert.Same(ToolboxTestItems.Circle, ToolboxDragSession.Current);
            Assert.Equal(1, changes);

            Assert.Null(ToolboxDragSession.Take<ToolboxTestItems.TextItem>());
            Assert.Same(ToolboxTestItems.Circle, ToolboxDragSession.Current);
            Assert.Equal(1, changes);

            Assert.Same(ToolboxTestItems.Circle, ToolboxDragSession.Take<ToolboxTestItems.ShapeItem>());
            Assert.Null(ToolboxDragSession.Current);
            Assert.Equal(2, changes);

            Assert.Null(ToolboxDragSession.Take<IToolboxItem>());
            Assert.Equal(2, changes);
        }
        finally
        {
            ToolboxDragSession.Changed -= handler;
        }
    }

    [StaFact]
    public void Cancel_ends_a_session_and_says_so_once()
    {
        ToolboxDragSession.Cancel();
        var changes = 0;
        EventHandler handler = (_, _) => changes++;
        ToolboxDragSession.Changed += handler;

        try
        {
            ToolboxDragSession.Start(ToolboxTestItems.Square);
            ToolboxDragSession.Cancel();
            ToolboxDragSession.Cancel();

            Assert.Null(ToolboxDragSession.Current);
            Assert.Equal(2, changes);
        }
        finally
        {
            ToolboxDragSession.Changed -= handler;
        }

        ToolboxDragSession.Start(ToolboxTestItems.Square);
        ToolboxDragSession.Cancel();
        Assert.Equal(2, changes);
    }

    [StaFact]
    public void A_session_and_its_listeners_belong_to_their_own_thread()
    {
        ToolboxDragSession.Cancel();
        var otherThreadCalls = 0;
        IToolboxItem? seenThere = null;
        using var subscribed = new ManualResetEventSlim();
        using var started = new ManualResetEventSlim();
        using var checkedThere = new ManualResetEventSlim();
        EventHandler handler = (_, _) => Interlocked.Increment(ref otherThreadCalls);

        var other = new Thread(() =>
        {
            ToolboxDragSession.Changed += handler;
            subscribed.Set();
            started.Wait(TimeSpan.FromSeconds(10));
            seenThere = ToolboxDragSession.Current;
            ToolboxDragSession.Changed -= handler;
            checkedThere.Set();
        });
        other.SetApartmentState(ApartmentState.STA);
        other.Start();

        Assert.True(subscribed.Wait(TimeSpan.FromSeconds(10)));
        ToolboxDragSession.Start(ToolboxTestItems.Square);
        started.Set();
        Assert.True(checkedThere.Wait(TimeSpan.FromSeconds(10)));
        other.Join(TimeSpan.FromSeconds(10));

        Assert.Null(seenThere);
        Assert.Equal(0, otherThreadCalls);
        Assert.Same(ToolboxTestItems.Square, ToolboxDragSession.Current);
        ToolboxDragSession.Cancel();
    }

    [StaFact]
    public void A_listener_is_not_kept_alive_by_the_event()
    {
        ToolboxDragSession.Cancel();
        var reference = Subscribe();

        Assert.True(ControlLeakProbe.IsCollected(reference));

        // Raising with a collected listener does nothing.
        ToolboxDragSession.Start(ToolboxTestItems.Square);
        ToolboxDragSession.Cancel();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference Subscribe()
    {
        var listener = new Listener();
        ToolboxDragSession.Changed += listener.OnChanged;
        return new WeakReference(listener);
    }

    private sealed class Listener
    {
        public List<object?> Senders { get; } = [];

        public void OnChanged(
            object? sender,
            System.EventArgs e)
            => Senders.Add(sender);
    }
}