using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basic_Inventory.Entities
{
    internal class Item
    {
        public int id { get; private set; }
        private static int autoInc = 1;

        public string name { get; private set; }
        public int cost { get; private set; }

        public bool isExpendable { get; set; }

        public Item(string name, int cost, bool isExpendable)
        {
            this.id = autoInc++;
            this.name = name;
            this.cost = cost;
            this.isExpendable = isExpendable; 
        }
    }
}

