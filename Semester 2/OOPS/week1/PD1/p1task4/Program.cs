using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace p1task4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(" Enter a number : ");
            int n=int.Parse(Console.ReadLine());
            if(n%2==0)
            {
                Console.WriteLine("Even");
            }
            else
            {
                Console.WriteLine("ODD");
            }
        }
    }
}
