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
        public void AddItem(Player player, Item item)
        {
            if (item == null)
                throw new ArgumentException("Item can`t be null");
            if (player.Inventory.Count > Player.maxSlots)
                throw new InvalidOperationException("Inventory is full");

            player.Inventory.Add(item);
        }

        public void DeleteItem(Player player, int id)
        {
            Item item = player.Inventory.FirstOrDefault(i => i.id == id);
            if (item == null)
                throw new InvalidOperationException("Item doesn`t exsist");
            player.Inventory.Remove(item);
        }

        public void ShowInventory(Player player)
        {
            if (player.Inventory.Count == 0)
                throw new InvalidOperationException("Inventory is empty");

            Console.WriteLine(player.name + " inventory");
            foreach (Item item in player.Inventory)
            {
                Console.WriteLine(item.id + ". " + item.name + " , cost: " + item.cost);
            }
        }

        public void UseItem(int id, Player player)
        {
            Item item = player.Inventory.FirstOrDefault(i => i.id == id);

            if (item == null)
                throw new Exception("No Item found");

            item.Use(player);
            player.Inventory.Remove(item);
        }
    }
}
