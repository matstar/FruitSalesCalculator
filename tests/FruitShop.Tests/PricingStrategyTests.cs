using FruitShop.Core.Pricing;
using Xunit;

namespace FruitShop.Tests;

public class PerItemPricingTests
{
    [Fact]
    public void CalculatePrice_MultipliesBasePriceByItemCount()
    {
        // Arrange
        var strategy = new PerItemPricing();
        var basePrice = 0.30m;
        var itemCount = 5m;

        // Act
        var result = strategy.CalculatePrice(basePrice, itemCount);

        // Assert
        Assert.Equal(1.50m, result);
    }

    [Fact]
    public void CalculatePrice_ZeroItems_ReturnsZero()
    {
        // Arrange
        var strategy = new PerItemPricing();

        // Act
        var result = strategy.CalculatePrice(0.30m, 0m);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void CalculatePrice_NegativeItemCount_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var strategy = new PerItemPricing();

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => strategy.CalculatePrice(0.30m, -1m));
    }
}

public class PerKgPricingTests
{
    [Fact]
    public void CalculatePrice_MultipliesBasePriceByWeight()
    {
        // Arrange
        var strategy = new PerKgPricing();

        // Act
        var result = strategy.CalculatePrice(2.00m, 3m);

        // Assert
        Assert.Equal(6.00m, result);
    }

    [Fact]
    public void CalculatePrice_NegativeWeight_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var strategy = new PerKgPricing();

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => strategy.CalculatePrice(2.00m, -1m));
    }
}

public class PerKgWithBulkDiscountPricingTests
{
    [Fact]
    public void CalculatePrice_AtThreshold_NoDiscountApplied()
    {
        // Arrange
        var strategy = new PerKgWithBulkDiscountPricing(discountThresholdKg: 2m, discountPercentage: 0.10m);

        // Act
        var result = strategy.CalculatePrice(5.00m, 2m);

        // Assert: discount only applies when weight EXCEEDS the threshold
        Assert.Equal(10.00m, result);
    }

    [Fact]
    public void CalculatePrice_AboveThreshold_DiscountApplied()
    {
        // Arrange
        var strategy = new PerKgWithBulkDiscountPricing(discountThresholdKg: 2m, discountPercentage: 0.10m);

        // Act
        var result = strategy.CalculatePrice(5.00m, 3m);

        // Assert: 3kg * $5 = $15, less 10% = $13.50
        Assert.Equal(13.50m, result);
    }

    [Fact]
    public void CalculatePrice_JustOverThreshold_DiscountApplied()
    {
        // Arrange
        var strategy = new PerKgWithBulkDiscountPricing(discountThresholdKg: 2m, discountPercentage: 0.10m);

        // Act
        var result = strategy.CalculatePrice(5.00m, 2.01m);

        // Assert: 2.01kg * $5 = $10.05, less 10% = $9.045
        Assert.Equal(9.045m, result);
    }

    [Fact]
    public void Constructor_DiscountPercentageAboveOne_ThrowsArgumentOutOfRangeException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new PerKgWithBulkDiscountPricing(2m, 1.5m));
    }

    [Fact]
    public void Constructor_NegativeThreshold_ThrowsArgumentOutOfRangeException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new PerKgWithBulkDiscountPricing(-1m, 0.10m));
    }
}
