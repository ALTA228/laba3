using System;

class Program
{
    static void Main()
    {
        int M = 4;
        int[,] matrix =
        {
            { 1, 0, 3, 4 },
            { 0, 2, 0, 5 },
            { 6, 0, 7, 0 },
            { 8, 9, 0, 10 }
        };

        Console.WriteLine("Початковий масив:");
        PrintMatrix(matrix, M);

        for (int j = 0; j < M; j++)
        {
            int[] temp = new int[M];
            int index = 0;
            for (int i = 0; i < M; i++)
                if (matrix[i, j] != 0)
                    temp[index++] = matrix[i, j];
            for (int i = index; i < M; i++)
                temp[i] = 0;
            for (int i = 0; i < M; i++)
                matrix[i, j] = temp[i];
        }

        Console.WriteLine("\nМасив після переміщення нулів вниз:");
        PrintMatrix(matrix, M);
    }

    static void PrintMatrix(int[,] matrix, int M)
    {
        for (int i = 0; i < M; i++)
        {
            for (int j = 0; j < M; j++)
                Console.Write(matrix[i, j] + "\t");
            Console.WriteLine();
        }
    }
}
