# Potionwright

A small, data-driven alchemy shop built in Unity for the Azulon Unity Technical Challenge. The player buys ingredients, collects them in an inventory, combines them into potions and fulfils customer orders to earn gold.

The project focuses on clear separation of data, gameplay logic and presentation, with a complete gameplay loop built around item collection rather than an inventory that exists in isolation.

## Getting started

- **Unity version:** 6000.6.7f1
- **Language:** C#
- **Dependencies:** Unity packages only; no third-party architecture or dependency injection frameworks.

1. Clone the repository and open its root folder in Unity Hub.
2. Open [SampleScene](Assets/Project/Scenes/SampleScene.unity).
3. Enter Play Mode.

## Gameplay loop

```mermaid
flowchart LR
    A[Buy ingredients] --> B[Collect in inventory]
    B --> C[Combine ingredients]
    C --> D[Brew potion]
    D --> E[Fulfil customer order]
    E --> F[Earn gold]
    F --> A
```

- **Shop:** Browse ingredients with names, icons, descriptions, prices and attributes. Purchases spend gold and add items to the inventory.
- **Inventory:** View owned items, quantities and attributes. Compatible stackable items are grouped together.
- **Brewing:** Select ingredients from the inventory. The preview displays a matching potion and its resulting attributes before brewing. A successful brew consumes the required ingredients and adds the potion to the inventory.
- **Recipe guide:** Browse the available recipes and required ingredient quantities. The guide and brewing system use the same recipe catalog.
- **Customer orders:** Deliver the requested potion for a gold reward and receive another order, or skip the current request.

The economy connects all of these systems: ingredients are a resource, recipes give collected items a purpose, and customer rewards fund further experimentation. Feedback for purchases, recipe matching, brewing and deliveries helps the player understand the consequences of their actions.

The project includes **10 ingredients, 5 attributes, 10 potions, 10 recipes and 10 customer orders**, all configured as data assets.

## Architecture

The project uses Model–View–Presenter (MVP) for UI and constructor injection for gameplay services, with a single scene composition root.

| Layer | Responsibility |
| --- | --- |
| Data | ScriptableObject definitions and catalogs describe content independently of runtime state. |
| Runtime model | `ItemInstance`, `InventoryEntry`, `Inventory` and `Wallet` hold the player's actual items, quantities, attributes and balance. |
| Gameplay logic | `ShopService`, `BrewingService`, `RecipeMatcher`, `PotionAttributeCalculator` and `OrderService` implement gameplay rules independently of UI components. |
| Presentation | Presenters translate UI requests into gameplay operations and map state to view data. Views handle rendering and Unity UI interactions through view interfaces. |
| Composition | `GameBootstrap` creates shared dependencies, injects them into services and presenters, and manages initialization and disposal. |

### Key design decisions

- **Definitions vs. instances:** An item definition describes shared content. An item instance stores runtime attributes separately, so brewing can calculate potion attributes without modifying the original assets.
- **Configurable comparison:** `Inventory` receives an `IItemComparer`. The default implementation compares definitions and attribute values, and respects the stackable flag. Removal targets the actual inventory stack.
- **Consistent transactions:** Brewing validates the recipe and all required quantities before consuming items. Orders validate the requested potion and remove it before granting a reward.
- **Event-driven presentation:** Inventory, wallet and order changes notify presenters, which refresh their respective views. Gameplay objects do not need to reference UI or scene components.
- **Explicit dependencies:** Services use shared inventory and wallet instances where needed through manual composition rather than global state or an external DI container.

### Project structure

```text
Assets/Project/
├── Art/                # Item icons and customer portraits
├── Data/               # Attributes, items, recipes, orders, catalogs and UI data
├── Prefabs/            # Reusable UI elements
├── Scenes/             # Playable scene
└── Scripts/
    ├── Bootstrap/      # Composition root
    ├── Core/           # Shared definition base
    ├── Items/          # Definitions, runtime model, catalogs and inventory
    ├── Economy/        # Wallet
    ├── Shop/           # Purchases
    ├── Brewing/        # Recipes and brewing logic
    ├── Orders/         # Customer order logic
    └── UI/             # Views, presenters and view data
```

## Adding content and extending behavior

Existing content types can be expanded entirely in the Unity Editor. No changes to the inventory, shop, brewing or order services are required.

### Add an ingredient

1. In [Data/Items/Ingredients](Assets/Project/Data/Items/Ingredients), use **Create → PotionWright → Items → Ingredient Definition**.
2. Configure its display name, description, icon, base price, stackability and attribute values.
3. Add the asset to [ItemCatalog](Assets/Project/Data/Items/Catalogs/ItemCatalog.asset).

The ingredient is now available in the shop, can be acquired and handled by the existing inventory and brewing selection logic.

### Add a potion, recipe and customer order

1. Create a **Potion Definition** in [Data/Items/Potions](Assets/Project/Data/Items/Potions) and configure its item data.
2. Create a **Recipe Definition** in [Data/Items/Recipes](Assets/Project/Data/Items/Recipes), assign the output potion and define a unique combination of ingredients with quantities (one entry per ingredient definition).
3. Register the recipe in [RecipeCatalog](Assets/Project/Data/Items/Catalogs/RecipeCatalog.asset). The recipe becomes available to both the guide and recipe matcher. Potion attributes are calculated from the selected ingredients at runtime.
4. Create an **Order Definition** in [Data/Orders/Definitions](Assets/Project/Data/Orders/Definitions), assign the customer name, portrait, description, required potion and gold reward.
5. Register it in [OrderCatalog](Assets/Project/Data/Orders/OrderCatalog.asset). Restart Play Mode to try the new content.

### Add an attribute or change a rule

Create an **Attribute Definition** under [Data/Attributes](Assets/Project/Data/Attributes) and assign it to an ingredient with a value. The existing attribute calculator and UI formatter work with definition references rather than a fixed list of attribute types.

For new code-level behaviors, the existing boundaries provide focused extension points. For example, a different stacking rule can be implemented through `IItemComparer` and injected into the inventory. A new attribute aggregation rule belongs in the potion attribute calculator. A new item category can extend `ItemDefinition` and use the existing inventory model; category-specific interactions may require an additional service or presenter/view changes.

The current scope intentionally uses exact ingredient combinations, additive potion attributes and potion-type-based order validation. It does not attempt to provide a general-purpose behavior scripting system.

## Verification

A short Play Mode walkthrough can be used to verify the main interactions:

- Purchase the same stackable ingredient twice; check the wallet and inventory quantity.
- Attempt a purchase with insufficient gold.
- Use the recipe guide to select a valid combination and inspect the potion preview. Change the selection to an invalid combination and verify that brewing is unavailable.
- Brew a valid potion; verify ingredient consumption and the resulting potion's attributes.
- Attempt to deliver the wrong potion, then deliver the requested potion and verify the reward and next order.
- Add a new ingredient or recipe through the Inspector and confirm it is available without editing gameplay scripts.

This is a focused technical challenge implementation: the priority is a cohesive, extensible gameplay loop and readable architecture, not a production-scale progression or persistence system.

---

**Developer:** Oleksandr Antonesku
