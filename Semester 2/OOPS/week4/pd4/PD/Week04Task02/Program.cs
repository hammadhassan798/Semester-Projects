using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Remoting.Services;
using System.Text;
using System.Threading.Tasks;

namespace Week04Task02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Stats> skills = new List<Stats>();
            Player[] players = new Player[100];
            int opt, pCount = 0;

            do
            {
                opt = menu();
                if (opt == 1)
                {
                    Console.Clear();
                    players[pCount++] = addPlayer(players);
                }
                else if (opt == 2)
                {
                    Console.Clear();
                    skills.Add(addSkill(skills));
                }
                else if (opt == 3)
                {
                    Console.Clear();
                    for(int i =0; i < pCount; i++)
                    {
                        Console.WriteLine("Player");
                        Console.WriteLine();
                        Console.WriteLine("Name: " + players[i].name);
                        Console.WriteLine("Health: " + players[i].hp);
                        Console.WriteLine("Energy: " + players[i].energy);
                        Console.WriteLine("Armor: " + players[i].armor);

                    }
                    Console.ReadKey();
                }
                else if (opt == 4)
                {
                    Console.Clear();
                    Console.Write("Enter Player name: ");
                    string name = Console.ReadLine();
                    for(int i = 0; i < pCount; i++)
                    {
                        if (players[i].name == name)
                        {
                            Console.Write("Enter Skill name: ");
                            string skill = Console.ReadLine();
                            foreach (Stats item in skills)
                            {
                                if (skill == item.name)
                                {
                                    players[i].skillStatistics = item;
                                }
                            }
                        }
                    }
                }
                else if (opt == 5)
                {
                    Console.Clear();
                    for(int i = 0; i < pCount; i++)
                    {
                        Console.WriteLine(i + ") " + players[i].name);
                    }
                    Console.WriteLine();
                    Console.Write("Enter Player number who's going to attack: ");
                    int x = int.Parse(Console.ReadLine());
                    Console.Write("Enter Player number to attack: ");
                    int y = int.Parse(Console.ReadLine());
                    Console.WriteLine();

                    players[x].attack(players[y]);
                    Console.ReadKey();
                    
                }
                Console.Clear();
            }
            while (opt != 6);
        }
        static int menu()
        {
            Console.WriteLine("1. Add Player");
            Console.WriteLine("2. Add Skill Statistics");
            Console.WriteLine("3. Display Player Info");
            Console.WriteLine("4. Learn a Skill");
            Console.WriteLine("5. Attack");
            Console.WriteLine("6. Exit");
            Console.Write("Enter Your Option: ");
            int opt = int.Parse(Console.ReadLine());
            return opt;
        }
        static Player addPlayer(Player[] players)
        {
            Console.Write("Enter Player Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter Health: ");
            float hp = float.Parse(Console.ReadLine());
            Console.Write("Enter Energy: ");
            float energy = float.Parse(Console.ReadLine());
            Console.Write("Enter Armor: ");
            float armor = float.Parse(Console.ReadLine());

            Player temp = new Player(name, hp, energy, armor);
            return temp;

        }
        static Stats addSkill(List<Stats> skills)
        {
            Console.Write("Enter Skill Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter damage: ");
            float damage = float.Parse(Console.ReadLine());
            Console.Write("Enter Penetration: ");
            float penetration = float.Parse(Console.ReadLine());
            Console.Write("Enter Heal: ");
            float heal = float.Parse(Console.ReadLine());
            Console.Write("Enter Cost: ");
            float cost = float.Parse(Console.ReadLine());
            Console.Write("Enter description: ");
            string desc = Console.ReadLine();

            Stats temp = new Stats(damage, penetration, heal, cost, desc);
            return temp;
        }
    }
}
