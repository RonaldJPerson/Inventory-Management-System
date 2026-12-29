using System;
using System.Collections.Generic;
using System.Linq;

namespace IMSv4
{
    class CRUD
    {
        public void AddItem(Inventory item)
        {
            using (var entities = new IMSv3Entities())
            {
                entities.Inventories.Add(item);
                entities.SaveChanges();
            }
        }

        public void DeleteItem(string stockNumber)
        {
            using (var entities = new IMSv3Entities())
            {
                var item = entities.Inventories.Find(stockNumber);
                if (item == null)
                    throw new InvalidOperationException("The selected item no longer exists.");
                entities.Inventories.Remove(item);
                entities.SaveChanges();
            }
        }

        public Inventory FindStockNumber(string stockNumber)
        {
            using (var entities = new IMSv3Entities())
                return entities.Inventories.Find(stockNumber);
        }

        public List<Inventory> GetAll()
        {
            using (var entities = new IMSv3Entities())
                return entities.Inventories.ToList();
        }

        public void UpdateItem(Inventory item)
        {
            using (var entities = new IMSv3Entities())
            {
                var existing = entities.Inventories.Find(item.Stock_Number);
                if (existing == null)
                    throw new InvalidOperationException("The selected item no longer exists.");
                CopyValues(existing, item);
                entities.SaveChanges();
            }
        }

        public void ReplaceAll(List<Inventory> items)
        {
            using (var entities = new IMSv3Entities())
            {
                var existing = entities.Inventories.ToList();
                var incoming = items.ToDictionary(i => i.Stock_Number, StringComparer.OrdinalIgnoreCase);
                var old = existing.ToDictionary(i => i.Stock_Number.Trim(), StringComparer.OrdinalIgnoreCase);

                foreach (var item in existing)
                {
                    Inventory replacement;
                    if (!incoming.TryGetValue(item.Stock_Number.Trim(), out replacement))
                        entities.Inventories.Remove(item);
                    else
                        CopyValues(item, replacement);
                }

                foreach (var item in items)
                    if (!old.ContainsKey(item.Stock_Number))
                        entities.Inventories.Add(item);

                entities.SaveChanges();
            }
        }

        private static void CopyValues(Inventory target, Inventory source)
        {
            target.Item_Name = source.Item_Name;
            target.Quantity = source.Quantity;
            target.Description = source.Description;
            target.Unit_Price = source.Unit_Price;
            target.Department = source.Department;
        }
    }
}
