using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace C_game
{

    public class gametable
    {
        public char mazeId = '#';
        public char space = ' ';
        public int mazeLen = 50;
        public int mazehei = 30;
        public char[,] maze;
        public gametable() 
        {
            table();
        }
        public void table()
        {
            maze = new char[mazehei, mazeLen];
            for (int i = 0; i < mazehei; i++)
            {
                for (int j = 0; j < mazeLen; j++)
                {

                    if (i == 0 || i == mazehei - 1 || j == 0 || j == mazeLen - 1)
                    {
                        maze[i, j] = mazeId;
                    }
                    else
                    {
                        maze[i, j] = space;
                    }
                }

            }
        }
        public void PlaceCharacters(playerinfo player, enemyinfo enemy)
        {
            maze[player.posY, player.posX] = player.player;
            maze[enemy.posy, enemy.posX] = enemy.enemy;
        }
        public void Drawtable()
        {
            for(int i=0;i<mazehei;i++)
            {
                for(int j=0;j<mazeLen;j++)
                {
                    Console.Write(maze[i,j]);
                }
                Console.WriteLine();

            }
        }

    }

    


    public class enemyinfo
    {
        public char enemy = 'G';
        public int posX = 5;
        public int posy = 3;
        public int direction = 1;

        public void moveEnemy()
        {
            if(posX+direction>=49)
            {
                if(posy+1>=29)
                {
                   posy++;
                   direction = -1;

                }
            }
            else if(posX+direction<=1)
            {
                if(posy+1>=29)
                {
                    posy++;
                    direction = 1;
                }
                
            }
            posX += direction;
        }
        
        
    }
    public class playerinfo
    {
        public char player = 'P';
        public int posX = 10;
        public int posY = 27;



        public void movePlayerDown(char[,] maze, ref int playerX, ref int playerY)

        {

            if (maze[playerX + 1, playerY] == ' ' || maze[playerX + 1, playerY] == '.')

            {
                maze[playerX, playerY] = ' ';

                Console.SetCursorPosition(playerY, playerX);

                Console.Write(" ");

                playerX = playerX + 1;

                Console.SetCursorPosition(playerY, playerX);

                Console.Write("P");
            }
        }
        public void movePlayerLeft(char[,] maze)

        {

            if (maze[playerX, playerY - 1] == ' ' || maze[playerX, playerY - 1] == '.')

            {

                maze[playerX, playerY] = ' ';

                Console.SetCursorPosition(playerY, playerX);

                Console.Write(" ");

                playerY = playerY - 1;

                Console.SetCursorPosition(playerY, playerX);

                Console.Write("P");

            }

        }

    }
    
}