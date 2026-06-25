namespace FruitShop.Core.Pricing;

/// <summary>
/// Prices a fruit by weight, e.g. Apple: $2.00 per kg.
/// </summary>
public class PerKgPricing : IPricingStrategy
{
    public decimal CalculatePrice(decimal basePrice, decimal weightInKg)
    {
        if (weightInKg < 0)
            throw new ArgumentOutOfRangeException(nameof(weightInKg), "Weight cannot be negative.");

        return basePrice * weightInKg;
    }
}
