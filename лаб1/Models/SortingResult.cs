using System;
using System.Collections.Generic;
using System.Text;

namespace Lab1.Models
{
    public class SortingResult
    {
        public string AlgorithmName { get; set; } = "";
        public string ArrayType { get; set; } = "";
        public int Size { get; set; }

        public long TimeMs { get; set; }     
        public long Comparisons { get; set; }     
        public long Swaps { get; set; }
    }
}
