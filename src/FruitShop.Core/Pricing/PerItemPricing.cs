namespace FruitShop.Core.Pricing;

/// <summary>
/// Prices a fruit by simple item count, e.g. Banana: $0.30 per item.
/// </summary>
public class PerItemPricing : IPricingStrategy
{
    public decimal CalculatePrice(decimal basePrice, decimal itemCount)
    {
        if (itemCount < 0)
            throw new ArgumentOutOfRangeException(nameof(itemCount), "Item count cannot be negative.");

        return basePrice * itemCount;
    }
}
