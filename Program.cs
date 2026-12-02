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
            
            List<CountIds> countIds = new List<CountIds>();

            foreach (int id in IDs)
            {
                CountIds? count = countIds.FirstOrDefault(x => x.Id == id);

                if (count == null)
                {
                    count = new CountIds();
                    count.Id = id;
                    count.Count = 1;
                    countIds.Add(count);
                }
                else { count.Count++; }
            }

            countIds = countIds.OrderByDescending(x => x.Count).Take(3).ToList();

            int Result = 1;

            foreach (CountIds id in countIds)
            {
                Result = Result * id.Id;
            }

            Console.WriteLine(Result);
        }
    }
}
