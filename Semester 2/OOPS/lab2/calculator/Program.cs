using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            calculator cal = new calculator();
            Console.WriteLine("Enter one of the following options : ");
            Console.WriteLine("1.Addition ");
            Console.WriteLine("2.Subtraction ");
            Console.WriteLine("3.Multiplicstion ");
            Console.WriteLine("4.Division ");
            string option = Console.ReadLine();
            if(option=="1")
            {
                float x;
                float y;
                Console.WriteLine("Enter your first number : ");
                x =float.Parse( Console.ReadLine());
                y = float.Parse(Console.ReadLine());
                float result = cal.add(x, y);
                Console.WriteLine("Your answer is {0}:", result);
            }
            if (option == "2")
            {
                float x;
                float y;
                Console.WriteLine("Enter your first number : ");
                x = float.Parse(Console.ReadLine());
                y = float.Parse(Console.ReadLine());
                float result = cal.subtract(x, y);
                Console.WriteLine("Your answer is {0}:", result);
            }
            if (option == "3")
            {
                float x;
                float y;
                Console.WriteLine("Enter your first number : ");
                x = float.Parse(Console.ReadLine());
                y = float.Parse(Console.ReadLine());
                float result = cal.multiply(x, y);
                Console.WriteLine("Your answer is {0}:", result);
            }
            if (option == "4")
            {
                float x;
                float y;
                Console.WriteLine("Enter your first number : ");
                x = float.Parse(Console.ReadLine());
                Console.WriteLine("Enter your second number : ");

                y = float.Parse(Console.ReadLine());
                if(y==0)
                {
                    Console.WriteLine(" second value is not valid {0}:", y);
                }
                else
                {

                float result = cal.add(x, y);
                Console.WriteLine("Your answer is {0}:", result);
                }
            }


        }
    }
}
