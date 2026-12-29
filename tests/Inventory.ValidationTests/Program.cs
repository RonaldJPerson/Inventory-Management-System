using System;
using System.Globalization;
using IMSv4;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

void Check(bool condition, string message)
{
    if (!condition) throw new Exception(message);
}

bool Validate(string stock = "A-001", string name = "Item", string quantity = "0",
    string description = "", string price = "0", string department = "Sales")
{
    return InventoryValidation.TryCreate(stock, name, quantity, description, price, department, out _, out _);
}

Check(InventoryValidation.TryCreate(" A-001 ", " Item ", "12", " desc ", "12.3456", " Sales ",
    out var item, out _), "Valid item rejected");
Check(item.Stock_Number == "A-001" && item.Item_Name == "Item" && item.Quantity == 12
    && item.Description == "desc" && item.Unit_Price == 12.3456m && item.Department == "Sales",
    "Valid item was not mapped correctly");
Check(!Validate(stock: "") && !Validate(stock: "           ") && !Validate(stock: "12345678901"),
    "Invalid stock number accepted");
Check(Validate(stock: "0000123456") && Validate(stock: "ABC-12"), "String stock numbers rejected");
Check(!Validate(name: "") && !Validate(name: "12345678901"), "Invalid name accepted");
Check(!Validate(description: "12345678901"), "Long description accepted");
Check(!Validate(department: "") && !Validate(department: "12345678901"), "Invalid department accepted");
Check(!Validate(quantity: "-1") && !Validate(quantity: "1.5") && !Validate(quantity: "2147483648")
    && !Validate(quantity: "not a number"), "Invalid quantity accepted");
Check(Validate(quantity: "2147483647"), "Maximum quantity rejected");
Check(!Validate(price: "-1") && !Validate(price: "not a number") && !Validate(price: "0.00001")
    && !Validate(price: "922337203685477.5808"), "Invalid price accepted");
Check(Validate(price: "922337203685477.5807"), "Maximum SQL money value rejected");
Console.WriteLine("Inventory validation checks passed.");
