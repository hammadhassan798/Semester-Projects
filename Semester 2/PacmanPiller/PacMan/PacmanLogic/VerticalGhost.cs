using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PacMan
{
    public class VerticalGhost : Ghost
    {
        public string direction = "up";

        public VerticalGhost(int x, int y) : base(x, y) { }

        public bool Move(char[,] maze, PacMan pacman)
        {
            if (CheckPacManCollision(maze, pacman)) return false;

            if (direction == "up" && IsValidMove(maze, X - 1, Y))
            {
                Erase(maze);
                UpdatePosition(maze, X - 1, Y);
                if (maze[X - 1, Y] == '%' || maze[X - 1, Y] == '#') direction = "down";
            }
            else if (direction == "down" && IsValidMove(maze, X + 1, Y))
            {
                Erase(maze);
                UpdatePosition(maze, X + 1, Y);
                if (maze[X + 1, Y] == '%' || maze[X + 1, Y] == '#') direction = "up";
            }

            return true;
        }
    }
}
