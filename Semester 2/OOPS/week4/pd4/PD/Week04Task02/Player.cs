using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Week04Task02
{
    internal class Player
    {
        public float hp;
        public float maxHP;
        public float energy;
        public float maxEnergy;
        public float armor;
        public string name;
        public Stats skillStatistics = new Stats();
        public Player(string name, float hp, float energy, float armor)
        {
            this.name = name;
            this.hp = hp;
            maxHP = hp;
            this.energy = energy;
            maxEnergy = energy;
            this.armor = armor;

        }

        public void LearnSkill(Stats skill)
        {
            skillStatistics = skill;
        }
        public void attack(Player player)
        {
            player.armor = player.armor - skillStatistics.penetration;
            if (energy >= skillStatistics.cost)
            {
                energy = energy - skillStatistics.cost;
            }
            else
            {
                Console.WriteLine(name + " attempted to use " + skillStatistics.name + ", but didn't have enough energy!");
            }
            skillStatistics.damage = skillStatistics.damage * (100 - player.armor/100);

            Console.WriteLine(name + " used skill " + skillStatistics.name + "," + skillStatistics.description + " against " + player.name + " doing " + skillStatistics.damage + " damage!");
            player.hp -= skillStatistics.damage;

            Console.WriteLine(name + " healed for " + skillStatistics.heal + " health.");
            if(player.hp > 0)
            {
                Console.WriteLine(player + " is at " + player.hp + "% health.");
            }
            else
            {
                Console.WriteLine(player + " died.");
            }
        }
    }
}
