using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Week04Task01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Ship> shipList = new List<Ship>();
            int opt;
            do
            {
                opt = menu();
                if (opt == 1)
                {
                    Console.Clear();
                    shipList.Add(AddShip());
                }
                else if (opt == 2)
                {
                    Console.Write("Enter Ship Serial Number to find its position: ");
                    string serial = Console.ReadLine();
                    foreach(Ship shp in shipList)
                    {
                        if (shp.serial == serial)
                        {
                            Console.Clear();
                            shp.displayLocation();
                            Console.WriteLine();
                            Console.WriteLine("Press Any key to continue...");
                            Console.ReadKey();
                        }
                    }
                }
                else if (opt ==3)
                {
                    Angle latitude = inputAngle("latitude");
                    Angle longitude = inputAngle("longitude");
                    foreach(Ship shp in shipList)
                    {
                        if (shp.longitude == longitude && shp.latitude == latitude)
                        {
                            Console.Write("The serial number of ship is: " + shp.serial);
                        }
                    }
                }
                else if (opt == 4)
                {
                    Console.Write("Enter the ship number whose poistion you want to change: ");
                    string serial = Console.ReadLine();
                    foreach(Ship shp in shipList)
                    {
                        if (shp.serial == serial)
                        {
                            Console.Clear();
                            shp.latitude = inputAngle("latitude");
                            shp.longitude = inputAngle("longitude");
                        }
                    }
                }
                Console.Clear();
            }
            while (opt != 5);
        }
        static int menu()
        {
            Console.WriteLine("1. Add Ship");
            Console.WriteLine("2. View Ship Position");
            Console.WriteLine("3. View Ship Serial Number");
            Console.WriteLine("4. Change Ship Position");
            Console.WriteLine("5. Exit");
            int opt = int.Parse(Console.ReadLine());
            return opt;
        }
        static Ship AddShip()
        {

            Console.Write("Enter Ship Number: ");
            string serial = Console.ReadLine();
            Angle latitude = inputAngle("latitude");
            Angle longitude = inputAngle("longitude");

            Ship shp = new Ship(latitude, longitude, serial);
            return shp;
        }
        static Angle inputAngle(string type)
        {
            int deg;
            float min;
            char dir;
            if (type == "latitude")
            {
                Console.WriteLine();
                
                Console.WriteLine("Enter Ship Lattitude: ");
                Console.Write("Enter Latitude’s Degree: ");
                deg = int.Parse(Console.ReadLine());
                Console.Write("Enter Latitude’s Minute: ");
                min = float.Parse(Console.ReadLine());
                Console.Write("Enter Latitude’s Direction: ");
                dir = Console.ReadKey().KeyChar;
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Enter Ship Longitude:");
                Console.Write("Enter Longitude’s Degree: ");
                deg = int.Parse(Console.ReadLine());
                Console.Write("Enter Longitude’s Minute: ");
                min = float.Parse(Console.ReadLine());
                Console.Write("Enter Longitude’s Direction: ");
                dir = Console.ReadKey().KeyChar;
            }
            Angle angl = new Angle(deg, min, dir);
            return angl;
        }
    }
}
