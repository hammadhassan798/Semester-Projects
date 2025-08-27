using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PacMan
{
    public class HorizontalGhost : Ghost
    {
        public string direction = "left";

        public HorizontalGhost(int x, int y) : base(x, y) { }

        public bool Move(char[,] maze, PacMan pacman)
        {
            if (CheckPacManCollision(maze, pacman)) return false;

            if (direction == "left" && IsValidMove(maze, X, Y - 1))
            {
                Erase(maze);
                UpdatePosition(maze, X, Y - 1);
                if (maze[X, Y - 1] == '|') direction = "right";
            }
            else if (direction == "right" && IsValidMove(maze, X, Y + 1))
            {
                Erase(maze);
                UpdatePosition(maze, X, Y + 1);
                if (maze[X, Y + 1] == '|') direction = "left";
            }

            return true;
        }
    }
}
