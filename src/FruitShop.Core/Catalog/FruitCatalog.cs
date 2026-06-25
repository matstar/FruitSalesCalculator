using FruitShop.Core.Pricing;

namespace FruitShop.Core.Catalog;

/// <summary>
/// Factory-style catalog that creates and registers Fruit instances by name,
/// keeping the "which pricing strategy and base price belongs to which fruit"
/// wiring in one place rather than scattered through client code.
/// </summary>
public class FruitCatalog
{
    private readonly Dictionary<string, Fruit> _fruits = new(StringComparer.OrdinalIgnoreCase);

    public void Register(Fruit fruit) => _fruits[fruit.Name] = fruit;

    public Fruit Get(string name)
    {
        if (_fruits.TryGetValue(name, out var fruit))
            return fruit;

        throw new KeyNotFoundException($"No fruit registered with name '{name}'.");
    }

    /// <summary>
    /// Builds the catalog described in the requirements: Apple (per kg),
    /// Banana (per item), Cherry (per kg with bulk discount over 2kg).
    /// Adding a new fruit or pricing model only requires a new Register call
    /// here - nothing else in the system needs to change.
    /// </summary>
    public static FruitCatalog CreateDefault()
    {
        var catalog = new FruitCatalog();

        catalog.Register(new Fruit("Apple", 2.00m, new PerKgPricing()));
        catalog.Register(new Fruit("Banana", 0.30m, new PerItemPricing()));
        catalog.Register(new Fruit("Cherry", 5.00m, new PerKgWithBulkDiscountPricing(discountThresholdKg: 2m, discountPercentage: 0.10m)));

        return catalog;
    }
}
