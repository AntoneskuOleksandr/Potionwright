using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using PotionWright.Economy;
using PotionWright.Items;
using PotionWright.Orders;
using UnityEngine;

public class OrderServiceTests
{
    private readonly List<ScriptableObject> _assets = new();
    private Wallet _wallet;
    private Inventory _inventory;

    [SetUp]
    public void SetUp()
    {
        _wallet = new Wallet(100);
        _inventory = new Inventory(new DefaultItemComparer());
    }

    [TearDown]
    public void TearDown()
    {
        foreach (var asset in _assets)
            Object.DestroyImmediate(asset);
        _assets.Clear();
    }

    [Test]
    public void SkipOrder_DifferentPotionAvailable_DoesNotRepeatPotion()
    {
        var firstPotion = Create<PotionDefinition>();
        var secondPotion = Create<PotionDefinition>();
        var service = CreateService(
            CreateOrder(firstPotion), CreateOrder(firstPotion), CreateOrder(secondPotion));

        service.GenerateOrder();

        for (int i = 0; i < 50; i++)
        {
            var previousPotion = service.CurrentOrder.RequiredPotion;
            service.SkipOrder();
            Assert.That(service.CurrentOrder.RequiredPotion, Is.Not.SameAs(previousPotion));
        }
    }

    [Test]
    public void SkipOrder_OnlyOnePotionAvailable_KeepsOrderPlayable()
    {
        var potion = Create<PotionDefinition>();
        var service = CreateService(CreateOrder(potion), CreateOrder(potion));

        service.GenerateOrder();
        service.SkipOrder();

        Assert.That(service.CurrentOrder.RequiredPotion, Is.SameAs(potion));
    }

    [Test]
    public void TryCompleteOrder_WrongPotion_DoesNotConsumeOrReward()
    {
        var wanted = Create<PotionDefinition>();
        var other = Create<PotionDefinition>();
        var service = CreateService(CreateOrder(wanted));
        var item = new ItemInstance(other, new List<AttributeValue>());
        _inventory.AddItem(item, 1);
        service.GenerateOrder();

        Assert.That(service.TryCompleteOrder(item), Is.False);
        Assert.That(_inventory.GetStackQuantity(item), Is.EqualTo(1));
        Assert.That(_wallet.Balance, Is.EqualTo(100));
    }

    [Test]
    public void TryCompleteOrder_CorrectPotion_ConsumesOneAndRewards()
    {
        var potion = Create<PotionDefinition>();
        var service = CreateService(CreateOrder(potion));
        var item = new ItemInstance(potion, new List<AttributeValue>());
        _inventory.AddItem(item, 2);
        service.GenerateOrder();

        Assert.That(service.TryCompleteOrder(item), Is.True);
        Assert.That(_inventory.GetStackQuantity(item), Is.EqualTo(1));
        Assert.That(_wallet.Balance, Is.EqualTo(125));
    }

    private OrderService CreateService(params OrderDefinition[] orders)
    {
        var catalog = Create<OrderCatalog>();
        SetField(catalog, "orders", new List<OrderDefinition>(orders));
        return new OrderService(_wallet, _inventory, catalog);
    }

    private OrderDefinition CreateOrder(PotionDefinition potion)
    {
        var order = Create<OrderDefinition>();
        SetField(order, "requiredPotion", potion);
        SetField(order, "reward", 25);
        return order;
    }

    private T Create<T>() where T : ScriptableObject
    {
        var asset = ScriptableObject.CreateInstance<T>();
        _assets.Add(asset);
        return asset;
    }

    private void SetField(object target, string field, object value)
    {
        target.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic)
            .SetValue(target, value);
    }
}
