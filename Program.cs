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
                ButtonPress(0, button, buttons, count);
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

        public static void ButtonPress(int display, string button, List<string> buttons, List<int> count)
        {
            int newDisplay = display;
            if (button != " ")
            {
                if (int.TryParse(button, out int integer3) == true)
                {
                    newDisplay = int.Parse($"{newDisplay}{integer3}");
                }
                else if (button[0] == '*')
                {
                    string number = button.Remove(0, 1);
                    newDisplay *= int.Parse(number);
                }
                else if (button[0] == '/')
                {
                    string number = button.Remove(0, 1);
                    newDisplay /= int.Parse(number);
                }
                else if (button[1] == '-' && button[2] == '>')
                {
                    newDisplay = int.Parse(newDisplay.ToString().Replace(button[0], button[3]));
                }
                else if (button == "oct")
                {
                    if (newDisplay != 0)
                    {
                        int number = newDisplay;
                        string octal = "";

                        while (number > 0)
                        {
                            octal = (number % 8) + octal;
                            number /= 8;
                        }

                        newDisplay = int.Parse(octal);
                    }
                }
                else if (button == "bksp")
                {
                    if (newDisplay != 0)
                    {
                        newDisplay = newDisplay / 10;
                    }
                }
            }
            else
            {
                return;
            }

            if(newDisplay >= 10000)
            {
                return;
            }
            else if(newDisplay == 0)
            {
                return;
            }
            else
            {
                foreach(string newButton in buttons)
                {
                    count.Add(newDisplay);
                    ButtonPress(newDisplay,newButton,buttons,count);
                }
            }
        }
    }
}