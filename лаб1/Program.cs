using System;
using System.Collections.Generic;
using System.Diagnostics;
using Lab1.Models;
using Lab1.Testing;
using Lab1.Sorting;
using Lab1.Reporting;

class Program
{
    static void Main()
    {
        int[] sizes = { 1000, 5000, 10000 };
        var results = new List<SortingResult>();

        foreach (var size in sizes)
        {
            Test(size, "Sorted", ArrayGenerator.GenerateSortedArray(size), results);
            Test(size, "Random", ArrayGenerator.GenerateRandomlySortedArray(size), results);
            Test(size, "Reverse", ArrayGenerator.GenerateReverseSortedArray(size), results);
        }

        ConsoleTableRenderer.RenderPerformanceTable(results);
        Console.ReadKey();
    }

    static void Test(int size, string type, int[] originalArray, List<SortingResult> results)
    {
        TestAlgorithm("Insertion", type, size, originalArray, InsertionSort.Sort, results);
        TestAlgorithm("Quick", type, size, originalArray, QuickSort.Sort, results);
        TestAlgorithm("Merge", type, size, originalArray, MergeSort.Sort, results);
    }

    static void TestAlgorithm(
        string name,
        string type,
        int size,
        int[] original,
        Func<int[], SortingResult> sortFunc,
        List<SortingResult> results)
    {
        int[] arr = (int[])original.Clone();

        Stopwatch sw = Stopwatch.StartNew();
        var result = sortFunc(arr);
        sw.Stop();

        result.AlgorithmName = name;
        result.ArrayType = type;
        result.Size = size;
        result.TimeMs = sw.ElapsedMilliseconds;

        results.Add(result);
    }
}