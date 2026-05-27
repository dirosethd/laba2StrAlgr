using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("Лексикографическая сортировка строк матрицы по убыванию");

        // Ввод размерности матрицы
        Console.Write("Введите количество строк m: ");
        int m = int.Parse(Console.ReadLine());

        Console.Write("Введите количество столбцов n: ");
        int n = int.Parse(Console.ReadLine());

        int[,] matrix = new int[m, n];

        // Ввод элементов матрицы
        Console.WriteLine("Введите элементы матрицы:");
        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write($"A[{i},{j}] = ");
                matrix[i, j] = int.Parse(Console.ReadLine());
            }
        }

        Console.WriteLine("\nИсходная матрица:");
        PrintMatrix(matrix);

        SortRowsLexicographicallyDescending(matrix);

        Console.WriteLine("\nМатрица после сортировки строк по убыванию:");
        PrintMatrix(matrix);
    }

    static void SortRowsLexicographicallyDescending(int[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);

        var rowsList = new int[rows][];

        for (int i = 0; i < rows; i++)
        {
            rowsList[i] = new int[cols];
            for (int j = 0; j < cols; j++)
            {
                rowsList[i][j] = matrix[i, j];
            }
        }

        for (int i = 0; i < rows - 1; i++)
        {
            for (int k = 0; k < rows - i - 1; k++)
            {
                if (CompareRowsLexicographically(rowsList[k], rowsList[k + 1]) < 0)
                {
 
                    (rowsList[k], rowsList[k + 1]) = (rowsList[k + 1], rowsList[k]);
                }
            }
        }

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                matrix[i, j] = rowsList[i][j];
            }
        }
    }

    static int CompareRowsLexicographically(int[] row1, int[] row2)
    {
        int minLength = Math.Min(row1.Length, row2.Length);

        for (int i = 0; i < minLength; i++)
        {
            if (row1[i] != row2[i])
            {
                return row1[i].CompareTo(row2[i]);
            }
        }

        return row1.Length.CompareTo(row2.Length);
    }

    static void PrintMatrix(int[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{matrix[i, j],5} ");
            }
            Console.WriteLine();
        }
    }
}