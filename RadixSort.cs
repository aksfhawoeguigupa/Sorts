using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sorts
{
    public static partial class Sorts
    {
        // ==========================================================
        // ČÁST 1: PŘETÍŽENÍ (ROZCESTNÍK)
        // ==========================================================

        // Tato verze se zavolá, když přijde pole longů
        public static void RadixSort(long[] array)
        {
            RadixSortLongLSD(array);
        }

        // Tato verze se zavolá, když přijde pole stringů
        public static void RadixSort(string[] array)
        {
            RadixSortStringMSD(array);
        }

        // ==========================================================
        // ČÁST 2: IMPLEMENTACE PRO LONG (LSD)
        // ==========================================================
        private static void RadixSortLongLSD(long[] array)
        {
            if (array == null || array.Length < 2) return;

            // Ošetření záporných čísel (flip sign bit)
            for (int i = 0; i < array.Length; i++) array[i] ^= long.MinValue;

            long[] buffer = new long[array.Length];

            // 8 průchodů (64 bitů / 8 bitů na byte)
            for (int shift = 0; shift < 64; shift += 8)
            {
                int[] count = new int[256];

                for (int i = 0; i < array.Length; i++)
                    count[(array[i] >> shift) & 0xFF]++;

                for (int i = 1; i < 256; i++)
                    count[i] += count[i - 1];

                for (int i = array.Length - 1; i >= 0; i--)
                    buffer[--count[(array[i] >> shift) & 0xFF]] = array[i];

                Array.Copy(buffer, array, array.Length);
            }

            // Vrácení znaménka
            for (int i = 0; i < array.Length; i++) array[i] ^= long.MinValue;
        }

        // ==========================================================
        // ČÁST 3: IMPLEMENTACE PRO STRING (MSD)
        // ==========================================================
        private static void RadixSortStringMSD(string[] array)
        {
            if (array == null || array.Length < 2) return;
            string[] aux = new string[array.Length];
            MSD_Sort_Recursive(array, 0, array.Length - 1, 0, aux);
        }

        private static void MSD_Sort_Recursive(string[] a, int low, int high, int d, string[] aux)
        {
            // Optimalizace: Pro malá pole přepnout na Insertion Sort
            if (high <= low + 15)
            {
                InsertionSortForMSD(a, low, high, d);
                return;
            }

            int R = 256; // ASCII
            int[] count = new int[R + 2];

            // Četnosti
            for (int i = low; i <= high; i++)
                count[CharAt(a[i], d) + 2]++;

            // Indexy
            for (int r = 0; r < R + 1; r++)
                count[r + 1] += count[r];

            // Distribuce
            for (int i = low; i <= high; i++)
                aux[count[CharAt(a[i], d) + 1]++] = a[i];

            // Kopírování zpět
            for (int i = low; i <= high; i++)
                a[i] = aux[i - low];

            // Rekurze
            for (int r = 0; r < R; r++)
                MSD_Sort_Recursive(a, low + count[r], low + count[r + 1] - 1, d + 1, aux);
        }

        // Pomocné metody pro String MSD
        private static int CharAt(string s, int d) => d < s.Length ? s[d] : -1;

        private static void InsertionSortForMSD(string[] a, int low, int high, int d)
        {
            for (int i = low; i <= high; i++)
                for (int j = i; j > low && Less(a[j], a[j - 1], d); j--)
                    (a[j], a[j - 1]) = (a[j - 1], a[j]); // Tuple swap (C# 7+)
        }

        private static bool Less(string v, string w, int d)
        {
            for (int i = d; i < Math.Min(v.Length, w.Length); i++)
            {
                if (v[i] < w[i]) return true;
                if (v[i] > w[i]) return false;
            }
            return v.Length < w.Length;
        }
    }
}
