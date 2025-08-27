using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week04Task01
{
    internal class Ship
    {
        public Angle latitude;
        public Angle longitude;
        public string serial;
        public Ship(Angle latitude, Angle longitude, string serial)
        {
            this.latitude = latitude;
            this.longitude = longitude;
            this.serial = serial;
        }
        public void displayLocation()
        {
            Console.Write("Ship is at ");
            latitude.DisplayPosition();
            Console.Write(" and ");
            longitude.DisplayPosition();
        }
        public void displaySerial()
        {
            Console.Write("Ship's serial number is " + serial);
        }
    }
}
