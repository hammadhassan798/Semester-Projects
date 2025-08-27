using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePill.UI
{
    internal class Maze
    {
        private int width { get; set; }
        private int height { get; set; }
        private char[,] grid { get; set; }
        public Maze(int width, int height)
        {
            this.width = width;
            this.height = height;
            grid = new char[height, width];
        }
    }
}
