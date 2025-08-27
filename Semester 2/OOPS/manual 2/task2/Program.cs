using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ATM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            machine values = new machine();
            Console.WriteLine("Enter one of the following ootions : ");
            Console.WriteLine("1.Deposit ");
            Console.WriteLine("2.Withdraw ");
            Console.WriteLine("3.Check balance ");
            string option = Console.ReadLine();
            if(option=="1")
            {
                Console.WriteLine("Enter deposited amount : ");
                float amount = float.Parse(Console.ReadLine());
                float answer = values.deposit(amount);
                Console.WriteLine("Your remaining balance {0}:", answer);

            }
            if (option == "2")
            {
                Console.WriteLine("Enter withdraw amount : ");
                float amount = float.Parse(Console.ReadLine());
                float answer = values.withdraw(amount);

                Console.WriteLine("Your remaining balance {0}:", answer);


            }
            if (option == "3") 
                {
                float answer = values.value();
                Console.WriteLine("Your remaining value is {0} : ",answer);
                }
        }
    }
}
