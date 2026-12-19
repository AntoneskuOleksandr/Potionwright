using PotionWright.Items;

public interface IItemComparer
{
    bool HaveSameDefinition(ItemInstance first, ItemInstance second);
    bool AreEquivalent(ItemInstance first, ItemInstance second);
    bool CanStack(ItemInstance first, ItemInstance second);
}