using PotionWright.Items;
using System.Linq;

public class DefaultItemComparer : IItemComparer
{
    public bool HaveSameDefinition(ItemInstance first, ItemInstance second)
    {
        return first.Definition == second.Definition;
    }

    public bool AreEquivalent(ItemInstance first, ItemInstance second)
    {
        if (!HaveSameDefinition(first, second) || first.Attributes.Count != second.Attributes.Count)
        {
            return false;
        }

        foreach (var attribute in first.Attributes)
        {
            AttributeValue matchingAttribute = second.Attributes.FirstOrDefault(a => a.AttributeDefinition == attribute.AttributeDefinition);

            if (matchingAttribute.AttributeDefinition == null || matchingAttribute.Value != attribute.Value)
            {
                return false;
            }
        }

        return true;
    }

    public bool CanStack(ItemInstance first, ItemInstance second)
    {
        return first.Definition.IsStackable && AreEquivalent(first, second);
    }
}
