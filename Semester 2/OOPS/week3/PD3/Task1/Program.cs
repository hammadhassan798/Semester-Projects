using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Task1
{
    class Program
    {
        static int option()
        {
            int op;
            Console.WriteLine("Enter one of the following ooptions : ");
            Console.WriteLine("1.Create single object of calculator: ");
            Console.WriteLine("2.Change value of attribute: ");
            Console.WriteLine("3.Addition:");
            Console.WriteLine("4.Subtraction:");
            Console.WriteLine("5.Multiplication: ");
            Console.WriteLine("6.Division: ");
            Console.WriteLine("7.Square Root: ");
            Console.WriteLine("8.Logarithm: ");
            Console.WriteLine("9.Exponential: ");
            Console.WriteLine("10.Tigonometry Operations: ");
            Console.WriteLine("11.Break");
            op = int.Parse(Console.ReadLine());
            return op;
        }
        static void Main(string[] args)
        {
           Calculator Calobj = new Calculator(50.5, 20.5);
           int opt = 0;
            while(opt!=11)
            {
                opt = option();
                if(opt==1)
                {
                    Console.Clear();
                    Calculator Calobj1 = new Calculator(50.5, 20.5);
                    Console.WriteLine("Done");

                }
                if (opt == 2)
                {
                    Console.Clear();

                    Console.WriteLine("Enter first number : ");
                    double num1 = double.Parse(Console.ReadLine());
                    Console.WriteLine("Enter second number : ");
                    double num2 = double.Parse(Console.ReadLine());
                    Calobj.changeCode(num1, num2);
                }
                if (opt == 3)
                {
                    Console.Clear();

                    double res = Calobj.addition();
                    Console.WriteLine(res);
                }
                if (opt == 4)
                {
                    Console.Clear();

                    double res = Calobj.subtraction();
                    Console.WriteLine(res);

                }
                if (opt == 5)
                {
                    Console.Clear();

                    double res = Calobj.Multiply();
                    Console.WriteLine(res);

                }
                if (opt == 6)
                {
                    Console.Clear();

                    double res = Calobj.Divide();
                    Console.WriteLine(res);

                }
                if (opt == 7)
                {
                    Console.Clear();

                    Console.WriteLine("Enter number : ");
                    double n = double.Parse(Console.ReadLine());
                    double res = Calobj.squareRoot(n);
                    Console.WriteLine(res);
                }
                if (opt == 8)
                {
                    Console.Clear();

                    Console.WriteLine("Enter number : ");
                    double n = double.Parse(Console.ReadLine());
                    double res = Calobj.loga(n);
                    Console.WriteLine(res);
                }
                if (opt == 9)
                {
                    Console.Clear();

                    Console.WriteLine("Enter number : ");
                    double n = double.Parse(Console.ReadLine());
                    double res = Calobj.expo(n);
                    Console.WriteLine(res);
                }
                if (opt == 10)
                {
                    Console.Clear();

                    Console.WriteLine("Enter number : ");
                    double n = double.Parse(Console.ReadLine());
                    Console.WriteLine("1.Sine function");
                    Console.WriteLine("2.Cose function");
                    Console.WriteLine("3.Tan function");
                    int n1 = int.Parse(Console.ReadLine());
                    double res = Calobj.trigonoFunction(n,n1);
                    Console.WriteLine(res);
                }
                if (opt == 11)
                {
                    Console.Clear();

                    break;
                }
            }

}
    }
}
