using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace IMSv4
{
    interface ICRUD
    {
        void AddItem(Inventory item);
        bool DeleteItem(string stockNumber);
        ICollection<Inventory> GetAll();
        Inventory FindStockNumber(string stockNumber);
        bool UpdateItem(string stockNumber, Inventory item);
    }

    class CRUD : ICRUD
    {
        public void AddItem(Inventory item)
        {
            using (var entities = new IMSv3Entities())
            {
                entities.Inventories.Add(item);
                entities.SaveChanges();
            }
        }

        public bool DeleteItem(string stockNumber)
        {
            using (var entities = new IMSv3Entities())
            {
                var item = entities.Inventories.Find(stockNumber);
                if (item == null) return false;
                entities.Inventories.Remove(item);
                entities.SaveChanges();
                return true;
            }
        }

        public Inventory FindStockNumber(string stockNumber)
        {
            using (var entities = new IMSv3Entities())
            {
                return entities.Inventories.AsNoTracking().SingleOrDefault(item => item.Stock_Number == stockNumber);
            }
        }

        public ICollection<Inventory> GetAll()
        {
            using (var entities = new IMSv3Entities())
            {
                return entities.Inventories.AsNoTracking().ToList();
            }
        }

        public bool UpdateItem(string stockNumber, Inventory item)
        {
            using (var entities = new IMSv3Entities())
            {
                var existing = entities.Inventories.Find(stockNumber);
                if (existing == null) return false;
                existing.Item_Name = item.Item_Name;
                existing.Quantity = item.Quantity;
                existing.Description = item.Description;
                existing.Unit_Price = item.Unit_Price;
                existing.Department = item.Department;
                entities.SaveChanges();
                return true;
            }
        }
    }
}
