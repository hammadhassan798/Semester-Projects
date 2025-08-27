namespace Pacman
{
    public class Maze
    {
        // ATTRIBUTES
        private int width;
        private int height;
        private char[,] grid;

        // CONSTRUCTOR
        public Maze(int width, int height)
        {
            this.width = width;
            this.height = height;
            grid = new char[height,width];
        }

        // GETTER METHODS
        public int getWidth()
        {
            return width;
        }
        public int getHeight()
        {
            return height;
        }
        public char[,] getGrid()
        {
            return grid;
        }
    }
}