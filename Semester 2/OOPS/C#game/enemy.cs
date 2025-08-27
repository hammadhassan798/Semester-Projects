
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Pacman
{
    internal class enemy
    {
        public int enemyX;
        public int enemyY;
        char previousTile = ' ';
        public enemy(int x, int y)
        {
            enemyX = x;
            enemyY = y;
        }
        public void printenemy(char[,] maze)
        {
            maze[enemyX, enemyY] = 'G';
        }
        public void eraseenemy(char[,] maze)
        {
            maze[enemyX, enemyY] = ' ';
        }
        private Random rand = new Random();
        public void moveenemy(char[,] maze, char hero, int heroX, int heroY)
        {
            eraseenemy(maze);
            maze[enemyX, enemyY] = previousTile;
            int[] dx = { 1, -1, 0, 0 };
            int[] dy = { 0, 0, -1, 1 };
            int bestMove = -1;
            int minDistance = int.MaxValue;
            for (int i = 0; i < 4; i++)
            {
                int newX = enemyX + dx[i];
                int newY = enemyY + dy[i];
                if (maze[newX, newY] == ' ' || maze[newX, newY] == hero || maze[newX, newY] == '.')
                {
                    int distance = Math.Abs(newX - heroX) + Math.Abs(newY - heroY);
                    if (distance < minDistance)
                    {
                        minDistance = distance;
                        bestMove = i;
                    }
                }
            }
            if (bestMove != -1)
            {
                enemyX += dx[bestMove];
                enemyY += dy[bestMove];
            }
            if (maze[enemyX, enemyY] == '.')
            {
                previousTile = maze[enemyX, enemyY];
            }
            else
            {
                previousTile = ' ';
            }
            printenemy(maze);
        }
    }
}
