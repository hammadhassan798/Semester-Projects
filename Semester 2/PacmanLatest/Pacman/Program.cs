using System.Threading;
using EZInput;

namespace Pacman
{
    public class Program
    {
        static void Main(string[] args)
        {
            Level level = new Level();

            level.createMaze(71, 24);         
            Maze maze = level.getMaze();
            MazeDL.load(maze);

            Player pacman = new Player(31, 9);
            level.addPlayer(pacman);
            level.createPatrolGhost(39, 15, "left");
            level.createPatrolGhost(57, 20, "up");
            level.createRandomGhost(25, 19, "up");
            level.createSmartGhost(30, 21, "up");
            MazeUI.print(maze);

            bool isGameRunning = true;
            while (isGameRunning)
            {
                if (Keyboard.IsKeyPressed(Key.UpArrow))
                {
                    level.getPlayer().moveUp(maze);
                }
                if (Keyboard.IsKeyPressed(Key.DownArrow))
                {
                    level.getPlayer().moveDown(maze);
                }
                if (Keyboard.IsKeyPressed(Key.LeftArrow))
                {
                    level.getPlayer().moveLeft(maze);
                }
                if (Keyboard.IsKeyPressed(Key.RightArrow))
                {
                    level.getPlayer().moveRight(maze);
                }
                Ghost.MoveAll(level.getGhostList(), level.getPlayer(), maze);
                isGameRunning = !level.getPlayer().isCollidedGhost(level.getGhostList());
                MazeUI.print(maze);
                Legend.printScore(level.getPlayer());
                Thread.Sleep(150);
            }
            return;
        }
    }
}