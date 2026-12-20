using PotionWright.Items;
using System;
using System.Collections.Generic;

public class Inventory
{
    public IReadOnlyList<InventoryEntry> Entries => entries;
    public event Action OnChanged;

    private readonly List<InventoryEntry> entries = new List<InventoryEntry>();
    private readonly IItemComparer _itemComparer;

    public Inventory(IItemComparer itemComparer)
    {
        _itemComparer = itemComparer;
    }

    public void AddItem(ItemInstance itemInstance, int quantity)
    {
        if (itemInstance == null)
            throw new ArgumentNullException(nameof(itemInstance));

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));

        int index = entries.FindIndex(entry => _itemComparer.CanStack(entry.ItemInstance, itemInstance));

        if (index >= 0)
        {
            InventoryEntry entry = entries[index];
            entries[index] = new InventoryEntry(entry.ItemInstance, entry.Quantity + quantity);
        }
        else
        {
            entries.Add(new InventoryEntry(itemInstance, quantity));
        }

        OnChanged?.Invoke();
    }

    public bool TryRemoveItems(IReadOnlyDictionary<ItemInstance, int> items)
    {
        if (items == null || items.Count == 0)
            return false;

        foreach (var pair in items)
        {
            if (pair.Value <= 0 || GetStackQuantity(pair.Key) < pair.Value)
                return false;
        }

        foreach (var pair in items)
        {
            int index = entries.FindIndex(entry =>
                ReferenceEquals(entry.ItemInstance, pair.Key));

            InventoryEntry entry = entries[index];

            if (entry.Quantity == pair.Value)
                entries.RemoveAt(index);
            else
                entries[index] = new InventoryEntry(entry.ItemInstance, entry.Quantity - pair.Value);
        }

        OnChanged?.Invoke();

        return true;
    }

    public int GetStackQuantity(ItemInstance itemInstance)
    {
        foreach (var entry in entries)
        {
            if (ReferenceEquals(entry.ItemInstance, itemInstance))
                return entry.Quantity;
        }

        return 0;
    }
}
