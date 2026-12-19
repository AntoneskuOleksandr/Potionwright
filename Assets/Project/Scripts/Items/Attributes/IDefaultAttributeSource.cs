using System.Collections.Generic;

namespace PotionWright.Items
{
    public interface IDefaultAttributeSource
    {
        IReadOnlyList<AttributeValue> DefaultAttributes { get; }
    }
}
