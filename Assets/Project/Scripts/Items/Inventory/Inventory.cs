using PotionWright.Items;
using System;
using System.Collections.Generic;
using System.Linq;

public class Inventory
{
    private List<InventoryEntry> entries = new List<InventoryEntry>();

    public IReadOnlyList<InventoryEntry> Entries => entries;

    public event Action OnChanged;

    private IItemComparer _itemComparer;

    public Inventory(IItemComparer itemComparer)
    {
        _itemComparer = itemComparer;
    }

    public void AddItem(ItemInstance itemInstance, int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));
        }

        InventoryEntry existingEntry = entries.Find(entry => _itemComparer.CanStack(entry.ItemInstance, itemInstance));
        if (existingEntry != null)
        {
            InventoryEntry updatedEntry = new InventoryEntry(existingEntry.ItemInstance, existingEntry.Quantity + quantity);
            entries[entries.IndexOf(existingEntry)] = updatedEntry;
        }
        else
        {
            entries.Add(new InventoryEntry(itemInstance, quantity));
        }

        OnChanged?.Invoke();
    }

    public bool TryRemoveItems(IReadOnlyDictionary<ItemInstance, int> items)
    {
        foreach (var pair in items)
        {
            if (pair.Value <= 0 ||
                GetStackQuantity(pair.Key) < pair.Value)
                return false;
        }

        foreach (var pair in items)
        {
            InventoryEntry entry = entries.Find(
                entry => ReferenceEquals(entry.ItemInstance, pair.Key));

            if (entry.Quantity == pair.Value)
            {
                entries.Remove(entry);
            }
            else
            {
                entries[entries.IndexOf(entry)] =
                    new InventoryEntry(entry.ItemInstance,
                        entry.Quantity - pair.Value);
            }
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
