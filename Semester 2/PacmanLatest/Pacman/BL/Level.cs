using System.Collections.Generic;

namespace Pacman
{
    public class Level
    {
        // ATTRIBUTES
        private Maze maze;
        private Player pacman;
        private List<Ghost> ghosts;

        // CONSTRUCTOR
        public Level()
        {
            ghosts = new List<Ghost>();
        }

        // CREATING MAZE
        public void createMaze(int width, int height)
        {
            maze = new Maze(width, height);
        }
        public Maze getMaze()
        {
            return maze;
        }

        // CREATING GHOSTS
        public void createPatrolGhost(int x, int y, string direction)
        {
            PatrolGhost g = new PatrolGhost(x, y, direction);
            ghosts.Add(g);
            loadGhost(g);
        }
        public void createSmartGhost(int x, int y, string direction)
        {
            SmartGhost g = new SmartGhost(x, y, direction);
            ghosts.Add(g);
            loadGhost(g);
        }
        public void createRandomGhost(int x, int y, string direction)
        {
            RandomGhost g = new RandomGhost(x, y, direction);
            ghosts.Add(g);
            loadGhost(g);
        }
        public void loadGhost(Ghost ghost)
        {
            maze.getGrid()[ghost.getY(), ghost.getX()] = 'G';
        }
        public List<Ghost> getGhostList()
        {
            return ghosts;
        }

        //  ADDING PLAYER
        public void addPlayer(Player pacman)
        {
            this.pacman = pacman;
            if (pacman != null)
            {
                loadPlayer(pacman);
            }
        }
        public void loadPlayer(Player player)
        {
            maze.getGrid()[player.getY(), player.getX()] = 'P';
        }
        public Player getPlayer()
        {
            return pacman;
        }

    }
}
