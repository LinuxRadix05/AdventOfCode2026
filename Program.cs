using System.Text;

namespace AdventOfCode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] passwordData = File.ReadAllLines(@"..\..\..\Data.txt");

            string seed = passwordData[0].Remove(0, passwordData[0].IndexOf(":") + 2);

            int passwordStart = int.Parse(passwordData[1].Remove(0, passwordData[1].IndexOf(":") + 2));

            int passwordLength = int.Parse(passwordData[2].Remove(0, passwordData[2].IndexOf(":") + 2));

            for (int i = 0; seed.Length <= passwordStart + passwordLength; i++)
            {
                string toAdd = seed.Remove(i * 2 + 1);

                toAdd = toAdd.Remove(0, i);

                char[] charArray = toAdd.ToCharArray();
                Array.Reverse(charArray);
                toAdd = new string(charArray);

                seed = new StringBuilder(seed).Append(toAdd).ToString();
            }

            string password = seed.Remove(0, passwordStart -1);

            password = password.Remove(passwordLength);

            Console.WriteLine(password);
        }
    }
}