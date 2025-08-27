namespace Pacman
{
    public class SmartGhost : Ghost
    {
        // CONSTRUCTOR
        public SmartGhost(int x, int y, string direction) : base(x, y, direction)
        {
            this.x = x;
            this.y = y;
            this.direction = direction;
        }

        // METHODS
        public override bool Move(Sprite p, Maze m)
        {
            UpdateDirection(p, m);
            return UpdatePosition(m);
        }

        public override void UpdateDirection(Sprite p, Maze m)
        {
            // Calculating Distance From Player

            double[] distance = new double[4] { 1000000, 1000000, 1000000, 1000000 };
            int tempX = x;
            int tempY = y;
            string tempDir = this.direction;

            x = tempX - 1;
            y = tempY;
            distance[0] = (calculateDistance(p));

            x = tempX + 1;
            y = tempY;
            distance[1] = (calculateDistance(p));

            x = tempX;
            y = tempY + 1;
            distance[2] = (calculateDistance(p));

            x = tempX;
            y = tempY - 1;
            distance[3] = (calculateDistance(p));

            x = tempX;
            y = tempY;
            direction = tempDir;

            // Setting Direction Towards Nearest Route

            if (distance[0] <= distance[1] && distance[0] <= distance[2] && distance[0] <= distance[3])
            {
                direction = "left";
            }
            else if (distance[1] <= distance[0] && distance[1] <= distance[2] && distance[1] <= distance[3])
            {
                direction = "right";
            }
            else if (distance[2] <= distance[0] && distance[2] <= distance[1] && distance[2] <= distance[3])
            {
                direction = "down";
            }
            else
            {
                direction = "up";
            }
        }
    }
}
