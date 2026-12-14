using System.Collections;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Bounded logical-order storage; no shifting on append.</summary>
internal sealed class ScopeRing<T> : IReadOnlyList<T> where T : struct
{
    private T[] _items = Array.Empty<T>();
    private int _start;
    public int Count { get; private set; }

    public T this[int index]
    {
        get
        {
            if ((uint)index >= (uint)Count)
                throw new ArgumentOutOfRangeException(nameof(index));
            return _items[(_start + index) % _items.Length];
        }
    }

    public void Add(T item, int capacity)
    {
        Resize(capacity);
        if (Count < capacity)
        {
            _items[(_start + Count) % capacity] = item;
            Count++;
        }
        else
        {
            _items[_start] = item;
            _start = (_start + 1) % capacity;
        }
    }

    public void Resize(int capacity)
    {
        if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));
        if (_items.Length == capacity) return;
        var retained = Math.Min(Count, capacity);
        var replacement = new T[capacity];
        for (var i = 0; i < retained; i++)
            replacement[i] = this[Count - retained + i];
        _items = replacement;
        _start = 0;
        Count = retained;
    }

    public void Clear()
    {
        // Both actual sample types contain only value fields.
        _start = 0;
        Count = 0;
    }

    public IEnumerator<T> GetEnumerator()
    {
        for (var i = 0; i < Count; i++) yield return this[i];
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
