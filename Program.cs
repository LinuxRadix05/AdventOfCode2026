using Microsoft.VisualBasic;
using System.IO;
namespace AdventOfCode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> IDs = File.ReadAllLines(@"..\..\..\Data.txt")
                   .Select(int.Parse)
                   .ToList();
        }
    }
}
