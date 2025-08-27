using System;

namespace Pacman
{
    public class MazeUI
    {
        public static void print(Maze maze)
        {
            string str = "";
            for (int y = 0; y < maze.getHeight(); y++)
            {
                for (int x = 0; x < maze.getWidth(); x++)
                {
                    str = str + maze.getGrid()[y, x];
                }
                str = str + "\n";
            }
            Console.SetCursorPosition(0, 0);
            Console.Write(str);
        }
    }
}