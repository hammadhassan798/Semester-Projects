using System;

namespace Pacman
{
    public class Sprite
    {
        // ATTRIBUTES
        protected int x;
        protected int y;
        protected string direction = "up";

        // GETTER METHODS
        public int getX()
        {
            return x;
        }
        public int getY()
        {
            return y;
        }
        public string getDirection()
        {
            return direction;
        }

        // SPRITES' INTERACTION

            // Checking Hurdle In Given Direction Ahead Of Given Object Body

        protected bool noHurdleAhead(string validitySet, Maze maze)
        {
            bool result = true;

            if (direction == "up")      // Check Above
            {
                int checkX = x;
                int checkY = y - 1;

                int validitySetLength = validitySet.Length;

                for (int i = 0; i < 1; i = i + 1)
                {
                    bool canMove = false;

                    for (int j = 0; j < validitySetLength; j = j + 1)
                    {
                        char x = (char)validitySet[j];
                        char[,] grid = maze.getGrid();
                        if (grid[checkY, checkX + i] == x)
                        {
                            canMove = true;
                        }
                    }
                    if (canMove == false)
                    {
                        result = false;
                    }
                }
            }

            if (direction == "down")      // Check Below
            {
                int checkX = x;
                int checkY = y + 1;

                int validitySetLength = validitySet.Length;

                for (int i = 0; i < 1; i = i + 1)
                {
                    bool canMove = false;

                    for (int j = 0; j < validitySetLength; j = j + 1)
                    {
                        char x = (char)validitySet[j];
                        char[,] grid = maze.getGrid();
                        if (grid[checkY, checkX + i] == x)
                        {
                            canMove = true;
                        }
                    }
                    if (canMove == false)
                    {
                        result = false;
                    }
                }
            }

            if (direction == "left")      // Check Left
            {
                int checkX = x - 1;
                int checkY = y;

                int validitySetLength = validitySet.Length;

                for (int i = 0; i < 1; i = i + 1)
                {
                    bool canMove = false;

                    for (int j = 0; j < validitySetLength; j = j + 1)
                    {
                        char x = (char)validitySet[j];
                        char[,] grid = maze.getGrid();
                        if (grid[checkY + i, checkX] == x)
                        {
                            canMove = true;
                        }
                    }
                    if (canMove == false)
                    {
                        result = false;
                    }
                }
            }

            if (direction == "right")      // Check Right
            {
                int checkX = x + 1;
                int checkY = y;

                int validitySetLength = validitySet.Length;

                for (int i = 0; i < 1; i = i + 1)
                {
                    bool canMove = false;

                    for (int j = 0; j < validitySetLength; j = j + 1)
                    {
                        char x = (char)validitySet[j];
                        char[,] grid = maze.getGrid();
                        if (grid[checkY + i, checkX] == x)
                        {
                            canMove = true;
                        }
                    }
                    if (canMove == false)
                    {
                        result = false;
                    }
                }
            }

            return result;
        }


            // Check Collision With Passed Sprite
        public bool collidedWithSprite(Sprite s)
        {
            return ( x == s.getX() && y == s.getY() );
        }

            // Calculate Distance From Passed Sprite
        protected double calculateDistance(Sprite s)
        {
            int sX = s.getX();
            int sY = s.getY();
            double distance = Math.Sqrt(Math.Pow((sX - x), 2) + Math.Pow((sY - y), 2));
            return distance;
        }
    }
}