using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace p1task6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] var = new int[5];
            Console.WriteLine("enter 5 numbers : ");
            for(int i=0;i<var.Length;i++)
            {
                var[i]=int.Parse(Console.ReadLine());
            }
            for (int i = 0; i < var.Length; i++)
            {
                Console .WriteLine(var[i]);
            }
        }
    }
}
