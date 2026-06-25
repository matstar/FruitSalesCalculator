namespace FruitShop.Core.Pricing;

/// <summary>
/// Strategy pattern abstraction for the different ways a fruit's price
/// can be calculated (per item, per kg, per kg with bulk discount, etc).
/// New pricing models can be added by implementing this interface without
/// modifying any existing pricing classes (Open/Closed Principle).
/// </summary>
public interface IPricingStrategy
{
    /// <param name="basePrice">The fruit's base unit price.</param>
    /// <param name="quantityOrWeight">Item count (for per-item pricing) or weight in kg (for per-kg pricing).</param>
    decimal CalculatePrice(decimal basePrice, decimal quantityOrWeight);
}
