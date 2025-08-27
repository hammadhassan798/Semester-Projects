using System.Collections.Generic;

namespace Pacman
{
    public class Ghost : Sprite
    {
        // ATTRIBUTES
        private static string validitySet = "P. ";
        private char previous = '.';
        protected int count;

        // CONSTRUCTOR
        public Ghost(int x, int y, string direction)
        {
            this.x = x;
            this.y = y;
            this.direction = direction;
        }

        // STATIC METHOD TO MOVE ALL GHOSTS
        public static void MoveAll(List<Ghost> ghosts, Sprite p, Maze m)
        {
            foreach (Ghost ghost in ghosts)
            {
                ghost.Move(p ,m);
            }
        }

        // VIRTUAL FUNCTIONS FOR CHILD-SPECIFIC MOVEMENT
        public virtual bool Move(Sprite p, Maze m)
        {
            return true;
        }
        public virtual void UpdateDirection(Sprite p, Maze m)
        {
            return;
        }

        // UPDATING GHOST POSITION ON MAZE
        protected bool UpdatePosition(Maze m)
        {
            char[,] maze = m.getGrid();
            bool moved = false;

            if (direction == "up" && noHurdleAhead(validitySet, m))
            {
                maze[y, x] = previous;
                y = y - 1;
                previous = maze[y, x];
                maze[y, x] = 'G';
                moved = true;
            }

            else if (direction == "down" && noHurdleAhead(validitySet, m))
            {
                maze[y, x] = previous;
                y = y + 1;
                previous = maze[y, x];
                maze[y, x] = 'G';
                moved = true;
            }

            else if (direction == "left" && noHurdleAhead(validitySet, m))
            {
                maze[y, x] = previous;
                x = x - 1;
                previous = maze[y, x];
                maze[y, x] = 'G';
                moved = true;
            }

            else if (direction == "right" && noHurdleAhead(validitySet, m))
            {
                maze[y, x] = previous;
                x = x + 1;
                previous = maze[y, x];
                maze[y, x] = 'G';
                moved = true;
            }

            return moved;
        }
    }
}