using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week04Task01
{
    internal class Angle
    {
        public int degrees;
        public float minutes;
        public char direction;
        public Angle(int deg, float min, char dir)
        {
            degrees = deg;
            minutes = min;
            direction = dir;
        }
        public void DisplayPosition()
        {
            Console.Write(degrees + "\u00b0" + minutes + "' " + direction);
        }
    }
}
