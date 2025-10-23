namespace SchiffeSetzen
{
    using System;

    static class SchiffeSetzen
    {
        static void Main(string[] args)
        {
            PositionX();
        }

        static void PositionX()
        {
            char[,] field = new char[10, 10];

            for (int row = 0; row < 10; row++)
            {
                for (int col = 0; col < 10; col++)
                {
                    field[row, col] = ' ';
                }
            }

            bool finished = false;

            while (!finished)
            {
                Console.Clear();
                Console.WriteLine("    0   1   2   3   4   5   6   7   8   9");
                Console.WriteLine("  +---+---+---+---+---+---+---+---+---+---+");

                for (int row = 0; row < 10; row++)
                {
                    char rowChar = (char)('A' + row); //Buchstaben A-J
                    Console.Write($"{rowChar} |");

                    for (int col = 0; col < 10; col++)
                    {
                        Console.Write($" {field[row, col]} |");
                    }

                    Console.WriteLine();
                    Console.WriteLine("  +---+---+---+---+---+---+---+---+---+---+");
                }

                Console.Write("Enter position (e.g. A1 or press Enter to exit): ");
                string input = Console.ReadLine();

                if (string.IsNullOrEmpty(input))
                {
                    finished = true;
                }
                else if (input.Length == 2)
                {
                    char rowInput = char.ToUpper(input[0]); //Großbuchstaben
                    char colInput = input[1];

                    if (rowInput >= 'A' && rowInput <= 'J' && colInput >= '0' && colInput <= '9')
                    {
                        int rowIndex = rowInput - 'A';
                        int colIndex = colInput - '0';

                        field[rowIndex, colIndex] = 'X';
                    }
                }
            }
        }
    }
}
