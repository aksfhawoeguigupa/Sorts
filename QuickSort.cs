using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sorts
{
    public static partial class Sorts
    {
        // Public entry
        public static void QuickSort<T>(T[] array) where T : IComparable<T>
        {
            if (array == null || array.Length < 2) return;
            QuickSortInternal(array, 0, array.Length - 1);
        }

        // Internal quicksort with tail recursion elimination and insertion cutoff
        private static void QuickSortInternal<T>(T[] a, int low, int high) where T : IComparable<T>
        {
            const int INSERTION_CUTOFF = 16;

            while (low < high)
            {
                if (high - low < INSERTION_CUTOFF)
                {
                    InsertionSort(a, low, high);
                    break;
                }

                int p = HoarePartitionMedianOfThree(a, low, high);

                // Recurse on the smaller side first to limit stack depth
                if (p - low < high - (p + 1))
                {
                    QuickSortInternal(a, low, p);
                    low = p + 1; // tail-call into the larger side
                }
                else
                {
                    QuickSortInternal(a, p + 1, high);
                    high = p; // tail-call into the larger side
                }
            }
        }

        // Hoare partition using median-of-three pivot selection
        private static int HoarePartitionMedianOfThree<T>(T[] a, int low, int high) where T : IComparable<T>
        {
            int mid = low + ((high - low) >> 1);
            int pivotIndex = MedianOfThreeIndex(a, low, mid, high);
            T pivot = a[pivotIndex];

            int left = low - 1;
            int right = high + 1;

            while (true)
            {
                do { left++; } while (a[left].CompareTo(pivot) < 0);
                do { right--; } while (a[right].CompareTo(pivot) > 0);

                if (left >= right)
                    return right;

                Swap(a, left, right);
            }
        }

        // Return index of median among a[x], a[y], a[z]
        private static int MedianOfThreeIndex<T>(T[] a, int x, int y, int z) where T : IComparable<T>
        {
            T A = a[x], B = a[y], C = a[z];

            // if B is between A and C
            if ((A.CompareTo(B) <= 0 && B.CompareTo(C) <= 0) || (C.CompareTo(B) <= 0 && B.CompareTo(A) <= 0))
                return y;

            // if A is between B and C
            if ((B.CompareTo(A) <= 0 && A.CompareTo(C) <= 0) || (C.CompareTo(A) <= 0 && A.CompareTo(B) <= 0))
                return x;

            // otherwise C is the median
            return z;
        }

        private static void InsertionSort<T>(T[] a, int low, int high) where T : IComparable<T>
        {
            for (int i = low + 1; i <= high; i++)
            {
                T key = a[i];
                int j = i - 1;
                while (j >= low && a[j].CompareTo(key) > 0)
                {
                    a[j + 1] = a[j];
                    j--;
                }
                a[j + 1] = key;
            }
        }

        private static void Swap<T>(T[] a, int i, int j)
        {
            (a[i], a[j]) = (a[j], a[i]);
        }
    }
}
