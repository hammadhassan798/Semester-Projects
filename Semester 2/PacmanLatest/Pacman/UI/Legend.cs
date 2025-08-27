using System;

namespace Pacman
{
    public class Legend
    {
        public static void printScore(Player p)
        {
            Console.SetCursorPosition(79, 12);
            Console.WriteLine("Score: " + p.getScore());
        }
    }
}
