using System;

namespace Test
{
    class Program
    {
        static void Main(string[] args)
        {
            int money = 0;
            int toys = 0;

            Console.WriteLine("Enter price of machine:");
            int priceOfMachine = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter your age:");
            int age = int.Parse(Console.ReadLine());

            for (int i = 1; i <= age; i++)
            {
                if (i % 2 == 0) 
                { 
                    money += (i / 2) * 10 - 1;
                }
                else 
                {
                    toys++;
                }
            }

            Console.WriteLine("Enter price of toy:");
            int priceOfToy = int.Parse(Console.ReadLine());

            int totalSavings = (toys * priceOfToy) + money;

            if (totalSavings >= priceOfMachine)
            {
                Console.WriteLine("Yes!");
                Console.WriteLine($"Remaining money: {totalSavings - priceOfMachine}");
            }
            else
            {
                Console.WriteLine("No!");
                Console.WriteLine($"Short of: {priceOfMachine - totalSavings}");
            }
        }
    }
}
