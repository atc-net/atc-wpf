namespace Atc.Wpf.Tests.Collections;

public sealed class ObservableCollectionExTests
{
    [Fact]
    public void AddRange_adds_all_items_and_raises_one_Reset_event()
    {
        var sut = new ObservableCollectionEx<int>();
        var events = new List<NotifyCollectionChangedAction>();
        sut.CollectionChanged += (_, e) => events.Add(e.Action);

        sut.AddRange([1, 2, 3, 4]);

        Assert.Equal(new[] { 1, 2, 3, 4 }, sut);
        Assert.Single(events);
        Assert.Equal(NotifyCollectionChangedAction.Reset, events[0]);
    }

    [Fact]
    public void AddRange_throws_for_null_input()
    {
        var sut = new ObservableCollectionEx<int>();

        Assert.Throws<ArgumentNullException>(() => sut.AddRange(list: null!));
    }

    [Fact]
    public void AddRange_with_empty_input_raises_no_event()
    {
        var sut = new ObservableCollectionEx<int>();
        var events = new List<NotifyCollectionChangedAction>();
        sut.CollectionChanged += (_, e) => events.Add(e.Action);

        sut.AddRange(Array.Empty<int>());

        Assert.Empty(sut);
        Assert.Empty(events);
    }

    [Fact]
    public void Refresh_raises_a_single_Reset_event()
    {
        var sut = new ObservableCollectionEx<int> { 1, 2, 3 };
        var events = new List<NotifyCollectionChangedAction>();
        sut.CollectionChanged += (_, e) => events.Add(e.Action);

        sut.Refresh();

        Assert.Single(events);
        Assert.Equal(NotifyCollectionChangedAction.Reset, events[0]);
    }

    [Fact]
    public void Toggling_SuppressOnChangedNotification_off_after_changes_raises_a_Reset_event()
    {
        var sut = new ObservableCollectionEx<int>();
        sut.SuppressOnChangedNotification = true;

        var events = new List<NotifyCollectionChangedAction>();
        sut.CollectionChanged += (_, e) => events.Add(e.Action);

        sut.Add(1);
        sut.Add(2);
        Assert.Empty(events);

        sut.SuppressOnChangedNotification = false;

        Assert.Single(events);
        Assert.Equal(NotifyCollectionChangedAction.Reset, events[0]);
    }

    [Fact]
    public void Toggling_SuppressOnChangedNotification_to_the_same_value_is_a_no_op()
    {
        var sut = new ObservableCollectionEx<int>();
        var events = new List<NotifyCollectionChangedAction>();
        sut.CollectionChanged += (_, e) => events.Add(e.Action);

        sut.SuppressOnChangedNotification = false;

        Assert.Empty(events);
    }

    [Fact]
    public void Add_outside_AddRange_raises_one_Add_event_per_item()
    {
        var sut = new ObservableCollectionEx<int>();
        var events = new List<NotifyCollectionChangedAction>();
        sut.CollectionChanged += (_, e) => events.Add(e.Action);

        sut.Add(1);
        sut.Add(2);

        Assert.Equal(2, events.Count);
        Assert.All(events, a => Assert.Equal(NotifyCollectionChangedAction.Add, a));
    }

    [Fact]
    public void RemoveRange_removes_the_items_and_raises_one_Reset_event()
    {
        var sut = new ObservableCollectionEx<int>();
        sut.AddRange([1, 2, 3, 4, 5, 6]);
        var events = new List<NotifyCollectionChangedAction>();
        sut.CollectionChanged += (_, e) => events.Add(e.Action);

        sut.RemoveRange(0, 4);

        Assert.Equal(new[] { 5, 6 }, sut);
        Assert.Equal([NotifyCollectionChangedAction.Reset], events);
    }

    [Fact]
    public void RemoveRange_from_the_middle_keeps_the_order()
    {
        var sut = new ObservableCollectionEx<int>();
        sut.AddRange([1, 2, 3, 4, 5]);

        sut.RemoveRange(1, 3);

        Assert.Equal(new[] { 1, 5 }, sut);
    }

    [Fact]
    public void RemoveRange_of_no_items_raises_no_event()
    {
        var sut = new ObservableCollectionEx<int>();
        sut.AddRange([1, 2]);
        var events = new List<NotifyCollectionChangedAction>();
        sut.CollectionChanged += (_, e) => events.Add(e.Action);

        sut.RemoveRange(1, 0);

        Assert.Equal(new[] { 1, 2 }, sut);
        Assert.Empty(events);
    }

    [Theory]
    [InlineData(-1, 1)]
    [InlineData(0, -1)]
    [InlineData(2, 2)]
    public void RemoveRange_outside_the_collection_throws(
        int index,
        int count)
    {
        var sut = new ObservableCollectionEx<int>();
        sut.AddRange([1, 2, 3]);

        Assert.ThrowsAny<ArgumentException>(() => sut.RemoveRange(index, count));
        Assert.Equal(new[] { 1, 2, 3 }, sut);
    }

    [Fact]
    public void RemoveRange_while_notifications_are_suppressed_keeps_them_suppressed()
    {
        var sut = new ObservableCollectionEx<int>();
        sut.AddRange([1, 2, 3]);
        var events = new List<NotifyCollectionChangedAction>();
        sut.CollectionChanged += (_, e) => events.Add(e.Action);

        sut.SuppressOnChangedNotification = true;
        sut.RemoveRange(0, 2);
        sut.AddRange([4]);

        Assert.Empty(events);

        sut.SuppressOnChangedNotification = false;

        Assert.Equal(new[] { 3, 4 }, sut);
        Assert.Equal([NotifyCollectionChangedAction.Reset], events);
    }

    [Fact]
    public void RemoveRange_raises_Count_changed()
    {
        var sut = new ObservableCollectionEx<int>();
        sut.AddRange([1, 2, 3]);
        var changed = new List<string?>();
        ((INotifyPropertyChanged)sut).PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        sut.RemoveRange(0, 2);

        Assert.Contains("Count", changed, StringComparer.Ordinal);
        Assert.Contains("Item[]", changed, StringComparer.Ordinal);
    }

    [StaFact]
    public void Sorted_ListCollectionView_follows_RemoveRange()
    {
        var sut = new ObservableCollectionEx<int>();
        sut.AddRange([5, 1, 4, 2, 3]);
        var view = new ListCollectionView(sut);
        view.SortDescriptions.Add(new SortDescription(string.Empty, ListSortDirection.Ascending));

        sut.RemoveRange(0, 3);

        Assert.Equal(new[] { 2, 3 }, view.Cast<int>());
    }
}