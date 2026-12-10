namespace ALGDAP04.Collections;

public sealed class RandomPicker<T>
{
    private readonly List<T> _items = new();
    private readonly Random _random;

    public RandomPicker(Random? random = null)
    {
        _random = random ?? Random.Shared;
    }

    public RandomPicker(IEnumerable<T> items, Random? random = null)
        : this(random)
    {
        ArgumentNullException.ThrowIfNull(items);
        _items.AddRange(items);
    }

    public void Add(T item)
    {
        _items.Add(item);
    }

    public T Pick()
    {
        if (_items.Count == 0)
        {
            throw new InvalidOperationException("Cannot pick an item from an empty list.");
        }

        return _items[_random.Next(_items.Count)];
    }
}
