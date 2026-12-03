namespace AdventOfCode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] stringMap = File.ReadAllLines(@"..\..\..\Data.txt");

            int count = 0;

            for(int i = 0; i < stringMap.Length -1; i++)
            {
                for(int j = 0; j < stringMap[i].Length -1; j++)
                {
                    char first = stringMap[i][j];

                    if (first == '#')
                    {
                        for (int k = j+1; k < stringMap.Length; k++)
                        {
                            char second = stringMap[i][k];
                            if (second == '#')
                            {
                                int distance = k - j;

                                if (i + distance > stringMap.Length -1)
                                {
                                    break;
                                }

                                char thired = stringMap[i + distance][j];

                                char fourthed = stringMap[i + distance][k];

                                if (thired == '#' && fourthed == '#')
                                {
                                    count++;
                                }
                            }
                        }
                    }
                }
            }
            Console.WriteLine(count);
        }
    }
}
