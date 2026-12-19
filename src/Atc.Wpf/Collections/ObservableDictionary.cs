namespace Atc.Wpf.Collections;

/// <summary>
/// A dictionary backed by an observable collection of <see cref="ObservableKeyValuePair{TKey, TValue}"/> items that raises collection change notifications.
/// </summary>
/// <remarks>
/// Unlike <see cref="Dictionary{TKey, TValue}"/>, a <see langword="null"/> key is allowed; it is found, read, set and
/// removed like any other key.
/// </remarks>
public sealed class ObservableDictionary<TKey, TValue>
    : ObservableCollection<ObservableKeyValuePair<TKey, TValue>>, IDictionary<TKey, TValue>
{
    /// <inheritdoc />
    public void Add(
        TKey key,
        TValue value)
    {
        if (ContainsKey(key))
        {
            throw new ArgumentException(
                "The dictionary already contains the key",
                nameof(key));
        }

        // The base InsertItem raises the single, indexed Add notification.
        Add(new ObservableKeyValuePair<TKey, TValue> { Key = key, Value = value });
    }

    /// <inheritdoc />
    public bool ContainsKey(TKey key)
    {
        var r = ThisAsCollection()
            .FirstOrDefault(i => Equals(
                key,
                i.Key));

        return !Equals(
            default(ObservableKeyValuePair<TKey, TValue>),
            r);
    }

#pragma warning disable CS0693 // Type parameter has the same name as the type parameter from outer type
    /// <summary>
    /// Determines whether two keys are equal using the default equality comparer.
    /// </summary>
    public bool Equals<TKey>(
        TKey a,
        TKey b)
#pragma warning restore CS0693 // Type parameter has the same name as the type parameter from outer type
        => EqualityComparer<TKey>.Default.Equals(
            a,
            b);

    private ObservableCollection<ObservableKeyValuePair<TKey, TValue>> ThisAsCollection()
        => this;

    /// <inheritdoc />
    public ICollection<TKey> Keys
        => GetKeys();

    /// <inheritdoc />
    public bool Remove(TKey key)
    {
        var pair = ThisAsCollection().FirstOrDefault(p => Equals(key, p.Key));

        if (pair is null)
        {
            return false;
        }

        // The base RemoveItem raises the single, indexed Remove notification.
        return ThisAsCollection().Remove(pair);
    }

    /// <inheritdoc />
    public bool TryGetValue(
        TKey key,
        out TValue value)
    {
        value = default!;
        var r = GetKvpByTheKey(key);
        if (Equals(
            r,
            default))
        {
            return false;
        }

        value = r!.Value;
        return true;
    }

    private ObservableKeyValuePair<TKey, TValue>? GetKvpByTheKey(TKey key)
        => ThisAsCollection()
            .FirstOrDefault(i => EqualityComparer<TKey>.Default.Equals(i.Key, key));

    /// <inheritdoc />
    public ICollection<TValue> Values
        => GetValues();

    /// <inheritdoc />
    [SuppressMessage("Usage", "MA0015:Specify the parameter name in ArgumentException", Justification = "OK")]
    public TValue this[TKey key]
    {
        get
        {
            if (!TryGetValue(
                key,
                out var result))
            {
                throw new ArgumentException("Key not found");
            }

            return result;
        }

        set
        {
            if (ContainsKey(key))
            {
                GetKvpByTheKey(key)!.Value = value;
            }
            else
            {
                Add(
                    key,
                    value);
            }
        }
    }

    /// <inheritdoc />
    public void Add(KeyValuePair<TKey, TValue> item)
        => Add(
            item.Key,
            item.Value);

    /// <inheritdoc />
    public bool Contains(KeyValuePair<TKey, TValue> item)
    {
        var r = GetKvpByTheKey(item.Key);
        if (Equals(
            r,
            default))
        {
            return false;
        }

        return Equals(
            r!.Value,
            item.Value);
    }

    /// <inheritdoc />
    public void CopyTo(
        KeyValuePair<TKey, TValue>[] array,
        int arrayIndex)
    {
        ArgumentNullException.ThrowIfNull(array);
        ArgumentOutOfRangeException.ThrowIfNegative(arrayIndex);

        if (array.Length - arrayIndex < Count)
        {
            throw new ArgumentException(
                "The destination array has insufficient space.",
                nameof(array));
        }

        foreach (var pair in ThisAsCollection())
        {
            array[arrayIndex++] = new KeyValuePair<TKey, TValue>(pair.Key, pair.Value);
        }
    }

    /// <inheritdoc />
    public bool IsReadOnly => false;

    /// <inheritdoc />
    public bool Remove(KeyValuePair<TKey, TValue> item)
    {
        var pair = GetKvpByTheKey(item.Key);
        if (Equals(
            pair,
            default))
        {
            return false;
        }

        if (!Equals(
            pair!.Value,
            item.Value))
        {
            return false;
        }

        // The base RemoveItem raises the single, indexed Remove notification.
        return ThisAsCollection().Remove(pair);
    }

    /// <summary>
    /// Replaces the entry with the same key as <paramref name="item"/>, keeping its position in the collection
    /// (one Replace notification). An unknown key is appended like <see cref="Add(TKey, TValue)"/>.
    /// </summary>
    public void Update(KeyValuePair<TKey, TValue> item)
    {
        for (var i = 0; i < Items.Count; i++)
        {
            if (!Equals(Items[i].Key, item.Key))
            {
                continue;
            }

            SetItem(
                i,
                new ObservableKeyValuePair<TKey, TValue>
                {
                    Key = item.Key,
                    Value = item.Value,
                });
            return;
        }

        Add(item.Key, item.Value);
    }

    /// <inheritdoc />
    public new IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
        => ThisAsCollection()
            .Select(i => new KeyValuePair<TKey, TValue>(i.Key, i.Value))
            .GetEnumerator();

    private ICollection<TKey> GetKeys()
        => ThisAsCollection()
            .Select(i => i.Key)
            .ToArray();

    private ICollection<TValue> GetValues()
        => ThisAsCollection()
            .Select(i => i.Value)
            .ToArray();
}