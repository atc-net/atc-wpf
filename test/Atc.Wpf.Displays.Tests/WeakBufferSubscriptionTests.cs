namespace Atc.Wpf.Displays.Tests;

public sealed class WeakBufferSubscriptionTests
{
    [StaFact]
    public void Follow_MovesFromTheOldBufferToTheNewOne()
    {
        var first = new MonochromeFrameBuffer(8, 8);
        var second = new MonochromeFrameBuffer(8, 8);
        var owner = new Owner();

        owner.Subscription.Follow(first);
        owner.Subscription.Follow(first);
        first.SetPixel(0, 0, isOn: true);
        owner.Subscription.Follow(second);
        first.SetPixel(1, 1, isOn: true);
        second.SetPixel(2, 2, isOn: true);

        Assert.Same(second, owner.Subscription.Buffer);
        Assert.Equal([first, second], owner.Changes);

        owner.Subscription.Follow(null);
        second.SetPixel(3, 3, isOn: true);

        Assert.Null(owner.Subscription.Buffer);
        Assert.Equal(2, owner.Changes.Count);
    }

    [StaFact]
    public void Follow_IgnoresAChangeOfABufferItLeftWhileTheChangeWasDelivered()
    {
        var first = new MonochromeFrameBuffer(8, 8);
        var second = new MonochromeFrameBuffer(8, 8);
        var owner = new Owner();

        // The mover listens to the first buffer before the owner, so it runs first and moves the owner to the second buffer while
        // the change of the first is still being delivered: the owner's handler is called for the first buffer and must ignore it.
        var mover = new Mover(owner, second);
        WeakEventManager<MonochromeFrameBuffer, EventArgs>.AddHandler(first, nameof(MonochromeFrameBuffer.Changed), mover.OnChanged);
        owner.Subscription.Follow(first);

        first.SetPixel(0, 0, isOn: true);

        Assert.Equal(1, mover.Calls);
        Assert.Same(second, owner.Subscription.Buffer);
        Assert.Empty(owner.Changes);

        second.SetPixel(1, 1, isOn: true);

        Assert.Equal([second], owner.Changes);
        GC.KeepAlive(mover);
    }

    [StaFact]
    public void Follow_HoldsTheOwnerOnlyWeakly()
    {
        var buffer = new MonochromeFrameBuffer(8, 8);
        var owner = CreateFollowingOwner(buffer);

        Assert.True(Atc.Wpf.Testing.ControlLeakProbe.IsCollected(owner), "The buffer keeps the owner alive.");

        // A change after the owner is gone reaches no one and does not throw.
        buffer.SetPixel(0, 0, isOn: true);
        GC.KeepAlive(buffer);
    }

    [StaFact]
    public void Follow_TakesTheEventArgsTypeOfTheEvent()
    {
        var buffer = new EPaperFrameBuffer(8, 8, hasRed: false);
        var refreshes = new List<EPaperFrameBuffer>();
        var subscription = new WeakBufferSubscription<EPaperFrameBuffer, EPaperRefreshedEventArgs>(
            nameof(EPaperFrameBuffer.Refreshed),
            refreshes.Add);

        subscription.Follow(buffer);
        buffer.Refresh(EPaperRefreshKind.Full);

        Assert.Equal([buffer], refreshes);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference CreateFollowingOwner(
        MonochromeFrameBuffer buffer)
    {
        var owner = new Owner();
        owner.Subscription.Follow(buffer);
        buffer.SetPixel(1, 1, isOn: true);
        Assert.Single(owner.Changes);
        return new WeakReference(owner);
    }

    private sealed class Owner
    {
        public Owner()
            => Subscription = new WeakBufferSubscription<MonochromeFrameBuffer, EventArgs>(
                nameof(MonochromeFrameBuffer.Changed),
                OnChanged);

        public WeakBufferSubscription<MonochromeFrameBuffer, EventArgs> Subscription { get; }

        public List<MonochromeFrameBuffer> Changes { get; } = [];

        private void OnChanged(MonochromeFrameBuffer source)
            => Changes.Add(source);
    }

    private sealed class Mover(
        Owner owner,
        MonochromeFrameBuffer next)
    {
        public int Calls { get; private set; }

        public void OnChanged(
            object? sender,
            EventArgs e)
        {
            Calls++;
            owner.Subscription.Follow(next);
        }
    }
}