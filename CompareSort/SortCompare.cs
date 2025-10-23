/*--------------------------------------------------------------
*				HTBLA-Leonding / Class: 1AHIF
*--------------------------------------------------------------
*              Eymen Sevim
*--------------------------------------------------------------
* Description: Sorting Numbers
*--------------------------------------------------------------
*/

using System;
using System.Diagnostics;

namespace SortCompare
{
    class Program
    {
        enum SortingStrategy
        {
            BruteForce,
            BubbleSort,
            InsertionSort,
            SelectionSort
        };

        static void Main(string[] args)
        {
            Console.WriteLine("Sorting Numbers");
            Console.WriteLine("===============");
            Console.WriteLine();

            Console.Write("Please enter array size: ");
            int arraySize = int.Parse(Console.ReadLine());
            int[] numbers = CreateRandomArray(arraySize);
            int[] sorted = new int[arraySize];

            Console.WriteLine($"Ticks for sorting {arraySize} numbers:");
            Console.WriteLine($"- BruteForce:           :   {MeasureSortingTime(numbers, sorted, SortingStrategy.BruteForce)}");
            Console.WriteLine($"- BubbleSort:           :   {MeasureSortingTime(numbers, sorted, SortingStrategy.BubbleSort)}");
            Console.WriteLine($"- InsertionSort:        :   {MeasureSortingTime(numbers, sorted, SortingStrategy.InsertionSort)}");
            Console.WriteLine($"- SelectionSort:        :   {MeasureSortingTime(numbers, sorted, SortingStrategy.SelectionSort)}");

            Console.WriteLine($"Ticks for sorting already sorted {arraySize} numbers:");
            Console.WriteLine($"- BruteForce:           :   {MeasureSortingTime(sorted, sorted, SortingStrategy.BruteForce)}");
            Console.WriteLine($"- BubbleSort:           :   {MeasureSortingTime(sorted, sorted, SortingStrategy.BubbleSort)}");
            Console.WriteLine($"- InsertionSort:        :   {MeasureSortingTime(sorted, sorted, SortingStrategy.InsertionSort)}");
            Console.WriteLine($"- SelectionSort:        :   {MeasureSortingTime(sorted, sorted, SortingStrategy.SelectionSort)}" +
                $"");
        

        // int[] numbers = CreateRandom(arraySize);

        //TODO
    }
        private static int[] CreateRandomArray(int size)
        {
            Random random = new Random();
            int[] array = new int[size];
            for (int i = 0; i < size; i++)
            {
                array[i] = random.Next(1, 10000);
            }
            return array;
        }
        private static long MeasureSortingTime(int[] numbers, int[] sorted, SortingStrategy strategy)
        {
            Array.Copy(numbers, sorted, numbers.Length);
            Stopwatch timer = Stopwatch.StartNew();
            switch (strategy)
            {
                case SortingStrategy.BruteForce: Sorting.SortBruteForce(sorted); break;
                case SortingStrategy.BubbleSort: Sorting.BubbleSort(sorted); break;
                case SortingStrategy.InsertionSort: Sorting.InsertionSort(sorted); break;
                case SortingStrategy.SelectionSort: Sorting.SelectionSort(sorted); break;
            }
            timer.Stop();
            return timer.ElapsedTicks;
        }

    }
}