using System;
using System.Threading;
using EZInput;
using System.IO;

namespace PacMan
{
    class Program
    {
        static void Main(string[] args)
        {
            Game game = new Game();
            game.Run();
        }
    }
}