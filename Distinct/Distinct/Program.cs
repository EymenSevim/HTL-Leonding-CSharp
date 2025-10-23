/*--------------------------------------------------------------
*				HTBLA-Leonding / Class: 1AHIF
*--------------------------------------------------------------
*              Eymen Sevim
*--------------------------------------------------------------
* Description: (Array-)Distinct with UnitTests
*--------------------------------------------------------------
*/
namespace Distinct
{
    using System;
    using System.Linq;

    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Distinct");
            Console.WriteLine("**********************");

            Console.Write("Please enter the count of numbers: ");
            string input = Console.ReadLine();
            int counter = int.Parse(input);
            string input2;
            int[] list = new int[counter];
            int number;

            for (int i = 0; i < counter; i++)
            {
                Console.Write($"Please enter {i + 1}. number: ");
                input2 = Console.ReadLine();
                number = int.Parse(input2);
                list[i] = number;

            }

            bool isDistinct = DistinctTools.IsDistinct(list);

            if (isDistinct)
            {
                Console.WriteLine($"Input: {string.Join(", ", list)} => This array is distinct");
            }
            else
            {
                Console.WriteLine($"Input: {string.Join(", ", list)} => This array is NOT distinct");
            }
            Console.WriteLine($"Distinct: {string.Join(", ", DistinctTools.Distinct(list))}");
            Console.WriteLine($"Duplicates: {string.Join(", ", DistinctTools.Duplicate(list))}");
        }
    }
}