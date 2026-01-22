using Lab1.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lab1.Sorting
{
    public static class InsertionSort
    {
        public static SortingResult Sort(int[] array)
        {
            long comparisons = 0;
            long swaps = 0;

            for (int i = 1; i < array.Length; i++)
            {
                int key = array[i];
                int j = i - 1;

                while (j >= 0)
                {
                    comparisons++;

                    if (array[j] > key)
                    {
                        array[j + 1] = array[j];
                        swaps++;
                        j--;
                    }
                    else
                        break;
                }

                array[j + 1] = key;
                swaps++;
            }

            return new SortingResult
            {
                Comparisons = comparisons,
                Swaps = swaps
            };
        }
    }
}
