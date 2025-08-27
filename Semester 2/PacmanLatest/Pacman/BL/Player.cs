using System.Collections.Generic;

namespace Pacman
{
    public class Player : Sprite
    {
        // ATTRIBUTES
        private int score = 0;
        private static string validitySet = "G. ";

        // CONSTRUCTOR
        public Player(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        // MANAGE SCORE        
        public int getScore()
        {
            return score;
        }
        public void addScore()
        {
            score++;
        }

        // MOVE IN CURRENT DIRECTION
        public void moveUp(Maze maze)
        {
            direction = "up";
            if (noHurdleAhead(validitySet, maze))
            {
                maze.getGrid()[y, x] = ' ';
                y = y - 1;
                if (maze.getGrid()[y, x] == '.')
                {
                    addScore();
                }
                maze.getGrid()[y, x] = 'P';
            }
        }

        public void moveDown(Maze maze)
        {
            direction = "down";
            if (noHurdleAhead(validitySet, maze))
            {
                maze.getGrid()[y, x] = ' ';
                y = y + 1;
                if (maze.getGrid()[y, x] == '.')
                {
                    addScore();
                }
                maze.getGrid()[y, x] = 'P';
            }
        }

        public void moveLeft(Maze maze)
        {
            direction = "left";
            if (noHurdleAhead(validitySet, maze))
            {
                maze.getGrid()[y, x] = ' ';
                x = x - 1;
                if (maze.getGrid()[y, x] == '.')
                {
                    addScore();
                }
                maze.getGrid()[y, x] = 'P';
            }
        }

        public void moveRight(Maze maze)
        {
            direction = "right";
            if (noHurdleAhead(validitySet, maze))
            {
                maze.getGrid()[y, x] = ' ';
                x = x + 1;
                if (maze.getGrid()[y, x] == '.')
                {
                    addScore();
                }
                maze.getGrid()[y, x] = 'P';
            }
        }

        // CHECK COLLISION WITH GHOSTS
        public bool isCollidedGhost(List<Ghost> ghosts)
        {
            foreach (Sprite g in ghosts)
            {
                if (collidedWithSprite(g))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
