using System.Runtime.Serialization;

namespace IMSv4
{
    [DataContract]
    public sealed class InventoryFileItem
    {
        [DataMember(IsRequired = true)] public string Stock_Number { get; set; }
        [DataMember(IsRequired = true)] public string Item_Name { get; set; }
        [DataMember(IsRequired = true)] public int Quantity { get; set; }
        [DataMember(IsRequired = true)] public string Description { get; set; }
        [DataMember(IsRequired = true)] public decimal Unit_Price { get; set; }
        [DataMember(IsRequired = true)] public string Department { get; set; }

        public static InventoryFileItem FromInventory(Inventory item)
        {
            return new InventoryFileItem { Stock_Number = item.Stock_Number, Item_Name = item.Item_Name,
                Quantity = item.Quantity, Description = item.Description, Unit_Price = item.Unit_Price,
                Department = item.Department };
        }

        public Inventory ToInventory()
        {
            return new Inventory { Stock_Number = Stock_Number, Item_Name = Item_Name, Quantity = Quantity,
                Description = Description, Unit_Price = Unit_Price, Department = Department };
        }
    }
}
