
using NUnit.Framework;
using PotionWright.Items;
using UnityEngine;

public class ItemComparerTests
{
    private DefaultItemComparer _comparer;
    private IngredientDefinition _definition;
    private AttributeDefinition _healing;
    private AttributeDefinition _toxicity;

    [SetUp]
    public void SetUp()
    {
        _comparer = new DefaultItemComparer();

        _definition = ScriptableObject
            .CreateInstance<IngredientDefinition>();

        _healing = ScriptableObject
            .CreateInstance<AttributeDefinition>();

        _toxicity = ScriptableObject
            .CreateInstance<AttributeDefinition>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(_definition);
        Object.DestroyImmediate(_healing);
        Object.DestroyImmediate(_toxicity);
    }

    [TestCase(40f, true)]
    [TestCase(60f, false)]
    public void AreEquivalent_CompareAttributeValues(
        float secondValue, bool expected)
    {
        // Arrange
        var first = CreateItem(Attribute(_healing, 40));
        var second = CreateItem(Attribute(_healing, secondValue));

        // Act
        bool result = _comparer.AreEquivalent(first, second);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void AreEquivalent_DifferentAttributeOrder_ReturnsTrue()
    {
        var first = CreateItem(
            Attribute(_healing, 40),
            Attribute(_toxicity, 10));

        var second = CreateItem(
            Attribute(_toxicity, 10),
            Attribute(_healing, 40));

        Assert.That(
            _comparer.AreEquivalent(first, second),
            Is.True);
    }

    [Test]
    public void AreEquivalent_DifferentAttributeTypes_ReturnsFalse()
    {
        var first = CreateItem(Attribute(_healing, 40));
        var second = CreateItem(Attribute(_toxicity, 40));

        Assert.That(
            _comparer.AreEquivalent(first, second),
            Is.False);
    }

    [Test]
    public void AreEquivalent_DifferentAttributeCount_ReturnsFalse()
    {
        var first = CreateItem(Attribute(_healing, 40));

        var second = CreateItem(
            Attribute(_healing, 40),
            Attribute(_toxicity, 10));

        Assert.That(
            _comparer.AreEquivalent(first, second),
            Is.False);
    }

    private ItemInstance CreateItem(params AttributeValue[] attributes)
    {
        return new ItemInstance(_definition, attributes);
    }

    private AttributeValue Attribute(
        AttributeDefinition definition, float value)
    {
        return new AttributeValue
        {
            AttributeDefinition = definition,
            Value = value
        };
    }
}
