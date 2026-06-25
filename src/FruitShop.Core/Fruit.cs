using FruitShop.Core.Pricing;

namespace FruitShop.Core;

/// <summary>
/// Represents a single type of fruit sold by the shop, along with the
/// pricing strategy used to calculate its cost for a given order line.
/// </summary>
public class Fruit
{
    public string Name { get; }
    public decimal BasePrice { get; }
    public IPricingStrategy PricingStrategy { get; }

    public Fruit(string name, decimal basePrice, IPricingStrategy pricingStrategy)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Fruit name cannot be empty.", nameof(name));

        if (basePrice < 0)
            throw new ArgumentOutOfRangeException(nameof(basePrice), "Base price cannot be negative.");

        Name = name;
        BasePrice = basePrice;
        PricingStrategy = pricingStrategy ?? throw new ArgumentNullException(nameof(pricingStrategy));
    }

    /// <summary>
    /// Calculates the price for a given quantity (item count) or weight (kg),
    /// delegating the actual calculation logic to the assigned pricing strategy.
    /// </summary>
    public decimal CalculatePrice(decimal quantityOrWeight)
        => PricingStrategy.CalculatePrice(BasePrice, quantityOrWeight);
}
