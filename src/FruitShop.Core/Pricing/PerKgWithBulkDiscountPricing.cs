namespace FruitShop.Core.Pricing;

/// <summary>
/// Prices a fruit by weight, applying a percentage discount once the
/// weight exceeds a given threshold, e.g. Cherry: $5.00 per kg with a
/// 10% discount for orders over 2kg.
///
/// The threshold and discount are configurable per-instance rather than
/// hardcoded, so this single class can back any "bulk discount" fruit -
/// not just Cherry - simply by constructing it with different parameters.
/// </summary>
public class PerKgWithBulkDiscountPricing : IPricingStrategy
{
    private readonly decimal _discountThresholdKg;
    private readonly decimal _discountPercentage;

    /// <param name="discountThresholdKg">Weight (kg) that must be exceeded for the discount to apply.</param>
    /// <param name="discountPercentage">Discount applied above the threshold, expressed as 0.0-1.0 (e.g. 0.10 = 10%).</param>
    public PerKgWithBulkDiscountPricing(decimal discountThresholdKg, decimal discountPercentage)
    {
        if (discountThresholdKg < 0)
            throw new ArgumentOutOfRangeException(nameof(discountThresholdKg), "Discount threshold cannot be negative.");

        if (discountPercentage < 0 || discountPercentage > 1)
            throw new ArgumentOutOfRangeException(nameof(discountPercentage), "Discount percentage must be between 0 and 1.");

        _discountThresholdKg = discountThresholdKg;
        _discountPercentage = discountPercentage;
    }

    public decimal CalculatePrice(decimal basePrice, decimal weightInKg)
    {
        if (weightInKg < 0)
            throw new ArgumentOutOfRangeException(nameof(weightInKg), "Weight cannot be negative.");

        var subtotal = basePrice * weightInKg;

        return weightInKg > _discountThresholdKg
            ? subtotal * (1 - _discountPercentage)
            : subtotal;
    }
}
