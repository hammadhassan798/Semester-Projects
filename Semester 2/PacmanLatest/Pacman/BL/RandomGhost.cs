using System;

namespace Pacman
{
    public class RandomGhost : Ghost
    {
        // CONSTRUCTOR
        public RandomGhost(int x, int y, string direction) : base(x, y, direction)
        {
            this.x = x;
            this.y = y;
            this.direction = direction;
        }

        // METHODS
        public override bool Move(Sprite p, Maze m)
        {
            bool moved = UpdatePosition(m);
            if (!moved)
            {
                while (!moved)
                {
                    UpdateDirection(p, m);
                    moved = UpdatePosition(m);
                }
            }
            return moved;
        }

        public override void UpdateDirection(Sprite p, Maze m)
        {
            Random r = new Random();
            int value = r.Next(5);
            switch (value)
            {
                case 1:
                    direction = "up";
                    break;
                case 2:
                    direction = "right";
                    break;
                case 3:
                    direction = "down";
                    break;
                case 4:
                    direction = "left";
                    break;
            }
        }
    }
}