namespace AdventOfCode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string buttonString = File.ReadAllText(@"..\..\..\Data.txt");

            List<string> buttons = buttonString.Split(" ").ToList();

            List<int> count = new();

            for (int i = 0; i < buttons.Count; i++)
            {
                buttons[i] = buttons[i].Replace("[", string.Empty);
                buttons[i] = buttons[i].Replace("]", string.Empty);
            }

            buttons.Add(" ");

            foreach (string button in buttons)
            {
                foreach (string button2 in buttons)
                {
                    foreach (string button3 in buttons)
                    {
                        foreach (string button4 in buttons)
                        {
                            int display = 0;
                            display = ButtonPress(display, button);
                            display = ButtonPress(display, button2);
                            display = ButtonPress(display, button3);
                            count.Add(ButtonPress(display, button4));
                        }
                    }
                }
            }
            List<int> sum = new(); 
            sum.AddRange(count.Distinct().Order());
            int result = 0;
            foreach(int digit in sum)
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