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

    class Program
    {
        static void Main(string[] args)
        {
            int[,] matrixA = {
                {3, 6, 7},
                {5, 3, 5},
                {6, 2, 9}};
            int[,] matrixB = {
                {1, 2, 7},
                {0, 9, 3},
                {6, 0, 6}};
            Matrix.PrintMatrix(matrixB);
            int[,] result = Matrix.MultiplyMatrix(matrixA, matrixB);
            Matrix.PrintMatrix(result);
        }
    }
}
