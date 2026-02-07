using System;

namespace task_3
{
    class MyMatrix
    {
        private int[,] matrix;
        public int Rows { get; private set; }
        public int Columns { get; private set; }

        public MyMatrix(int rows, int columns)
        {
            Rows = rows;
            Columns = columns;
            matrix = new int[rows, columns];
            FillWithRandom();
        }

        private void FillWithRandom()
        {
            Random rand = new Random();
            for (int i = 0; i < Rows; i++)
                for (int j = 0; j < Columns; j++)
                    matrix[i, j] = rand.Next(10, 99);
        }

        public void ChangeSize(int newRows, int newColumns)
        {
            int[,] newMatrix = new int[newRows, newColumns];

            int minRows = Math.Min(Rows, newRows);
            int minCols = Math.Min(Columns, newColumns);

            for (int i = 0; i < minRows; i++)
                for (int j = 0; j < minCols; j++)
                    newMatrix[i, j] = matrix[i, j];

            matrix = newMatrix;
            Rows = newRows;
            Columns = newColumns;
        }

        public void Show()
        {
            Console.WriteLine($"Matrix {Rows}x{Columns}:");
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Columns; j++)
                {
                    Console.Write(matrix[i, j] + " ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            MyMatrix myMat = new MyMatrix(3, 3);
            myMat.Show();

            Console.WriteLine("--- Increasing size to 2x3 ---");
            myMat.ChangeSize(2, 3);
            myMat.Show();

            Console.WriteLine("--- Decreasing size to 2x2 ---");
            myMat.ChangeSize(2, 2);
            myMat.Show();

            Console.ReadKey();
        }
    }
}