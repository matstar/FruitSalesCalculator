namespace FruitShop.Core;

/// <summary>
/// A single line within an order: one fruit and the quantity (items) or
/// weight (kg) being purchased, depending on that fruit's pricing model.
/// </summary>
public class OrderLine
{
    public Fruit Fruit { get; }
    public decimal QuantityOrWeight { get; }

    public OrderLine(Fruit fruit, decimal quantityOrWeight)
    {
        Fruit = fruit ?? throw new ArgumentNullException(nameof(fruit));

        if (quantityOrWeight < 0)
            throw new ArgumentOutOfRangeException(nameof(quantityOrWeight), "Quantity or weight cannot be negative.");

        QuantityOrWeight = quantityOrWeight;
    }

    public decimal LineTotal => Fruit.CalculatePrice(QuantityOrWeight);
}

/// <summary>
/// Represents a customer's order as a collection of order lines, each of
/// which may use a different fruit and pricing model.
/// </summary>
public class Order
{
    private readonly List<OrderLine> _lines = new();

    public IReadOnlyList<OrderLine> Lines => _lines;

    public void AddLine(Fruit fruit, decimal quantityOrWeight)
        => _lines.Add(new OrderLine(fruit, quantityOrWeight));
}
