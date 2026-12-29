using IMSv4;

static void Equal(decimal expected, decimal actual)
{
    if (expected != actual)
        throw new Exception($"Expected {expected}, got {actual}.");
}

Equal(0m, InventoryMath.Total(Array.Empty<decimal>()));
Equal(0m, InventoryMath.ItemTotal(0, 100m));
Equal(37.50m, InventoryMath.ItemTotal(3, 12.50m));
Equal(2.469m, InventoryMath.ItemTotal(2, 1.2345m));
Equal(10000000000m, InventoryMath.ItemTotal(100000, 100000m));
Equal(40.969m, InventoryMath.Total(new[] { 37.50m, 2.469m, 1m }));

try
{
    InventoryMath.Total(new[] { decimal.MaxValue, 1m });
    throw new Exception("Expected overflow to be reported.");
}
catch (OverflowException)
{
}

Console.WriteLine("Inventory calculation checks passed.");
