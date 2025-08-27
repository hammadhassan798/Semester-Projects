using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace p1task5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the string ");
             string name=Console.ReadLine();
            foreach(char arg in name)
            {
                Console.WriteLine(arg);
            }

        }
    }
}
