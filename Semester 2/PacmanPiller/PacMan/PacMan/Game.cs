using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using EZInput;

namespace PacMan
{
    public class Game
    {
        private Maze maze;
        private PacMan pacman;
        private HorizontalGhost ghost1;
        private VerticalGhost ghost2;
        private RandomGhost ghost3;
        private SmartGhost ghost4;
        private int score = 0;
        private bool isRunning = true;

        public Game()
        {
            maze = new Maze(24, 71);
            maze.LoadFromFile("maze.txt");

            pacman = new PacMan(9, 31);

            ghost1 = new HorizontalGhost(15, 39);
            ghost2 = new VerticalGhost(20, 57);
            ghost3 = new RandomGhost(19, 25);
            ghost4 = new SmartGhost(21, 30);
        }

        public void Run()
        {
            maze.Print();
            pacman.Draw();
            ghost1.Draw();
            ghost2.Draw();
            ghost3.Draw();
            ghost4.Draw();

            int ghost1Counter = 0;
            int ghost2Counter = 0;

            while (isRunning)
            {
                Thread.Sleep(90);
                PrintScore();
                HandleInput();

                ghost1Counter++;
                ghost2Counter++;

                // Slowest ghost movement
                if (ghost1Counter == 5)
                {
                    isRunning = ghost1.Move(maze.grid, pacman);
                    ghost1Counter = 0;
                }

                // Slow ghost movement
                if (ghost2Counter == 2)
                {
                    isRunning = ghost2.Move(maze.grid, pacman);
                    ghost2Counter = 0;
                }

                // Random and smart ghosts move every frame
                isRunning = isRunning && ghost3.Move(maze.grid, pacman);
                isRunning = isRunning && ghost4.Move(maze.grid, pacman);

                // Check if any ghost caught PacMan
                if (ghost1.CheckCollision(pacman.X, pacman.Y)) isRunning = false;
                if (ghost2.CheckCollision(pacman.X, pacman.Y)) isRunning = false;
                if (ghost3.CheckCollision(pacman.X, pacman.Y)) isRunning = false;
                if (ghost4.CheckCollision(pacman.X, pacman.Y)) isRunning = false;
            }
        }

        private void HandleInput()
        {
            if (Keyboard.IsKeyPressed(Key.UpArrow))
            {
                pacman.MoveUp(maze.grid, ref score);
            }
            if (Keyboard.IsKeyPressed(Key.DownArrow))
            {
                pacman.MoveDown(maze.grid, ref score);
            }
            if (Keyboard.IsKeyPressed(Key.LeftArrow))
            {
                pacman.MoveLeft(maze.grid, ref score);
            }
            if (Keyboard.IsKeyPressed(Key.RightArrow))
            {
                pacman.MoveRight(maze.grid, ref score);
            }
        }

        private void PrintScore()
        {
            Console.SetCursorPosition(79, 12);
            Console.WriteLine("Score: " + score);
        }
    }
}
