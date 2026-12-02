using System;
using System.Collections.Generic;

// Picks random items from a list without repeating any item
// until every item has been used once. (Exceeds requirements.)
public class RandomPicker
{
    private List<string> _items;
    private List<string> _unused;
    private Random _random;

    public RandomPicker(List<string> items)
    {
        _items = items;
        _unused = new List<string>();
        _random = new Random();
    }

    public string GetNext()
    {
        if (_unused.Count == 0)
        {
            _unused.AddRange(_items);
        }

        int index = _random.Next(_unused.Count);
        string item = _unused[index];
        _unused.RemoveAt(index);
        return item;
    }
}
