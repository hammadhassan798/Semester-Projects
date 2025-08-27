using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
          ClockType clock = new ClockType(5,30,30);
            Console.WriteLine("Time:{0} secs", clock.elapTime());
            Console.WriteLine("Remaining Time: {0} secs",clock.remainingtiming());
            Console.WriteLine("Current time : {0} secs", clock.timeDifference(8,30,30));
           clock.showTime();
        }
    }
}
