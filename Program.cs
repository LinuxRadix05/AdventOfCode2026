namespace AdventOfCode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string buttonString = File.ReadAllText(@"..\..\..\Data.txt");

            List<string> buttons = buttonString.Split(" ").ToList();

            List<int> numbers = new();

            for (int i = 0; i < buttons.Count; i++)
            {
                buttons[i] = buttons[i].Replace("[", string.Empty);
                buttons[i] = buttons[i].Replace("]", string.Empty);
            }

            buttons.Add(" ");
            bool same = false;

            foreach (string button in buttons)
            {
                numbers.Add(ButtonPress(0, button));
            }

            numbers = numbers.Distinct().Order().ToList();

            while (!same)
            {
                List<int> newNumbers = new();
                List<int> oldNumbers = new();

                foreach (int number in numbers)
                {
                    foreach (string button in buttons)
                    {
                        int newNumber = ButtonPress(number, button);

                        if (newNumber < 10000)
                        {
                            newNumbers.Add(newNumber);
                        }
                    }
                }

                oldNumbers.AddRange(numbers);
                numbers.AddRange(newNumbers);
                numbers = numbers.Distinct().Order().ToList();
                if (oldNumbers.Count == numbers.Count)
                {
                    same = true;
                }
            }
            int result = 0;
            foreach (int digit in numbers)
            {
                Console.WriteLine(digit);
                result += digit;
            }
            Console.WriteLine(result);
        }

        public static int ButtonPress(int display, string button)
        {
            if (button != " ")
            {
                if (int.TryParse(button, out int integer3) == true)
                {
                    display = int.Parse($"{display}{integer3}");
                }
                else if (button[0] == '*')
                {
                    string number = button.Remove(0, 1);
                    display *= int.Parse(number);
                }
                else if (button[0] == '/')
                {
                    string number = button.Remove(0, 1);
                    display /= int.Parse(number);
                }
                else if (button[1] == '-' && button[2] == '>')
                {
                    display = int.Parse(display.ToString().Replace(button[0], button[3]));
                }
                else if (button == "oct")
                {
                    if (display != 0)
                    {
                        int number = display;
                        string octal = "";

                        while (number > 0)
                        {
                            octal = (number % 8) + octal;
                            number /= 8;
                        }

                        display = int.Parse(octal);
                    }
                }
                else if (button == "bksp")
                {
                    if (display != 0)
                    {
                        display = display / 10;
                    }
                }
            }
            return display;

        }
    }
}