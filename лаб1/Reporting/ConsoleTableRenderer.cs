using Lab1.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lab1.Reporting
{
    public static class ConsoleTableRenderer
    {
        public static void RenderPerformanceTable(List<SortingResult> results)
        {
            Console.WriteLine("-------------------------------------------------------------------------------------");
            Console.WriteLine($"{"Algorithm",-12} {"Type",-10} {"Size",-8} {"Time(ms)",-10} {"Comp",-10} {"Swaps",-10}");
            Console.WriteLine("-------------------------------------------------------------------------------------");

            foreach (var r in results)
            {
                Console.WriteLine(
                    $"{r.AlgorithmName,-12} {r.ArrayType,-10} {r.Size,-8} {r.TimeMs,-10} {r.Comparisons,-10} {r.Swaps,-10}"
                );
            }

            Console.WriteLine("-------------------------------------------------------------------------------------");
        }
    }
}
