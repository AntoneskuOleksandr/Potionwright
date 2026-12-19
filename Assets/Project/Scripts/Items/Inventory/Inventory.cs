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
            OnChanged?.Invoke();
        }
        else
        {
            entries.Add(new InventoryEntry(itemInstance, quantity));
            OnChanged?.Invoke();
        }
    }

    public bool TryRemoveItem(ItemInstance itemInstance, int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));
        }

        InventoryEntry existingEntry = entries.Find(entry => ReferenceEquals(entry.ItemInstance, itemInstance));

        if (existingEntry != null)
        {
            if (existingEntry.Quantity > quantity)
            {
                InventoryEntry updatedEntry = new InventoryEntry(existingEntry.ItemInstance, existingEntry.Quantity - quantity);
                entries[entries.IndexOf(existingEntry)] = updatedEntry;

                OnChanged?.Invoke();
                return true;
            }
            else if (existingEntry.Quantity == quantity)
            {
                entries.Remove(existingEntry);

                OnChanged?.Invoke();
                return true;
            }
        }

        return false;
    }

    public int GetQuantity(ItemInstance itemInstance)
    {
        return entries
            .Where(entry => _itemComparer.AreEquivalent(entry.ItemInstance, itemInstance))
            .Sum(entry => entry.Quantity);
    }

    public int GetQuantity(ItemDefinition definition)
    {
        return entries
            .Where(entry => entry.ItemInstance.Definition == definition)
            .Sum(entry => entry.Quantity);
    }
}
