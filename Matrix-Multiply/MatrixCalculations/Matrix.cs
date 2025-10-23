/*--------------------------------------------------------------
*				HTBLA-Leonding / Class: 1AHIF
*--------------------------------------------------------------
*              Eymen Sevim
*--------------------------------------------------------------
* Description: MatrixCalculation
*--------------------------------------------------------------
*/

namespace MatrixCalculations
{
    using System;

    public class Matrix
    {
        public static void PrintMatrix(int[,] matrix)
        {
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    Console.Write($"{matrix[i, j]} ");
                }
                Console.WriteLine();
            }
        }

        public static int[,] MultiplyMatrix(int[,] matrixA, int[,] matrixB)
        {
            if (matrixA.GetLength(1) != matrixB.GetLength(0))
            {
                return null;
            }

            int[,] result = new int[matrixA.GetLength(0), matrixB.GetLength(1)];

            for (int i = 0; i < result.GetLength(0); i++)
            {
                for (int j = 0; j < result.GetLength(1); j++)
                {
                    int sum = 0;

                    for (int k = 0; k < matrixA.GetLength(1); k++)
                    {
                        sum += matrixA[i, k] * matrixB[k, j];
                    }

                    result[i, j] = sum;
                }
            }

            return result;
        }

        public static int MultiplyPosition(int[,] matrix1, int[,] matrix2, int size, int row, int col)
        {
            int result = 0;
            for (int i = 0; i < size; i++)
            {
                result += matrix1[row, i] * matrix2[i, col];
            }

            return result;
        }

        public static bool CompareMatrix(int[,] matrix1, int[,] matrix2)
        {
            if (matrix1.GetLength(0) != matrix2.GetLength(0) || 
                matrix1.GetLength(1) != matrix2.GetLength(1))
            {
                return false;
            }
            
            for (int row = 0; row < matrix1.GetLength(0); row++)
            {
                for (int col = 0; col < matrix1.GetLength(1); col++)
                {
                    if (matrix1[row, col] != matrix2[row, col])
                    {
                        return false;
                    }
                }
            }
            return true;
        }
    }
}