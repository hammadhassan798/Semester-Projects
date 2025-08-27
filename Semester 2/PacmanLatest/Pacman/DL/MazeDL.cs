using System.IO;

namespace Pacman
{
    public class MazeDL
    {
        public static void load(Maze maze)
        {
            StreamReader fp = new StreamReader("maze.txt");
            string record;
            int row = 0;
            while ((record = fp.ReadLine()) != null)
            {
                for (int x = 0; x < maze.getWidth(); x++)
                {
                    maze.getGrid()[row, x] = record[x];
                }
                row++;
            }
            fp.Close();
        }
    }
}