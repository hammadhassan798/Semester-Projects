using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PacMan
{
    public class SmartGhost : Ghost
    {
        public SmartGhost(int x, int y) : base(x, y) { }

        public bool Move(char[,] maze, PacMan pacman)
        {
            if (CheckPacManCollision(maze, pacman)) return false;

            double[] distances = new double[4] { double.MaxValue, double.MaxValue, double.MaxValue, double.MaxValue };

            if (IsValidMove(maze, X, Y - 1)) distances[0] = CalculateDistance(X, Y - 1, pacman.X, pacman.Y);
            if (IsValidMove(maze, X, Y + 1)) distances[1] = CalculateDistance(X, Y + 1, pacman.X, pacman.Y);
            if (IsValidMove(maze, X + 1, Y)) distances[2] = CalculateDistance(X + 1, Y, pacman.X, pacman.Y);
            if (IsValidMove(maze, X - 1, Y)) distances[3] = CalculateDistance(X - 1, Y, pacman.X, pacman.Y);

            int minIndex = Array.IndexOf(distances, Math.Min(Math.Min(distances[0], distances[1]), Math.Min(distances[2], distances[3])));

            switch (minIndex)
            {
                case 0: // Left
                    Erase(maze);
                    UpdatePosition(maze, X, Y - 1);
                    break;
                case 1: // Right
                    Erase(maze);
                    UpdatePosition(maze, X, Y + 1);
                    break;
                case 2: // Down
                    Erase(maze);
                    UpdatePosition(maze, X + 1, Y);
                    break;
                case 3: // Up
                    Erase(maze);
                    UpdatePosition(maze, X - 1, Y);
                    break;
            }

            return true;
        }

        public double CalculateDistance(int x1, int y1, int x2, int y2)
        {
            return Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));
        }
    }
}
