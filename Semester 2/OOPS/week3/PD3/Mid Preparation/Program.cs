using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mid_Preparation
{
    class Program
    {
        static void Main(string[] args)
        {
            Y y1 = new Y(5);
            Y y2 = new Y(y1);

            y1.x1.val += 2;
            y1.x2.val += 3;

            y2.x1.val += 4;
            y2.x2.val += 5;

            Console.WriteLine(y1.x1.val + " " + y1.x2.val + " " + y2.x1.val + " " + y2.x2.val);
        }
    }
}
