namespace AdventOfCode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] locations = File.ReadAllLines(@"..\..\..\Data.txt");

            bool shovelSolved = false;

            List<Cordinates> cordinates = new();

            while (!shovelSolved)
            {
                foreach (string location in locations)
                {
                    if(!cordinates.Any(x => x.Name == (location.Remove(location.IndexOf(" ")))))
                    {
                        if (location.Contains("at"))
                        {
                            string removed = location.Remove(0, location.IndexOf("at") + 3);

                            string[] stringCordinates = removed.Split(",");

                            Cordinates cordinate = new()
                            {
                                Name = location.Remove(location.IndexOf(" ")),
                                X = int.Parse(stringCordinates[0]),
                                Y = int.Parse(stringCordinates[1])
                            };
                            cordinates.Add(cordinate);
                        }
                        else if (location.Contains("from"))
                        {
                            Cordinates? fromCordinate = cordinates.FirstOrDefault(x => x.Name == location.Remove(0, location.IndexOf("from") + 5));

                            if (fromCordinate != null)
                            {
                                string removed = location.Remove(location.IndexOf("from") - 1);
                                removed = removed.Remove(0, location.IndexOf("is") + 3);
                                string[] stringCordinates = removed.Split(",");

                                Cordinates cordinate = new()
                                {
                                    Name = location.Remove(location.IndexOf(" ")),
                                    X = fromCordinate.X + int.Parse(stringCordinates[0]),
                                    Y = fromCordinate.Y + int.Parse(stringCordinates[1])
                                };

                                cordinates.Add(cordinate);
                            }
                        }
                        else
                        {
                            string help = location.Remove(0, location.IndexOf("between") + 8);
                            Cordinates? fromCordinate1 = cordinates.FirstOrDefault(x => x.Name == help.Remove(help.IndexOf("and") -1));
                            Cordinates? fromCordinate2 = cordinates.FirstOrDefault(x => x.Name == location.Remove(0, location.IndexOf("and") + 4));

                            if (fromCordinate1 != null && fromCordinate2 != null)
                            {
                                int differenceX = (fromCordinate2.X - fromCordinate1.X) / 2;
                                int differenceY = (fromCordinate2.Y - fromCordinate1.Y) / 2;

                                Cordinates cordinate = new()
                                {
                                    Name = location.Remove(location.IndexOf(" ")),
                                    X = fromCordinate1.X + differenceX,
                                    Y = fromCordinate1.Y + differenceY,
                                };

                                cordinates.Add(cordinate);
                            }
                        }
                    }
                }

                if (cordinates.Any(x => x.Name == "SHOVEL"))
                {
                    shovelSolved = true;
                }
            }
            Cordinates result = cordinates.First(x => x.Name == "SHOVEL");
            Console.WriteLine(result.X + "," + result.Y);
        }
    }
}