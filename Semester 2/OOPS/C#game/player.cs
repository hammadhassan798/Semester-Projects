
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pacman
{
    internal class player
    {
        public char hero;
        public int playerY;
        public int playerX;
        public int score = 0;
        public int lives = 3;
        public player(char h, int x, int y)
        {
            playerX = x;
            playerY = y;
            hero = h;
        }
        public void printPlayer(char[,] maze)
        {
            maze[playerX, playerY] = hero;
        }
        public void erasePlayer(char[,] maze)
        {
            maze[playerX, playerY] = ' ';
        }
        public void movePlayerRight(char[,] maze)
        {
            if (maze[playerX, playerY + 1] == ' ' || maze[playerX, playerY + 1] == '.')
            {
                erasePlayer(maze);
                playerY = playerY + 1;
                if (maze[playerX, playerY] == '.')
                {
                    score++;
                }
                printPlayer(maze);
            }
        }
        public void movePlayerleft(char[,] maze)
        {
            if (maze[playerX, playerY - 1] == ' ' || maze[playerX, playerY - 1] == '.')
            {
                erasePlayer(maze);
                playerY = playerY - 1;
                if (maze[playerX, playerY] == '.')
                {
                    score++;
                }
                printPlayer(maze);
            }
        }
        public void movePlayerup(char[,] maze)
        {
            if (maze[playerX - 1, playerY] == ' ' || maze[playerX - 1, playerY] == '.')
            {
                erasePlayer(maze);
                playerX = playerX - 1;
                if (maze[playerX, playerY] == '.')
                {
                    score++;
                }
                printPlayer(maze);
            }
        }
        public void movePlayerdown(char[,] maze)
        {
            if (maze[playerX + 1, playerY] == ' ' || maze[playerX + 1, playerY] == '.')
            {
                erasePlayer(maze);
                playerX = playerX + 1;
                if (maze[playerX, playerY] == '.')
                {
                    score++;
                }
                printPlayer(maze);
            }
        }
        public void showscore()
        {
            Console.SetCursorPosition(100, 15);
            Console.WriteLine("Score: {0}", score);
        }
        public void showlives()
        {
            Console.SetCursorPosition(100, 17);
            Console.WriteLine("Lives: {0}", lives);
        }
        public void detectcollision(char[,] maze)
        {
            if (maze[playerX - 1, playerY] == 'G' || maze[playerX + 1, playerY] == 'G' || maze[playerX, playerY - 1] == 'G' || maze[playerX, playerY + 1] == 'G')
            {
                lives--;
            }
        }
    }
}