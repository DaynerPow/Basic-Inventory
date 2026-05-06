using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basic_Inventory.Entities
{
    internal class Player
    {
        public string name { get; }

        public int health { get; private set; }
        public int maxHealth { get; private set; }

        public int mana { get; private set; }
        public int maxMana { get; private set; }

        public int energy { get; private set; }
        public int maxEnergy { get; private set; }

        public List<Item> Inventory { get; } = new List<Item>();
        public const int maxSlots = 10;

        public Player(string name, int maxHealth, int maxMana, int maxEnergy)
        {
            this.name = name;
            
            this.health = maxHealth;
            this.maxHealth = maxHealth;

            this.mana = maxMana;
            this.maxMana = maxMana;

            this.energy = maxEnergy;
            this.maxEnergy = maxEnergy;
        }

        public int AddStat(int current, int max, int amount)
        {
            current += amount;

            if (current > max)
                current = max;

            if (current <= 0)
                throw new ArgumentException("Characteristic of the player can`t be 0 or smaller");

            return current;
        }

        public void AddHealth(int amount)
        {
            this.health = AddStat(health, maxHealth, amount);
        }

        public void AddMana(int amount)
        {
            this.mana = AddStat(mana, maxMana, amount);
        }

        public void AddEnergy(int amount)
        {
            this.energy = AddStat(energy, maxEnergy, amount);
        }
    }
}
