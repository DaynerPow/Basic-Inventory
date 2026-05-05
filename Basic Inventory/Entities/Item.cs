using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basic_Inventory.Entities
{
    internal class Item
    {

        private static Random rnd = new Random();

        public int id { get; private set; }
        private static int autoInc = 1;

        public string name { get; private set; }
        public int cost { get; private set; }

        public Item(string name, int cost)
        {
            this.id = autoInc++;
            this.name = name;
            this.cost = cost;
        }

        public void Use(Player player)
        {
            player.AddHealth(rnd.Next(1, 20));
            //Як говорили мудреці, хай буде так, ніж ніяк.    Так же?
        }
    }
}

