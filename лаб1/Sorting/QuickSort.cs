using Lab1.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lab1.Sorting
{
    public static class QuickSort
    {
        private static long comparisons;
        private static long swaps;

        public static SortingResult Sort(int[] array)
        {
            comparisons = 0;
            swaps = 0;

            QuickSortInternal(array, 0, array.Length - 1);

            return new SortingResult
            {
                Comparisons = comparisons,
                Swaps = swaps
            };
        }

        private static void QuickSortInternal(int[] arr, int low, int high)
        {
            if (low < high)
            {
                int pi = Partition(arr, low, high);
                QuickSortInternal(arr, low, pi - 1);
                QuickSortInternal(arr, pi + 1, high);
            }
        }

        private static int Partition(int[] arr, int low, int high)
        {
            int pivot = arr[high];
            int i = low - 1;

            for (int j = low; j < high; j++)
            {
                comparisons++;
                if (arr[j] < pivot)
                {
                    i++;
                    Swap(arr, i, j);
                }
            }

            Swap(arr, i + 1, high);
            return i + 1;
        }

        private static void Swap(int[] arr, int i, int j)
        {
            swaps++;
            int temp = arr[i];
            arr[i] = arr[j];
            arr[j] = temp;
        }
    }
}
