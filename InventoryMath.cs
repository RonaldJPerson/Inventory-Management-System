using System.Collections.Generic;

namespace IMSv4
{
    public static class InventoryMath
    {
        public static decimal ItemTotal(int quantity, decimal unitPrice)
        {
            return quantity * unitPrice;
        }

        public static decimal Total(IEnumerable<decimal> itemTotals)
        {
            decimal total = 0;
            foreach (decimal itemTotal in itemTotals)
                total += itemTotal;
            return total;
        }
    }
}
