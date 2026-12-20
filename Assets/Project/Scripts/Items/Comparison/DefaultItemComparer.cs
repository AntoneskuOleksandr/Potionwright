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
        if (!HaveSameDefinition(first, second) || first.AttributeValues.Count != second.AttributeValues.Count)
        {
            return false;
        }

        foreach (var attribute in first.AttributeValues)
        {
            AttributeValue matchingAttribute = second.AttributeValues.FirstOrDefault(a => a.AttributeDefinition == attribute.AttributeDefinition);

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
