using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sorts
{
    public static partial class Sorts
    {
        public static void InsertonSort<T>(T[] array) where T : IComparable<T>
        {
            for (int i = 1; i < array.Length; i++)
            {
                T key = array[i];
                int j = i - 1;

                for (; j >= 0 && array[j].CompareTo(key) > 0; j--)
                {
                    array[j + 1] = array[j];
                }

                array[j + 1] = key;
            }
        }
    }
}
