using System.Diagnostics.CodeAnalysis;

namespace ALGDAP04.Collections;

public sealed class LruCache<TKey, TValue> where TKey : notnull
{
    private readonly int _capacity;
    private readonly LinkedList<KeyValuePair<TKey, TValue>> _items = new();
    private readonly Dictionary<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>> _lookup = new();

    public LruCache(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);
        _capacity = capacity;
    }

    public LruCache(int capacity, IEnumerable<KeyValuePair<TKey, TValue>> items)
        : this(capacity)
    {
        ArgumentNullException.ThrowIfNull(items);

        foreach (var item in items)
        {
            Put(item.Key, item.Value);
        }
    }

    public bool TryGet(TKey key, [MaybeNullWhen(false)] out TValue value)
    {
        if (!_lookup.TryGetValue(key, out var node))
        {
            value = default;
            return false;
        }

        _items.Remove(node);
        _items.AddFirst(node);
        value = node.Value.Value;
        return true;
    }

    public void Put(TKey key, TValue value)
    {
        if (_lookup.TryGetValue(key, out var node))
        {
            node.Value = new KeyValuePair<TKey, TValue>(key, value);
            _items.Remove(node);
            _items.AddFirst(node);
            return;
        }

        if (_items.Count == _capacity)
        {
            var oldest = _items.Last!;
            _lookup.Remove(oldest.Value.Key);
            _items.RemoveLast();
        }

        _lookup.Add(key, _items.AddFirst(new KeyValuePair<TKey, TValue>(key, value)));
    }
}
