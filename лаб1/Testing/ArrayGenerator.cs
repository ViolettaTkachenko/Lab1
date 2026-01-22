using System;
using System.Collections.Generic;
using System.Text;

namespace Lab1.Testing
{
    public static class ArrayGenerator
    {
        public static int[] GenerateSortedArray(int size)
        {
            int[] arr = new int[size];
            for (int i = 0; i < size; i++)
                arr[i] = i + 1;
            return arr;
        }
        public static int[] GenerateReverseSortedArray(int size)
        {
            int[] arr = new int[size];
            for (int i = 0; i < size; i++)
                arr[i] = size - i;
            return arr;
        }

        public static int[] GenerateRandomlySortedArray(int size)
        {
            int[] arr = GenerateSortedArray(size);
            Random rand = new Random();

            for (int i = arr.Length - 1; i > 0; i--)
            {
                int j = rand.Next(0, i + 1);

                int temp = arr[i];
                arr[i] = arr[j];
                arr[j] = temp;
            }

            return arr;
        }
    }
}
