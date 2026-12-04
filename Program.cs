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
                for(int j = 0; j < stringMap.Length -1; j++)
                {
                    char first = stringMap[i][j];
                    
                    if (first == '#')
                    {
                        for (int l = i; l < stringMap.Length; l++)
                        {
                            for (int k = j+1; k < stringMap.Length; k++)
                            {
                                char second = stringMap[l][k];
                                
                                if (second == '#')
                                {
                                    int distance1 = k - j;
                                    int distance2 = l - i;

                                    int vertical = distance1 - distance2;
                                    int horizontal = distance2 + distance1;

                                    if (i + distance1 > stringMap.Length - 1 || i+ distance1 < 0 || 
                                        j - distance2 > stringMap.Length -1|| j - distance2 < 0 )
                                    {
                                        break;
                                    }
                                    if (i + horizontal > stringMap.Length -1 || i + horizontal < 0 ||
                                        j + vertical > stringMap.Length - 1 || j + vertical < 0)
                                    {
                                        break;
                                    }

                                    char third = stringMap[i + distance1][j - distance2];

                                    char fourth = stringMap[i+ horizontal][ j + vertical];

                                    if (third == '#' && fourth == '#')
                                    {
                                        count++;
                                    }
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
