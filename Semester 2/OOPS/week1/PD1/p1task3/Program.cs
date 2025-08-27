using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace p1task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int sum=0;
            Console.WriteLine("Enter the limit upto sum : ");
            int n=int.Parse(Console.ReadLine());
            for (int i = 1; i <= n; i++)
            {
                sum += i;
            }
            Console.WriteLine("Sum is {0} ", sum);

        }
    }
}
