using System;
using System.IO;

namespace PacMan
{
    public class Maze
    {
        public char[,] grid;
        public int Rows { get; }
        public int Cols { get; }

        public Maze(int rows, int cols)
        {
            Rows = rows;
            Cols = cols;
            grid = new char[rows, cols];
        }

        public void LoadFromFile(string filePath)
        {
            using (StreamReader reader = new StreamReader(filePath))
            {
                string line;
                int row = 0;
                while ((line = reader.ReadLine()) != null && row < Rows)
                {
                    for (int col = 0; col < Cols && col < line.Length; col++)
                    {
                        grid[row, col] = line[col];
                    }
                    row++;
                }
            }
        }

        public void Print()
        {
            for (int row = 0; row < Rows; row++)
            {
                for (int col = 0; col < Cols; col++)
                {
                    Console.Write(grid[row, col]);
                }
                Console.WriteLine();
            }
        }

        public char this[int row, int col]
        {
            get => grid[row, col];
            set => grid[row, col] = value;
        }
    }
}
