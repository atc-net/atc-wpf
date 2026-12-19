namespace Atc.Wpf.Tests.Translation;

public sealed class WeakEventListTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Raising_ASubscriberThrows_TheOthersAreStillCalledAndItsExceptionIsRethrownUnwrapped(
        bool throwerFirst)
    {
        // Arrange
        var list = new Atc.Wpf.Internal.WeakEventList();
        var thrower = new Subscriber(throws: true);
        var counter = new Subscriber(throws: false);

        if (throwerFirst)
        {
            list.Add(new EventHandler(thrower.Handle));
            list.Add(new EventHandler(counter.Handle));
        }
        else
        {
            list.Add(new EventHandler(counter.Handle));
            list.Add(new EventHandler(thrower.Handle));
        }

        // Act
        var exception = Record.Exception(() => list.Raise(sender: null, EventArgs.Empty));

        // Assert
        Assert.IsType<InvalidOperationException>(exception);
        Assert.Equal(1, counter.CallCount);
        Assert.Equal(1, thrower.CallCount);
    }

    [Fact]
    public void Raising_TwoSubscribersThrow_EveryOneIsCalledAndBothExceptionsAreReported()
    {
        // Arrange
        var list = new Atc.Wpf.Internal.WeakEventList();
        var first = new Subscriber(throws: true);
        var second = new Subscriber(throws: true);
        var counter = new Subscriber(throws: false);
        list.Add(new EventHandler(first.Handle));
        list.Add(new EventHandler(counter.Handle));
        list.Add(new EventHandler(second.Handle));

        // Act
        var exception = Record.Exception(() => list.Raise(sender: null, EventArgs.Empty));

        // Assert
        var aggregate = Assert.IsType<AggregateException>(exception);
        Assert.Equal(2, aggregate.InnerExceptions.Count);
        Assert.All(aggregate.InnerExceptions, inner => Assert.IsType<InvalidOperationException>(inner));
        Assert.Equal(1, counter.CallCount);
    }

    [Fact]
    public void Raising_NoSubscriberThrows_CallsEachOnce()
    {
        // Arrange
        var list = new Atc.Wpf.Internal.WeakEventList();
        var first = new Subscriber(throws: false);
        var second = new Subscriber(throws: false);
        list.Add(new EventHandler(first.Handle));
        list.Add(new EventHandler(second.Handle));

        // Act
        list.Raise(sender: null, EventArgs.Empty);

        // Assert
        Assert.Equal(1, first.CallCount);
        Assert.Equal(1, second.CallCount);
    }

    private sealed class Subscriber(bool throws)
    {
        public int CallCount { get; private set; }

        public void Handle(
            object? sender,
            EventArgs e)
        {
            CallCount++;

            if (throws)
            {
                throw new InvalidOperationException("The subscriber failed.");
            }
        }
    }
}