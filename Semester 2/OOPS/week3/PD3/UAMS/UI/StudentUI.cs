using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UAMS.UI
{
   public class StudentUI
    {
        public int mainMenu()
        {
            Console.Write("1.Add Student");
            Console.Write("2.Add degree Program");
            Console.Write("3.Generate Merit ");
            Console.Write("4.View Registrared Students: ");
            Console.Write("5.View Student of specific program");
            Console.Write("6.Register Students for specific program ");
            Console.Write("7.Calculate fees for all Regeisters Student");
            Console.Write("8.Exit");
            Console.Write("Enter option: ");
            int op = int.Parse(Console.ReadLine());
            return op;
        }
    }
}
