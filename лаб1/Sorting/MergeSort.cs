using Lab1.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lab1.Sorting
{
    public static class MergeSort
    {
        private static long comparisons;
        private static long swaps;

        public static SortingResult Sort(int[] array)
        {
            comparisons = 0;
            swaps = 0;

            MergeSortInternal(array, 0, array.Length - 1);

            return new SortingResult
            {
                Comparisons = comparisons,
                Swaps = swaps
            };
        }

        private static void MergeSortInternal(int[] arr, int left, int right)
        {
            if (left < right)
            {
                int mid = (left + right) / 2;

                MergeSortInternal(arr, left, mid);
                MergeSortInternal(arr, mid + 1, right);

                Merge(arr, left, mid, right);
            }
        }

        private static void Merge(int[] arr, int left, int mid, int right)
        {
            int n1 = mid - left + 1;
            int n2 = right - mid;

            int[] L = new int[n1];
            int[] R = new int[n2];

            for (int i = 0; i < n1; i++)
                L[i] = arr[left + i];
            for (int j = 0; j < n2; j++)
                R[j] = arr[mid + 1 + j];

            int iL = 0, iR = 0, k = left;

            while (iL < n1 && iR < n2)
            {
                comparisons++;
                if (L[iL] <= R[iR])
                {
                    arr[k++] = L[iL++];
                }
                else
                {
                    arr[k++] = R[iR++];
                }
                swaps++;
            }

            while (iL < n1)
            {
                arr[k++] = L[iL++];
                swaps++;
            }

            while (iR < n2)
            {
                arr[k++] = R[iR++];
                swaps++;
            }
        }
    }
}
