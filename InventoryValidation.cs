using System;
using System.Globalization;

namespace IMSv4
{
    static class InventoryValidation
    {
        public static bool TryCreate(string stockNumber, string name, string quantity, string description,
            string unitPrice, string department, out Inventory item, out string error)
        {
            item = null;
            stockNumber = (stockNumber ?? "").Trim();
            name = (name ?? "").Trim();
            description = (description ?? "").Trim();
            department = (department ?? "").Trim();

            if (stockNumber.Length == 0 || stockNumber.Length > 10)
                error = "Stock number is required and must be at most 10 characters.";
            else if (name.Length == 0 || name.Length > 10)
                error = "Name is required and must be at most 10 characters.";
            else if (description.Length > 10)
                error = "Description must be at most 10 characters.";
            else if (department.Length == 0 || department.Length > 10)
                error = "Department is required and must be at most 10 characters.";
            else if (!int.TryParse(quantity, NumberStyles.Integer, CultureInfo.CurrentCulture, out int parsedQuantity) || parsedQuantity < 0)
                error = "Quantity must be a non-negative whole number.";
            else if (!decimal.TryParse(unitPrice, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal parsedPrice)
                || parsedPrice < 0 || parsedPrice > 922337203685477.5807m || decimal.Round(parsedPrice, 4) != parsedPrice)
                error = "Unit price must be non-negative, fit SQL Server money, and have at most four decimal places.";
            else
            {
                item = new Inventory
                {
                    Stock_Number = stockNumber,
                    Item_Name = name,
                    Quantity = parsedQuantity,
                    Description = description,
                    Unit_Price = parsedPrice,
                    Department = department
                };
                error = null;
                return true;
            }
            return false;
        }
    }
}
