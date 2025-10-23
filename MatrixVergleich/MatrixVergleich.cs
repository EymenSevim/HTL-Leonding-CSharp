/*--------------------------------------------------------------
*				HTBLA-Leonding / Class: 1AHIF
*--------------------------------------------------------------
*              Eymen Sevim
*--------------------------------------------------------------
* Description: (Array-)Distinct with UnitTests
*--------------------------------------------------------------
*/
using System;
using System.Threading.Channels;
using System.Threading.Tasks.Dataflow;

namespace MatrixVergleich
{
    public static class MatrixVergleich
    {
        public static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.White;

            do
            {
                Console.Write("Zeilen:   ");
                int rows = int.Parse(Console.ReadLine());

                Console.Write("Spalten:  ");
                int cols = int.Parse(Console.ReadLine());

                int[,] matrix = CreateMatrix(rows, cols);
                CompareAndPrintMatrix(matrix);

                Console.Write("Neue Matrix? (j) ");
            } while (Console.ReadLine() == "j");
        }
        static int[,] CreateMatrix(int rows, int cols)
        {
            int[,] matrix = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = Random.Shared.Next(1, 10);
                }
            }
            return matrix;
        }
        static int[,] CompareAndPrintMatrix(int[,] ar)
        {
            for (int x = 0; x < ar.GetLength(0); x++)
            {
                for (int y = 0; y < ar.GetLength(1); y++)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write($"{ar[x, y]}");

                    if (y + 1 < ar.GetLength(1))
                    {
                        if (ar[x, y] == ar[x, y + 1])
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.Write(" = ");                                        
                        }
                        else if (ar[x, y] > ar[x, y + 1])
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.Write(" > ");
                        }
                        else if (ar[x, y] < ar[x, y + 1])
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.Write(" < ");
                        }
                    }
                }
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine();
            }
            return ar;
        }
    }
}