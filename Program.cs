namespace AdventOfCode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] map = File.ReadAllLines(@"..\..\..\Data.txt");

            Dictionary<int, List<int>> conections = new();

            foreach (string cordinate in map)
            {
                int idLenght = cordinate.IndexOf('-');
                int id = int.Parse(cordinate.Remove(idLenght));

                string values = cordinate.Remove(0, cordinate.IndexOf('-') + 1);
                List<string> valueList = values.Split(',').ToList();
                List<int> intValues = new();

                foreach (string value in valueList)
                {
                    intValues.Add(int.Parse(value));
                }

                int key = conections.FirstOrDefault(x => x.Key == id).Key;
                if (key == 0)
                {
                    conections.Add(id, intValues);
                }
                else
                {
                    List<int> addList = conections.First(x => x.Key == id).Value;
                    addList.AddRange(intValues);
                    addList = addList.Distinct().ToList();
                }

                foreach (int value in intValues)
                {
                    int valueKey = conections.FirstOrDefault(x => x.Key == value).Key;
                    if (valueKey == 0)
                    {
                        List<int> add = new List<int> { id };
                        conections.Add(value, add);
                    }
                    else
                    {
                        List<int> addList = conections.First(x => x.Key == value).Value;
                        if (!addList.Contains(id))
                        {
                            addList.Add(id);
                        }
                    }
                }
            }

            bool last = false;

            while (!last)
            {
                List<int> remove = new();
                foreach ( KeyValuePair<int,List<int>> keyValuePair in conections)
                {
                    List<int> values = keyValuePair.Value;
                    if(values.Count < 4)
                    {
                        remove.Add(keyValuePair.Key);
                    }
                }

                foreach(int id in remove)
                {
                    List<List<int>> removeValues = conections.Where(x => x.Value.Contains(id)).Select(x => x.Value).ToList();
                    foreach(List<int> removeValue in removeValues)
                    {
                        removeValue.Remove(id);
                    }
                    conections.Remove(id);
                }

                if (conections.Count == 1)
                {
                    last = true;
                }
            }
            Console.WriteLine(conections.First().Key);
        }
    }
}