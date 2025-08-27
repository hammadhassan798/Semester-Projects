using System;
using System.IO;

namespace LabPF
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            Console.WriteLine("Test Case 1:");
            CheckPizzaPoints(5, 20);

            Console.WriteLine("\nTest Case 2:");
            CheckPizzaPoints(3, 10);

            Console.WriteLine("\nTest Case 3:");
            CheckPizzaPoints(5, 100);
        }

        static void CheckPizzaPoints(int minOrders, double minPrice)
        {
            
            if (!File.Exists("Customers.txt"))
            {
                Console.WriteLine("Error: Customers.txt not found.");
                return;
            }

            
            string[] lines = File.ReadAllLines("Customers.txt");

           
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                string[] parts = line.Split(' ');
                string name = parts[0]; 
                int numOrders = int.Parse(parts[1]); 
                string prices = parts[2]; 


                prices = prices.Trim('(', ')');
                string[] priceArray = prices.Split(',');

                int validOrderCount = 0;

                
                for (int j = 0; j < priceArray.Length; j++)
                {
                    double price = double.Parse(priceArray[j]);
                    if (price >= minPrice)
                    {
                        validOrderCount++;
                    }
                }

                
                if (validOrderCount >= minOrders)
                {
                    Console.WriteLine(name);
                }
            }
        }
    }
}
