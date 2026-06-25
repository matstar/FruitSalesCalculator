namespace FruitShop.Core;

/// <summary>
/// Calculates the total cost of an order by summing each line's total,
/// each of which is itself calculated via that fruit's pricing strategy.
/// Kept separate from Order/Fruit so calculation logic can evolve
/// (e.g. add taxes, loyalty pricing at the order level) without touching
/// the domain model.
/// </summary>
public class OrderCalculator
{
    public decimal CalculateTotal(Order order)
    {
        if (order is null)
            throw new ArgumentNullException(nameof(order));

        return order.Lines.Sum(line => line.LineTotal);
    }
}
