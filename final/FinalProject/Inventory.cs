using System.Collections.Generic;

public class Inventory
{
    private List<Item> _items = new List<Item>();
    private int _maxCapacity;

    public Inventory(int maxCapacity)
    {
        _maxCapacity = maxCapacity;
    }

    public bool AddItem(Item item)
    {
        if (_items.Count < _maxCapacity)
        {
            _items.Add(item);
            return true;
        }
        return false;
    }

    public void UseItem(int index, Player player)
    {
        if (index < 0 || index >= _items.Count)
        {
            return;
        }
        Item item = _items[index];
        item.Use(player);
        if (item is Potion)
        {
            _items.RemoveAt(index);
        }
    }

    public List<Item> GetItems()
    {
        return _items;
    }
}