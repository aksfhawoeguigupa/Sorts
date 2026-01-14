using System.ComponentModel;
using System.Diagnostics;
using System;
using System.Threading.Tasks;
using System.Net;

namespace Sorts
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string addressNumbers = GetAddress(4);
            long[] numbers = GetFile<long>(addressNumbers);

            string addressWords = GetAddress(6);
            string[] words = GetFile<string>(addressWords);

            Action<long[]>[] algorithmsLong =
            {
                //Sorts.SelectionSort,
                //Sorts.BubbleSort,
                //Sorts.InsertonSort,
                Sorts.HeapSort,
                Sorts.QuickSort,
                Sorts.RadixSort
            };

            Action<string[]>[] algorithmsString =
           {
                //Sorts.SelectionSort,
                //Sorts.BubbleSort,
                //Sorts.InsertonSort,
                Sorts.HeapSort,
                Sorts.QuickSort,
                Sorts.RadixSort
            };

            for (int i = 0; i < algorithmsLong.Length; i++)
            {
                // Vytvoříme kopii, abychom nezničili původní pole pro další algoritmy
                long[] clonedDataNumbers = (long[])numbers.Clone();
                string[] clonedDataWords = (string[])words.Clone();

                Console.WriteLine("Testing: " + addressNumbers);
                RunSort<long>(clonedDataNumbers, algorithmsLong[i]);

                Console.WriteLine("Testing: " + addressWords);
                RunSort<string>(clonedDataWords, algorithmsString[i]);

                Console.WriteLine("----------------------------------------------");
            }
        }

        static void RunSort<T>(T[] array, Action<T[]> algorithm) where T : IComparable<T>
        {
            double sortedPercentageStart = SortedPercentage(array);

            Stopwatch sw = Stopwatch.StartNew();

            Console.WriteLine($"Testing {algorithm.Method.Name}...");
            Task sortTask = Task.Run(() =>
            {
                algorithm(array);
            });

            // čekáme maximálně 1 hodinu
            bool finishedInTime = sortTask.Wait(TimeSpan.FromHours(1));

            sw.Stop();

            double elapsedSeconds = sw.Elapsed.TotalSeconds;
            double maxSeconds = TimeSpan.FromHours(1).TotalSeconds;

            double percent = Math.Min(100, (elapsedSeconds / maxSeconds) * 100);

            if (finishedInTime)
            {
                Console.WriteLine("Sorting finished.");
            }
            else
            {
                Console.WriteLine("Sorting not FINISHED – time limit exceeded.");
            }

            Console.WriteLine($"Runtime: {sw.Elapsed}");
            //Console.WriteLine($"Procento z 1 hodiny: {percent:F2} %");
            Console.WriteLine("Sorted percentage: " + (((SortedPercentage(array) - sortedPercentageStart)/(100 - sortedPercentageStart)) * 100) + "%\n");
        }


        static string GetAddress(int type)
        {
            string address = "";
            switch (type)
            {
                case 1:
                    address = "integers_0_to_4294967295.txt";
                    break;
                case 2:
                    address = "rando_1M_cela_cisla.txt";
                    break;
                case 3:
                    address = "random_10M_interval.txt";
                    break;
                case 4:
                    address = "random_integers_10M.txt";
                    break;
                case 5:
                    address = "random_words_1M.txt";
                    break;
                default:
                    address = "random_words_10M.txt";
                    break;
            }

            return address;
        }

        static T[] GetFile<T>(string fileName)
        {
            T[] numbers = File.ReadAllLines(/*address*/@"..\..\..\Files\" + fileName)
                                .Select(line => (T)Convert.ChangeType(line, typeof(T)))
                                .ToArray();

            return numbers;
        }

        static double SortedPercentage<T>(T[] array) where T : IComparable<T>
        {
            if (array.Length < 2)
                return 100;

            int correct = 0;

            for (int i = 0; i < array.Length - 1; i++)
            {
                if (array[i].CompareTo(array[i + 1]) <= 0)
                    correct++;
            }

            return (double)correct / (array.Length - 1) * 100;
        }
    }
}