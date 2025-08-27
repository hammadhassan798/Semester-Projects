
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EZInput;

namespace Pacman
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Maze m = new Maze();
            player p1 = new player('P', 6, 36);
            enemy e1 = new enemy(1, 2);
            p1.printPlayer(m.maze);
            e1.printenemy(m.maze);
            while (p1.lives > 0)
            {
                System.Threading.Thread.Sleep(100);
                m.PrintMaze();
                p1.showscore();
                p1.showlives();
                e1.moveenemy(m.maze, 'P', p1.playerX, p1.playerY);
                if (Keyboard.IsKeyPressed(Key.UpArrow))
                {
                    p1.movePlayerup(m.maze);
                }
                if (Keyboard.IsKeyPressed(Key.DownArrow))
                {
                    p1.movePlayerdown(m.maze);
                }
                if (Keyboard.IsKeyPressed(Key.LeftArrow))
                {
                    p1.movePlayerleft(m.maze);
                }
                if (Keyboard.IsKeyPressed(Key.RightArrow))
                {
                    p1.movePlayerRight(m.maze);
                }
                p1.detectcollision(m.maze);
            }
        }
    }
}
