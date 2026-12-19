namespace PotionWright.Items
{
    public class InventoryEntry
    {
        public ItemInstance ItemInstance { get; }
        public int Quantity { get; } = 0;

        public InventoryEntry(ItemInstance itemInstance, int quantity)
        {
            ItemInstance = itemInstance;
            Quantity = quantity;
        }
    }
}
