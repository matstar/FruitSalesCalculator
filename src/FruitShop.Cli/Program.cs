using FruitShop.Core;
using FruitShop.Core.Catalog;

var catalog = FruitCatalog.CreateDefault();

var order = new Order();
order.AddLine(catalog.Get("Apple"), 3m);     // 3kg of apples
order.AddLine(catalog.Get("Banana"), 5m);    // 5 bananas
order.AddLine(catalog.Get("Cherry"), 2.5m);  // 2.5kg of cherries -> triggers bulk discount

var calculator = new OrderCalculator();

Console.WriteLine("Order summary:");
foreach (var line in order.Lines)
{
    Console.WriteLine($"  {line.Fruit.Name,-10} x {line.QuantityOrWeight,-6:0.##} = ${line.LineTotal:F2}");
}

Console.WriteLine($"Total: ${calculator.CalculateTotal(order):F2}");
