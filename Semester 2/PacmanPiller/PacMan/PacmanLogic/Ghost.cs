using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PacMan
{
    public class Ghost : GameCharacter
    {
        public Ghost(int x, int y) : base(x, y, 'G') { }

        public bool IsValidMove(char[,] maze, int newX, int newY)
        {
            char cell = maze[newX, newY];
            return cell != '|' && cell != '%' && cell != '#';
        }

        public bool CheckPacManCollision(char[,] maze, PacMan pacman)
        {
            return maze[X, Y - 1] == pacman.DisplayChar ||
                   maze[X, Y + 1] == pacman.DisplayChar ||
                   maze[X + 1, Y] == pacman.DisplayChar ||
                   maze[X - 1, Y] == pacman.DisplayChar;
        }
    }
}
