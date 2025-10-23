/*--------------------------------------------------------------
 *				HTBLA-Leonding / Class: 1xHIF
 *--------------------------------------------------------------
 *              Musterlösung-Sevim Eymen
 *--------------------------------------------------------------
 * Description: Solve DameProblem
 * see: https://de.wikipedia.org/wiki/Damenproblem
 *--------------------------------------------------------------
 */

namespace DameProblem
{
    public class Dame
    {
        public static bool IsValid(bool[,] field)
        {
            bool hasQueens = false;
            for (int row = 0; row < field.GetLength(0); row++)
            {
                for (int col = 0; col < field.GetLength(1); col++)
                {
                    if (field[row, col] == true)    //found a queen
                    {
                        hasQueens = true;   
                        if (!CheckFieldWithQueen(field, row, col))      //check for another queen in the same row, col or in the same diagonal
                        {
                            return false;
                        }
                    }
                }
            }
            return hasQueens;
        }

        public static bool CheckFieldWithQueen(bool[,] field, int rowWithQueen, int colWithQueen)
        {
            // Check for another queen in the same row on the right side
            for (int col = colWithQueen + 1; col < field.GetLength(1); col++) //+1 to not start with our first queen 
            {
                if (field[rowWithQueen, col] == true)   //if found a queen
                {
                    return false;
                }
            }

            // Check for another queen in the same row on the left side
            for (int col = colWithQueen - 1; col >= 0; col--)
            {
                if (field[rowWithQueen, col] == true)
                {
                    return false;
                }
            }

            // Check for another queen in the same column on the bottom side
            for (int row = rowWithQueen + 1; row < field.GetLength(0); row++)
            {
                if (field[row, colWithQueen] == true)
                {
                    return false;
                }
            }

            // Check for another queen in the same column on the top side
            for (int row = rowWithQueen - 1; row >= 0; row--)
            {
                if (field[row, colWithQueen] == true)
                {
                    return false;
                }
            }

            // Check for another queen in the diagonal on the right bottom side
            for (int row = rowWithQueen + 1; row < field.GetLength(0); row++)
            {
                for (int col = colWithQueen + 1; col < field.GetLength(1); col++)
                {
                    if ((row - rowWithQueen) == (col - colWithQueen))   //check for a possible diagonal
                    {
                        if (field[row, col] == true)
                        {
                            return false;
                        }
                    }
                }
            }

            // Check for another queen in the diagonal on the right top side
            for (int row = rowWithQueen - 1; row >= 0; row--)
            {
                for (int col = colWithQueen + 1; col < field.GetLength(1); col++)
                {
                    if ((rowWithQueen - row) == (col - colWithQueen))
                    {
                        if (field[row, col] == true)
                        {
                            return false;
                        }
                    }
                }
            }
            
            // Check for another queen in the diagonal on the left bottom side
            for (int row = rowWithQueen + 1; row < field.GetLength(0); row++)
            {
                for (int col = colWithQueen - 1; col >= 0; col--)
                {
                    if ((row - rowWithQueen) == (colWithQueen - col))
                    {
                        if (field[row, col] == true)
                        {
                            return false;
                        }
                    }
                }
            }

            // Check for another queen in the diagonal on the left top side
            for (int row = rowWithQueen - 1; row >= 0; row--)
            {
                for (int col = colWithQueen - 1; col >= 0; col--)
                {
                    if ((rowWithQueen- row) == (colWithQueen - col))
                    {
                        if (field[row, col] == true)
                        {
                            return false;
                        }
                    }
                }
            }
            return true;
        }
    }
}