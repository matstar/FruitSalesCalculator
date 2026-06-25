using FruitShop.Core;
using FruitShop.Core.Catalog;
using FruitShop.Core.Pricing;
using Xunit;

namespace FruitShop.Tests;

public class FruitCatalogTests
{
    [Fact]
    public void Get_RegisteredFruit_ReturnsThatFruit()
    {
        // Arrange
        var catalog = new FruitCatalog();
        var apple = new Fruit("Apple", 2.00m, new PerKgPricing());
        catalog.Register(apple);

        // Act
        var result = catalog.Get("Apple");

        // Assert
        Assert.Same(apple, result);
    }

    [Fact]
    public void Get_UnknownFruit_ThrowsKeyNotFoundException()
    {
        // Arrange
        var catalog = new FruitCatalog();

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() => catalog.Get("Durian"));
    }

    [Fact]
    public void Get_NameLookupIsCaseInsensitive()
    {
        // Arrange
        var catalog = new FruitCatalog();
        catalog.Register(new Fruit("Apple", 2.00m, new PerKgPricing()));

        // Act
        var result = catalog.Get("apple");

        // Assert
        Assert.Equal("Apple", result.Name);
    }

    [Fact]
    public void CreateDefault_RegistersAppleBananaAndCherryWithCorrectPrices()
    {
        // Arrange
        var catalog = FruitCatalog.CreateDefault();

        // Act
        var apple = catalog.Get("Apple");
        var banana = catalog.Get("Banana");
        var cherry = catalog.Get("Cherry");

        // Assert
        Assert.Equal(2.00m, apple.BasePrice);
        Assert.Equal(0.30m, banana.BasePrice);
        Assert.Equal(5.00m, cherry.BasePrice);
    }
}
