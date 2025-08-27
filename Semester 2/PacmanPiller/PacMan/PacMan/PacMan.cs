using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PacMan
{
    public class PacMan : GameCharacter
    {
        public PacMan(int x, int y) : base(x, y, 'P') { }

        public void MoveUp(char[,] maze, ref int score)
        {
            if (CanMove(maze, X - 1, Y))
            {
                Erase(maze);
                if (maze[X - 1, Y] == '.') score++;
                UpdatePosition(maze, X - 1, Y);
            }
        }

        public void MoveDown(char[,] maze, ref int score)
        {
            if (CanMove(maze, X + 1, Y))
            {
                Erase(maze);
                if (maze[X + 1, Y] == '.') score++;
                UpdatePosition(maze, X + 1, Y);
            }
        }

        public void MoveLeft(char[,] maze, ref int score)
        {
            if (CanMove(maze, X, Y - 1))
            {
                Erase(maze);
                if (maze[X, Y - 1] == '.') score++;
                UpdatePosition(maze, X, Y - 1);
            }
        }

        public void MoveRight(char[,] maze, ref int score)
        {
            if (CanMove(maze, X, Y + 1))
            {
                Erase(maze);
                if (maze[X, Y - 1] == '.') score++;
                UpdatePosition(maze, X, Y + 1);
            }
        }

        private bool CanMove(char[,] maze, int newX, int newY)
        {
            return maze[newX, newY] == ' ' || maze[newX, newY] == '.';
        }
    }
}
