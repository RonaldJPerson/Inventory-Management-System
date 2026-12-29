using IMSv4;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;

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

var serializer = new DataContractJsonSerializer(typeof(List<InventoryFileItem>));
using var stream = new MemoryStream();
serializer.WriteObject(stream, new List<InventoryFileItem> {
    InventoryFileItem.FromInventory(new Inventory { Stock_Number = "A1", Item_Name = "Part",
        Quantity = 3, Unit_Price = 12.50m, Description = "", Department = "Parts" })
});
stream.Position = 0;
var restored = ((List<InventoryFileItem>)serializer.ReadObject(stream)).Single().ToInventory();
Equal(37.50m, InventoryMath.ItemTotal(restored.Quantity, restored.Unit_Price));
if (restored.Stock_Number != "A1" || restored.Item_Name != "Part")
    throw new Exception("Inventory file round-trip failed.");

using var incomplete = new MemoryStream(Encoding.UTF8.GetBytes(
    "[{\"Stock_Number\":\"A1\",\"Item_Name\":\"Part\",\"Department\":\"Parts\",\"Description\":\"\"}]"));
try
{
    serializer.ReadObject(incomplete);
    throw new Exception("Missing quantity and price should be rejected.");
}
catch (SerializationException)
{
}
Console.WriteLine("Inventory file checks passed.");
