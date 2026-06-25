# Fruit Sales Calculator

A small system for calculating fruit order totals, supporting multiple
pricing models (per item, per kg, per kg with bulk discount) and built to
make adding new fruit or pricing rules a low-friction, low-risk change.

## Running it

```bash
# Run the console demo
dotnet run --project src/FruitShop.Cli

# Run the tests
dotnet test
```

## Project structure

```
src/
  FruitShop.Core/         Domain model and business logic
    Fruit.cs              A fruit: name, base price, pricing strategy
    Order.cs              OrderLine + Order (a collection of order lines)
    OrderCalculator.cs    Sums an order's lines into a total
    Pricing/
      IPricingStrategy.cs            Strategy interface
      PerItemPricing.cs              e.g. Banana: $0.30/item
      PerKgPricing.cs                e.g. Apple: $2.00/kg
      PerKgWithBulkDiscountPricing.cs e.g. Cherry: $5.00/kg, 10% off over 2kg
    Catalog/
      FruitCatalog.cs      Factory that registers/looks up fruit by name
  FruitShop.Cli/
    Program.cs             Demo: builds a sample order, prints the total
tests/
  FruitShop.Tests/         xUnit tests (Arrange/Act/Assert) for everything above
```

## Design decisions

**Fruit and pricing are deliberately separated.** A `Fruit` only knows its
name, base price, and *which* pricing strategy it uses - it has no idea how
that price is actually calculated. That calculation logic lives entirely in
the strategy class. This means a fruit's pricing model can be swapped out
without touching the `Fruit` class itself, and a pricing model can be tested
in complete isolation from any specific fruit.

**`PerKgWithBulkDiscountPricing` is parameterised, not hardcoded to Cherry.**
The discount threshold (2kg) and discount percentage (10%) are constructor
arguments rather than magic numbers baked into the class. That means the
exact same class can back any future "bulk discount" fruit with different
numbers, instead of needing a new class per fruit.

**`OrderCalculator` is a separate class from `Order`.** `Order` just holds
data (a list of `OrderLine`s); `OrderCalculator` is where the "sum it all up"
behaviour lives. This keeps the door open for the total calculation to grow
more complex later (taxes, order-level discounts, currency conversion) without
turning `Order` into a god class.

## Design pattern(s) used

**Strategy pattern** (`IPricingStrategy` and its three implementations) is
the primary pattern. It directly addresses the brief's requirement to
"easily support new pricing strategies": adding a new pricing model means
writing one new class that implements `IPricingStrategy` - nothing else in
the system needs to change. This satisfies the Open/Closed Principle and is
the natural fit because pricing is genuinely an *algorithm* that varies
per-fruit, not just a piece of data.

**Factory pattern** (`FruitCatalog`), as a secondary pattern. It centralises
the "which fruit has which base price and pricing strategy" wiring in one
place (`FruitCatalog.CreateDefault()`), instead of `new Fruit(...)` calls
being scattered through calling code. This also gives a single, obvious spot
to extend when a new fruit is added.

## How I'd extend this

**Adding a new fruit with an existing pricing model** (e.g. a new per-kg
fruit, "Mango: $3.50/kg"):
```csharp
catalog.Register(new Fruit("Mango", 3.50m, new PerKgPricing()));
```
One line, in `FruitCatalog.CreateDefault()`. No other code changes.

**Adding a new pricing model** (e.g. loyalty pricing - a flat percentage off
for members):
```csharp
public class LoyaltyPricing : IPricingStrategy
{
    private readonly decimal _discountPercentage;

    public LoyaltyPricing(decimal discountPercentage) => _discountPercentage = discountPercentage;

    public decimal CalculatePrice(decimal basePrice, decimal quantityOrWeight)
        => basePrice * quantityOrWeight * (1 - _discountPercentage);
}
```
Implement `IPricingStrategy`, then assign it to whichever fruit(s) should use
it. `Fruit`, `Order`, and `OrderCalculator` are all untouched.

**Adding a bulk discount with multiple tiers** (e.g. 10% over 2kg, 20% over
5kg) would be a new strategy class (`TieredKgDiscountPricing`) taking a list
of `(threshold, discount)` pairs rather than a single pair - again, no
changes needed outside that one new class.

**Combining pricing behaviours** (e.g. a fruit that's both seasonal *and*
bulk-discounted) is the one place the current design would need a small
addition: introduce a `CompositePricingStrategy` (Decorator-style) that wraps
an inner `IPricingStrategy` and applies an additional adjustment on top of it.
This was intentionally left out for now to avoid over-engineering for a
requirement that wasn't asked for, but the `IPricingStrategy` seam makes it a
contained addition rather than a rework.

## How I ensured the tests give confidence

Each pricing strategy is tested in isolation, including boundary conditions
specifically (e.g. cherry at exactly 2kg vs. just over 2kg) since that's
where off-by-one discount bugs typically hide. `OrderCalculator` is tested
against a *mixed* order (all three fruit types together) to prove the
strategies compose correctly through `Fruit` → `OrderLine` → `Order`, not
just that each strategy works alone. Constructor/argument validation
(negative weights, empty names, unknown fruit lookups) is tested explicitly
so invalid states fail loudly rather than silently producing wrong totals.

## Notes on the AI-assisted submission instructions

This solution was scaffolded with AI assistance (Claude), per the brief's
allowance to use any tools. I'm prepared to walk through every design
decision, the reasoning behind the patterns chosen, and how I'd extend the
system in the follow-up interview.
