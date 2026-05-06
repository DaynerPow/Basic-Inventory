using Basic_Inventory.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basic_Inventory.Services
{
    internal class UseService
    {
        private static Random rnd = new Random();

        public void UseAddHealth(Item item, Player player, int min, int max)
        {
            player.AddHealth(rnd.Next(min, max));
        }

        public void UseAddMana(Item item, Player player, int min, int max)
        {
            player.AddMana(rnd.Next(min, max));
        }

        public void UseAddEnergy(Item item, Player player, int min, int max)
        {
            player.AddEnergy(rnd.Next(min, max));
        }
    }
}
