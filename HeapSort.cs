using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sorts
{
    public static partial class Sorts
    {
        public static void HeapSort<T>(T[] array) where T : IComparable<T>
        {
            for (int i = array.Length / 2 - 1; i >= 0; i--)
            {
                Heapify(array, array.Length, i);
            }

            for (int i = array.Length - 1; i > 0; i--)
            {
                (array[0], array[i]) = (array[i], array[0]);

                Heapify(array, i, 0);
            }
        }


        private static void Heapify<T>(T[] array, int heapSize, int root)
            where T : IComparable<T>
        {
            int largest = root;
            int left = 2 * root + 1;
            int right = 2 * root + 2;

            if (left < heapSize && array[left].CompareTo(array[largest]) > 0)
                largest = left;

            if (right < heapSize && array[right].CompareTo(array[largest]) > 0)
                largest = right;

            if (largest != root)
            {
                (array[root], array[largest]) = (array[largest], array[root]);
                Heapify(array, heapSize, largest);
            }
        }
    }
}
