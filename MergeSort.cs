using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sorts
{
    public static partial class Sorts
    {
        public static void MergeSort<T>(T[] array) where T : IComparable<T>
        {
            T[] tempArray = new T[array.Length];
            MergeSortRecursive(array, tempArray, 0, array.Length - 1);
        }

        private static void MergeSortRecursive<T>(
        T[] array,
        T[] tempArray,
        int left,
        int right) where T : IComparable<T>
        {
            if (left >= right)
                return;

            int mid = (left + right) / 2;
            MergeSortRecursive(array, tempArray, left, mid);
            MergeSortRecursive(array, tempArray, mid + 1, right);

            Merge(array, tempArray, left, mid, right);

        }

        private static void Merge<T>(
        T[] array,
        T[] tempArray,
        int left,
        int mid,
        int right) where T : IComparable<T>
        {
            int i = left;
            int j = mid + 1;
            int k = left;

            while (i <= mid && j <= right)
            {
                if (array[i].CompareTo(array[j]) <= 0)
                    tempArray[k++] = array[i++];
                else
                    tempArray[k++] = array[j++];
            }

            while (i <= mid)
                tempArray[k++] = array[i++];

            while (j <= right)
                tempArray[k++] = array[j++];

            for (int p = left; p <= right; p++)
                array[p] = tempArray[p];
        }

    }
}
