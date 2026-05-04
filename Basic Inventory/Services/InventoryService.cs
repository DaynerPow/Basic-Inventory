using Basic_Inventory.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basic_Inventory
{
    internal class InventoryService
    {
        Player player = new Player("Hero", 50, 10, 100, 100, 500, 250);

        List<Item> inventory = new List<Item>();
        const int maxSlots = 10;

        public void AddItem(Item item)
        {
            if (inventory.Count >= maxSlots)
                throw new Exception("Inventory is full");

            inventory.Add(item);
        }

        public void DeleteItem(int id)
        {
            inventory.RemoveAll(item => item.id == id);
        }

        public void ShowInventory()
        {
            foreach (Item item in inventory)
            {
                Console.WriteLine(item.id + ". " + item.name + " , cost: " + item.cost);
            }
        }

        public void UseItem(int id)
        {
            Item item = inventory.FirstOrDefault(i => i.id == id);

            if (item == null)
                throw new Exception("No Item found");

            item.Use();
            inventory.Remove(item);
        }
    }
}
