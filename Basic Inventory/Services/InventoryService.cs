using Basic_Inventory.Entities;
using Basic_Inventory.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basic_Inventory
{
    internal class InventoryService
    {
        private readonly UseService _useService;
        public InventoryService(UseService useItemService)
        {
            _useService = useItemService;
        }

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

        //хотів зробити Use по іншому, але часу у мене було впритик
        public void UseItemHeal(int id, Player player, int min, int max)
        {
            Item item = player.Inventory.FirstOrDefault(i => i.id == id);

            if (item == null)
                throw new Exception("No Item found");

            _useService.UseAddHealth(item, player, min, max);

            if (item.isExpendable)
                player.Inventory.Remove(item);
        }

        public void UseItemMana(int id, Player player, int min, int max)
        {
            Item item = player.Inventory.FirstOrDefault(i => i.id == id);

            if (item == null)
                throw new Exception("No Item found");

            _useService.UseAddMana(item, player, min, max);

            if (item.isExpendable)
                player.Inventory.Remove(item);
        }

        public void UseItemEnergy(int id, Player player, int min, int max)
        {
            Item item = player.Inventory.FirstOrDefault(i => i.id == id);

            if (item == null)
                throw new Exception("No Item found");

            _useService.UseAddEnergy(item, player, min, max);

            if (item.isExpendable)
                player.Inventory.Remove(item);
        }
    }
}
