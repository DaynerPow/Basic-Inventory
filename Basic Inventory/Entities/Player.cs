using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basic_Inventory.Entities
{
    internal class Player
    {
        private string name { get; }

        private int health { get; set; }
        private int maxHealth { get; set; }

        private int mana { get; set; }
        private int maxMana { get; set; }

        private int energy { get; set; }
        private int maxEnergy { get; set; }

        public Player(string name, int health, int mana, int energy, int maxHealth, int maxMana, int maxEnergy)
        {
            this.name = name;

            this.health = health;
            this.maxHealth = maxHealth;

            this.mana = mana;
            this.maxMana = maxMana;

            this.energy = energy;
            this.maxEnergy = maxEnergy;
        }

        public void AddHealth(int amount)
        {
            this.health += amount; 

            if (this.health > this.maxHealth)
            {
                this.health = this.maxHealth;
            }
        }
    }
}
