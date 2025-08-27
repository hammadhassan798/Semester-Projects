namespace Pacman
{
    public class PatrolGhost : Ghost
    {
        // CONSTRUCTOR
        public PatrolGhost(int x, int y, string direction) : base(x, y, direction)
        {
            this.x = x;
            this.y = y;
            this.direction = direction;
        }

        // METHODS
        public override bool Move(Sprite p, Maze m)
        {
            count++;
            if ( ((direction == "up" || direction == "down") && count % 2 == 0) ||
                 ((direction == "left" || direction == "right") && count % 5 == 0) )
            {
                bool moved = UpdatePosition(m);
                if (!moved)
                {
                    UpdateDirection(p, m);
                }
                return moved;
            }
            return false;
        }

        public override void UpdateDirection(Sprite p, Maze m)
        {
            if (direction == "up")
            {
                direction = "down";
            }
            else if (direction == "down")
            {
                direction = "up";
            }
            else if (direction == "left")
            {
                direction = "right";
            }
            else if (direction == "right")
            {
                direction = "left";
            }
        }
    }
}
