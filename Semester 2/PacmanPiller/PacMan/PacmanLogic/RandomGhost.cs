using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PacMan
{
    public class RandomGhost : Ghost
    {
        public Random random = new Random();

        public RandomGhost(int x, int y) : base(x, y) { }

        public bool Move(char[,] maze, PacMan pacman)
        {
            if (CheckPacManCollision(maze, pacman)) return false;

            int direction = random.Next(4);
            bool moved = false;

            while (!moved)
            {
                switch (direction)
                {
                    case 0: // Left
                        if (IsValidMove(maze, X, Y - 1))
                        {
                            Erase(maze);
                            UpdatePosition(maze, X, Y - 1);
                            moved = true;
                        }
                        break;
                    case 1: // Right
                        if (IsValidMove(maze, X, Y + 1))
                        {
                            Erase(maze);
                            UpdatePosition(maze, X, Y + 1);
                            moved = true;
                        }
                        break;
                    case 2: // Up
                        if (IsValidMove(maze, X - 1, Y))
                        {
                            Erase(maze);
                            UpdatePosition(maze, X - 1, Y);
                            moved = true;
                        }
                        break;
                    case 3: // Down
                        if (IsValidMove(maze, X + 1, Y))
                        {
                            Erase(maze);
                            UpdatePosition(maze, X + 1, Y);
                            moved = true;
                        }
                        break;
                }

                if (!moved) direction = (direction + 1) % 4;
            }

            return true;
        }
    }

}
