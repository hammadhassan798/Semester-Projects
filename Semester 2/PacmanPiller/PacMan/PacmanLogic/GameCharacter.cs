using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PacMan
{
    public class GameCharacter
    {
        public int X { get; set; }
        public int Y { get; set; }
        public char DisplayChar { get; set; }
        protected char PreviousCellValue { get; set; } = ' ';

        public GameCharacter(int x, int y, char displayChar)
        {
            X = x;
            Y = y;
            DisplayChar = displayChar;
        }

        public void Draw()
        {
            Console.SetCursorPosition(Y, X);
            Console.Write(DisplayChar);
        }

        public void Erase(char[,] maze)
        {
            Console.SetCursorPosition(Y, X);
            Console.Write(PreviousCellValue);
            maze[X, Y] = PreviousCellValue;
        }

        public void UpdatePosition(char[,] maze, int newX, int newY)
        {
            PreviousCellValue = maze[newX, newY];
            X = newX;
            Y = newY;
            maze[X, Y] = DisplayChar;
            Draw();
        }

        public bool CheckCollision(int otherX, int otherY)
        {
            return X == otherX && Y == otherY;
        }
    }
}
