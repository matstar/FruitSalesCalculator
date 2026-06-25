using FruitShop.Core;
using FruitShop.Core.Pricing;
using Xunit;

namespace FruitShop.Tests;

public class OrderLineTests
{
    [Fact]
    public void LineTotal_UsesFruitsPricingStrategy()
    {
        // Arrange
        var fruit = new Fruit("Banana", 0.30m, new PerItemPricing());
        var line = new OrderLine(fruit, 5m);

        // Act
        var result = line.LineTotal;

        // Assert
        Assert.Equal(1.50m, result);
    }

    [Fact]
    public void Constructor_NegativeQuantity_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var fruit = new Fruit("Banana", 0.30m, new PerItemPricing());

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new OrderLine(fruit, -1m));
    }
}

public class OrderCalculatorTests
{
    [Fact]
    public void CalculateTotal_MixedOrder_SumsAllLineTotals()
    {
        // Arrange
        var apple = new Fruit("Apple", 2.00m, new PerKgPricing());
        var banana = new Fruit("Banana", 0.30m, new PerItemPricing());
        var cherry = new Fruit("Cherry", 5.00m, new PerKgWithBulkDiscountPricing(2m, 0.10m));

        var order = new Order();
        order.AddLine(apple, 3m);   // $6.00
        order.AddLine(banana, 5m);  // $1.50
        order.AddLine(cherry, 3m);  // $13.50 (bulk discount applied above 2kg)

        var calculator = new OrderCalculator();

        // Act
        var total = calculator.CalculateTotal(order);

        // Assert
        Assert.Equal(21.00m, total);
    }

    [Fact]
    public void CalculateTotal_EmptyOrder_ReturnsZero()
    {
        // Arrange
        var order = new Order();
        var calculator = new OrderCalculator();

        // Act
        var total = calculator.CalculateTotal(order);

        // Assert
        Assert.Equal(0m, total);
    }

    [Fact]
    public void CalculateTotal_NullOrder_ThrowsArgumentNullException()
    {
        // Arrange
        var calculator = new OrderCalculator();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => calculator.CalculateTotal(null!));
    }
}
