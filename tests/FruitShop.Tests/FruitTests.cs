using FruitShop.Core;
using FruitShop.Core.Pricing;
using Xunit;

namespace FruitShop.Tests;

public class FruitTests
{
    [Fact]
    public void CalculatePrice_DelegatesToAssignedPricingStrategy()
    {
        // Arrange
        var fruit = new Fruit("Apple", 2.00m, new PerKgPricing());

        // Act
        var result = fruit.CalculatePrice(3m);

        // Assert
        Assert.Equal(6.00m, result);
    }

    [Fact]
    public void Constructor_EmptyName_ThrowsArgumentException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => new Fruit("", 2.00m, new PerKgPricing()));
    }

    [Fact]
    public void Constructor_NegativeBasePrice_ThrowsArgumentOutOfRangeException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new Fruit("Apple", -1m, new PerKgPricing()));
    }

    [Fact]
    public void Constructor_NullPricingStrategy_ThrowsArgumentNullException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentNullException>(() => new Fruit("Apple", 2.00m, null!));
    }
}
